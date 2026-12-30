using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Glow
{
    // Read-only application metadata sources. No Win32_Product, installer execution or shortcut resolution.
    internal static class GlowInstalledAppsNative
    {
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("msi.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern uint MsiGetProductInfoExW(string product, string userSid, uint context,
            string property, StringBuilder value, ref uint length);

        internal static bool IsVisible(object systemComponent, string parent, string release)
        {
            if (int.TryParse(Convert.ToString(systemComponent, CultureInfo.InvariantCulture), out int hidden) && hidden == 1) return false;
            if (!string.IsNullOrWhiteSpace(parent)) return false;
            string type = (release ?? string.Empty).Trim();
            return !new[] { "Update", "Hotfix", "Security Update", "Service Pack" }.Contains(type, StringComparer.OrdinalIgnoreCase);
        }

        internal static string ReadMsiProperty(string productKey, bool currentUser, string property)
        {
            if (!Guid.TryParse(productKey, out Guid code)) return null;
            try
            {
                string product = code.ToString("B").ToUpperInvariant();
                string Read(uint context)
                {
                    uint n = 0;
                    uint result = MsiGetProductInfoExW(product, null, context, property, null, ref n);
                    if ((result != 0 && result != 234) || n == 0 || n > 32768) return null;
                    n++;
                    var value = new StringBuilder((int)n);
                    return MsiGetProductInfoExW(product, null, context, property, value, ref n) == 0
                        ? value.ToString().Trim() : null;
                }
                if (!currentUser) return Read(4);
                string managed = Read(1), unmanaged = Read(2);
                if (!string.IsNullOrEmpty(managed) && !string.IsNullOrEmpty(unmanaged) &&
                    !managed.Equals(unmanaged, StringComparison.OrdinalIgnoreCase)) return null;
                return string.IsNullOrEmpty(managed) ? unmanaged : managed;
            }
            catch { return null; }
        }

        internal static string ExistingLocalPath(string raw, bool directory)
        {
            try
            {
                string value = Environment.ExpandEnvironmentVariables((raw ?? string.Empty).Trim().Trim('"'));
                if (!GlowSafeIO.IsLocalCandidate(value)) return null;
                string full = Path.GetFullPath(value).TrimEnd('\\', '/');
                if (!GlowSafeIO.IsPlainPath(full)) return null;
                return (directory ? Directory.Exists(full) : File.Exists(full)) ? full : null;
            }
            catch { return null; }
        }

        internal static bool CanMeasureLocation(string path)
        {
            if (ExistingLocalPath(path, true) == null) return false;
            var broad = new[] { Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFilesX86),
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.Windows) };
            return !broad.Where(x => !string.IsNullOrWhiteSpace(x)).Any(x =>
                path.TrimEnd('\\', '/').Equals(x.TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase));
        }

        internal static bool IsInside(string file, string folder)
        {
            return !string.IsNullOrEmpty(file) && !string.IsNullOrEmpty(folder) &&
                file.StartsWith(folder.TrimEnd('\\', '/') + "\\", StringComparison.OrdinalIgnoreCase);
        }

        internal static bool ConfirmProduct(string name, string publisher, string actualName, string actualPublisher)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(actualName) ||
                !name.Trim().Equals(actualName.Trim(), StringComparison.OrdinalIgnoreCase)) return false;
            if (string.IsNullOrWhiteSpace(publisher)) return true;
            return !string.IsNullOrWhiteSpace(actualPublisher) &&
                publisher.Trim().Equals(actualPublisher.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        internal static FileVersionInfo ConfirmedVersion(string file, string name, string publisher)
        {
            try
            {
                string path = ExistingLocalPath(file, false);
                if (path == null || !path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) return null;
                var version = FileVersionInfo.GetVersionInfo(path);
                return ConfirmProduct(name, publisher, version.ProductName, version.CompanyName) ? version : null;
            }
            catch { return null; }
        }

        [ComImport, Guid("000214F9-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IShellLinkW
        {
            [PreserveSig] int GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder path, int size, IntPtr findData, uint flags);
            [PreserveSig] int GetIDList(out IntPtr pidl);
            [PreserveSig] int SetIDList(IntPtr pidl);
            [PreserveSig] int GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder text, int size);
            [PreserveSig] int SetDescription([MarshalAs(UnmanagedType.LPWStr)] string text);
            [PreserveSig] int GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder path, int size);
            [PreserveSig] int SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string path);
            [PreserveSig] int GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder args, int size);
            [PreserveSig] int SetArguments([MarshalAs(UnmanagedType.LPWStr)] string args);
            [PreserveSig] int GetHotkey(out short key);
            [PreserveSig] int SetHotkey(short key);
            [PreserveSig] int GetShowCmd(out int command);
            [PreserveSig] int SetShowCmd(int command);
            [PreserveSig] int GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder path, int size, out int index);
        }

        internal sealed class ShortcutInfo
        {
            internal string Target, Icon;
        }

        internal static ShortcutInfo ReadShortcut(string linkPath)
        {
            object instance = null;
            try
            {
                string path = ExistingLocalPath(linkPath, false);
                if (path == null || !path.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase)) return null;
                instance = Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("00021401-0000-0000-C000-000000000046")));
                ((IPersistFile)instance).Load(path, 0); // STGM_READ; never call Resolve or execute target.
                var link = (IShellLinkW)instance;
                var target = new StringBuilder(32768);
                if (link.GetPath(target, target.Capacity, IntPtr.Zero, 4) < 0) return null;
                string localTarget = ExistingLocalPath(target.ToString(), false);
                if (localTarget == null || !localTarget.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) return null;
                var icon = new StringBuilder(32768);
                string iconLocation = null;
                if (link.GetIconLocation(icon, icon.Capacity, out int index) >= 0)
                {
                    string file = ExistingLocalPath(icon.ToString(), false);
                    if (file != null) iconLocation = "\"" + file + "\"," + index.ToString(CultureInfo.InvariantCulture);
                }
                return new ShortcutInfo { Target = localTarget, Icon = iconLocation };
            }
            catch { return null; }
            finally { if (instance != null && Marshal.IsComObject(instance)) Marshal.FinalReleaseComObject(instance); }
        }

        internal static Dictionary<string, List<string>> IndexShortcuts(IEnumerable<string> names, CancellationToken token)
        {
            var result = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            var wanted = new HashSet<string>(names.Where(n => !string.IsNullOrWhiteSpace(n)), StringComparer.OrdinalIgnoreCase);
            if (wanted.Count == 0) return result;
            var watch = Stopwatch.StartNew();
            var stack = new Stack<string>(new[] { Environment.GetFolderPath(Environment.SpecialFolder.Programs),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms) });
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int entries = 0;
            while (stack.Count > 0 && entries < 4096 && watch.ElapsedMilliseconds < 750)
            {
                token.ThrowIfCancellationRequested();
                string directory = ExistingLocalPath(stack.Pop(), true);
                if (directory == null || !seen.Add(directory)) continue;
                try
                {
                    foreach (var file in Directory.EnumerateFiles(directory, "*.lnk", SearchOption.TopDirectoryOnly))
                    {
                        if (++entries > 4096 || watch.ElapsedMilliseconds >= 750) break;
                        string name = Path.GetFileNameWithoutExtension(file).Trim();
                        if (!wanted.Contains(name)) continue;
                        if (!result.TryGetValue(name, out List<string> list)) result[name] = list = new List<string>();
                        list.Add(file);
                    }
                    foreach (var dir in Directory.EnumerateDirectories(directory, "*", SearchOption.TopDirectoryOnly))
                    {
                        if (++entries > 4096 || watch.ElapsedMilliseconds >= 750) break;
                        stack.Push(dir);
                    }
                }
                catch { }
            }
            return result;
        }

        [ComImport, Guid("000214E6-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IProgramsShellFolder
        {
            [PreserveSig] int ParseDisplayName(IntPtr hwnd, IntPtr context, [MarshalAs(UnmanagedType.LPWStr)] string name, ref uint eaten, out IntPtr pidl, ref uint attrs);
            [PreserveSig] int EnumObjects(IntPtr hwnd, uint flags, out IProgramsEnumIDList list);
            [PreserveSig] int BindToObject(IntPtr pidl, IntPtr context, ref Guid iid, [MarshalAs(UnmanagedType.Interface)] out IProgramsShellFolder2 folder);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PropertyKey { internal Guid Format; internal uint Id; }
        [ComImport, Guid("93F2F68C-1D1B-11D3-A30E-00C04F79ABD1"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IProgramsShellFolder2
        {
            [PreserveSig] int ParseDisplayName(IntPtr hwnd, IntPtr context, [MarshalAs(UnmanagedType.LPWStr)] string name, ref uint eaten, out IntPtr pidl, ref uint attrs);
            [PreserveSig] int EnumObjects(IntPtr hwnd, uint flags, out IProgramsEnumIDList list);
            [PreserveSig] int BindToObject(IntPtr pidl, IntPtr context, ref Guid iid, out IntPtr folder);
            [PreserveSig] int BindToStorage(IntPtr pidl, IntPtr context, ref Guid iid, out IntPtr storage);
            [PreserveSig] int CompareIDs(IntPtr param, IntPtr a, IntPtr b);
            [PreserveSig] int CreateViewObject(IntPtr hwnd, ref Guid iid, out IntPtr view);
            [PreserveSig] int GetAttributesOf(uint count, IntPtr pidls, ref uint attrs);
            [PreserveSig] int GetUIObjectOf(IntPtr hwnd, uint count, IntPtr pidls, ref Guid iid, IntPtr reserved, [MarshalAs(UnmanagedType.Interface)] out IProgramsExtractIcon obj);
            [PreserveSig] int GetDisplayNameOf(IntPtr pidl, uint flags, IntPtr name);
            [PreserveSig] int SetNameOf(IntPtr hwnd, IntPtr pidl, [MarshalAs(UnmanagedType.LPWStr)] string name, uint flags, out IntPtr result);
            [PreserveSig] int GetDefaultSearchGUID(out Guid id);
            [PreserveSig] int EnumSearches(out IntPtr searches);
            [PreserveSig] int GetDefaultColumn(uint reserved, out uint sort, out uint display);
            [PreserveSig] int GetDefaultColumnState(uint column, out uint flags);
            [PreserveSig] int GetDetailsEx(IntPtr pidl, ref PropertyKey key, [MarshalAs(UnmanagedType.Struct)] out object value);
            [PreserveSig] int GetDetailsOf(IntPtr pidl, uint column, IntPtr details);
            [PreserveSig] int MapColumnToSCID(uint column, out PropertyKey key);
        }
        internal sealed class ControlPanelItem : IDisposable
        {
            internal Image Icon;
            internal DateTime? InstallDate;
            internal string Publisher, Version;
            public void Dispose() { Icon?.Dispose(); }
            internal bool Matches(string publisher, string version) =>
                (string.IsNullOrWhiteSpace(Publisher) || string.IsNullOrWhiteSpace(publisher) || Publisher.Equals(publisher, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(Version) || string.IsNullOrWhiteSpace(version) || Version.Equals(version, StringComparison.OrdinalIgnoreCase));
        }
        [ComImport, Guid("000214F2-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IProgramsEnumIDList
        {
            [PreserveSig] int Next(uint count, out IntPtr pidl, out uint fetched);
        }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct ShellFileInfo
        {
            internal IntPtr Icon;
            internal int IconIndex;
            internal uint Attributes;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] internal string DisplayName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)] internal string TypeName;
        }
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("shell32.dll")] private static extern int SHGetDesktopFolder(out IProgramsShellFolder folder);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("shell32.dll")] private static extern int SHGetKnownFolderIDList(ref Guid id, uint flags, IntPtr token, out IntPtr pidl);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("shell32.dll")] private static extern IntPtr ILCombine(IntPtr root, IntPtr child);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("shell32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern IntPtr SHGetFileInfoW(IntPtr pidl, uint attrs, ref ShellFileInfo info, uint size, uint flags);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("user32.dll")] private static extern bool DestroyIcon(IntPtr icon);

        // One authoritative Programs and Features snapshot provides the actual icon and typed Installed On date.
        // Exact unique names only: never give another same-name side-by-side instance our metadata.
        private static Dictionary<string, ControlPanelItem> ReadControlPanelItemsCore(string[] names, CancellationToken token)
        {
            var result = new Dictionary<string, ControlPanelItem>(StringComparer.OrdinalIgnoreCase);
            var wanted = new HashSet<string>(names ?? new string[0], StringComparer.OrdinalIgnoreCase);
            if (wanted.Count == 0) return result;
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            IProgramsShellFolder desktop = null;
            IProgramsShellFolder2 folder = null;
            IProgramsEnumIDList items = null;
            IntPtr root = IntPtr.Zero;
            try
            {
                if (SHGetDesktopFolder(out desktop) < 0 || desktop == null) return result;
                Guid known = new Guid("df7266ac-9274-4867-8d55-3bd661de872d");
                if (SHGetKnownFolderIDList(ref known, 0, IntPtr.Zero, out root) < 0 || root == IntPtr.Zero) return result;
                Guid iid = typeof(IProgramsShellFolder2).GUID;
                if (desktop.BindToObject(root, IntPtr.Zero, ref iid, out folder) < 0 || folder == null) return result;
                bool hasDate = folder.MapColumnToSCID(2, out PropertyKey dateKey) >= 0;
                bool hasPublisher = folder.MapColumnToSCID(1, out PropertyKey publisherKey) >= 0;
                bool hasVersion = folder.MapColumnToSCID(4, out PropertyKey versionKey) >= 0;
                if (folder.EnumObjects(IntPtr.Zero, 0x20 | 0x40, out items) < 0 || items == null) return result;
                int count = 0;
                while (count++ < 10000 && items.Next(1, out IntPtr child, out uint fetched) == 0 && fetched == 1)
                {
                    IntPtr full = IntPtr.Zero;
                    try
                    {
                        token.ThrowIfCancellationRequested();
                        full = ILCombine(root, child);
                        if (full == IntPtr.Zero) continue;
                        var info = new ShellFileInfo();
                        uint size = (uint)Marshal.SizeOf(typeof(ShellFileInfo));
                        if (SHGetFileInfoW(full, 0, ref info, size, 0x8 | 0x200) == IntPtr.Zero) continue;
                        string name = (info.DisplayName ?? string.Empty).Trim();
                        if (!wanted.Contains(name)) continue;
                        if (!seen.Add(name))
                        {
                            if (result.TryGetValue(name, out ControlPanelItem duplicate)) { duplicate.Dispose(); result.Remove(name); }
                            continue;
                        }
                        var item = new ControlPanelItem();
                        if (hasDate && folder.GetDetailsEx(child, ref dateKey, out object date) >= 0 && date is DateTime installed && installed.Year > 1900)
                            item.InstallDate = installed.Date;
                        if (hasPublisher && folder.GetDetailsEx(child, ref publisherKey, out object publisher) >= 0)
                            item.Publisher = Convert.ToString(publisher)?.Trim();
                        if (hasVersion && folder.GetDetailsEx(child, ref versionKey, out object version) >= 0)
                            item.Version = Convert.ToString(version)?.Trim();
                        item.Icon = ReadShellIcon(folder, child, full);
                        result[name] = item;
                    }
                    finally
                    {
                        if (full != IntPtr.Zero) Marshal.FreeCoTaskMem(full);
                        if (child != IntPtr.Zero) Marshal.FreeCoTaskMem(child);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                foreach (var item in result.Values) item.Dispose();
                throw;
            }
            catch { }
            finally
            {
                if (items != null) Marshal.FinalReleaseComObject(items);
                if (folder != null) Marshal.FinalReleaseComObject(folder);
                if (desktop != null) Marshal.FinalReleaseComObject(desktop);
                if (root != IntPtr.Zero) Marshal.FreeCoTaskMem(root);
            }
            return result;
        }

        [ComImport, Guid("000214FA-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IProgramsExtractIcon
        {
            [PreserveSig] int GetIconLocation(uint flags, [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder path, uint size, out int index, out uint resultFlags);
            [PreserveSig] int Extract([MarshalAs(UnmanagedType.LPWStr)] string path, uint index, out IntPtr large, out IntPtr small, uint size);
        }
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("shell32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int SHDefExtractIconW(string file, int index, uint flags, out IntPtr large, out IntPtr small, uint size);

        private static Image CopyIconAndRelease(IntPtr large, IntPtr small)
        {
            try
            {
                IntPtr handle = large != IntPtr.Zero ? large : small;
                if (handle == IntPtr.Zero) return null;
                using (var icon = (Icon)Icon.FromHandle(handle).Clone()) return icon.ToBitmap();
            }
            finally
            {
                if (large != IntPtr.Zero) DestroyIcon(large);
                if (small != IntPtr.Zero && small != large) DestroyIcon(small);
            }
        }

        internal static Image ReadLocalIcon(string path, int index)
        {
            string file = ExistingLocalPath(path, false);
            if (file == null) return null;
            try
            {
                SHDefExtractIconW(file, index, 0, out IntPtr large, out IntPtr small, (uint)(96 | (48 << 16)));
                return CopyIconAndRelease(large, small);
            }
            catch { return null; }
        }

        private static Image ReadShellIcon(IProgramsShellFolder2 folder, IntPtr child, IntPtr full)
        {
            IProgramsExtractIcon extractor = null;
            IntPtr array = Marshal.AllocCoTaskMem(IntPtr.Size);
            try
            {
                Marshal.WriteIntPtr(array, child);
                Guid iid = typeof(IProgramsExtractIcon).GUID;
                if (folder.GetUIObjectOf(IntPtr.Zero, 1, array, ref iid, IntPtr.Zero, out extractor) >= 0 && extractor != null)
                {
                    var path = new StringBuilder(32768);
                    if (extractor.GetIconLocation(2, path, (uint)path.Capacity, out int index, out uint flags) >= 0)
                    {
                        int hr = extractor.Extract(path.ToString(), unchecked((uint)index), out IntPtr large, out IntPtr small,
                            (uint)(96 | (48 << 16)));
                        Image image = CopyIconAndRelease(large, small);
                        if (image != null) return image;
                        if (hr == 1 && (flags & 8) == 0)
                        {
                            image = ReadLocalIcon(path.ToString(), index);
                            if (image != null) return image;
                        }
                    }
                }
            }
            catch { }
            finally
            {
                Marshal.FreeCoTaskMem(array);
                if (extractor != null) Marshal.FinalReleaseComObject(extractor);
            }
            var info = new ShellFileInfo();
            if (SHGetFileInfoW(full, 0, ref info, (uint)Marshal.SizeOf(typeof(ShellFileInfo)), 0x8 | 0x100) == IntPtr.Zero)
            {
                if (info.Icon != IntPtr.Zero) DestroyIcon(info.Icon);
                return null;
            }
            return CopyIconAndRelease(info.Icon, IntPtr.Zero);
        }

        // Shell Programs and Features icon handlers require STA. A thread-pool MTA returns
        // a generic blank document even for valid programs. Keep that STA off the WinForms UI.
        internal static Dictionary<string, ControlPanelItem> ReadControlPanelItems(string[] names, CancellationToken token)
        {
            if (Thread.CurrentThread.GetApartmentState() == ApartmentState.STA)
                return ReadControlPanelItemsCore(names, token);
            var completion = new TaskCompletionSource<Dictionary<string, ControlPanelItem>>(TaskCreationOptions.RunContinuationsAsynchronously);
            var worker = new Thread(() =>
            {
                try { completion.TrySetResult(ReadControlPanelItemsCore(names, token)); }
                catch (OperationCanceledException) { completion.TrySetCanceled(); }
                catch (Exception ex) { completion.TrySetException(ex); }
            })
            { IsBackground = true };
            worker.SetApartmentState(ApartmentState.STA);
            worker.Start();
            void DisposeLate()
            {
                _ = completion.Task.ContinueWith(t =>
                {
                    if (t.Status == TaskStatus.RanToCompletion) foreach (var item in t.Result.Values) item.Dispose();
                    else if (t.IsFaulted) GC.KeepAlive(t.Exception);
                }, TaskScheduler.Default);
            }
            try
            {
                if (Task.WaitAny(new Task[] { completion.Task }, 4000, token) < 0)
                {
                    DisposeLate();
                    return new Dictionary<string, ControlPanelItem>(StringComparer.OrdinalIgnoreCase);
                }
                return completion.Task.GetAwaiter().GetResult();
            }
            catch (OperationCanceledException) { DisposeLate(); throw; }
            catch { return new Dictionary<string, ControlPanelItem>(StringComparer.OrdinalIgnoreCase); }
        }
    }
}

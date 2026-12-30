using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Threading;

namespace Glow
{
    internal static class GlowScmSnapshot
    {
        internal sealed class Entry
        {
            internal string Name, DisplayName, Path, ServiceType, StartMode, State;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct QueryServiceConfig
        {
            internal uint Type, Start, ErrorControl;
            internal IntPtr BinaryPath, LoadOrderGroup;
            internal uint TagId;
            internal IntPtr Dependencies, AccountName, DisplayName;
        }

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true, ExactSpelling = true)]
        private static extern IntPtr OpenSCManagerW(string machine, string database, uint access);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true, ExactSpelling = true)]
        private static extern IntPtr OpenServiceW(IntPtr scm, string name, uint access);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool QueryServiceConfigW(IntPtr service, IntPtr buffer, uint size, out uint required);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("advapi32.dll", SetLastError = true, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CloseServiceHandle(IntPtr handle);

        internal static Entry[] Read(bool drivers, bool includeConfiguration, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            ServiceController[] controllers = drivers ? ServiceController.GetDevices() : ServiceController.GetServices();
            var result = new List<Entry>(controllers.Length);
            IntPtr scm = IntPtr.Zero, buffer = IntPtr.Zero;
            try
            {
                if (includeConfiguration)
                {
                    scm = OpenSCManagerW(null, null, 1); // SC_MANAGER_CONNECT
                    if (scm != IntPtr.Zero) buffer = Marshal.AllocHGlobal(8192);
                }
                foreach (ServiceController controller in controllers)
                {
                    token.ThrowIfCancellationRequested();
                    string name;
                    try { name = controller.ServiceName?.Trim(); } catch { continue; }
                    if (string.IsNullOrWhiteSpace(name)) continue;
                    var entry = new Entry
                    {
                        Name = name,
                        DisplayName = string.Empty,
                        Path = string.Empty,
                        ServiceType = string.Empty,
                        StartMode = string.Empty,
                        State = string.Empty
                    };
                    try { entry.State = controller.Status.ToString(); } catch { }
                    if (includeConfiguration)
                    {
                        try { entry.DisplayName = controller.DisplayName?.Trim() ?? string.Empty; } catch { }
                        if (scm != IntPtr.Zero && buffer != IntPtr.Zero)
                        {
                            IntPtr service = OpenServiceW(scm, name, 1); // SERVICE_QUERY_CONFIG only
                            if (service != IntPtr.Zero)
                            {
                                try
                                {
                                    if (QueryServiceConfigW(service, buffer, 8192, out _))
                                    {
                                        var config = (QueryServiceConfig)Marshal.PtrToStructure(buffer, typeof(QueryServiceConfig));
                                        entry.Path = NormalizeImagePath(Marshal.PtrToStringUni(config.BinaryPath));
                                        if (drivers && entry.Path.Length == 0 && (config.Type & 3) != 0 &&
                                            name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0)
                                        {
                                            // Windows may omit ImagePath when its conventional driver path is used.
                                            string candidate = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                                                "System32", "drivers", name + ".sys");
                                            if (File.Exists(candidate)) entry.Path = candidate;
                                        }
                                        entry.StartMode = FormatStart((int)config.Start);
                                        entry.ServiceType = FormatType((int)config.Type);
                                    }
                                }
                                finally { CloseServiceHandle(service); }
                            }
                        }
                    }
                    result.Add(entry);
                }
            }
            finally
            {
                if (buffer != IntPtr.Zero) Marshal.FreeHGlobal(buffer);
                if (scm != IntPtr.Zero) CloseServiceHandle(scm);
                foreach (ServiceController controller in controllers) controller.Dispose();
            }
            return result.ToArray();
        }
        internal static string FormatStart(int value)
        {
            switch (value)
            {
                case 0: return "Boot";
                case 1: return "System";
                case 2: return "Auto";
                case 3: return "Manual";
                case 4: return "Disabled";
                default: return string.Empty;
            }
        }


        internal static string PendingStateKey(string state)
        {
            switch (state)
            {
                case "StartPending": return "ss_c_start_pending";
                case "StopPending": return "ss_c_stop_pending";
                case "ContinuePending": return "ss_c_continue_pending";
                case "PausePending": return "ss_c_pause_pending";
                case "Paused": return "ss_c_paused";
                default: return string.Empty;
            }
        }

        internal static string FormatType(int value)
        {
            var parts = new List<string>();
            if ((value & 1) != 0) parts.Add("Kernel Driver");
            else if ((value & 2) != 0) parts.Add("File System Driver");
            else if ((value & 4) != 0) parts.Add("Adapter");
            else if ((value & 8) != 0) parts.Add("Recognizer Driver");
            else if ((value & 0x10) != 0) parts.Add("Own Process");
            else if ((value & 0x20) != 0) parts.Add("Share Process");
            if ((value & 0x40) != 0) parts.Add("User Service");
            if ((value & 0x80) != 0) parts.Add("User Service Instance");
            if ((value & 0x100) != 0) parts.Add("Interactive Process");
            if ((value & 0x200) != 0) parts.Add("Packaged Service");
            return string.Join("|", parts);
        }

        internal static string NormalizeImagePath(string raw)
        {
            string path = (raw ?? string.Empty).Trim();
            if (path.Length == 0) return path;
            // The SCM registry entry can contain a quoted executable and arguments.
            if (path[0] == '"')
            {
                int end = path.IndexOf('"', 1);
                if (end > 1) path = path.Substring(1, end - 1);
                else path = path.Trim('"');
            }
            else
            {
                // Drivers and services commonly end in an executable or .sys before args.
                int end = -1;
                foreach (string ext in new[] { ".sys", ".exe", ".dll" })
                {
                    int index = path.IndexOf(ext, StringComparison.OrdinalIgnoreCase);
                    if (index >= 0 && (index + ext.Length == path.Length || char.IsWhiteSpace(path[index + ext.Length])))
                    {
                        int candidate = index + ext.Length;
                        if (end < 0 || candidate < end) end = candidate;
                    }
                }
                if (end >= 0) path = path.Substring(0, end);
            }
            if (path.StartsWith(@"\??\", StringComparison.Ordinal)) path = path.Substring(4);
            string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            if (path.StartsWith(@"\SystemRoot\", StringComparison.OrdinalIgnoreCase))
                path = Path.Combine(windows, path.Substring(12));
            else if (path.StartsWith(@"System32\", StringComparison.OrdinalIgnoreCase))
                path = Path.Combine(windows, path);
            return Environment.ExpandEnvironmentVariables(path).Trim();
        }
    }
}
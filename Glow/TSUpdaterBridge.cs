using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ComTypesFILETIME = global::System.Runtime.InteropServices.ComTypes.FILETIME;

namespace TSUpdaterIntegration
{
    internal enum UpdaterLaunchResult { Ready, Missing, Busy, Untrusted, NotReady, Failed }

    internal static class TSUpdaterBridge
    {
        private static readonly string[] Products = { "Astel", "Encryphix", "Glow", "VCardix", "Vimera", "Walpa", "Yamira", "Zafuse" };
        private static readonly Regex VersionPattern = new Regex(@"\A([1-9][0-9]*)(\.(0|[1-9][0-9]*)){1,3}\z", RegexOptions.CultureInvariant);
        private static readonly Regex DigestPattern = new Regex(@"\A[a-fA-F0-9]{64}\z", RegexOptions.CultureInvariant);

        private static bool KnownProduct(string product) => Products.Contains(product, StringComparer.Ordinal);

        internal static bool TryVersion(string value, out Version normalized)
        {
            normalized = null;
            if (string.IsNullOrEmpty(value) || value.Length > 43 || !VersionPattern.IsMatch(value) || !Version.TryParse(value, out Version parsed) || parsed.Major <= 0)
                return false;
            normalized = new Version(parsed.Major, parsed.Minor, Math.Max(0, parsed.Build), Math.Max(0, parsed.Revision));
            return true;
        }

        internal static string ParseVersionFile(string content)
        {
            if (string.IsNullOrWhiteSpace(content) || content.Length > 65536) throw new InvalidDataException();
            string[] lines = content.TrimStart('\uFEFF').Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            if (lines.Skip(1).Any(x => !string.IsNullOrWhiteSpace(x))) throw new InvalidDataException();
            string value = lines[0].Trim();
            int equals = value.IndexOf('=');
            if (equals >= 0)
            {
                if (!string.Equals(value.Substring(0, equals).Trim(), "software_version", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException();
                value = value.Substring(equals + 1).Trim();
            }
            if (!TryVersion(value, out _)) throw new InvalidDataException();
            return value;
        }

        internal static string DisplayVersion(Version v)
        {
            if (v.Revision > 0) return v.ToString(4);
            if (v.Build > 0) return v.ToString(3);
            return v.ToString(2);
        }

        internal static async Task<Version> CheckOnlineAsync(string product, string configuredUrl)
        {
            if (!KnownProduct(product)) throw new InvalidDataException();
            string expected = "https://raw.githubusercontent.com/turkaysoft/" + product.ToLowerInvariant() + "/main/" + product + "/SoftwareVersion.txt";
            if (!string.Equals(expected, configuredUrl, StringComparison.Ordinal)) throw new InvalidDataException();
            using (var handler = new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false, UseDefaultCredentials = false, SslProtocols = SslProtocols.Tls12 })
            using (var client = new HttpClient(handler))
            {
                client.Timeout = TimeSpan.FromSeconds(15);
                client.MaxResponseContentBufferSize = 65536;
                using (var request = new HttpRequestMessage(HttpMethod.Get, expected + "?_ts=" + DateTimeOffset.UtcNow.ToUnixTimeSeconds()))
                {
                    request.Headers.UserAgent.ParseAdd(product + "/TSUpdater");
                    request.Headers.CacheControl = new CacheControlHeaderValue { NoCache = true, NoStore = true, MustRevalidate = true };
                    using (var response = await client.SendAsync(request).ConfigureAwait(false))
                    {
                        response.EnsureSuccessStatusCode();
                        string content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        string value = ParseVersionFile(content);
                        if (!TryVersion(value, out Version version)) throw new InvalidDataException();
                        return version;
                    }
                }
            }
        }

        internal static bool TryReadPins(IEnumerable<AssemblyMetadataAttribute> metadata, out string executable, out string configuration)
        {
            executable = configuration = null;
            if (metadata == null) return false;
            var attributes = metadata.Where(a => a != null).ToArray();
            var executables = attributes.Where(a => string.Equals(a.Key, "TSUpdaterSha256", StringComparison.OrdinalIgnoreCase)).ToArray();
            var configurations = attributes.Where(a => string.Equals(a.Key, "TSUpdaterConfigSha256", StringComparison.OrdinalIgnoreCase)).ToArray();
            if (executables.Length != 1 || configurations.Length != 1 ||
                !string.Equals(executables[0].Key, "TSUpdaterSha256", StringComparison.Ordinal) ||
                !string.Equals(configurations[0].Key, "TSUpdaterConfigSha256", StringComparison.Ordinal) ||
                !DigestPattern.IsMatch(executables[0].Value ?? "") || !DigestPattern.IsMatch(configurations[0].Value ?? "")) return false;
            executable = executables[0].Value;
            configuration = configurations[0].Value;
            return true;
        }

        internal static bool VerifyStream(Stream stream, string expected)
        {
            if (expected == null || !DigestPattern.IsMatch(expected) || stream == null || !stream.CanRead || !stream.CanSeek) return false;
            stream.Position = 0;
            using (var sha = SHA256.Create())
                return string.Equals(BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", ""), expected, StringComparison.OrdinalIgnoreCase);
        }

        private static string LockName(string root)
        {
            string path = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar).ToUpperInvariant();
            using (var sha = SHA256.Create())
                return @"Global\TSUpdater_" + BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(path))).Replace("-", "");
        }

        private static bool IsBusy(string root)
        {
            try
            {
                using (var mutex = Mutex.OpenExisting(LockName(root), MutexRights.Synchronize | MutexRights.Modify))
                {
                    bool acquired = false;
                    try
                    {
                        try { acquired = mutex.WaitOne(0); } catch (AbandonedMutexException) { acquired = true; }
                        return !acquired;
                    }
                    finally { if (acquired) mutex.ReleaseMutex(); }
                }
            }
            catch (WaitHandleCannotBeOpenedException) { return false; }
            catch (UnauthorizedAccessException) { return true; }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DirectoryFileInfo
        {
            public uint Attributes;
            public ComTypesFILETIME Creation, Access, Write;
            public uint Volume, SizeHigh, SizeLow, Links, IndexHigh, IndexLow;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern SafeFileHandle CreateFile(string path, uint access, uint share, IntPtr security, uint creation, uint flags, IntPtr template);
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetFileInformationByHandle(SafeFileHandle handle, out DirectoryFileInfo info);

        // Open the exact regular file without following a reparse point. Deny writers and
        // renames/deletes (FILE_SHARE_READ only) until the caller disposes the lease.
        internal static FileStream OpenPinnedFile(string path, string expected)
        {
            SafeFileHandle handle = CreateFile(path, 0x80000000, (uint)FileShare.Read, IntPtr.Zero, 3, 0x00200000, IntPtr.Zero);
            try
            {
                if (handle.IsInvalid || !GetFileInformationByHandle(handle, out DirectoryFileInfo info) ||
                    (info.Attributes & (uint)(FileAttributes.ReparsePoint | FileAttributes.Directory)) != 0)
                    throw new InvalidDataException();
                var file = new FileStream(handle, FileAccess.Read);
                handle = null; // The FileStream owns the native read-only handle.
                try
                {
                    if (!VerifyStream(file, expected)) throw new InvalidDataException();
                    return file;
                }
                catch { file.Dispose(); throw; }
            }
            finally { handle?.Dispose(); }
        }

        private sealed class ParentLease : IDisposable
        {
            private readonly List<SafeFileHandle> handles = new List<SafeFileHandle>();
            internal ParentLease(string folder)
            {
                try
                {
                    var chain = new Stack<string>();
                    for (DirectoryInfo dir = new DirectoryInfo(Path.GetFullPath(folder)); dir != null; dir = dir.Parent) chain.Push(dir.FullName);
                    while (chain.Count != 0)
                    {
                        var handle = CreateFile(chain.Pop(), 0x80, 3, IntPtr.Zero, 3, 0x02200000, IntPtr.Zero);
                        if (handle.IsInvalid || !GetFileInformationByHandle(handle, out DirectoryFileInfo info) ||
                            (info.Attributes & (uint)FileAttributes.ReparsePoint) != 0 ||
                            (info.Attributes & (uint)FileAttributes.Directory) == 0)
                        { handle.Dispose(); throw new InvalidDataException(); }
                        handles.Add(handle);
                    }
                }
                catch { Dispose(); throw; }
            }
            public void Dispose() { for (int i = handles.Count - 1; i >= 0; i--) handles[i].Dispose(); handles.Clear(); }
        }

        private static bool WaitForMilestone(EventWaitHandle signal, Process process, Stopwatch watch)
        {
            while (true)
            {
                TimeSpan remaining = TimeSpan.FromSeconds(25) - watch.Elapsed;
                if (remaining <= TimeSpan.Zero) return false;
                if (signal.WaitOne(0)) return true;
                if (process.HasExited) return false;
                if (signal.WaitOne((int)Math.Min(200, Math.Ceiling(remaining.TotalMilliseconds))))
                    return watch.Elapsed <= TimeSpan.FromSeconds(25);
            }
        }

        internal static async Task<UpdaterLaunchResult> LaunchAsync(string installRoot, string updaterName, string product)
        {
            if (!KnownProduct(product) || !string.Equals(updaterName, "TSUpdater.exe", StringComparison.Ordinal)) return UpdaterLaunchResult.Untrusted;
            try
            {
                if (IsBusy(installRoot)) return UpdaterLaunchResult.Busy;
                string path = Path.Combine(installRoot, updaterName);
                if (!File.Exists(path)) return UpdaterLaunchResult.Missing;
                string configurationPath = path + ".config";
                var metadata = typeof(TSUpdaterBridge).Assembly.GetCustomAttributes(typeof(AssemblyMetadataAttribute), false).Cast<AssemblyMetadataAttribute>();
                if (!TryReadPins(metadata, out string expected, out string expectedConfiguration))
                    return UpdaterLaunchResult.Untrusted;
                string id = Guid.NewGuid().ToString("N");
                var security = new EventWaitHandleSecurity();
                using (var identity = WindowsIdentity.GetCurrent())
                {
                    if (identity.User == null) return UpdaterLaunchResult.Failed;
                    security.SetAccessRuleProtection(true, false);
                    foreach (var sid in new[] { identity.User, new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null) }.Distinct())
                        security.AddAccessRule(new EventWaitHandleAccessRule(sid, EventWaitHandleRights.FullControl, AccessControlType.Allow));
                }
                using (var ready = new EventWaitHandle(false, EventResetMode.ManualReset, @"Local\TSUpdaterReady_" + id, out bool readyCreated, security))
                using (var loaded = new EventWaitHandle(false, EventResetMode.ManualReset, @"Local\TSUpdaterLoaded_" + id, out bool loadedCreated, security))
                using (var released = new EventWaitHandle(false, EventResetMode.ManualReset, @"Local\TSUpdaterReleased_" + id, out bool releasedCreated, security))
                {
                    if (!readyCreated || !loadedCreated || !releasedCreated) return UpdaterLaunchResult.Failed;
                    Process process = null;
                    try
                    {
                        Stopwatch watch;
                        using (new ParentLease(installRoot))
                        using (var file = OpenPinnedFile(path, expected))
                        using (var configuration = OpenPinnedFile(configurationPath, expectedConfiguration))
                        {
                            var info = FileVersionInfo.GetVersionInfo(path);
                            if (!string.Equals(info.ProductName, "TS Updater", StringComparison.OrdinalIgnoreCase) ||
                                !TryVersion(info.FileVersion, out Version version) || version < new Version(1, 8, 0, 0))
                                return UpdaterLaunchResult.Untrusted;
                            if (IsBusy(installRoot)) return UpdaterLaunchResult.Busy;
                            process = Process.Start(new ProcessStartInfo(path)
                            {
                                WorkingDirectory = installRoot,
                                UseShellExecute = true,
                                Arguments = "-app=" + product + " -ready=" + id
                            });
                            if (process == null) return UpdaterLaunchResult.Failed;
                            watch = Stopwatch.StartNew();
                            if (!await Task.Run(() => WaitForMilestone(loaded, process, watch)).ConfigureAwait(false) || ready.WaitOne(0))
                                return UpdaterLaunchResult.NotReady;
                        }
                        // The trusted managed entry point has loaded the pinned files. Recovery
                        // can now safely rename/restore them; acknowledge the actual lease release.
                        if (!released.Set()) return UpdaterLaunchResult.Failed;
                        return await Task.Run(() => WaitForMilestone(ready, process, watch)).ConfigureAwait(false)
                            ? UpdaterLaunchResult.Ready : UpdaterLaunchResult.NotReady;
                    }
                    finally { process?.Dispose(); }
                }
            }
            catch (InvalidDataException ex) { Debug.WriteLine(ex); return UpdaterLaunchResult.Untrusted; }
            catch (Exception ex) { Debug.WriteLine(ex); return UpdaterLaunchResult.Failed; }
        }
    }
}

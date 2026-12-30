using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using FILETIME = System.Runtime.InteropServices.ComTypes.FILETIME;

namespace Glow
{
    internal static class GlowFolderSize
    {
        private const int FindExInfoBasic = 1, FindExSearchNameMatch = 0;
        private const uint FindFirstExLargeFetch = 2;
        private const int ErrorFileNotFound = 2, ErrorNoMoreFiles = 18;
        private static readonly IntPtr InvalidHandle = new IntPtr(-1);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct FindData
        {
            internal FileAttributes Attributes;
            internal FILETIME CreationTime, LastAccessTime, LastWriteTime;
            internal uint SizeHigh, SizeLow, Reserved0, Reserved1;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] internal string FileName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 14)] internal string AlternateName;
        }

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        private static extern IntPtr FindFirstFileExW(string path, int infoLevel, out FindData data, int searchOperation, IntPtr filter, uint flags);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool FindNextFileW(IntPtr handle, out FindData data);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("kernel32.dll", ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool FindClose(IntPtr handle);

        internal static string NormalizeLocalPath(string path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path) || path.Length < 3 || !char.IsLetter(path[0]) || path[1] != ':' || (path[2] != '\\' && path[2] != '/')) return null;
                return Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            }
            catch { return null; }
        }

        // One canonical measurement per location, with at most two workers.
        // Unknown/partial measurements are omitted, not replaced with zero or estimates.
        internal static Dictionary<string, long> MeasureBatch(IEnumerable<string> paths, CancellationToken token, int limitMs)
        {
            token.ThrowIfCancellationRequested();
            var unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string path in paths)
            {
                token.ThrowIfCancellationRequested();
                string normalized = NormalizeLocalPath(path);
                if (normalized != null) unique.Add(normalized);
            }
            var measured = new ConcurrentDictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            Parallel.ForEach(unique, new ParallelOptions { MaxDegreeOfParallelism = 2, CancellationToken = token }, path =>
            {
                long? size = Measure(path, token, limitMs);
                if (size.HasValue) measured.TryAdd(path, size.Value);
            });
            return new Dictionary<string, long>(measured, StringComparer.OrdinalIgnoreCase);
        }

        // Count logical file bytes from native directory records in batches; no file contents are opened.
        // A failed/partial estimate is not a measured size.
        internal static long? Measure(string path, CancellationToken token, int limitMs)
        {
            token.ThrowIfCancellationRequested();
            if (limitMs <= 0) return null;
            try
            {
                string full = NormalizeLocalPath(path);
                if (string.IsNullOrEmpty(full)) return null;
                string root = Path.GetPathRoot(Path.GetFullPath(path));
                if (string.IsNullOrEmpty(root) || root.TrimEnd('\\', '/').Equals(full, StringComparison.OrdinalIgnoreCase))
                    return null;
                var drive = new DriveInfo(root);
                if (drive.DriveType != DriveType.Fixed && drive.DriveType != DriveType.Removable) return null;
                string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows).TrimEnd('\\', '/');
                if (full.Equals(windows, StringComparison.OrdinalIgnoreCase) ||
                    full.StartsWith(windows + "\\", StringComparison.OrdinalIgnoreCase)) return null;
                var timer = Stopwatch.StartNew();
                for (DirectoryInfo current = new DirectoryInfo(full); current != null; current = current.Parent)
                {
                    token.ThrowIfCancellationRequested();
                    if (!current.Exists || (current.Attributes & FileAttributes.ReparsePoint) != 0) return null;
                }
                long bytes = 0;
                int entries = 0;
                var stack = new Stack<string>();
                stack.Push(full);
                while (stack.Count > 0)
                {
                    token.ThrowIfCancellationRequested();
                    if (timer.ElapsedMilliseconds >= limitMs) return null;
                    string directory = stack.Pop();
                    FileAttributes attrs = File.GetAttributes(directory);
                    if ((attrs & FileAttributes.ReparsePoint) != 0) continue;
                    if ((attrs & FileAttributes.Directory) == 0) return null;
                    IntPtr find = FindFirstFileExW(@"\\?\" + directory + @"\*", FindExInfoBasic, out FindData data,
                        FindExSearchNameMatch, IntPtr.Zero, FindFirstExLargeFetch);
                    if (find == InvalidHandle)
                    {
                        int error = Marshal.GetLastWin32Error();
                        if (error == ErrorFileNotFound && Directory.Exists(directory) &&
                            (File.GetAttributes(directory) & FileAttributes.ReparsePoint) == 0) continue;
                        return null;
                    }
                    try
                    {
                        while (true)
                        {
                            token.ThrowIfCancellationRequested();
                            if (timer.ElapsedMilliseconds >= limitMs) return null;
                            if (data.FileName != "." && data.FileName != "..")
                            {
                                if (++entries > 250000) return null;
                                if ((data.Attributes & FileAttributes.ReparsePoint) == 0)
                                {
                                    if ((data.Attributes & FileAttributes.Directory) != 0)
                                        stack.Push(Path.Combine(directory, data.FileName));
                                    else
                                        bytes = checked(bytes + (long)(((ulong)data.SizeHigh << 32) | data.SizeLow));
                                }
                            }
                            if (!FindNextFileW(find, out data))
                            {
                                if (Marshal.GetLastWin32Error() != ErrorNoMoreFiles) return null;
                                break;
                            }
                        }
                    }
                    finally { FindClose(find); }
                }
                return timer.ElapsedMilliseconds >= limitMs ? (long?)null : bytes;
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception) { return null; }
        }
    }
}
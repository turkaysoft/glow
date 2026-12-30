using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Glow
{
    internal static class GlowSafeIO
    {
        internal static string SystemExe(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException(nameof(name));
            name = name.ToLowerInvariant();
            if (name.EndsWith(".exe", StringComparison.Ordinal)) name = name.Substring(0, name.Length - 4);
            switch (name)
            {
                case "explorer": return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe");
                case "netsh":
                case "ipconfig":
                case "shutdown":
                case "cscript":
                case "powercfg":
                case "sfc":
                case "dism":
                case "ie4uinit":
                    return Path.Combine(Environment.SystemDirectory, name + ".exe");
                default: throw new ArgumentException(nameof(name));
            }
        }

        internal static bool IsLocalCandidate(string path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path) || path.Length < 3 || path[1] != ':' || (path[2] != '\\' && path[2] != '/')) return false;
                var drive = new DriveInfo(Path.GetPathRoot(path));
                return drive.DriveType == DriveType.Fixed || drive.DriveType == DriveType.Removable;
            }
            catch { return false; }
        }
        internal static bool IsPlainPath(string path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path) || path.Length < 3 || path[1] != ':' ||
                    (path[2] != '\\' && path[2] != '/')) return false;
                string full = Path.GetFullPath(path);
                string root = Path.GetPathRoot(full);
                if (string.IsNullOrEmpty(root) || full.TrimEnd('\\', '/').Equals(root.TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase)) return false;
                string current = full;
                while (!string.IsNullOrEmpty(current))
                {
                    if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0) return false;
                    string parent = Path.GetDirectoryName(current);
                    if (string.IsNullOrEmpty(parent) || string.Equals(parent, current, StringComparison.OrdinalIgnoreCase)) break;
                    current = parent;
                }
                return true;
            }
            catch { return false; }
        }

        internal static IEnumerable<string> EnumeratePlainFiles(string root, string pattern)
        {
            if (!IsPlainPath(root)) throw new IOException();
            var directories = new Stack<string>();
            directories.Push(root);
            while (directories.Count > 0)
            {
                string dir = directories.Pop();
                if (!IsPlainPath(dir)) throw new IOException();
                foreach (string file in Directory.EnumerateFiles(dir, pattern, SearchOption.TopDirectoryOnly))
                {
                    if (!IsPlainPath(file)) throw new IOException();
                    yield return file;
                }
                foreach (string child in Directory.EnumerateDirectories(dir))
                {
                    if ((File.GetAttributes(child) & FileAttributes.ReparsePoint) != 0) continue;
                    if (!IsPlainPath(child)) throw new IOException();
                    directories.Push(child);
                }
            }
        }
        internal static void WriteAllText(string path, string text) => WriteAllText(path, text, new UTF8Encoding(false));
        internal static void WriteAllText(string path, string text, Encoding encoding)
        {
            WriteAtomic(path, stream =>
            {
                using (var writer = new StreamWriter(stream, encoding, 4096, true)) writer.Write(text);
            });
        }

        internal static void WriteAtomic(string path, Action<Stream> writer)
        {
            string full = Path.GetFullPath(path);
            string dir = Path.GetDirectoryName(full);
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) throw new IOException();
            // A same-directory, owned staging file is never a pre-existing user file.
            string temporary = Path.Combine(dir, ".glow-" + Guid.NewGuid().ToString("N") + ".tmp");
            bool owned = false;
            try
            {
                using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    owned = true;
                    writer(stream);
                    stream.Flush(true);
                }
                if (File.Exists(full))
                {
                    if ((File.GetAttributes(full) & FileAttributes.ReparsePoint) != 0) throw new IOException();
                    File.Replace(temporary, full, null, true);
                }
                else File.Move(temporary, full);
                owned = false;
            }
            finally { if (owned) try { File.Delete(temporary); } catch { } }
        }

        // Drain continuously but keep only a bounded tail. The caller still has a deadline for the entire child process.
        internal static string ReadBounded(StreamReader reader, Action<string> progress = null)
        {
            var result = new StringBuilder(8192);
            var buffer = new char[2048];
            int count;
            while ((count = reader.Read(buffer, 0, buffer.Length)) > 0)
            {
                string chunk = new string(buffer, 0, count);
                result.Append(chunk);
                if (result.Length > 1024 * 1024) result.Remove(0, result.Length - 1024 * 1024);
                progress?.Invoke(chunk);
            }
            return result.ToString();
        }

        internal static bool WaitForExit(Process process, int milliseconds)
        {
            if (process.WaitForExit(milliseconds)) return true;
            try { if (!process.HasExited) process.Kill(); } catch { }
            try { process.WaitForExit(5000); } catch { }
            return false;
        }
    }
}
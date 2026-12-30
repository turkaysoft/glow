using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
// TS Modules
using static Glow.TSModules;

namespace Glow
{
    public class Program
    {
        // ======================================================================================================
        // GLOBAL SYSTEM INFO
        public static int Windows_mode { get; private set; } = 0;
        public static string Windows_disk { get; private set; } = string.Empty;
        // ======================================================================================================
        // TS UPDATER TEXT
        public static readonly string updater_exe_name = "TSUpdater.exe";
        // ======================================================================================================
        // DEBUG MODE
        public static readonly bool glow_console_debug_mode = false;
        // ======================================================================================================
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Version osVersion = Environment.OSVersion.Version;
            Windows_mode = osVersion.Major > 10 || (osVersion.Major == 10 && osVersion.Build >= 22000) ? 1 : 0;
            Windows_disk = GetWindowsDisk();
            if (string.IsNullOrWhiteSpace(Windows_disk))
            {
                TS_MessageBoxEngine.TS_MessageBox(null, 3, StartupMessage("startup_unexpected_error"));
                return;
            }
            if (!TSHyperLoader()) return;
            Application.Run(new GlowMain());
        }
        // WINDOWS DISK DETECTION
        // ======================================================================================================
        private static string GetWindowsDisk()
        {
            try
            {
                var buffer = new StringBuilder(32768);
                uint length = GetWindowsDirectory(buffer, (uint)buffer.Capacity);
                if (length > 0 && length < buffer.Capacity)
                {
                    string root = Path.GetPathRoot(buffer.ToString());
                    if (!string.IsNullOrWhiteSpace(root) && Path.IsPathRooted(root)) return root;
                }
                string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
                if (!string.IsNullOrWhiteSpace(windows)) return Path.GetPathRoot(windows) ?? string.Empty;
            }
            catch (Exception ex) { Debug.WriteLine(ex); }
            return string.Empty;
        }
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern uint GetWindowsDirectory(StringBuilder buffer, uint size);
        // TS HYPER LOADER WRAPPER
        // ======================================================================================================
        private static bool TSHyperLoader()
        {
            try
            {
                if (!HasRequiredEnglishLanguage())
                {
                    ShowLanguageAlert();
                    return false;
                }
                try { EnsureSettingsFileAndSchema(); }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex);
                    TS_MessageBoxEngine.TS_MessageBox(null, 3, StartupMessage("startup_settings_failed"));
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                TS_MessageBoxEngine.TS_MessageBox(null, 3, StartupMessage("startup_unexpected_error"));
                return false;
            }
        }
        private static bool HasRequiredEnglishLanguage()
        {
            if (!Directory.Exists(ts_lf) || !File.Exists(ts_lang_en)) return false;
            try
            {
                var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                string section = "";
                foreach (string raw in File.ReadAllLines(ts_lang_en, new UTF8Encoding(false, true)))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith(";", StringComparison.Ordinal)) continue;
                    if (line.StartsWith("[", StringComparison.Ordinal) && line.EndsWith("]", StringComparison.Ordinal))
                    { section = line.Substring(1, line.Length - 2).Trim(); if (section.Length == 0) return false; continue; }
                    int eq = line.IndexOf('=');
                    if (eq <= 0 || section.Length == 0 || string.IsNullOrWhiteSpace(line.Substring(eq + 1)) || !keys.Add(section + "|" + line.Substring(0, eq).Trim())) return false;
                }
                if (keys.Count < 1154) return false;
                var english = new TSGetLangs(ts_lang_en);
                string title = english.TSReadLangs("SoftwareUpdate", "su_title");
                return !string.IsNullOrWhiteSpace(title) && title != "N/A Langs" && title.Contains("{0}");
            }
            catch { return false; }
        }
        // SHOW LANGUAGE ALERT TO USER
        // ======================================================================================================
        internal static string StartupMessage(string key)
        {
            // Only an emergency English fallback is embedded: language files can
            // themselves be missing or damaged before startup is able to load them.
            string fallback;
            switch (key)
            {
                case "startup_lang_missing": fallback = "The language folder or required English.ini is missing or damaged."; break;
                case "startup_redownload": fallback = "Would you like to open the latest release page and download the software again?"; break;
                case "startup_settings_failed": fallback = "Settings could not be loaded or saved safely. Close other instances and check write permissions, then try again."; break;
                default: fallback = "The application could not start safely. Please try again."; break;
            }
            try
            {
                string code = TSPreloaderSetDefaultLanguage(CultureInfo.CurrentUICulture.Name);
                string path = AllLanguageFiles.TryGetValue(code, out string selected) ? selected : ts_lang_en;
                string text = new TSGetLangs(path).TSReadLangs("Startup", key);
                if (!string.IsNullOrWhiteSpace(text) && text != "N/A Langs") return text;
            }
            catch (Exception ex) { Debug.WriteLine(ex); }
            return fallback;
        }
        private static void ShowLanguageAlert()
        {
            string message = StartupMessage("startup_lang_missing") + Environment.NewLine + Environment.NewLine + StartupMessage("startup_redownload");
            if (TS_MessageBoxEngine.TS_MessageBox(null, 7, message) == DialogResult.Yes)
            {
                try { Process.Start(new ProcessStartInfo(TS_LinkSystem.github_link_lr) { UseShellExecute = true }); }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex);
                    TS_MessageBoxEngine.TS_MessageBox(null, 3, StartupMessage("startup_unexpected_error"));
                }
            }
        }
        // CONFIGURATION FILE & SCHEMA MANAGEMENT
        // ======================================================================================================

        private static void EnsureSettingsFileAndSchema()
        {
            string uiLang = CultureInfo.CurrentUICulture.Name;
            var defaults = GetDefaultSettings(uiLang)
                .Select(x => new KeyValuePair<string, string>(x.Key, x.ValueFactory())).ToList();
            new TSSettingsModule(ts_sf).TSInitializeSettings(ts_settings_container, defaults);
        }

        // DEFAULT SETTINGS
        // ======================================================================================================
        /*
            -- ThemeStatus
            ---------------------------
            0 = Dark Theme
            1 = Light Theme
            2 = System Theme

            -- LanguageStatus
            ---------------------------
            Moved to TSModules.cs

            -- StartupStatus
            ---------------------------
            1 = Full Screen
            0 = Windowed

            -- StealthModeStatus
            ---------------------------
            1 = On
            0 = Off

            -- DebugModeStatus
            ---------------------------
            1 = On
            0 = Off
        */
        private static IEnumerable<(string Key, Func<string> ValueFactory)> GetDefaultSettings(string uiLang)
        {
            // GLOBAL
            yield return ("ThemeStatus", () => Convert.ToString(TSThemeModeHelper.GetSystemTheme(2)));
            yield return ("LanguageStatus", () => TSPreloaderSetDefaultLanguage(uiLang));
            yield return ("StartupStatus", () => "0");
            // APPLICATION SPECIFIC
            yield return ("StealthModeStatus", () => "0");
            yield return ("DebugModeStatus", () => "0");
        }
    }
}
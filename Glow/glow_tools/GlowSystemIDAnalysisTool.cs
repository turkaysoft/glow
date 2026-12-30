using Glow.Properties;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
// TS Modules
using static Glow.TSModules;

namespace Glow.glow_tools
{
    public partial class GlowSystemIDAnalysisTool : Form
    {
        private readonly ConcurrentDictionary<string, ConcurrentBag<string>> hwBag = new ConcurrentDictionary<string, ConcurrentBag<string>>();
        // CONSTRUCTION
        // ======================================================================================================
        public GlowSystemIDAnalysisTool()
        {
            InitializeComponent();
            //
            hwBag.TryAdd("CPU", new ConcurrentBag<string>());
            hwBag.TryAdd("MOTHERBOARD", new ConcurrentBag<string>());
            hwBag.TryAdd("BIOS", new ConcurrentBag<string>());
            hwBag.TryAdd("TPM", new ConcurrentBag<string>());
            hwBag.TryAdd("MEMORY", new ConcurrentBag<string>());
            hwBag.TryAdd("GPU", new ConcurrentBag<string>());
            hwBag.TryAdd("MONITOR", new ConcurrentBag<string>());
            hwBag.TryAdd("STORAGE", new ConcurrentBag<string>());
            hwBag.TryAdd("BATTERY", new ConcurrentBag<string>());
            //
            typeof(DataGridView).InvokeMember("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty, null, DGV_MainTable, new object[] { true });
            //
            DGV_MainTable.Columns.Add("HardwareName", "HName");
            DGV_MainTable.Columns.Add("HardwareResult", "HResult");
            DGV_MainTable.AllowUserToResizeColumns = false;
            foreach (DataGridViewColumn A_Column in DGV_MainTable.Columns) { A_Column.SortMode = DataGridViewColumnSortMode.NotSortable; }
            ApplyDpiScaling(this.DeviceDpi);
        }
        // UI DPI (shared standard: TSDpiHelper)
        // ======================================================================================================
        private void ApplyDpiScaling(int dpi)
        {
            if (IsDisposed || Disposing) return;
            if (dpi <= 0) dpi = TSDpiHelper.BaseDpi;
            TSDpiHelper.ScaleDataGridView(DGV_MainTable, new[] { 325 }, 32, dpiOverride: dpi);
        }
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                ApplyDpiScaling(e.DeviceDpiNew);
                GTool_SystemIA_Preloader();
                this.PerformLayout();
                this.Invalidate(true);
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "OnDpiChanged()"); }
            }
        }
        // BYPASS TABLE CLICK
        // ======================================================================================================
        private void DGV_MainTable_SelectionChanged(object sender, EventArgs e) => DGV_MainTable.ClearSelection();
        // PRE-LOAD
        // ======================================================================================================
        public void GTool_SystemIA_Preloader()
        {
            try
            {
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                //
                Label_Info.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                Label_Info.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                //
                DGV_MainTable.BackgroundColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                DGV_MainTable.GridColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "SelectBoxBorderColor");
                DGV_MainTable.DefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                DGV_MainTable.DefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                DGV_MainTable.AlternatingRowsDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                DGV_MainTable.ColumnHeadersDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                DGV_MainTable.ColumnHeadersDefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                DGV_MainTable.ColumnHeadersDefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                DGV_MainTable.DefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                DGV_MainTable.DefaultCellStyle.SelectionForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                //
                foreach (Control ui_buttons in this.Controls)
                {
                    if (ui_buttons is Button ui_button)
                    {
                        ui_button.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                        ui_button.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                        ui_button.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                        ui_button.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                        ui_button.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "AccentColorHover");
                    }
                }
                //
                TSImageRenderer(Btn_Save, GlowMain.theme == 1 ? Resources.ct_export_light : Resources.ct_export_dark, 18, ContentAlignment.MiddleRight);
                TSImageRenderer(Btn_Compare, GlowMain.theme == 1 ? Resources.ct_compare_light : Resources.ct_compare_dark, 18, ContentAlignment.MiddleRight);
                // TEXT
                // ----------------------
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                Text = string.Format(software_lang.TSReadLangs("SystemIDTool", "sit_title"), Application.ProductName);
                Label_Info.Text = software_lang.TSReadLangs("SystemIDTool", "sit_info");
                //
                DGV_MainTable.Columns[0].HeaderText = software_lang.TSReadLangs("SystemIDTool", "sit_column_1");
                DGV_MainTable.Columns[1].HeaderText = software_lang.TSReadLangs("SystemIDTool", "sit_column_2");
                //
                Btn_Save.Text = " " + software_lang.TSReadLangs("SystemIDTool", "sit_save_btn");
                Btn_Compare.Text = " " + software_lang.TSReadLangs("SystemIDTool", "sit_compare_btn");
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "GTool_SystemIA_Preloader()"); }
            }
        }
        // LOAD
        // ======================================================================================================
        private async void GlowSystemIDAnalysisTool_Load(object sender, EventArgs e)
        {
            try
            {
                ApplyDpiScaling(this.DeviceDpi);
                GTool_SystemIA_Preloader();
                Btn_Save.Enabled = false;
                Btn_Compare.Enabled = false;
                DGV_MainTable.Rows.Clear();
                foreach (var key in hwBag.Keys)
                    hwBag[key] = new ConcurrentBag<string>();
                var tasks = new Task[]{
                    Task.Run(SID_Processor),
                    Task.Run(SID_Motherboard),
                    Task.Run(SID_BIOS),
                    Task.Run(SID_TPM),
                    Task.Run(SID_Memory),
                    Task.Run(SID_GPU),
                    Task.Run(SID_Monitor),
                    Task.Run(SID_Storage),
                    Task.Run(SID_Battery)
                };
                await Task.WhenAll(tasks);
                SortGridNatural();
                DGV_MainTable.ClearSelection();
                Btn_Save.Enabled = true;
                Btn_Compare.Enabled = true;
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "GlowSystemIDAnalysisTool_Load()"); }
            }
        }
        // HARDWARE ID SAVE BTN
        // ======================================================================================================
        private void Btn_Save_Click(object sender, EventArgs e)
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                using (var folder_browser = new FolderBrowserDialog())
                {
                    folder_browser.Description = software_lang.TSReadLangs("SystemIDTool", "sit_save_info");
                    folder_browser.ShowNewFolderButton = false;
                    folder_browser.SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    if (folder_browser.ShowDialog() == DialogResult.OK)
                    {
                        string save_file_name = string.Format(software_lang.TSReadLangs("SystemIDTool", "sit_file_name"), Application.ProductName);
                        string sha_name = string.Format(software_lang.TSReadLangs("SystemIDTool", "sit_sha_name") + " - " + DateTime.Now.ToString("dd.MM.yyyy - HH.mm.ss"), Application.ProductName);
                        string snapshot_name = string.Format(software_lang.TSReadLangs("SystemIDTool", "sit_snapshot_name") + " - " + DateTime.Now.ToString("dd.MM.yyyy - HH.mm.ss"), Application.ProductName);
                        string targetDir = Path.Combine(folder_browser.SelectedPath, save_file_name);
                        //
                        if (!Directory.Exists(targetDir))
                        {
                            Directory.CreateDirectory(targetDir);
                        }
                        //
                        string unique = "_" + Guid.NewGuid().ToString("N"); string shaPath = Path.Combine(targetDir, sha_name + unique + ".sha256");
                        string glowPath = Path.Combine(targetDir, snapshot_name + unique + ".glow"); bool shaSaved = false;
                        try
                        {
                            string snapshot = BuildHardwareSnapshot();
                            if (ParseHardwareSnapshot(snapshot).Count == 0) throw new IOException();
                            GlowSafeIO.WriteAllText(shaPath, $"{software_lang.TSReadLangs("SystemIDTool", "sit_sha_file_tag")}\n{new string('-', 65)}\n{BuildHardwareHash(snapshot)}"); shaSaved = true;
                            GlowSafeIO.WriteAllText(glowPath, $"{software_lang.TSReadLangs("SystemIDTool", "sit_snapshot_file_tag")}\n{new string('-', 65)}\n{snapshot}");
                        }
                        catch (Exception ex)
                        {
                            if (shaSaved && GlowSafeIO.IsPlainPath(shaPath)) try { File.Delete(shaPath); } catch { }
                            TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("SystemIDTool", "sit_after_failed"), ex.Message));
                            return;
                        }
                        //
                        var latest_message = TS_MessageBoxEngine.TS_MessageBox(this, 5, software_lang.TSReadLangs("SystemIDTool", "sit_after_message"));
                        if (latest_message == DialogResult.Yes)
                        {
                            Process.Start(GlowSafeIO.SystemExe("explorer.exe"), targetDir);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "Btn_Save_Click()"); }
            }
        }
        // BUILD HARDWARE SNAPSHOTS
        // ======================================================================================================
        private static readonly string[] SnapshotCategories = { "CPU", "MOTHERBOARD", "BIOS", "TPM", "MEMORY", "GPU", "MONITOR", "STORAGE", "BATTERY" };
        private string BuildHardwareSnapshot()
        {
            var sb = new StringBuilder("|GLOW2|");
            foreach (var key in SnapshotCategories)
            {
                if (!hwBag.TryGetValue(key, out var bag) || bag.Count == 0) continue;
                var values = bag.Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v.Trim()).OrderBy(v => v, StringComparer.Ordinal).ToArray();
                if (values.Length == 0) continue;
                sb.Append(key).Append(':').Append(string.Join(",", values.Select(v => Convert.ToBase64String(new UTF8Encoding(false, true).GetBytes(v))))).Append('|');
            }
            return sb.ToString();
        }
        // BUILD HARDWARE HASH
        // ======================================================================================================
        private string BuildHardwareHash(string snapshot)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(snapshot ?? string.Empty);
                var hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }
        // COMPARE HARDWARE BTN
        // ======================================================================================================
        private void Btn_Compare_Click(object sender, EventArgs e)
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                using (OpenFileDialog get_compare_file = new OpenFileDialog())
                {
                    get_compare_file.Title = string.Format(software_lang.TSReadLangs("SystemIDTool", "sit_compare_filter_title"), Application.ProductName);
                    get_compare_file.Filter = string.Format(software_lang.TSReadLangs("SystemIDTool", "sit_compare_filter_name"), Application.ProductName, "|*.sha256;*.glow");
                    get_compare_file.Multiselect = false;
                    get_compare_file.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    if (get_compare_file.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                    var source = new FileInfo(get_compare_file.FileName);
                    if (!source.Exists || source.Length > 4 * 1024 * 1024)
                    {
                        TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("SystemIDTool", "sit_compare_file_unvalid"));
                        return;
                    }
                    string[] get_lines = File.ReadAllLines(get_compare_file.FileName, new UTF8Encoding(false, true));
                    if (get_lines.Length != 3 || get_lines[1] != new string('-', 65))
                    {
                        TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("SystemIDTool", "sit_compare_file_unvalid"));
                        return;
                    }
                    string get_t_line = get_lines[2].Trim();
                    // SHA-256 Control
                    if (Regex.IsMatch(get_t_line, @"^[0-9a-fA-F]{64}$"))
                    {
                        if (get_t_line.Equals(BuildHardwareHash(BuildHardwareSnapshot()), StringComparison.OrdinalIgnoreCase))
                        {
                            TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("SystemIDTool", "sit_compare_sha_success"));
                        }
                        else
                        {
                            TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("SystemIDTool", "sit_compare_sha_failed"), "*.glow"));
                        }
                        return;
                    }
                    // Snapshot Control
                    if (!get_t_line.StartsWith("|"))
                    {
                        TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("SystemIDTool", "sit_compare_snapshot_unvalid"));
                        return;
                    }
                    var validSnapshot = ParseHardwareSnapshot(get_t_line);
                    if (validSnapshot.Count == 0)
                    {
                        TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("SystemIDTool", "sit_compare_snapshot_unvalid"));
                        return;
                    }
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, CompareSnapshots(validSnapshot));
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "ChangeDynamicUI()"); }
            }
        }
        // PARSE HARDWARE SNAPSHOTS
        // ======================================================================================================
        private Dictionary<string, List<string>> ParseHardwareSnapshot(string snap_text)
        {
            var result = new Dictionary<string, List<string>>(StringComparer.Ordinal);
            if (string.IsNullOrEmpty(snap_text) || snap_text.Length > 4 * 1024 * 1024 ||
                !snap_text.StartsWith("|GLOW2|", StringComparison.Ordinal) || !snap_text.EndsWith("|", StringComparison.Ordinal) || snap_text.Length <= 7) return result;
            try
            {
                string body = snap_text.Substring(7, snap_text.Length - 8);
                if (body.Length == 0) return result;
                int count = 0;
                foreach (string part in body.Split('|'))
                {
                    int at = part.IndexOf(':');
                    if (at <= 0 || at == part.Length - 1) throw new FormatException();
                    string category = part.Substring(0, at);
                    if (!SnapshotCategories.Contains(category, StringComparer.Ordinal) || result.ContainsKey(category)) throw new FormatException();
                    var list = new List<string>();
                    foreach (string encoded in part.Substring(at + 1).Split(','))
                    {
                        if (++count > 4096 || encoded.Length == 0 || encoded.Length > 131072) throw new FormatException();
                        byte[] bytes = Convert.FromBase64String(encoded);
                        if (Convert.ToBase64String(bytes) != encoded) throw new FormatException();
                        string value = new UTF8Encoding(false, true).GetString(bytes);
                        if (string.IsNullOrWhiteSpace(value) || value != value.Trim()) throw new FormatException();
                        list.Add(value);
                    }
                    result.Add(category, list.OrderBy(v => v, StringComparer.Ordinal).ToList());
                }
                return result;
            }
            catch (Exception) { return new Dictionary<string, List<string>>(StringComparer.Ordinal); }
        }
        // COMPARE SNAPSHOTS
        // ======================================================================================================
        private string CompareSnapshots(Dictionary<string, List<string>> oldSnap)
        {
            TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
            try
            {
                var sb_comp = new StringBuilder();
                var unavailable = new List<string>();
                //
                Dictionary<string, string> keyMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase){
                    { "CPU", software_lang.TSReadLangs("SystemIDTool", "sit_processor_ui")},
                    { "MOTHERBOARD", software_lang.TSReadLangs("SystemIDTool", "sit_motherboard_ui") },
                    { "BIOS", software_lang.TSReadLangs("SystemIDTool", "sit_bios_ui") },
                    { "TPM", software_lang.TSReadLangs("SystemIDTool", "sit_tpm_ui") },
                    { "MEMORY",software_lang.TSReadLangs("SystemIDTool", "sit_memory_ui") },
                    { "GPU", software_lang.TSReadLangs("SystemIDTool", "sit_gpu_ui") },
                    { "MONITOR", software_lang.TSReadLangs("SystemIDTool", "sit_monitor_ui") },
                    { "STORAGE",software_lang.TSReadLangs("SystemIDTool", "sit_storage_ui") },
                    { "BATTERY", software_lang.TSReadLangs("SystemIDTool", "sit_battery_ui") }
                };
                string LocalizeKey(string key) { return keyMap.TryGetValue(key, out string local) ? local : key; }
                //
                var allCats = new HashSet<string>(hwBag.Keys, StringComparer.OrdinalIgnoreCase);
                if (oldSnap != null)
                {
                    foreach (var k in oldSnap.Keys) allCats.Add(k);
                }
                List<string> Normalize(IEnumerable<string> seq) => seq.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).OrderBy(x => x, StringComparer.Ordinal).ToList();
                List<string> Subtract(List<string> left, List<string> right)
                {
                    var remaining = new List<string>(right);
                    var difference = new List<string>();
                    foreach (string value in left)
                    {
                        int at = remaining.FindIndex(v => string.Equals(v, value, StringComparison.Ordinal));
                        if (at < 0) difference.Add(value);
                        else remaining.RemoveAt(at);
                    }
                    return difference;
                }
                foreach (var key in allCats.OrderBy(x => x, StringComparer.Ordinal))
                {
                    var current = hwBag.ContainsKey(key) ? Normalize(hwBag[key]) : new List<string>();
                    oldSnap.TryGetValue(key, out var oldList);
                    oldList = oldList != null ? Normalize(oldList) : new List<string>();
                    if (current.Count == 0 || oldList.Count == 0) { unavailable.Add(LocalizeKey(key)); continue; }
                    var removed = Subtract(oldList, current);
                    var added = Subtract(current, oldList);
                    //
                    if (removed.Count == 0 && added.Count == 0)
                    {
                        continue;
                    }
                    //
                    sb_comp.AppendLine($"[ {LocalizeKey(key)} ]");
                    sb_comp.AppendLine(new string('-', 35));
                    if (removed.Count > 0)
                    {
                        sb_comp.AppendLine("\n" + "- " + software_lang.TSReadLangs("SystemIDTool", "sit_removed") + "\n");
                        foreach (var r in removed) sb_comp.AppendLine('\u25CF' + " " + r);
                    }
                    if (added.Count > 0)
                    {
                        sb_comp.AppendLine("\n" + "+ " + software_lang.TSReadLangs("SystemIDTool", "sit_added") + "\n");
                        foreach (var a in added) sb_comp.AppendLine('\u25CF' + " " + a);
                    }
                    sb_comp.AppendLine();
                }
                if (sb_comp.Length == 0) sb_comp.AppendLine(software_lang.TSReadLangs("SystemIDTool", "sit_compare_snapshot_success"));
                if (unavailable.Count > 0) sb_comp.AppendLine(string.Format(software_lang.TSReadLangs("SystemIDTool", "sit_compare_partial"), string.Join(", ", unavailable)));
                return sb_comp.ToString().TrimEnd();
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "CompareSnapshots()"); }
                return string.Format(software_lang.TSReadLangs("SystemIDTool", "sit_compare_snapshot_failed"), ex.Message);
            }
        }
        // SAFE UI THREAD
        // ======================================================================================================
        private void AddRowSafe(string nameColumn, string valueColumn)
        {
            if (DGV_MainTable.InvokeRequired)
            {
                DGV_MainTable.Invoke(new Action(() => DGV_MainTable.Rows.Add(nameColumn, valueColumn)));
            }
            else
            {
                DGV_MainTable.Rows.Add(nameColumn, valueColumn);
            }
        }
        // PROCESSOR SERIAL INFO
        // ======================================================================================================
        private void SID_Processor()
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                using (var search_cpu = new ManagementObjectSearcher("root\\CIMV2", "SELECT ProcessorId FROM Win32_Processor"))
                using (ManagementObjectCollection cpuResults = search_cpu.Get())
                {
                    foreach (ManagementObject query_cpu in cpuResults.Cast<ManagementObject>())
                    {
                        using (query_cpu)
                        {
                            string cpu_unique_id = (string)query_cpu["ProcessorId"];
                            if (!string.IsNullOrEmpty(cpu_unique_id))
                            {
                                hwBag["CPU"].Add(cpu_unique_id.Trim());
                                AddRowSafe(software_lang.TSReadLangs("SystemIDTool", "sit_processor"), cpu_unique_id.Trim());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "SID_Processor()"); }
            }
        }
        // MOTHERBOARD SERIAL INFO
        // ======================================================================================================
        private void SID_Motherboard()
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                using (var search_motherboard = new ManagementObjectSearcher("root\\CIMV2", "SELECT SerialNumber FROM Win32_BaseBoard"))
                using (ManagementObjectCollection mbResults = search_motherboard.Get())
                {
                    foreach (ManagementObject query_motherboard in mbResults.Cast<ManagementObject>())
                    {
                        using (query_motherboard)
                        {
                            string motherboard_serial = (string)query_motherboard["SerialNumber"];
                            if (!string.IsNullOrEmpty(motherboard_serial))
                            {
                                hwBag["MOTHERBOARD"].Add(motherboard_serial.Trim());
                                AddRowSafe(software_lang.TSReadLangs("SystemIDTool", "sit_motherboard"), motherboard_serial.Trim());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "SID_Motherboard()"); }
            }
        }
        // BIOS SERIAL INFO
        // ======================================================================================================
        private void SID_BIOS()
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                using (var search_bios = new ManagementObjectSearcher("root\\CIMV2", "SELECT SerialNumber FROM Win32_BIOS"))
                using (ManagementObjectCollection biosResults = search_bios.Get())
                {
                    foreach (ManagementObject query_bios in biosResults.Cast<ManagementObject>())
                    {
                        using (query_bios)
                        {
                            string bios_serial = (string)query_bios["SerialNumber"];
                            if (!string.IsNullOrEmpty(bios_serial))
                            {
                                hwBag["BIOS"].Add(bios_serial.Trim());
                                AddRowSafe(software_lang.TSReadLangs("SystemIDTool", "sit_bios"), bios_serial.Trim());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "SID_BIOS()"); }
            }
        }
        // MEMORY SERIAL INFO
        // ======================================================================================================
        private void SID_Memory()
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                using (var search_memory = new ManagementObjectSearcher("root\\CIMV2", "SELECT SerialNumber FROM Win32_PhysicalMemory"))
                using (ManagementObjectCollection memResults = search_memory.Get())
                {
                    foreach (ManagementObject query_memory in memResults.Cast<ManagementObject>())
                    {
                        using (query_memory)
                        {
                            string memory_serial = (string)query_memory["SerialNumber"];
                            if (!string.IsNullOrEmpty(memory_serial))
                            {
                                hwBag["MEMORY"].Add(memory_serial.Trim());
                                AddRowSafe(software_lang.TSReadLangs("SystemIDTool", "sit_memory"), memory_serial.Trim());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "SID_Memory()"); }
            }
        }
        // GPU PNP DEVICE ID INFO
        // ======================================================================================================
        private void SID_GPU()
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                using (var search_gpu = new ManagementObjectSearcher("root\\CIMV2", "SELECT PNPDeviceID FROM Win32_VideoController"))
                using (ManagementObjectCollection gpuResults = search_gpu.Get())
                {
                    foreach (ManagementObject query_gpu in gpuResults.Cast<ManagementObject>())
                    {
                        using (query_gpu)
                        {
                            string gpu_pnp_device_id = (string)query_gpu["PNPDeviceID"];
                            if (!string.IsNullOrEmpty(gpu_pnp_device_id))
                            {
                                hwBag["GPU"].Add(gpu_pnp_device_id.Trim());
                                AddRowSafe(software_lang.TSReadLangs("SystemIDTool", "sit_gpu"), gpu_pnp_device_id.Trim());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "SID_GPU()"); }
            }
        }
        // MONITOR SERIAL ID INFO
        // ======================================================================================================
        private void SID_Monitor()
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                using (var search_monitor = new ManagementObjectSearcher(@"root\WMI", "SELECT SerialNumberID FROM WmiMonitorID"))
                using (ManagementObjectCollection monResults = search_monitor.Get())
                {
                    foreach (ManagementObject query_monitor in monResults.Cast<ManagementObject>())
                    {
                        using (query_monitor)
                        {
                            string monitor_serial = GlowMain.GetMonitorFromUShortArray((ushort[])query_monitor["SerialNumberID"]);
                            if (!string.IsNullOrEmpty(monitor_serial))
                            {
                                hwBag["MONITOR"].Add(monitor_serial.Trim());
                                AddRowSafe(software_lang.TSReadLangs("SystemIDTool", "sit_monitor"), monitor_serial.Trim());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "SID_Monitor()"); }
            }
        }
        // STORAGE SERIAL INFO
        // ======================================================================================================
        private void SID_Storage()
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                using (var search_storage = new ManagementObjectSearcher("root\\CIMV2", "SELECT SerialNumber FROM Win32_DiskDrive"))
                using (ManagementObjectCollection stResults = search_storage.Get())
                {
                    foreach (ManagementObject query_storage in stResults.Cast<ManagementObject>())
                    {
                        using (query_storage)
                        {
                            string disk_serial = (string)query_storage["SerialNumber"];
                            if (!string.IsNullOrEmpty(disk_serial))
                            {
                                hwBag["STORAGE"].Add(disk_serial.Trim());
                                AddRowSafe(software_lang.TSReadLangs("SystemIDTool", "sit_storage"), disk_serial.Trim());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "SID_Storage()"); }
            }
        }
        // BATTERY SERIAL INFO
        // ======================================================================================================
        private void SID_Battery()
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                using (var search_battery = new ManagementObjectSearcher("root\\WMI", "SELECT SerialNumber FROM BatteryStaticData"))
                using (ManagementObjectCollection batResults = search_battery.Get())
                {
                    foreach (ManagementObject query_battery in batResults.Cast<ManagementObject>())
                    {
                        using (query_battery)
                        {
                            string battery_serial = (string)query_battery["SerialNumber"];
                            if (!string.IsNullOrEmpty(battery_serial))
                            {
                                hwBag["BATTERY"].Add(battery_serial.Trim());
                                AddRowSafe(software_lang.TSReadLangs("SystemIDTool", "sit_battery"), battery_serial.Trim());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "SID_Battery()"); }
            }
        }
        // TPM ID INFO
        // No row is added if the device has no TPM or it is not active.
        // ======================================================================================================
        private void SID_TPM()
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                using (var search_tpm = new ManagementObjectSearcher("root\\CIMV2\\Security\\MicrosoftTpm", "SELECT IsActivated_InitialValue, IsEnabled_InitialValue, ManufacturerId FROM Win32_Tpm"))
                using (ManagementObjectCollection tpmResults = search_tpm.Get())
                {
                    foreach (ManagementObject query_tpm in tpmResults.Cast<ManagementObject>())
                    {
                        using (query_tpm)
                        {
                            bool tpm_active = false;
                            try
                            {
                                tpm_active = Convert.ToBoolean(query_tpm["IsActivated_InitialValue"]);
                            }
                            catch
                            {
                                continue;
                            }
                            if (tpm_active != true)
                            {
                                continue;
                            }
                            try
                            {
                                if (query_tpm["IsEnabled_InitialValue"] != null)
                                {
                                    bool tpm_enabled = Convert.ToBoolean(query_tpm["IsEnabled_InitialValue"]);
                                    if (tpm_enabled != true)
                                    {
                                        continue;
                                    }
                                }
                            }
                            catch
                            {
                                // If IsEnabled cannot be read, the activation check is sufficient
                            }
                            string tpm_unique_id = Convert.ToString(query_tpm["ManufacturerId"])?.Trim() ?? string.Empty;
                            if (string.IsNullOrEmpty(tpm_unique_id) || tpm_unique_id == "0")
                            {
                                continue;
                            }
                            // ManufacturerId is descriptive only, not a per-device identity.
                            AddRowSafe(software_lang.TSReadLangs("SystemIDTool", "sit_tpm"), tpm_unique_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "SID_TPM()"); }
            }
        }
        // NATURAL SORTING
        // ======================================================================================================
        private void SortGridNatural()
        {
            var rows = DGV_MainTable.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).Select(r => new { Name = r.Cells[0].Value?.ToString() ?? "", Value = r.Cells[1].Value?.ToString() }).OrderBy(x => TSNaturalSortKey(x.Name)).ToList();
            DGV_MainTable.Rows.Clear();
            foreach (var item in rows)
                DGV_MainTable.Rows.Add(item.Name, item.Value);
        }
    }
}
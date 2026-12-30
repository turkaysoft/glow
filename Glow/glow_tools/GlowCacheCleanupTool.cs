using Glow.Properties;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
//
using static Glow.TSModules;

namespace Glow.glow_tools
{
    public partial class GlowCacheCleanupTool : Form
    {
        public GlowCacheCleanupTool()
        {
            InitializeComponent();
            //
            CCTTable.Columns.Add("CleanupName", "Name");
            CCTTable.Columns.Add("CleanupPath", "Path");
            CCTTable.Columns.Add("CleanupSize", "Size");
            ApplyDpiScaling(this.DeviceDpi);
        }
        // UI DPI (shared standard: TSDpiHelper)
        // ======================================================================================================
        private void ApplyDpiScaling(int dpi)
        {
            if (IsDisposed || Disposing) return;
            if (dpi <= 0) dpi = TSDpiHelper.BaseDpi;
            TSDpiHelper.ScaleDataGridView(CCTTable, new[] { 175, -1, 125 }, 32, dpiOverride: dpi);
        }
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                ApplyDpiScaling(e.DeviceDpiNew);
                GTool_CacheCleanup_Preloader();
                this.PerformLayout();
                this.Invalidate(true);
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "OnDpiChanged()"); }
            }
        }
        // CLEAN SYSTEM
        // ======================================================================================================
        readonly List<string> cct_path_list = new List<string>(){
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Temp"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Prefetch"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Windows", "Explorer"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SoftwareDistribution", "Download"),
        };
        private bool cleanupRunning;
        private readonly List<long> CCleanup_pathSizes = new List<long>();
        private string CCleanup_cctTitle;
        private volatile bool CCleanup_aRefresh = true, CCleanup_aRefreshRepeat = false;
        private readonly SemaphoreSlim _sizeCheckLock = new SemaphoreSlim(1, 1);
        // PRE-LOAD
        // ======================================================================================================
        public void GTool_CacheCleanup_Preloader()
        {
            try
            {
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                //
                BG_Panel.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                //
                CCTTable.BackgroundColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                CCTTable.GridColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "SelectBoxBorderColor");
                CCTTable.DefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                CCTTable.DefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                CCTTable.AlternatingRowsDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                CCTTable.ColumnHeadersDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                CCTTable.ColumnHeadersDefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                CCTTable.ColumnHeadersDefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                CCTTable.DefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                CCTTable.DefaultCellStyle.SelectionForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                //
                CCT_SelectLabel.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                CCT_SelectLabel.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                //
                CCT_StartBtn.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                CCT_StartBtn.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                CCT_StartBtn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                CCT_StartBtn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                CCT_StartBtn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "AccentColorHover");
                //
                TSImageRenderer(CCT_StartBtn, GlowMain.theme == 1 ? Resources.ct_clean_light : Resources.ct_clean_dark, 22, ContentAlignment.MiddleRight);
                // TEXT
                // ----------------------
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                Text = string.Format(software_lang.TSReadLangs("CacheCleanupTool", "cct_title"), Application.ProductName);
                //
                CCTTable.Columns[0].HeaderText = software_lang.TSReadLangs("CacheCleanupTool", "cct_h_info_feature");
                CCTTable.Columns[1].HeaderText = software_lang.TSReadLangs("CacheCleanupTool", "cct_h_info_path");
                CCTTable.Columns[2].HeaderText = software_lang.TSReadLangs("CacheCleanupTool", "cct_h_info_size");
                //
                CCT_StartBtn.Text = " " + software_lang.TSReadLangs("CacheCleanupTool", "cct_clean");
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "GTool_CacheCleanup_Preloader()"); }
            }
        }
        // CCT LOAD
        // ======================================================================================================
        private async void GlowCacheCleanupTool_Load(object sender, EventArgs e)
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                // GET THEME
                GTool_CacheCleanup_Preloader();
                List<string> cct_folder_name = new List<string>(){
                    software_lang.TSReadLangs("CacheCleanupTool", "cct_p_system_temp"),
                    software_lang.TSReadLangs("CacheCleanupTool", "cct_p_temp_user"),
                    software_lang.TSReadLangs("CacheCleanupTool", "cct_p_windows_temp"),
                    software_lang.TSReadLangs("CacheCleanupTool", "cct_p_windows_icon_temp"),
                    software_lang.TSReadLangs("CacheCleanupTool", "cct_p_windows_update_temp")
                };
                for (int i = 0; i <= cct_path_list.Count - 1; i++)
                {
                    CCTTable.Rows.Add(cct_folder_name[i], cct_path_list[i], software_lang.TSReadLangs("CacheCleanupTool", "cct_refreshing_title"));
                }
                foreach (DataGridViewColumn CCT_Column in CCTTable.Columns)
                {
                    CCT_Column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
                ApplyDpiScaling(this.DeviceDpi);
                CCTTable.ClearSelection();
                CCleanup_cctTitle = string.Format(software_lang.TSReadLangs("CacheCleanupTool", "cct_title"), Application.ProductName);
                // START FOLDER SIZE CHECK ALGORITHM & START AUTO FOLDER SIZE ALGORITHM
                await CheckFolderSizesAsync();
                _ = AutoFolderSizeRefreshAsync();
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "GlowCacheCleanupTool_Load()"); }
            }
        }
        // CHECK FOLDER SIZE ALGORITHM
        // ======================================================================================================
        private void Check_folder_sizes()
        {
            try
            {
                CCleanup_pathSizes.Clear();
                string explorerDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Windows", "Explorer");
                string iconCacheDb = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "IconCache.db");
                foreach (var path in cct_path_list)
                {
                    CCleanup_pathSizes.Add(GetPathSizeSafe(path, explorerDir, iconCacheDb));
                }
                for (int i = 0; i < CCleanup_pathSizes.Count && i < CCTTable.Rows.Count; i++)
                {
                    int index = i;
                    long size = CCleanup_pathSizes[i];
                    try
                    {
                        if (CCTTable.InvokeRequired)
                        {
                            CCTTable.BeginInvoke(new Action(() =>
                            {
                                try
                                {
                                    if (IsDisposed || !IsHandleCreated) return;
                                    if (index < CCTTable.Rows.Count) CCTTable.Rows[index].Cells[2].Value = size < 0 ? new TSGetLangs(GlowMain.lang_path).TSReadLangs("Os_Content", "os_c_unknown") : TS_FormatSize(size);
                                }
                                catch { }
                            }));
                        }
                        else
                        {
                            CCTTable.Rows[index].Cells[2].Value = size < 0 ? new TSGetLangs(GlowMain.lang_path).TSReadLangs("Os_Content", "os_c_unknown") : TS_FormatSize(size);
                        }
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "Check_folder_sizes()"); }
            }
            finally { CCleanup_pathSizes.Clear(); }
        }
        private static long GetPathSizeSafe(string path, string explorerDir, string iconCacheDb)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path) || path.Length < 3 || path[1] != (char)58 || (path[2] != (char)92 && path[2] != (char)47)) return -1;
                FileAttributes? ReadAttributes(string value)
                {
                    try { return File.GetAttributes(value); }
                    catch (FileNotFoundException) { return null; }
                    catch (DirectoryNotFoundException) { return null; }
                }
                long FileLength(string file)
                {
                    if (!GlowSafeIO.IsPlainPath(file)) throw new IOException();
                    return new FileInfo(file).Length;
                }
                long total = 0;
                int entries = 0;
                var watch = Stopwatch.StartNew();
                void Count() { if (++entries > 500000 || watch.ElapsedMilliseconds > 5000) throw new IOException(); }
                var attributes = ReadAttributes(path);
                if (attributes.HasValue && !GlowSafeIO.IsPlainPath(path)) return -1;
                if (string.Equals(path, explorerDir, StringComparison.OrdinalIgnoreCase))
                {
                    if (attributes.HasValue)
                    {
                        if ((attributes.Value & FileAttributes.Directory) == 0) return -1;
                        foreach (string pattern in new[] { "iconcache*", "thumbcache*" })
                            foreach (string file in Directory.EnumerateFiles(path, pattern, SearchOption.TopDirectoryOnly))
                            { Count(); total = checked(total + FileLength(file)); }
                    }
                    if (ReadAttributes(iconCacheDb).HasValue)
                    { Count(); total = checked(total + FileLength(iconCacheDb)); }
                }
                else if (attributes.HasValue && (attributes.Value & FileAttributes.Directory) != 0)
                {
                    var stack = new Stack<string>(); stack.Push(path);
                    while (stack.Count > 0)
                    {
                        string dir = stack.Pop();
                        if (!GlowSafeIO.IsPlainPath(dir)) return -1;
                        foreach (string file in Directory.EnumerateFiles(dir))
                        { Count(); total = checked(total + FileLength(file)); }
                        foreach (string child in Directory.EnumerateDirectories(dir))
                        {
                            Count();
                            if (!GlowSafeIO.IsPlainPath(child)) return -1;
                            stack.Push(child);
                        }
                    }
                }
                else if (attributes.HasValue) total = FileLength(path);
                return total;
            }
            catch { return -1; }
        }
        // SELECT LABEL WRITE PATH
        // ======================================================================================================
        private void CCTTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                    DataGridViewRow get_selected_path = CCTTable.Rows[e.RowIndex];
                    string pathText = string.Format(software_lang.TSReadLangs("CacheCleanupTool", "cct_selected_path"), get_selected_path.Cells[1].Value.ToString());
                    if (CCT_SelectLabel.InvokeRequired)
                    {
                        CCT_SelectLabel.Invoke(new Action(() => CCT_SelectLabel.Text = pathText));
                    }
                    else
                    {
                        CCT_SelectLabel.Text = pathText;
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "CCTTable_CellClick()"); }
            }
        }
        // START CLEAN BTN
        // ======================================================================================================
        private async void CCT_StartBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                if (cleanupRunning) return;
                else if (CCTTable.SelectedCells.Count > 0)
                {
                    var selectedPaths = new List<string>();
                    var selectedSet = new HashSet<string>();
                    foreach (DataGridViewCell cell in CCTTable.SelectedCells)
                    {
                        try
                        {
                            string p = CCTTable.Rows[cell.RowIndex].Cells[1].Value.ToString().Trim();
                            if (cct_path_list.Exists(x => string.Equals(x, p, StringComparison.OrdinalIgnoreCase)) && selectedSet.Add(p)) selectedPaths.Add(p);
                        }
                        catch { }
                    }
                    if (selectedPaths.Count == 0)
                    {
                        TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("CacheCleanupTool", "cct_check_select_clean_patch_info"));
                        return;
                    }
                    DialogResult cct_check_delete_notifi = TS_MessageBoxEngine.TS_MessageBox(this, 6, string.Format(software_lang.TSReadLangs("CacheCleanupTool", "cct_check_delete_notification"), string.Join("\n", selectedPaths.ToArray()), "\n\n"));
                    if (cct_check_delete_notifi == DialogResult.Yes)
                    {
                        cleanupRunning = true; CCT_StartBtn.Enabled = false; try { await Cleanup_engine(selectedPaths); } finally { cleanupRunning = false; if (!IsDisposed) CCT_StartBtn.Enabled = true; }
                    }
                }
                else
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("CacheCleanupTool", "cct_check_select_clean_patch_info"));
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "CCT_StartBtn_Click()"); }
            }
        }
        // CLEANUP ENGINE
        // ======================================================================================================
        private async Task Cleanup_engine(List<string> target_paths)
        {
            int failedFiles = 0;
            string firstPath = target_paths.Count > 0 ? target_paths[0] : string.Empty;
            try
            {
                string explorerDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Windows", "Explorer");
                string iconCacheDb = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "IconCache.db");
                bool needExplorerRestart = false;
                foreach (var tp in target_paths)
                {
                    if (string.Equals(tp, explorerDir, StringComparison.OrdinalIgnoreCase)) { needExplorerRestart = true; break; }
                }
                // Do not terminate Explorer or other user sessions to clear cache files.
                // Locked files are intentionally left in place.
                await Task.Run(() =>
                {
                    foreach (var target_path in target_paths)
                    {
                        try
                        {
                            if (!cct_path_list.Exists(x => string.Equals(x, target_path, StringComparison.OrdinalIgnoreCase)) ||
                                !GlowSafeIO.IsPlainPath(target_path)) { failedFiles++; continue; }
                            if (string.Equals(target_path, explorerDir, StringComparison.OrdinalIgnoreCase))
                            {
                                if (Directory.Exists(explorerDir))
                                {
                                    foreach (var f in Directory.EnumerateFiles(explorerDir, "iconcache*", SearchOption.TopDirectoryOnly))
                                    {
                                        try { DeleteCacheFileSafe(f); } catch { failedFiles++; }
                                    }
                                    foreach (var f in Directory.EnumerateFiles(explorerDir, "thumbcache*", SearchOption.TopDirectoryOnly))
                                    {
                                        try { DeleteCacheFileSafe(f); } catch { failedFiles++; }
                                    }
                                }
                                if (File.Exists(iconCacheDb))
                                {
                                    try { DeleteCacheFileSafe(iconCacheDb); } catch { failedFiles++; }
                                }
                            }
                            else if (File.Exists(target_path))
                            {
                                failedFiles++; // only listed directories are allowed
                            }
                            else if (Directory.Exists(target_path))
                            {
                                DeleteDirContentsSafe(new DirectoryInfo(target_path), ref failedFiles);
                            }
                        }
                        catch (Exception exInner)
                        {
                            failedFiles++;
                            if (GlowMain.debug_status) { TSErrorLog.LogException(exInner, "Cleanup_engine() - " + target_path); }
                        }
                    }
                });
                CCleanup_aRefreshRepeat = true;
                await CheckFolderSizesAsync();
                if (needExplorerRestart)
                {
                    RunIe4uinitShow();
                }
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                if (!IsDisposed && IsHandleCreated)
                {
                    int failed = failedFiles;
                    BeginInvoke(new Action(() =>
                    {
                        CCTTable.ClearSelection();
                        // Same text, warning icon when some locked files were skipped (no new lang keys).
                        TS_MessageBoxEngine.TS_MessageBox(this, failed == 0 ? 1 : 2, failed == 0 ?
                            string.Format(software_lang.TSReadLangs("CacheCleanupTool", "cct_delete_success_notification"), firstPath) :
                            string.Format(software_lang.TSReadLangs("CacheCleanupTool", "cct_delete_partial_notification"), failed));
                    }));
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "Cleanup_engine()"); }
            }
        }
        private static void DeleteCacheFileSafe(string filePath)
        {
            if (!GlowSafeIO.IsPlainPath(filePath)) throw new IOException();
            File.Delete(filePath);
        }
        private static void RunIe4uinitShow()
        {
            try
            {
                using (var p = Process.Start(new ProcessStartInfo(GlowSafeIO.SystemExe("ie4uinit.exe"), "-show") { UseShellExecute = false, CreateNoWindow = true }))
                {
                    try { if (p != null && !p.WaitForExit(5000)) { try { p.Kill(); } catch { } } } catch { }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "RunIe4uinitShow()"); }
            }
        }
        private static void DeleteDirContentsSafe(DirectoryInfo di, ref int failedFiles)
        {
            if (di == null || !GlowSafeIO.IsPlainPath(di.FullName))
            { failedFiles++; return; }
            try
            {
                foreach (var file in di.EnumerateFiles())
                {
                    try { DeleteCacheFileSafe(file.FullName); } catch { failedFiles++; }
                }
                foreach (var child in di.EnumerateDirectories())
                {
                    try
                    {
                        if (!GlowSafeIO.IsPlainPath(child.FullName)) { failedFiles++; continue; }
                        DeleteDirContentsSafe(new DirectoryInfo(child.FullName), ref failedFiles);
                        if (GlowSafeIO.IsPlainPath(child.FullName)) child.Delete(false);
                    }
                    catch { failedFiles++; }
                }
            }
            catch { failedFiles++; }
        }
        // SECURE EXPLORER RESET
        // ======================================================================================================
        private async Task AutoFolderSizeRefreshAsync()
        {
            try
            {
                int RefreshIntervalInSeconds = 15;
                var softwareLang = new TSGetLangs(GlowMain.lang_path);
                var refreshTitleFormat = softwareLang.TSReadLangs("CacheCleanupTool", "cct_refresh_title").Trim();
                var refreshingTitle = softwareLang.TSReadLangs("CacheCleanupTool", "cct_refreshing_title").Trim();
                while (CCleanup_aRefresh)
                {
                    for (int i = RefreshIntervalInSeconds; i >= 0; i--)
                    {
                        if (CCleanup_aRefreshRepeat)
                        {
                            CCleanup_aRefreshRepeat = false;
                            break;
                        }
                        if (!IsDisposed && IsHandleCreated)
                        {
                            BeginInvoke(new Action(() => Text = i != 0 ? $"{CCleanup_cctTitle} | {string.Format(refreshTitleFormat, i)}" : $"{CCleanup_cctTitle} | {refreshingTitle}"));
                        }
                        if (i == 0)
                            await CheckFolderSizesAsync();
                        await Task.Delay(1000);
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "AutoFolderSizeRefreshAsync()"); }
            }
        }
        private async Task CheckFolderSizesAsync()
        {
            bool entered = false;
            try
            {
                entered = await _sizeCheckLock.WaitAsync(0);
            }
            catch (ObjectDisposedException)
            {
                return;
            }
            if (!entered) return;
            try
            {
                await Task.Run(() => Check_folder_sizes());
            }
            finally
            {
                try { _sizeCheckLock.Release(); } catch (ObjectDisposedException) { }
            }
        }
        // BEFORE CCT TOOL EXIT AUTO REFRESH STOP
        // ======================================================================================================
        private void GlowCacheCleanupTool_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (cleanupRunning) { e.Cancel = true; return; }
            CCleanup_aRefresh = false;
            try { _sizeCheckLock?.Dispose(); } catch { }
        }
    }
}
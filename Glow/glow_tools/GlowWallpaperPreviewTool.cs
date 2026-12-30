using Glow.Properties;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
//
using static Glow.TSModules;

namespace Glow.glow_tools
{
    public partial class GlowWallpaperPreviewTool : Form
    {
        public GlowWallpaperPreviewTool()
        {
            InitializeComponent();
            //
            GTool_WP_Preloader();
            //
            ImageDGV.ColumnHeadersVisible = false;
            ImageDGV.Columns.Add("WallpaperPref", "Pref");
            ImageDGV.Columns.Add("WallpaperVal", "Value");
            ApplyDpiScaling(this.DeviceDpi);
        }
        // UI DPI (shared standard: TSDpiHelper)
        // ======================================================================================================
        private void ApplyDpiScaling(int dpi)
        {
            if (IsDisposed || Disposing) return;
            if (dpi <= 0) dpi = TSDpiHelper.BaseDpi;
            TSDpiHelper.ScaleDataGridView(ImageDGV, new[] { 175 }, 32, dpiOverride: dpi);
        }
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                ApplyDpiScaling(e.DeviceDpiNew);
                GTool_WP_Preloader();
                this.PerformLayout();
                this.Invalidate(true);
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "OnDpiChanged()"); }
            }
        }
        // THEME SETTINGS
        // ======================================================================================================
        public void GTool_WP_Preloader()
        {
            try
            {
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                BackPanel.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                WPImage.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                //
                ImageDGV.EnableHeadersVisualStyles = false;
                ImageDGV.BackgroundColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                ImageDGV.GridColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "SelectBoxBorderColor");
                ImageDGV.DefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                ImageDGV.DefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                ImageDGV.AlternatingRowsDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                ImageDGV.ColumnHeadersDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                ImageDGV.ColumnHeadersDefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                ImageDGV.ColumnHeadersDefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                ImageDGV.DefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                ImageDGV.DefaultCellStyle.SelectionForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                ImageDGV.ReadOnly = true;
                //
                foreach (Control ui_buttons in BackPanel.Controls)
                {
                    if (ui_buttons is Button open_btn)
                    {
                        open_btn.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                        open_btn.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                        open_btn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                        open_btn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                        open_btn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "AccentColorHover");
                    }
                }
                //
                TSImageRenderer(BtnWallpaperLocationBtn, GlowMain.theme == 1 ? Resources.ct_link_mc_light : Resources.ct_link_mc_dark, 18, ContentAlignment.MiddleRight);
                // TEXT
                // ----------------------
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                Text = string.Format(software_lang.TSReadLangs("WallpaperPreviewTool", "wpt_title"), Application.ProductName);
                BtnWallpaperLocationBtn.Text = " " + software_lang.TSReadLangs("WallpaperPreviewTool", "wpt_btn");
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "GTool_WP_Preloader()"); }
            }
        }
        // LOAD
        // ======================================================================================================
        private void GlowWallpaperPreviewTool_Load(object sender, EventArgs e)
        {
            try
            {
                // Ctor'daki Preloader handle-oncesi 96 ile uretti; handle sonrasi dogrusu icin tekrar.
                GTool_WP_Preloader();
                Task.Run(AsyncLoadWallpaper);
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "GlowWallpaperPreviewTool_Load()"); }
            }
        }
        private void AsyncLoadWallpaper()
        {
            try
            {
                string path = GlowMain.wp_rotate;
                var file = new FileInfo(path);
                if (!file.Exists || file.Length <= 0 || file.Length > 256L * 1024 * 1024) throw new IOException();
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var image = Image.FromStream(fs, false, true))
                {
                    if (image.Width <= 0 || image.Height <= 0 || (long)image.Width * image.Height > 48000000) throw new IOException();
                    using (var bitmap = new Bitmap(image))
                    {
                        string resolution = image.Width + "x" + image.Height;
                        if (IsDisposed || !IsHandleCreated) return;
                        Invoke(new Action(() =>
                        {
                            if (IsDisposed || Disposing) return;
                            AddRowsToDGV(file, resolution);
                            SetPictureBoxImage(WPImage, bitmap);
                        }));
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) TSErrorLog.LogException(ex, "AsyncLoadWallpaper()");
                if (!IsDisposed && IsHandleCreated) try { BeginInvoke(new Action(() => { if (IsDisposed) return; TS_MessageBoxEngine.TS_MessageBox(this, 2, new TSGetLangs(GlowMain.lang_path).TSReadLangs("Os_Content", "os_c_wallpaper_open_error")); Close(); })); } catch { }
            }
        }
        private void AddRowsToDGV(FileInfo fi, string img_res)
        {
            TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
            ImageDGV.Rows.Add(software_lang.TSReadLangs("WallpaperPreviewTool", "wpt_file_name"), Path.GetFileNameWithoutExtension(fi.FullName));
            ImageDGV.Rows.Add(software_lang.TSReadLangs("WallpaperPreviewTool", "wpt_extension"), fi.Extension);
            ImageDGV.Rows.Add(software_lang.TSReadLangs("WallpaperPreviewTool", "wpt_resolution"), img_res);
            ImageDGV.Rows.Add(software_lang.TSReadLangs("WallpaperPreviewTool", "wpt_size"), TS_FormatSize(fi.Length));
            ImageDGV.Rows.Add(software_lang.TSReadLangs("WallpaperPreviewTool", "wpt_file_location"), fi.DirectoryName);
            ImageDGV.Rows.Add(software_lang.TSReadLangs("WallpaperPreviewTool", "wpt_creation_date"), fi.CreationTime.ToString());
            ImageDGV.Rows.Add(software_lang.TSReadLangs("WallpaperPreviewTool", "wpt_change_date"), fi.LastWriteTime.ToString());
        }
        // OPEN WALLPAPER TO EXPLORER
        // ======================================================================================================
        private void BtnWallpaperLocationBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string wallpaper_start_path = string.Format("/select, \"{0}\"", GlowMain.wp_rotate.Trim().Replace("/", @"\"));
                ProcessStartInfo psi = new ProcessStartInfo(GlowSafeIO.SystemExe("explorer.exe"), wallpaper_start_path);
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "BtnWallpaperLocationBtn_Click()"); }
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                TS_MessageBoxEngine.TS_MessageBox(this, 3, software_lang.TSReadLangs("Os_Content", "os_c_wallpaper_open_error"));
            }
        }
        // CLEAR SELECTION
        // ======================================================================================================
        private void ImageDGV_SelectionChanged(object sender, EventArgs e)
        {
            ImageDGV.ClearSelection();
        }
        // DISPOSE AND EXIT
        // ======================================================================================================
        private void GlowWallpaperPreview_FormClosing(object sender, FormClosingEventArgs e)
        {
            SetPictureBoxImage(WPImage, null);
        }
    }
}
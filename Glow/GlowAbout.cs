using Glow.Properties;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
//
using static Glow.TSModules;

namespace Glow
{
    public partial class GlowAbout : Form
    {
        public GlowAbout()
        {
            InitializeComponent();
            //
            typeof(DataGridView).InvokeMember("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty, null, AboutTable, new object[] { true });
            //
            AboutTable.Columns.Add("LangName", "Language");
            AboutTable.Columns.Add("LangTranslator", "Translator");
            AboutTable.AllowUserToResizeColumns = false;
            foreach (DataGridViewColumn A_Column in AboutTable.Columns) { A_Column.SortMode = DataGridViewColumnSortMode.NotSortable; }
            ApplyDpiScaling(this.DeviceDpi);
        }
        // UI DPI (shared standard: TSDpiHelper)
        // ======================================================================================================
        private void ApplyDpiScaling(int dpi)
        {
            if (IsDisposed || Disposing) return;
            if (dpi <= 0) dpi = TSDpiHelper.BaseDpi;
            TSDpiHelper.ScaleDataGridView(AboutTable, new[] { 110 }, 28, dpiOverride: dpi);
        }
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                ApplyDpiScaling(e.DeviceDpiNew);
                About_Preloader();
                this.PerformLayout();
                this.Invalidate(true);
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "OnDpiChanged()"); }
            }
        }
        // ABOUT LOAD
        // ======================================================================================================
        private async void GlowAbout_Load(object sender, EventArgs e)
        {
            try
            {
                ApplyDpiScaling(this.DeviceDpi);
                LabelDeveloper.Text = Application.CompanyName;
                LabelSoftware.Text = Application.ProductName;
                LabelVersion.Text = TS_VersionEngine.TS_SoftwareVersion(1);
                LabelCopyright.Text = TS_SoftwareCopyrightDate.ts_scd_preloader;
                // GET PRELOAD SETTINGS
                About_Preloader();
                //
                await Task.Run(() => LoadLanguageConverterName());
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "GlowAbout_Load()"); }
            }
        }
        private void LoadLanguageConverterName()
        {
            foreach (var available_lang_file in AvailableLanguages)
            {
                try
                {
                    if (IsDisposed || !IsHandleCreated) return;
                    TSSettingsModule software_read_settings = new TSSettingsModule(available_lang_file);
                    string raw_name = software_read_settings.TSReadSettings("Main", "lang_name") ?? string.Empty;
                    string[] get_name = raw_name.Split('/');
                    string display_name = get_name.Length > 0 && !string.IsNullOrWhiteSpace(get_name[0]) ? get_name[0].Trim() : Path.GetFileNameWithoutExtension(available_lang_file);
                    string get_lang_translator = (software_read_settings.TSReadSettings("Main", "translator") ?? string.Empty).Trim();
                    if (string.IsNullOrEmpty(get_lang_translator)) get_lang_translator = "-";
                    AboutTable.BeginInvoke((Action)(() =>
                    {
                        try
                        {
                            if (IsDisposed || !IsHandleCreated) return;
                            AboutTable.Rows.Add(display_name, get_lang_translator);
                        }
                        catch { }
                    }));
                }
                catch { }
            }
            try
            {
                if (!IsDisposed && IsHandleCreated)
                    AboutTable.BeginInvoke((Action)(() => { try { AboutTable.ClearSelection(); } catch { } }));
            }
            catch { }
        }
        // DYNAMIC THEME VOID
        // ======================================================================================================
        public void About_Preloader()
        {
            try
            {
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                PanelTxt.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                //
                LabelDeveloper.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                LabelSoftware.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                LabelVersion.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor2");
                LabelCopyright.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor2");
                //
                foreach (Control ui_buttons in PanelTxt.Controls)
                {
                    if (ui_buttons is Button about_button)
                    {
                        about_button.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                        about_button.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                        about_button.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                        about_button.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                        about_button.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "AccentColorHover");
                    }
                }
                //
                TSImageRenderer(About_WebsiteBtn, GlowMain.theme == 1 ? Resources.ct_website_light : Resources.ct_website_dark, 18, ContentAlignment.MiddleRight);
                TSImageRenderer(About_GitHubBtn, GlowMain.theme == 1 ? Resources.ct_github_light : Resources.ct_github_dark, 18, ContentAlignment.MiddleRight);
                TSImageRenderer(About_DonateBtn, GlowMain.theme == 1 ? Resources.tm_donate_mc_light : Resources.tm_donate_mc_dark, 18, ContentAlignment.MiddleRight);
                //
                AboutTable.BackgroundColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                AboutTable.GridColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "SelectBoxBorderColor");
                AboutTable.DefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                AboutTable.DefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                AboutTable.AlternatingRowsDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                AboutTable.ColumnHeadersDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                AboutTable.ColumnHeadersDefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                AboutTable.ColumnHeadersDefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                AboutTable.DefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                AboutTable.DefaultCellStyle.SelectionForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                //
                // ======================================================================================================
                // TEXTS
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                Text = string.Format(software_lang.TSReadLangs("SoftwareAbout", "sa_title"), Application.ProductName);
                About_WebsiteBtn.Text = " " + software_lang.TSReadLangs("SoftwareAbout", "sa_website_link");
                About_GitHubBtn.Text = " " + software_lang.TSReadLangs("SoftwareAbout", "sa_github_link");
                About_DonateBtn.Text = " " + software_lang.TSReadLangs("SoftwareAbout", "sa_donate_link");
                //
                AboutTable.Columns[0].HeaderText = software_lang.TSReadLangs("SoftwareAbout", "sa_lang_name");
                AboutTable.Columns[1].HeaderText = software_lang.TSReadLangs("SoftwareAbout", "sa_lang_translator");
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "About_Preloader()"); }
            }
        }
        // DGV CLEAR SELECTION
        // ======================================================================================================
        private void AboutTable_SelectionChanged(object sender, EventArgs e) { AboutTable.ClearSelection(); }
        // WEBSITE LINK
        // ======================================================================================================
        private void About_WebsiteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(TS_LinkSystem.website_link) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "About_WebsiteBtn_Click()"); }
            }
        }
        // GITHUB LINK
        // ======================================================================================================
        private void About_GitHubBtn_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(TS_LinkSystem.github_link) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "About_GitHubBtn_Click()"); }
            }
        }
        // DONATE LINK
        // ======================================================================================================
        private void About_DonateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(TS_LinkSystem.ts_donate) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "About_DonateBtn_Click()"); }
            }
        }
    }
}
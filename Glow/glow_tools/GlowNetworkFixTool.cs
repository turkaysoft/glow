using Glow.Properties;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//
using static Glow.TSModules;

namespace Glow.glow_tools
{
    public partial class GlowNetworkFixTool : Form
    {
        public GlowNetworkFixTool() { InitializeComponent(); }
        private bool nftRunning = false;
        private bool nftPreviewShowing = false;
        private static readonly string[][] nftPlannedCommands = new string[][]{
            new string[]{ "netsh", "winsock reset" },
            new string[]{ "netsh", "int ip reset" },
            new string[]{ "ipconfig", "/release" },
            new string[]{ "ipconfig", "/renew" },
            new string[]{ "ipconfig", "/flushdns" }
        };
        // PRE-LOAD
        // ======================================================================================================
        public void GTool_NetworkFix_Preloader()
        {
            try
            {
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                //
                Panel_BG.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                //
                NFT_TitleLabel.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                NFT_TitleLabel.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                //
                NFT_ResultList.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                NFT_ResultList.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                NFT_ResultList.SelectedBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                NFT_ResultList.SelectedForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                //
                NFT_StartBtn.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                NFT_StartBtn.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                NFT_StartBtn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                NFT_StartBtn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                NFT_StartBtn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "AccentColorHover");
                //
                TSImageRenderer(NFT_StartBtn, GlowMain.theme == 1 ? Resources.ct_fix_light : Resources.ct_fix_dark, 18, ContentAlignment.MiddleRight);
                // TEXT
                // ----------------------
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                Text = string.Format(software_lang.TSReadLangs("NetworkFixTool", "nft_title"), Application.ProductName);
                //
                NFT_StartBtn.Text = " " + software_lang.TSReadLangs("NetworkFixTool", "nft_process_start_btn");
                ShowPreviewIfIdle();
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "GTool_NetworkFix_Preloader()"); }
            }
        }
        // IDLE PREVIEW (engine untouched, header from lang file)
        // ======================================================================================================
        private void ShowPreviewIfIdle()
        {
            try
            {
                if (nftRunning) return;
                TSGetLangs preview_lang = new TSGetLangs(GlowMain.lang_path);
                string preview_header = preview_lang.TSReadLangs("NetworkFixTool", "nft_planned_header");
                NFT_ResultList.ExecuteSafe(() =>
                {
                    if (nftRunning) return;
                    if (NFT_ResultList.Items.Count != 0 && !nftPreviewShowing) return;
                    NFT_ResultList.Items.Clear();
                    NFT_ResultList.Cursor = Cursors.Hand;
                    if (!string.IsNullOrWhiteSpace(preview_header)) NFT_ResultList.Items.Add(preview_header);
                    foreach (var cmd in nftPlannedCommands)
                    {
                        NFT_ResultList.Items.Add("- " + cmd[0] + " " + cmd[1]);
                    }
                    nftPreviewShowing = true;
                });
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "ShowPreviewIfIdle()"); }
            }
        }
        private void ScrollResultToBottom()
        {
            try
            {
                if (NFT_ResultList.Items.Count == 0) return;
                NFT_ResultList.TopIndex = NFT_ResultList.Items.Count - 1;
            }
            catch { }
        }
        // UI DPI
        // ======================================================================================================
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                GTool_NetworkFix_Preloader();
                this.PerformLayout();
                this.Invalidate(true);
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "OnDpiChanged()"); }
            }
        }
        // LOAD
        // ======================================================================================================
        private void GlowNetworkFixTool_Load(object sender, EventArgs e)
        {
            try
            {
                GTool_NetworkFix_Preloader();
                //
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                NFT_TitleLabel.Text = software_lang.TSReadLangs("NetworkFixTool", "nft_title_label_before_start");
                NFT_ResultList.DoubleClick -= NFT_ResultList_DoubleClick;
                NFT_ResultList.DoubleClick += NFT_ResultList_DoubleClick;
                ShowPreviewIfIdle();
                this.FormClosing += new FormClosingEventHandler(GlowNetworkFixTool_FormClosing);
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "GlowNetworkFixTool_Load()"); }
            }
        }
        private void GlowNetworkFixTool_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (nftRunning)
            {
                e.Cancel = true;
            }
        }
        // RESULT LIST SELECTION (allow select + double-click copy, engine untouched)
        // ======================================================================================================
        private void NFT_ResultList_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Intentionally empty: keep native ListBox selection so results stay selectable.
        }
        private void NFT_ResultList_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (nftRunning) return;
                if (NFT_ResultList.SelectedItem == null) return;
                string text = Convert.ToString(NFT_ResultList.SelectedItem);
                if (string.IsNullOrWhiteSpace(text)) return;
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                Clipboard.SetText(text);
                TS_MessageBoxEngine.TS_MessageBox(this, 1, string.Format(software_lang.TSReadLangs("ContentCrossFeature", "ccf_copy_message"), text));
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "NFT_ResultList_DoubleClick()"); }
            }
        }
        // NETWORK FIX ENGINE STARTER BTN
        // ======================================================================================================
        private async void NFT_StartBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (nftRunning) return;
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                DialogResult start_engine_query = TS_MessageBoxEngine.TS_MessageBox(this, 6, string.Format(software_lang.TSReadLangs("NetworkFixTool", "nft_process_start_query"), "\n"));
                if (start_engine_query == DialogResult.Yes)
                {
                    NFT_TitleLabel.Text = software_lang.TSReadLangs("NetworkFixTool", "nft_title_label_in_process");
                    await Start_network_fix_engine_async();
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "NFT_StartBtn_Click()"); }
            }
        }
        // NETWORK FIX ENGINE STARTER
        // ======================================================================================================
        private async Task Start_network_fix_engine_async()
        {
            nftRunning = true;
            nftPreviewShowing = false;
            try
            {
                NFT_ResultList.Items.Clear();
                NFT_StartBtn.Enabled = false;
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                NFT_TitleLabel.Text = software_lang.TSReadLangs("NetworkFixTool", "nft_title_label_in_process");
                var results = new[] {
                    await Ts_RunNetworkFixCommandAsync("netsh", "winsock reset"),
                    await Ts_RunNetworkFixCommandAsync("netsh", "int ip reset"),
                    await Ts_RunNetworkFixCommandAsync("ipconfig", "/release"),
                    await Ts_RunNetworkFixCommandAsync("ipconfig", "/renew"),
                    await Ts_RunNetworkFixCommandAsync("ipconfig", "/flushdns")
                };
                if (this.IsDisposed || !this.IsHandleCreated) return;
                int successCount = Array.FindAll(results, result => result).Length;
                if (successCount != results.Length)
                {
                    string incomplete = string.Format(software_lang.TSReadLangs("NetworkFixTool", "nft_result_incomplete"), successCount, results.Length);
                    NFT_TitleLabel.Text = incomplete;
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, incomplete);
                    return;
                }
                NFT_TitleLabel.Text = software_lang.TSReadLangs("NetworkFixTool", "nft_title_label_after_end");
                DialogResult end_engine_query = TS_MessageBoxEngine.TS_MessageBox(this, 6, string.Format(software_lang.TSReadLangs("NetworkFixTool", "nft_process_after_query"), "\n\n", "\n\n", "\n\n"));
                if (end_engine_query == DialogResult.Yes)
                {
                    try
                    {
                        ProcessStartInfo pc_restart_query = new ProcessStartInfo
                        {
                            FileName = GlowSafeIO.SystemExe("shutdown"),
                            Arguments = "/r /t 0",
                            CreateNoWindow = true,
                            UseShellExecute = false,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true
                        };
                        using (Process pc_restart_starter = Process.Start(pc_restart_query))
                        {
                            if (pc_restart_starter != null)
                            {
                                bool exited = await Task.Run(() => GlowSafeIO.WaitForExit(pc_restart_starter, 30000));
                                if (!exited || pc_restart_starter.ExitCode != 0) throw new InvalidOperationException();
                            }
                        }
                    }
                    catch (Exception)
                    {
                        if (this.IsDisposed || !this.IsHandleCreated) return;
                        TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("NetworkFixTool", "nft_process_after_restart_info"), "\n"));
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "Start_network_fix_engine_async()"); }
            }
            finally
            {
                nftRunning = false;
                try
                {
                    if (!this.IsDisposed && this.IsHandleCreated)
                    {
                        NFT_StartBtn.Enabled = true;
                    }
                }
                catch { }
            }
        }
        // NETWORK FIX ENGINE
        // ======================================================================================================
        private async Task<bool> Ts_RunNetworkFixCommandAsync(string get_command, string get_arguments)
        {
            string currentLangPath = GlowMain.lang_path;
            Encoding oemEncoding;
            try { oemEncoding = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage); }
            catch { oemEncoding = Encoding.Default; }
            int exitCode = -1;
            string stdoutText = string.Empty;
            string stderrText = string.Empty;
            bool startFailed = false;
            string startError = string.Empty;
            try
            {
                await Task.Run(() =>
                {
                    ProcessStartInfo start_network_fix_process = new ProcessStartInfo
                    {
                        FileName = GlowSafeIO.SystemExe(get_command),
                        Arguments = get_arguments,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        StandardOutputEncoding = oemEncoding,
                        StandardErrorEncoding = oemEncoding,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };
                    using (Process network_fix_runner = Process.Start(start_network_fix_process))
                    {
                        if (network_fix_runner == null)
                        {
                            startFailed = true;
                            return;
                        }
                        Task<string> stdoutTask = Task.Run(() => GlowSafeIO.ReadBounded(network_fix_runner.StandardOutput));
                        Task<string> stderrTask = Task.Run(() => GlowSafeIO.ReadBounded(network_fix_runner.StandardError));
                        bool exited = GlowSafeIO.WaitForExit(network_fix_runner, 60000);
                        bool drained = false;
                        try { drained = Task.WaitAll(new Task[] { stdoutTask, stderrTask }, 5000); } catch { }
                        if (exited && drained && stdoutTask.Status == TaskStatus.RanToCompletion && stderrTask.Status == TaskStatus.RanToCompletion)
                        {
                            stdoutText = stdoutTask.Result; stderrText = stderrTask.Result; exitCode = network_fix_runner.ExitCode;
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                startFailed = true;
                startError = ex.Message.Trim();
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "Ts_RunNetworkFixCommandAsync()"); }
            }
            try
            {
                if (this.IsDisposed || !this.IsHandleCreated) return false;
                TSGetLangs software_lang = new TSGetLangs(currentLangPath);
                string displayErr;
                if (startFailed)
                {
                    displayErr = !string.IsNullOrWhiteSpace(startError) ? ToSingleLine(startError) : string.Format(software_lang.TSReadLangs("NetworkFixTool", "nft_exit_code"), exitCode);
                    this.BeginInvoke(new Action(() =>
                    {
                        if (this.IsDisposed || !this.IsHandleCreated) return;
                        NFT_ResultList.Items.Add(string.Format(software_lang.TSReadLangs("NetworkFixTool", "nft_process_code_transfer_error"), get_command, get_arguments, displayErr));
                        ScrollResultToBottom();
                    }));
                    return false;
                }
                if (exitCode == 0)
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        if (this.IsDisposed || !this.IsHandleCreated) return;
                        NFT_ResultList.Items.Add(string.Format(software_lang.TSReadLangs("NetworkFixTool", "nft_process_code_transfer"), get_command, get_arguments));
                        ScrollResultToBottom();
                    }));
                }
                else
                {
                    string raw = !string.IsNullOrWhiteSpace(stderrText) ? stderrText : (!string.IsNullOrWhiteSpace(stdoutText) ? stdoutText : string.Format(software_lang.TSReadLangs("NetworkFixTool", "nft_exit_code"), exitCode));
                    displayErr = ToSingleLine(raw);
                    this.BeginInvoke(new Action(() =>
                    {
                        if (this.IsDisposed || !this.IsHandleCreated) return;
                        NFT_ResultList.Items.Add(string.Format(software_lang.TSReadLangs("NetworkFixTool", "nft_process_code_transfer_error"), get_command, get_arguments, displayErr));
                        ScrollResultToBottom();
                    }));
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "Ts_RunNetworkFixCommandAsync() UI"); }
            }
            return !startFailed && exitCode == 0;
        }
        private static string ToSingleLine(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            string[] lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            string first = lines.Length > 0 ? lines[0].Trim() : text.Trim();
            const int maxLen = 300;
            if (first.Length <= maxLen) return first;
            return first.Substring(0, maxLen) + "...";
        }
    }
}
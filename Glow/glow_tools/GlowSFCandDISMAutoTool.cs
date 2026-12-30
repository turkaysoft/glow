using Glow.Properties;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
//
using static Glow.TSModules;

namespace Glow.glow_tools
{
    public partial class GlowSFCandDISMAutoTool : Form
    {
        // FIELDS
        // ======================================================================================================
        private Stopwatch sadtStopwatch;
        private Timer sadtUiTimer;
        private bool processStatus = true;
        private string titleMessage;
        private string processStatusMessage;
        private const int SadtLongRunWarningMs = 90 * 60 * 1000; // 90 min (sfc/DISM can legitimately take 15-30+ min)
        private static readonly Regex sadtProgressRegex = new Regex(@"(\d{1,3}(?:\.\d{1,2})?)%", RegexOptions.Compiled);
        private static readonly Regex sadtNonRepairableRegex = new Regex(@"non[\s\-]?repairable|not repairable|cannot be repaired|cannot repair", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex sadtSfcRepairedRegex = new Regex(
            @"successfully repaired|ba[şs]ar[ıi]yla onard[ıi]|erfolgreich repariert|les a r[ée]par[ée]s|repar[óo] correctamente|reparados correctamente|ripristinati|reparou com [êe]xito|com [êe]xito|succesvol hersteld|met succes hersteld|pomy[śs]lnie.*naprawi|naprawiono|успешно.*восстанови|восстановлены|تم إصلاحها بنجاح|بنجاح.*إصلاح|成功修复|成功修復|正常に修復|성공적으로 복구|सफलतापूर्वक.*मरम्मत",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex sadtSfcFailedRegex = new Regex(
            @"unable to fix|unable to repair|but was unable|could not perform|could not repair|"
            + @"onaramad[ıi]|onar[ıi]lamad[ıi]|ger[çc]ekle[şs]tiremedi|"
            + @"konnte.*nicht reparieren|konnte.*nicht ausf[üu]hren|"
            + @"n'a pas pu.*r[ée]parer|n'a pas pu effectuer|impossible d'effectuer|"
            + @"no pudo reparar|no pudo realizar|no se pudo realizar|"
            + @"non [èe] stato possibile|impossibile eseguire|"
            + @"n[ãa]o foi poss[íi]vel|n[ãa]o p[ôo]de executar|mas n[ãa]o foi poss[íi]vel|"
            + @"kon.*niet herstellen|kon de aangevraagde bewerking niet uitvoeren|"
            + @"nie mog[łl]a naprawi[ćc]|nie mo[żz]na by[łl]o wykona[ćc]|nie mog[łl]a wykona[ćc]|"
            + @"не смогла исправить|не удалось выполнить|не удалось исправить|"
            + @"تعذر.*إصلاح|تعذر.*تنفيذ|"
            + @"无法修复|无法执行|無法修復|無法執行|"
            + @"修復できませんでした|実行できませんでした|"
            + @"수정하지 못했습니다|수행할 수 없습니다|복구하지 못했습니다|"
            + @"असमर्थ|नहीं कर सका|ठीक करने में असमर्थ",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex sadtRestoreFailedRegex = new Regex(@"restore.*failed|the repair content could not be found|source files could not be found|error:\s*(?:0x[0-9a-f]+|\d+)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex sadtSfcCleanRegex = new Regex(@"did not find any integrity violations|no integrity violations|bütünlük ihlali bulamadı|bütünlük ihlali bulunamadı|keine Integritätsverletzungen|n.a trouvé aucune violation d.intégrité|no encontró ninguna infracción de integridad|nessuna violazione di integrità|não encontrou nenhuma violação de integridade|geen integriteitsschendingen|nie znalazł naruszeń integralności|не обнаружила нарушений целостности|未找到任何完整性冲突|找不到任何完整性違規|整合性違反を検出しませんでした|무결성 위반을 발견하지 못했습니다", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private sealed class SadtCommand
        {
            public readonly string FileName;
            public readonly string Arguments;
            public readonly string Display;
            public SadtCommand(string fileName, string args, string display) { FileName = fileName; Arguments = args; Display = display; }
        }
        public GlowSFCandDISMAutoTool() { InitializeComponent(); }
        // DYNAMIC THEME VOID
        // ======================================================================================================
        public void GTool_SADT_Preloader()
        {
            try
            {
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                Back_Panel.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                SADT_L1.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                SADT_L2.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                SADT_L3.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                SADT_L4.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                SADT_StartBtn.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                SADT_StartBtn.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                SADT_StartBtn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                SADT_StartBtn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                SADT_StartBtn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "AccentColorHover");
                //
                TSImageRenderer(SADT_StartBtn, GlowMain.theme == 1 ? Resources.ct_fix_light : Resources.ct_fix_dark, 18, ContentAlignment.MiddleRight);
                // TEXT
                // ----------------------
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                TSSettingsModule software_read_settings = new TSSettingsModule(ts_sf);
                //
                titleMessage = string.Format(software_lang.TSReadLangs("DISMandSFCTool", "sadt_title"), Application.ProductName);
                Text = titleMessage;
                //
                SADT_L1.Text = software_lang.TSReadLangs("DISMandSFCTool", "sadt_sub_title");
                if (!GlowMain.SFCandDISMprocessStatus)
                {
                    SADT_L2.Text = software_lang.TSReadLangs("DISMandSFCTool", "sadt_description");
                }
                SADT_L3.Text = software_lang.TSReadLangs("DISMandSFCTool", "sadt_last_repair_time");
                //
                string lastFixDate = software_read_settings.TSReadSettings(ts_settings_container, "SADTime");
                SADT_L4.Text = !string.IsNullOrWhiteSpace(lastFixDate) ? lastFixDate : software_lang.TSReadLangs("DISMandSFCTool", "sadt_not_start");
                SADT_StartBtn.Text = " " + software_lang.TSReadLangs("DISMandSFCTool", "sadt_start_engine");
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "GTool_SADT_Preloader()"); }
            }
        }
        // UI DPI
        // ======================================================================================================
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                GTool_SADT_Preloader();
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
        private void GlowSFCandDISMAutoTool_Load(object sender, EventArgs e)
        {
            try
            {
                GTool_SADT_Preloader();
                sadtStopwatch = new Stopwatch();
                sadtUiTimer = new Timer
                {
                    Interval = 500
                };
                sadtUiTimer.Tick += (s, ev) =>
                {
                    if (!sadtStopwatch.IsRunning) return;
                    var eTime = sadtStopwatch.Elapsed;
                    this.Text = titleMessage + $" - {eTime:hh\\:mm\\:ss}";
                    int msToNextSecond = 1000 - eTime.Milliseconds;
                    sadtUiTimer.Interval = Math.Max(50, msToNextSecond);
                };
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "GlowSFCandDISMAutoTool_Load()"); }
            }
        }
        // SFC AND DISM AUTO TOOL START ENGINE BTN
        // ======================================================================================================
        private void SADT_StartBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (GlowMain.SFCandDISMprocessStatus)
                {
                    return;
                }
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                DialogResult sadt_start_check = TS_MessageBoxEngine.TS_MessageBox(this, 5, string.Format(software_lang.TSReadLangs("DISMandSFCTool", "sadt_engine_start_notification"), "\n\n"));
                if (sadt_start_check == DialogResult.Yes)
                {
                    SADT_StartBtn.Enabled = false;
                    GlowMain.SFCandDISMprocessStatus = true;
                    _ = Task.Run(SadtEngine);
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "SADT_StartBtn_Click()"); }
            }
        }
        // SYSTEM32 EXE RESOLVER (avoids PATH dependency)
        // ======================================================================================================
        private static readonly Regex sadtRestoreSuccessRegex = new Regex(@"(?:^|\r?\n)\s*(?:The restore operation completed successfully|The operation completed successfully)\.?\s*(?:$|\r?\n)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static SadtCommand[] CreateSadtPlan()
        {
            return new[] {
                new SadtCommand("dism", "/Online /Cleanup-Image /RestoreHealth /English /NoRestart", "DISM /Online /Cleanup-Image /RestoreHealth /English /NoRestart"),
                new SadtCommand("sfc", "/scannow", "sfc /scannow")
            };
        }
        // 0 failure, 1 completed, 2 confirmed SFC repair, 3 restart, 4 unrecognized output.
        private static int ClassifySadtResult(bool dism, int exitCode, string output)
        {
            output = output ?? string.Empty;
            if (dism ? sadtNonRepairableRegex.IsMatch(output) || sadtRestoreFailedRegex.IsMatch(output) : sadtSfcFailedRegex.IsMatch(output)) return 0;
            if (exitCode == 3010 || exitCode == 1641) return 3;
            if (exitCode != 0) return 0;
            if (dism) return sadtRestoreSuccessRegex.IsMatch(output) ? 1 : 4;
            bool repaired = sadtSfcRepairedRegex.IsMatch(output), clean = sadtSfcCleanRegex.IsMatch(output);
            return repaired == clean ? 4 : repaired ? 2 : 1;
        }

        // SFC AND DISM AUTO TOOL ENGINE
        // ======================================================================================================
        private void SadtEngine()
        {
            processStatus = true;
            processStatusMessage = string.Empty;
            //
            var repairedCommands = new List<string>();
            bool restartRequired = false;
            //
            try
            {
                sadtStopwatch?.Restart();
            }
            catch { }
            try
            {
                if (sadtUiTimer != null) BeginInvoke(new Action(() => { try { sadtUiTimer.Start(); } catch { } }));
            }
            catch { }
            //
            TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
            string process_message = software_lang.TSReadLangs("DISMandSFCTool", "sadt_current_running_pro");
            //
            try
            {
                GlowMain.SFCandDISMprocessStatus = true;
                UpdateSafeEnabled(SADT_StartBtn, false);
                foreach (var cmd in CreateSadtPlan())
                {
                    UpdateSafeText(SADT_L2, string.Format(software_lang.TSReadLangs("DISMandSFCTool", "sadt_current_running"), cmd.Display, "\n\n"));
                    bool isDism = cmd.FileName.Equals("dism", StringComparison.OrdinalIgnoreCase);
                    Encoding encoding = isDism ? GetSadtOutputEncoding() : Encoding.Unicode;
                    int exitCode = RunSadtProcess(cmd.FileName, cmd.Arguments, encoding, cmd.Display, process_message, out string combinedOutput);
                    int result = ClassifySadtResult(isDism, exitCode, combinedOutput);
                    if (result == 3)
                    {
                        restartRequired = true;
                        processStatus = false;
                        break;
                    }
                    if (result == 0 || result == 4)
                    {
                        processStatus = false;
                        processStatusMessage = (result == 4
                            ? string.Format(software_lang.TSReadLangs("DISMandSFCTool", "sadt_process_read_failed"), cmd.Display)
                            : "[" + string.Format(software_lang.TSReadLangs("DISMandSFCTool", "sadt_exit_code"), exitCode) + "]")
                            + "\n\n" + TruncateSadtOutput(combinedOutput);
                        break;
                    }
                    if (result == 2) repairedCommands.Add(cmd.Display);
                }
                //
                if (processStatus)
                {
                    string current_time = DateTime.Now.ToString("dd.MM.yyyy - HH:mm:ss");
                    UpdateSafeText(SADT_L4, current_time);
                    try { new TSSettingsModule(ts_sf).TSWriteSettings(ts_settings_container, "SADTime", current_time); }
                    catch (Exception settingEx) { if (GlowMain.debug_status) { TSErrorLog.LogException(settingEx, "SadtEngine() Settings Save"); } }
                }
            }
            catch (Exception ex)
            {
                processStatus = false;
                processStatusMessage = TruncateSadtOutput(ex.Message.Trim());
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "SadtEngine()"); }
            }
            finally
            {
                try { sadtStopwatch?.Stop(); } catch { }
                try { if (sadtUiTimer != null) BeginInvoke(new Action(() => { try { sadtUiTimer.Stop(); } catch { } })); } catch { }
                GlowMain.SFCandDISMprocessStatus = false;
                //
                UpdateSafeEnabled(SADT_StartBtn, true);
                UpdateSafeText(this, titleMessage);
                UpdateSafeText(SADT_L2, software_lang.TSReadLangs("DISMandSFCTool", "sadt_description"));
                //
                TimeSpan totalTime = TimeSpan.Zero;
                try { if (sadtStopwatch != null) totalTime = sadtStopwatch.Elapsed; } catch { }
                string timeStr = string.Format("{0:hh\\:mm\\:ss}", totalTime);
                //
                if (processStatus)
                {
                    string finalMsg = string.Empty;
                    if (repairedCommands.Count > 0)
                    {
                        finalMsg = string.Format(software_lang.TSReadLangs("DISMandSFCTool", "sadt_process_success"), "\n\n", timeStr);
                        finalMsg += "\n\n" + software_lang.TSReadLangs("DISMandSFCTool", "sadt_repair_codes") + "\n\n";
                        foreach (var cmd in repairedCommands)
                        {
                            finalMsg += "- " + cmd + "\n";
                        }
                    }
                    else
                    {
                        finalMsg = string.Format(software_lang.TSReadLangs("DISMandSFCTool", "sadt_process_success"), "\n\n", timeStr) + "\n\n" + software_lang.TSReadLangs("DISMandSFCTool", "sadt_no_repair_needed");
                    }
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, finalMsg);
                }
                else if (restartRequired)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("DISMandSFCTool", "sadt_restart_required") + "\n\n" + string.Format(software_lang.TSReadLangs("DISMandSFCTool", "sadt_total_time"), timeStr));
                }
                else
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("DISMandSFCTool", "sadt_process_failed"), "\n\n", processStatusMessage, "\n\n", timeStr));
                }
            }
        }
        private static string TruncateSadtOutput(string output)
        {
            if (string.IsNullOrEmpty(output)) return string.Empty;
            const int maxLen = 4000;
            string trimmed = output.Trim();
            if (trimmed.Length <= maxLen) return trimmed;
            return "[...]\n" + trimmed.Substring(trimmed.Length - maxLen);
        }
        private static Encoding GetSadtOutputEncoding()
        {
            try
            {
                Encoding consoleEnc = Console.OutputEncoding;
                if (consoleEnc != null) return consoleEnc;
            }
            catch { }
            try
            {
                return Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage);
            }
            catch { }
            return Encoding.UTF8;
        }
        private int RunSadtProcess(string fileName, string arguments, Encoding encoding, string displayCmd, string progressFormat, out string combinedOutput)
        {
            combinedOutput = string.Empty;
            using (var processRepair = new Process())
            {
                processRepair.StartInfo = new ProcessStartInfo
                {
                    FileName = GlowSafeIO.SystemExe(fileName),
                    Arguments = arguments,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardOutputEncoding = encoding,
                    StandardErrorEncoding = encoding,
                    CreateNoWindow = true
                };
                if (!processRepair.Start()) return -1;
                var window = new StringBuilder(640);
                long lastUiTicks = 0;
                int lastPercent = -1;
                var stdout = Task.Run(() => GlowSafeIO.ReadBounded(processRepair.StandardOutput, chunk =>
                {
                    window.Append(chunk);
                    if (window.Length > 600) window.Remove(0, window.Length - 600);
                    long now = DateTime.UtcNow.Ticks;
                    if (now - lastUiTicks < TimeSpan.TicksPerMillisecond * 500) return;
                    var matches = sadtProgressRegex.Matches(window.ToString());
                    if (matches.Count == 0) return;
                    string value = matches[matches.Count - 1].Groups[1].Value;
                    if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed)) return;
                    int pct = (int)parsed;
                    if (pct == lastPercent || pct < 0 || pct > 100) return;
                    lastPercent = pct; lastUiTicks = now;
                    try { UpdateSafeText(SADT_L2, string.Format(progressFormat, displayCmd, "\n\n", "\n", value + "%")); } catch { }
                }));
                var stderr = Task.Run(() => GlowSafeIO.ReadBounded(processRepair.StandardError));
                bool exited = processRepair.WaitForExit(SadtLongRunWarningMs);
                if (!exited)
                {
                    UpdateSafeText(SADT_L2, new TSGetLangs(GlowMain.lang_path).TSReadLangs("DISMandSFCTool", "sadt_long_running"));
                    // Servicing can legitimately take longer; do not kill it mid-transaction.
                    processRepair.WaitForExit();
                    exited = true;
                }
                bool drained = false;
                try { drained = Task.WaitAll(new Task[] { stdout, stderr }, 5000); } catch { }
                if (!exited || !drained || stdout.Status != TaskStatus.RanToCompletion || stderr.Status != TaskStatus.RanToCompletion) return -1;
                combinedOutput = (stdout.Result + "\n" + stderr.Result).Trim();
                return processRepair.ExitCode;
            }
        }
        // SAFE TEXT UI THREAD
        // ======================================================================================================
        private void UpdateSafeText(Form renderForm, string renderMessage)
        {
            if (renderForm.InvokeRequired)
            {
                renderForm.BeginInvoke(new Action(() => renderForm.Text = renderMessage));
            }
            else
            {
                renderForm.Text = renderMessage;
            }
        }
        private void UpdateSafeText(Label renderLabel, string renderMessage)
        {
            if (renderLabel.InvokeRequired)
            {
                renderLabel.BeginInvoke(new Action(() => renderLabel.Text = renderMessage));
            }
            else
            {
                renderLabel.Text = renderMessage;
            }
        }
        private void UpdateSafeEnabled(Button renderBtn, bool renderMode)
        {
            if (renderBtn.InvokeRequired)
            {
                renderBtn.BeginInvoke(new Action(() => renderBtn.Enabled = renderMode));
            }
            else
            {
                renderBtn.Enabled = renderMode;
            }
        }
        // CLOSE CHECK STATUS
        // ======================================================================================================
        private void GlowSFCandDISMAutoTool_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (GlowMain.SFCandDISMprocessStatus)
            {
                e.Cancel = true;
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("GToolsMessage", "gtm_dism_and_sfc_prs_msg"));
            }
            else
            {
                try { if (sadtUiTimer != null) { sadtUiTimer.Stop(); sadtUiTimer.Dispose(); sadtUiTimer = null; } } catch { }
            }
        }
    }
}
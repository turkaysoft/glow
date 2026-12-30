using Glow.Properties;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
//
using static Glow.TSModules;

namespace Glow.glow_tools
{
    public partial class GlowBenchMemoryTool : Form
    {
        // VARIABLES
        // ======================================================================================================
        private long RAMBench_TargetMemoryUsage, RAMBench_totalAllocated = 0;
        private const long RAMBench_ReserveBytes = 1024L * 1024L * 1024L;
        private const int RAMBench_AllocationSize = 100 * 1024 * 1024, RAMBench_SleepTime = 150; // 1 = 100 MB | 2 = 0.15 seconds
        private readonly List<byte[]> RAMBench_allocations = new List<byte[]>();
        private readonly object RAMBench_lock = new object();
        private CancellationTokenSource RAMBench_cancellationTokenSource;
        private bool RAMBench_dynamicMemoryUsage = true, RAMBench_stopMode = false, RAMBench_sessionActive = false;
        public GlowBenchMemoryTool()
        {
            InitializeComponent();
            //
            Bench_TLP.Columns.Add("RAMPref", "Pref");
            Bench_TLP.Columns.Add("RAMValue", "Value");
            //
            Bench_TLP.Rows.Add("RAMSpec1", "RAMVal1");
            Bench_TLP.Rows.Add("RAMSpec2", "RAMVal2");
            Bench_TLP.Rows.Add("RAMSpec3", "RAMVal3");
            Bench_TLP.Rows.Add("RAMSpec4", "RAMVal4");
            ApplyDpiScaling(this.DeviceDpi);
            //
            Bench_TLP.ColumnHeadersVisible = false;
            Bench_TLP.AllowUserToResizeColumns = false;
            typeof(DataGridView).InvokeMember("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty, null, Bench_TLP, new object[] { true });
        }
        // UI DPI (shared standard: TSDpiHelper)
        // ======================================================================================================
        private void ApplyDpiScaling(int dpi)
        {
            if (IsDisposed || Disposing) return;
            if (dpi <= 0) dpi = TSDpiHelper.BaseDpi;
            TSDpiHelper.ScaleDataGridView(Bench_TLP, null, 32, dpiOverride: dpi);
        }
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                ApplyDpiScaling(e.DeviceDpiNew);
                GTool_BenchRAM_Preloader();
                this.PerformLayout();
                this.Invalidate(true);
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "OnDpiChanged()"); }
            }
        }
        // PRE-LOAD
        // ======================================================================================================
        public void GTool_BenchRAM_Preloader()
        {
            try
            {
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                //
                Bench_MStart.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                Bench_MStart.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                Bench_MStart.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                Bench_MStart.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                Bench_MStart.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "AccentColorHover");
                Bench_MStop.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                Bench_MStop.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                Bench_MStop.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                Bench_MStop.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                Bench_MStop.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "AccentColorHover");
                //
                Bench_TLP.BackgroundColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                Bench_TLP.GridColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "SelectBoxBorderColor");
                Bench_TLP.DefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                Bench_TLP.DefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                Bench_TLP.AlternatingRowsDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                Bench_TLP.ColumnHeadersDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                Bench_TLP.ColumnHeadersDefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                Bench_TLP.ColumnHeadersDefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                Bench_TLP.DefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                Bench_TLP.DefaultCellStyle.SelectionForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                Bench_TLP.ReadOnly = true;
                //
                TSImageRenderer(Bench_MStart, GlowMain.theme == 1 ? Resources.ct_test_start_light : Resources.ct_test_start_dark, 18, ContentAlignment.MiddleRight);
                TSImageRenderer(Bench_MStop, GlowMain.theme == 1 ? Resources.ct_test_stop_light : Resources.ct_test_stop_dark, 18, ContentAlignment.MiddleRight);
                // TEXT
                // ----------------------
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                Text = string.Format(software_lang.TSReadLangs("BenchRAM", "br_title"), Application.ProductName);
                //
                Bench_TLP.Rows[0].Cells[0].Value = software_lang.TSReadLangs("BenchRAM", "br_ram_total");
                Bench_TLP.Rows[1].Cells[0].Value = software_lang.TSReadLangs("BenchRAM", "br_ram_used");
                Bench_TLP.Rows[2].Cells[0].Value = software_lang.TSReadLangs("BenchRAM", "br_ram_empty");
                Bench_TLP.Rows[3].Cells[0].Value = software_lang.TSReadLangs("BenchRAM", "br_ram_allocated");
                //
                Bench_MStart.Text = " " + software_lang.TSReadLangs("BenchRAM", "br_start");
                Bench_MStop.Text = " " + software_lang.TSReadLangs("BenchRAM", "br_stop");
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "GTool_BenchRAM_Preloader()"); }
            }
        }
        private void Bench_TLP_SelectionChanged(object sender, EventArgs e)
        {
            Bench_TLP.ClearSelection();
        }
        // MAIN LOAD
        // ======================================================================================================
        private void GlowBenchMemoryTool_Load(object sender, EventArgs e)
        {
            try
            {
                ApplyDpiScaling(this.DeviceDpi);
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                Bench_TLP.Rows[3].Cells[1].Value = software_lang.TSReadLangs("BenchRAM", "br_await_start");
                //
                GTool_BenchRAM_Preloader();
                //
                Task.Run(() => Dynamic_ram_status());
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "Bench_ram_settings()"); }
            }
        }
        // DYNAMIC RAM STATUS
        // ======================================================================================================

        private async Task Dynamic_ram_status()
        {
            while (RAMBench_dynamicMemoryUsage && !IsDisposed)
            {
                try
                {
                    var data = GlowSystemNative.ReadTelemetry();
                    string unknown = new TSGetLangs(GlowMain.lang_path).TSReadLangs("Os_Content", "os_c_unknown");
                    Bench_TLP.ExecuteSafe(() =>
                    {
                        if (IsDisposed || !IsHandleCreated) return;
                        Bench_TLP.Rows[0].Cells[1].Value = data == null ? unknown : TS_FormatSize(data.TotalPhysical);
                        Bench_TLP.Rows[1].Cells[1].Value = data == null ? unknown :
                            string.Format("{0} - {1:0.00}%", TS_FormatSize(data.TotalPhysical - data.FreePhysical),
                                (double)(data.TotalPhysical - data.FreePhysical) * 100.0 / data.TotalPhysical);
                        Bench_TLP.Rows[2].Cells[1].Value = data == null ? unknown : TS_FormatSize(data.FreePhysical);
                        Bench_TLP.ClearSelection();
                    });
                }
                catch (Exception ex) { if (GlowMain.debug_status) TSErrorLog.LogException(ex, "Dynamic_ram_status()"); }
                await Task.Delay(1000);
            }
        }
        // TIMER
        // ======================================================================================================
        private async Task BenchTimer()
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            //
            TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
            string titleFormat = software_lang.TSReadLangs("BenchRAM", "br_title");
            string elapsedTimeFormat = software_lang.TSReadLangs("BenchRAM", "br_elapsed_time");
            try
            {
                while (GlowMain.RAMbenchMode)
                {
                    //
                    TimeSpan elapsed = stopwatch.Elapsed;
                    int fh_second = (int)elapsed.TotalSeconds % 60;
                    int fh_minute = (int)(elapsed.TotalMinutes % 60);
                    int fh_hour = (int)(elapsed.TotalHours);
                    //
                    if (InvokeRequired)
                    {
                        BeginInvoke(new Action(() =>
                        {
                            if (IsDisposed || !IsHandleCreated)
                                return;
                            Text = string.Format(titleFormat, Application.ProductName) + " | " + elapsedTimeFormat + " " + string.Format("{0:D2}:{1:D2}:{2:D2}", fh_hour, fh_minute, fh_second);
                        }));
                    }
                    else
                    {
                        if (IsDisposed || !IsHandleCreated)
                            return;
                        Text = string.Format(titleFormat, Application.ProductName) + " | " + elapsedTimeFormat + " " + string.Format("{0:D2}:{1:D2}:{2:D2}", fh_hour, fh_minute, fh_second);
                    }
                    //
                    await Task.Delay(1000);
                }
                try
                {
                    TSGetLangs software_lang_end = new TSGetLangs(GlowMain.lang_path);
                    string titleFormatEnd = software_lang_end.TSReadLangs("BenchRAM", "br_title");
                    if (IsDisposed || !IsHandleCreated)
                        return;
                    if (InvokeRequired)
                    {
                        BeginInvoke(new Action(() =>
                        {
                            if (IsDisposed || !IsHandleCreated)
                                return;
                            Text = string.Format(titleFormatEnd, Application.ProductName);
                        }));
                    }
                    else
                    {
                        Text = string.Format(titleFormatEnd, Application.ProductName);
                    }
                }
                catch (Exception ex)
                {
                    if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "BenchTimer() - Text Render"); }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "BenchTimer()"); }
            }
        }
        // START ENGINE
        // ======================================================================================================
        private async void Bench_MStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (RAMBench_sessionActive || GlowMain.RAMbenchMode) return;
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                DialogResult warning_test = TS_MessageBoxEngine.TS_MessageBox(this, 6, string.Format(software_lang.TSReadLangs("BenchRAM", "br_warning"), "\n\n", "\n"));
                if (warning_test == DialogResult.Yes)
                {
                    try { RAMBench_cancellationTokenSource?.Dispose(); } catch { }
                    RAMBench_cancellationTokenSource = new CancellationTokenSource();
                    //
                    RAMBench_totalAllocated = 0;
                    RAMBench_stopMode = false;
                    lock (RAMBench_lock) { RAMBench_allocations.Clear(); }
                    //
                    var telemetry = GlowSystemNative.ReadTelemetry();
                    ulong available = telemetry == null ? 0 : Math.Min(telemetry.FreePhysical, telemetry.FreeVirtual);
                    long usableRam = (long)Math.Min(available, (ulong)long.MaxValue);
                    RAMBench_TargetMemoryUsage = Math.Max(0, usableRam - RAMBench_ReserveBytes);
                    //
                    Bench_MStart.Enabled = false;
                    Bench_MStop.Enabled = true;
                    RAMBench_sessionActive = true; GlowMain.RAMbenchMode = true;
                    //
                    var timer = Task.Run(() => BenchTimer());
                    var token = RAMBench_cancellationTokenSource.Token;
                    try { await Task.Run(() => RAMBenchmarkEngine(token)); }
                    finally
                    {
                        GlowMain.RAMbenchMode = false;
                        try { await timer; } catch { }
                        RAMBench_sessionActive = false;
                        if (!IsDisposed) { Bench_MStart.Enabled = true; Bench_MStop.Enabled = false; }
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "Bench_MStart_Click()"); }
            }
        }
        // STOP ENGINE
        // ======================================================================================================
        private void Bench_MStop_Click(object sender, EventArgs e)
        {
            try
            {
                RAMBenchStop();
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "Bench_MStop_Click()"); }
            }
        }
        private void RAMBenchStop()
        {
            if (!RAMBench_sessionActive) return;
            RAMBench_stopMode = true;
            try { RAMBench_cancellationTokenSource?.Cancel(); } catch { }
            Bench_MStop.Enabled = false;
        }
        // GC RUN
        // ======================================================================================================
        private void Gc_run()
        {
            lock (RAMBench_lock) { RAMBench_allocations.Clear(); }
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }
        // RAM BENCHMARK ENGINE
        // ======================================================================================================
        private static int ComputeAllocationLength(ulong physicalFree, ulong commitFree, long target, long allocated, long reserve, int chunk)
        {
            if (target <= allocated || allocated < 0 || reserve < 0 || chunk <= 0) return 0;
            ulong available = Math.Min(physicalFree, commitFree);
            if (available <= (ulong)reserve) return 0;
            ulong allowance = Math.Min(available - (ulong)reserve, (ulong)(target - allocated));
            return (int)Math.Min(allowance, (ulong)chunk);
        }

        private async Task RAMBenchmarkEngine(CancellationToken cancellationToken)
        {
            bool completed = false;
            try
            {
                while (RAMBench_totalAllocated < RAMBench_TargetMemoryUsage && !cancellationToken.IsCancellationRequested)
                {
                    var data = GlowSystemNative.ReadTelemetry();
                    if (data == null) break;
                    int allocationLength = ComputeAllocationLength(data.FreePhysical, data.FreeVirtual,
                        RAMBench_TargetMemoryUsage, RAMBench_totalAllocated, RAMBench_ReserveBytes, RAMBench_AllocationSize);
                    if (allocationLength <= 0 || cancellationToken.IsCancellationRequested) break;
                    byte[] allocation = new byte[allocationLength];
                    for (int i = 0; i < allocationLength; i += 4096) allocation[i] = 1;
                    lock (RAMBench_lock) RAMBench_allocations.Add(allocation);
                    RAMBench_totalAllocated += allocationLength;
                    long testAllocated = RAMBench_totalAllocated;
                    if (IsDisposed || !IsHandleCreated) break;
                    Bench_TLP.ExecuteSafe(() =>
                    {
                        if (!IsDisposed && IsHandleCreated) Bench_TLP.Rows[3].Cells[1].Value = TS_FormatSize(testAllocated);
                    });
                    await Task.Delay(RAMBench_SleepTime, cancellationToken);
                }
                completed = RAMBench_TargetMemoryUsage > 0 && RAMBench_totalAllocated >= RAMBench_TargetMemoryUsage;
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { if (GlowMain.debug_status) TSErrorLog.LogException(ex, "RAMBenchmarkEngine()"); }
            finally
            {
                bool stopped = RAMBench_stopMode || cancellationToken.IsCancellationRequested;
                long finalAllocated = RAMBench_totalAllocated, finalTarget = RAMBench_TargetMemoryUsage;
                GlowMain.RAMbenchMode = false;
                try { RAMBench_cancellationTokenSource?.Dispose(); RAMBench_cancellationTokenSource = null; } catch { }
                Gc_run();
                if (!IsDisposed && IsHandleCreated)
                {
                    BeginInvoke((Action)(() =>
                    {
                        if (IsDisposed || !IsHandleCreated) return;
                        Bench_MStop.Enabled = false;
                        TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                        Text = string.Format(software_lang.TSReadLangs("BenchRAM", "br_title"), Application.ProductName);
                        Bench_TLP.Rows[3].Cells[1].Value = software_lang.TSReadLangs("BenchRAM", "br_await_start");
                        if (stopped)
                            TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("BenchRAM", "br_stopped"));
                        else if (completed)
                            TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("BenchRAM", "br_end"));
                        else
                            TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("BenchRAM", "br_incomplete"),
                                TS_FormatSize(finalAllocated), TS_FormatSize(finalTarget)));
                        RAMBench_stopMode = false;
                    }));
                }
            }
        }
        // EXIT
        // ======================================================================================================
        private void GlowBenchMemory_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (RAMBench_sessionActive || GlowMain.RAMbenchMode)
            {
                e.Cancel = true;
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("GToolsMessage", "gtm_benchmark_ram_prs_msg"));
            }
            else
            {
                RAMBench_dynamicMemoryUsage = false;
                RAMBenchStop();
            }
        }
    }
}
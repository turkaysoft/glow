using Glow.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
//
using static Glow.TSModules;

namespace Glow.glow_tools
{
    public partial class GlowShowWiFiPasswordTool : Form
    {
        public GlowShowWiFiPasswordTool()
        {
            InitializeComponent();
            SWP_DGV.Columns.Add("col_ssid", string.Empty);
            SWP_DGV.Columns.Add("col_pass", string.Empty);
            ApplyDpiScaling(this.DeviceDpi);
        }
        // UI DPI (shared standard: TSDpiHelper)
        // ======================================================================================================
        private void ApplyDpiScaling(int dpi)
        {
            if (IsDisposed || Disposing) return;
            if (dpi <= 0) dpi = TSDpiHelper.BaseDpi;
            TSDpiHelper.ScaleDataGridView(SWP_DGV, new[] { 260 }, 32, dpiOverride: dpi);
        }
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                ApplyDpiScaling(e.DeviceDpiNew);
                GTool_SWP_Preloader();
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
        public void GTool_SWP_Preloader()
        {
            try
            {
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                Panel_BG.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                //
                SWP_DGV.BackgroundColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                SWP_DGV.GridColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "SelectBoxBorderColor");
                SWP_DGV.DefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                SWP_DGV.DefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                SWP_DGV.AlternatingRowsDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                SWP_DGV.ColumnHeadersDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                SWP_DGV.ColumnHeadersDefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                SWP_DGV.ColumnHeadersDefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                SWP_DGV.DefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                SWP_DGV.DefaultCellStyle.SelectionForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                //
                SWPT_ExportBtn.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                SWPT_ExportBtn.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                SWPT_ExportBtn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                SWPT_ExportBtn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                SWPT_ExportBtn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "AccentColorHover");
                //
                TSImageRenderer(SWPT_ExportBtn, GlowMain.theme == 1 ? Resources.ct_export_light : Resources.ct_export_dark, 18, ContentAlignment.MiddleRight);
                // TEXT
                // ----------------------
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                Text = string.Format(software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_title"), Application.ProductName);
                //
                if (SWP_DGV.Columns.Count > 0)
                {
                    SWP_DGV.Columns[0].HeaderText = software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_profile_name");
                    SWP_DGV.Columns[1].HeaderText = software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_profile_password");
                }
                //
                SWPT_ExportBtn.Text = " " + software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_export_btn");
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "GTool_SWP_Preloader()"); }
            }
        }
        // LOAD SWPT
        // ======================================================================================================
        private async void GlowShowWiFiPasswordTool_Load(object sender, EventArgs e)
        {
            try
            {
                GTool_SWP_Preloader();
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                Text = string.Format(software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_title"), Application.ProductName) + " - " + software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_load");
                var rows = await Task.Run(() => ReadProfiles());
                if (IsDisposed || !IsHandleCreated) return;
                if (rows.Count == 0)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_no_profile"), "\n", software_lang.TSReadLangs("HeaderTools", "ht_show_wifi_password_tool")));
                    Close();
                    return;
                }
                Text = string.Format(software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_title"), Application.ProductName);
                SWPT_ExportBtn.Enabled = true;
                var labels = BuildProfileLabels(rows.Select(row => row.Name).ToArray(), rows.Select(row => row.InterfaceName).ToArray(), rows.Select(row => row.InterfaceOrdinal).ToArray());
                for (int i = 0; i < rows.Count; i++)
                {
                    var row = rows[i];
                    string value = row.Password ?? software_lang.TSReadLangs("ShowWiFiPasswordTool", row.Readable ? "swpt_profile_no_password" : "swpt_profile_no_read");
                    int index = SWP_DGV.Rows.Add(labels[i], value);
                    SWP_DGV.Rows[index].Tag = row.Password != null;
                }
                SWP_DGV.ClearSelection();
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                var langs = new TSGetLangs(GlowMain.lang_path);
                TS_MessageBoxEngine.TS_MessageBox(this, 2, langs.TSReadLangs("ShowWiFiPasswordTool", "swpt_profile_no_read"));
                if (GlowMain.debug_status) TSErrorLog.LogException(ex, "GlowShowWiFiPasswordTool_Load()");
            }
        }

        private sealed class ProfileResult
        {
            internal string Name, Password, InterfaceName;
            internal int InterfaceOrdinal;
            internal bool Readable;
        }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct InterfaceInfo
        {
            internal Guid Id;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] internal string Description;
            internal int State;
        }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct ProfileInfo
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] internal string Name;
            internal uint Flags;
        }
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("wlanapi.dll")] private static extern uint WlanOpenHandle(uint version, IntPtr reserved, out uint negotiated, out IntPtr handle);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("wlanapi.dll")] private static extern uint WlanCloseHandle(IntPtr handle, IntPtr reserved);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("wlanapi.dll")] private static extern uint WlanEnumInterfaces(IntPtr handle, IntPtr reserved, out IntPtr list);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("wlanapi.dll")] private static extern uint WlanGetProfileList(IntPtr handle, ref Guid id, IntPtr reserved, out IntPtr list);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("wlanapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true)] private static extern uint WlanGetProfile(IntPtr handle, ref Guid id, string name, IntPtr reserved, out IntPtr xml, ref uint flags, out uint access);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("wlanapi.dll")] private static extern void WlanFreeMemory(IntPtr ptr);

        // The sharedKey element is the only source of a password. A security status is never a password.
        private static string ReadProfileKey(string xml, out bool readable)
        {
            readable = false;
            if (string.IsNullOrWhiteSpace(xml) || xml.Length > 2 * 1024 * 1024) return null;
            try
            {
                var document = new XmlDocument { XmlResolver = null };
                using (var reader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 2 * 1024 * 1024 }))
                    document.Load(reader);
                var ns = new XmlNamespaceManager(document.NameTable);
                ns.AddNamespace("w", "http://www.microsoft.com/networking/WLAN/profile/v1");
                if (document.SelectSingleNode("/w:WLANProfile", ns) == null) return null;
                var shared = document.SelectSingleNode("/w:WLANProfile/w:MSM/w:security/w:sharedKey", ns);
                if (shared == null) { readable = true; return null; }
                if (!string.Equals(shared.SelectSingleNode("w:protected", ns)?.InnerText, "false", StringComparison.OrdinalIgnoreCase)) return null;
                var material = shared.SelectSingleNode("w:keyMaterial", ns);
                if (material == null || material.InnerText.Length == 0) return null;
                readable = true;
                return material.InnerText;
            }
            catch { return null; }
        }

        private static string[] BuildProfileLabels(string[] names, string[] descriptions, int[] ordinals)
        {
            var counts = names.GroupBy(name => name ?? string.Empty, StringComparer.Ordinal).ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);
            var labels = new string[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                string name = names[i] ?? string.Empty;
                string adapter = descriptions[i] ?? string.Empty;
                labels[i] = counts[name] <= 1 ? name : name + " (" +
                    (string.IsNullOrWhiteSpace(adapter) ? "" : adapter.Trim() + " ") + "#" + ordinals[i].ToString() + ")";
            }
            return labels;
        }

        private static List<ProfileResult> ReadProfiles()
        {
            var rows = new List<ProfileResult>();
            uint error = WlanOpenHandle(2, IntPtr.Zero, out _, out IntPtr handle);
            if (error != 0 || handle == IntPtr.Zero) throw new Win32Exception((int)error);
            try
            {
                error = WlanEnumInterfaces(handle, IntPtr.Zero, out IntPtr interfaces);
                if (error != 0 || interfaces == IntPtr.Zero) throw new Win32Exception((int)error);
                try
                {
                    int count = Marshal.ReadInt32(interfaces);
                    if (count < 0 || count > 256) throw new InvalidDataException();
                    for (int i = 0; i < count; i++)
                    {
                        var info = (InterfaceInfo)Marshal.PtrToStructure(IntPtr.Add(interfaces, 8 + i * Marshal.SizeOf(typeof(InterfaceInfo))), typeof(InterfaceInfo));
                        uint listError = WlanGetProfileList(handle, ref info.Id, IntPtr.Zero, out IntPtr list); if (listError != 0 || list == IntPtr.Zero) throw new Win32Exception((int)listError);
                        try
                        {
                            int profiles = Marshal.ReadInt32(list);
                            if (profiles < 0 || profiles > 4096 || rows.Count + profiles > 4096) throw new InvalidDataException();
                            for (int j = 0; j < profiles; j++)
                            {
                                var profile = (ProfileInfo)Marshal.PtrToStructure(IntPtr.Add(list, 8 + j * Marshal.SizeOf(typeof(ProfileInfo))), typeof(ProfileInfo));
                                var row = new ProfileResult { Name = profile.Name, InterfaceName = info.Description, InterfaceOrdinal = i + 1 };
                                uint flags = 4; // WLAN_PROFILE_GET_PLAINTEXT_KEY; on ACL failure, show unreadable.
                                error = WlanGetProfile(handle, ref info.Id, profile.Name, IntPtr.Zero, out IntPtr xml, ref flags, out _);
                                if (xml != IntPtr.Zero)
                                {
                                    try { if (error == 0) row.Password = ReadProfileKey(Marshal.PtrToStringUni(xml), out row.Readable); }
                                    finally { WlanFreeMemory(xml); }
                                }
                                rows.Add(row);
                            }
                        }
                        finally { WlanFreeMemory(list); }
                    }
                }
                finally { WlanFreeMemory(interfaces); }
            }
            finally { WlanCloseHandle(handle, IntPtr.Zero); }
            return rows;
        }
        // COPY SELECTED WI-FI PASSWORD
        // ======================================================================================================
        private void SWP_DGV_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                if (e.RowIndex < 0)
                    return;
                DataGridViewRow row = SWP_DGV.Rows[e.RowIndex];
                if (row == null || row.Cells.Count < 2)
                    return;
                string profileName = row.Cells[0].Value?.ToString().Trim();
                string password = row.Cells[1].Value?.ToString();
                if (string.IsNullOrEmpty(profileName) || string.IsNullOrEmpty(password))
                    return;
                if (!(row.Tag is bool valid) || !valid) return;
                var data = new DataObject();
                data.SetText(password);
                data.SetData("CanIncludeInClipboardHistory", false, new MemoryStream(new byte[4]));
                data.SetData("CanUploadToCloudClipboard", false, new MemoryStream(new byte[4]));
                Clipboard.SetDataObject(data, true);
                TS_MessageBoxEngine.TS_MessageBox(this, 1, string.Format(software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_copy_txt"), profileName));
                SWP_DGV.ClearSelection();
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "SWP_DGV_CellDoubleClick()"); }
            }
        }
        // EXPORT WI-FI'S PASSWORD
        // ======================================================================================================
        readonly List<string> PrintWiFiList = new List<string>();
        private void SWPT_ExportBtn_Click(object sender, EventArgs e)
        {
            TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
            if (TS_MessageBoxEngine.TS_MessageBox(this, 5, software_lang.TSReadLangs("StealthMode", "sm_sensitive_tool_warn")) != DialogResult.Yes) return;
            try
            {
                string profile_name = software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_profile_name") + ":";
                string profile_password = software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_profile_password") + ":";
                //
                PrintWiFiList.Clear();
                PrintWiFiList.Add(string.Format(software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_profile_title"), Application.ProductName));
                PrintWiFiList.Add(Environment.NewLine + new string('-', 100) + Environment.NewLine);
                //
                for (int i = 0; i <= SWP_DGV.Rows.Count - 1; i++)
                {
                    int lineLength = (i == SWP_DGV.Rows.Count - 1) ? 100 : 25;
                    PrintWiFiList.Add(profile_name + " " + SWP_DGV.Rows[i].Cells[0].Value.ToString() + "\n" + profile_password + " " + SWP_DGV.Rows[i].Cells[1].Value.ToString() + Environment.NewLine + Environment.NewLine + new string('-', lineLength) + Environment.NewLine);
                }
                //
                using (SaveFileDialog saveDlg = new SaveFileDialog
                {
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    Title = Application.ProductName + " - " + software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_save_directory"),
                    DefaultExt = "txt",
                    FileName = Application.ProductName + " - " + string.Format(software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_save_name"), software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_export_name")),
                    Filter = software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_save_txt") + " (*.txt)|*.txt"
                })
                {
                    if (saveDlg.ShowDialog() == DialogResult.OK)
                    {
                        string content = string.Join(Environment.NewLine, PrintWiFiList);
                        content = content.TrimEnd(Environment.NewLine.ToCharArray());
                        GlowSafeIO.WriteAllText(saveDlg.FileName, content);
                        var res = TS_MessageBoxEngine.TS_MessageBox(this, 5, string.Format(software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_save_success") + Environment.NewLine + Environment.NewLine + software_lang.TSReadLangs("ShowWiFiPasswordTool", "swpt_save_info_open"), Application.ProductName, saveDlg.FileName));
                        if (res == DialogResult.Yes)
                            Process.Start(saveDlg.FileName);
                    }
                }
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "SWPT_ExportBtn_Click()"); }
            }
        }
    }
}
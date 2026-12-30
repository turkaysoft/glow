using Glow.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
// TS MODULES
using static Glow.TSModules;

namespace Glow.glow_tools
{
    public partial class GlowBluetoothFinderTool : Form
    {
        public GlowBluetoothFinderTool() { InitializeComponent(); }
        // TS BLUETOOTH FINDER CLASS
        // ======================================================================================================
        private static string MapBluetoothVersion(int lmp)
        {
            switch (lmp)
            {
                case 0: return "1.0b";
                case 1: return "1.1";
                case 2: return "1.2";
                case 3: return "2.0";
                case 4: return "2.1";
                case 5: return "3.0";
                case 6: return "4.0";
                case 7: return "4.1";
                case 8: return "4.2";
                case 9: return "5.0";
                case 10: return "5.1";
                case 11: return "5.2";
                case 12: return "5.3";
                case 13: return "5.4";
                case 14: return "6.0";
                case 15: return "6.1";
                case 16: return "6.2";
                case 17: return "6.3";
                default: return null;
            }
        }

        private readonly List<TSAdvancedBluetoothAdapterInfo> BluetoothAdaptersList = new List<TSAdvancedBluetoothAdapterInfo>();
        class TSAdvancedBluetoothAdapterInfo
        {
            public static string TextUnknownAdapter { get; set; }
            public static string TextSuspiciousTag { get; set; }
            public string AdapterName { get; set; }
            public int LmpVersion { get; set; } = -1;
            public string BluetoothVersion { get; set; }
            public string DriverVersion { get; set; }
            public string DriverDate { get; set; }
            public string Manufacturer { get; set; }
            public string HardwareId { get; set; }
            public string VendorId { get; set; }
            public bool IsLikelyRadio { get; set; } = true;
            // Text visible to the user in the ComboBox
            public override string ToString()
            {
                string name = string.IsNullOrWhiteSpace(AdapterName) ? TextUnknownAdapter : AdapterName.Trim();
                string flag = IsLikelyRadio ? "" : $" [{TextSuspiciousTag}]";
                // Return Combobox Value
                return $"{name}{flag}";
            }
        }
        // USB-IF valid VID list 2026-10-28; relevant product identities from USB ID Repository 2026-12-25.
        // PCI vendor identities from PCI ID Project 2026-12-27. Registered owners are not inferred manufacturers.
        private static readonly Dictionary<string, string> UsbVendorIdMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["03EE"] = "Mitsumi",
            ["03F0"] = "HP Inc.",
            ["0400"] = "National Semiconductor",
            ["0403"] = "Future Technology Devices International Limited",
            ["040A"] = "Eastman Kodak Company",
            ["041E"] = "Creative Labs",
            ["0442"] = "Cygnion Corp.",
            ["044E"] = "ALPS ALPINE CO., LTD.",
            ["0451"] = "Texas Instruments",
            ["0458"] = "KYE Systems Corp.",
            ["045E"] = "Microsoft Corporation",
            ["0461"] = "Primax Electronics",
            ["046D"] = "Logitech Inc.",
            ["0471"] = "Philips Consumer Lifestyle BV",
            ["047D"] = "Kensington",
            ["047F"] = "Plantronics, Inc.",
            ["0483"] = "STMicroelectronics",
            ["0489"] = "Foxconn / Hon Hai",
            ["049F"] = "Compaq Computer Corporation",
            ["04AD"] = "Dooin Electronics",
            ["04B4"] = "Cypress Semiconductor",
            ["04BF"] = "TDK Corporation",
            ["04CA"] = "Lite-On Technology Corp.",
            ["04D7"] = "Oki Semiconductor",
            ["04E8"] = "Samsung Electronics Co., Ltd.",
            ["04F2"] = "Chicony Electronics Co., Ltd.",
            ["0506"] = "3Com Corporation",
            ["050D"] = "Belkin International, Inc.",
            ["0525"] = "PLX Technology, Inc.",
            ["0547"] = "Anchor Chips Inc.",
            ["055D"] = "Samsung Electro-Mechanics Co.",
            ["057C"] = "FRITZ! Technology GmbH",
            ["057E"] = "Nintendo Co., Ltd.",
            ["05AC"] = "Apple",
            ["05B1"] = "First International Computer, Inc.",
            ["05C6"] = "Qualcomm, Inc",
            ["05D1"] = "Brainboxes Limited",
            ["05E1"] = "Syntek Semiconductor Co., Ltd.",
            ["0609"] = "SMK Corporation",
            ["067B"] = "Prolific Technology, Inc.",
            ["07B8"] = "AboCom Systems, Inc.",
            ["083A"] = "Accton Technology Corporation",
            ["0858"] = "Hitachi Maxell Ltd.",
            ["085A"] = "Xircom",
            ["08EA"] = "Ericsson Inc.",
            ["08FD"] = "Digianswer A/S",
            ["0930"] = "Toshiba Corporation",
            ["09D3"] = "COM ONE",
            ["0A12"] = "Cambridge Silicon Radio Ltd.",
            ["0A5C"] = "Broadcom Limited",
            ["0B05"] = "ASUSTek Computer Inc.",
            ["0B62"] = "Orange Micro, Inc.",
            ["0B7A"] = "Zeevo, Inc.",
            ["0BDA"] = "Realtek Semiconductor Corp.",
            ["0BDB"] = "Ericsson AB",
            ["0C24"] = "Taiyo Yuden Co., Ltd.",
            ["0CF3"] = "Qualcomm Atheros, Inc.",
            ["0D62"] = "Darfon Electronics Corp.",
            ["0D9A"] = "RTX Telecom A/S",
            ["0DB0"] = "Micro-Star International Co., Ltd.",
            ["0DF6"] = "Sitecom Europe B.V.",
            ["0DF7"] = "Mobile Action Technology Inc.",
            ["0E39"] = "Smart Modular Technologies, Inc.",
            ["0E55"] = "Speed Dragon Multimedia Ltd.",
            ["0E8D"] = "MediaTek Inc.",
            ["0F4D"] = "Microtune, Inc.",
            ["1046"] = "Hitachi Asahi Electronics Co., Ltd.",
            ["105B"] = "TOKIWA WEST Co., Ltd.",
            ["1076"] = "GCT Semiconductor, Inc.",
            ["10AB"] = "Universal Global Scientific Industrial Co., Ltd.",
            ["10C4"] = "Silicon Laboratories, Inc.",
            ["1131"] = "Integrated System Solution Corp.",
            ["1286"] = "MARVELL SEMICONDUCTOR, INC.",
            ["1310"] = "Air2U Inc.",
            ["13D3"] = "AzureWave Technologies, Inc.",
            ["148F"] = "Ralink Technology, Corp.",
            ["1532"] = "Razer (Asia-Pacific) Pte Ltd.",
            ["1557"] = "OQO",
            ["1668"] = "Actiontec Electronics, Inc.",
            ["16C0"] = "Van Ooijen Technische Informatica",
            ["16CA"] = "Wireless Cables Inc.",
            ["17EF"] = "Lenovo",
            ["18D1"] = "Google LLC",
            ["19FF"] = "Best Buy China Ltd.",
            ["1BCF"] = "Sunplus Innovation Technology Inc.",
            ["2001"] = "D-Link Corporation",
            ["22B8"] = "Motorola Mobility Inc.",
            ["2357"] = "TP-LINK Technologies Co., Ltd.",
            ["2458"] = "Bluegiga Technologies Oy",
            ["413C"] = "Dell Inc.",
            ["8086"] = "Intel Corporation",
            ["8087"] = "Intel Corporation",
        };
        private static readonly Dictionary<string, string> PciVendorIdMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["1022"] = "AMD",
            ["106B"] = "Apple Inc.",
            ["10DE"] = "NVIDIA Corporation",
            ["10EC"] = "Realtek Semiconductor Co., Ltd.",
            ["1106"] = "VIA Technologies, Inc.",
            ["11AB"] = "Marvell Technology Group Ltd.",
            ["14C3"] = "MediaTek Corp.",
            ["14E4"] = "Broadcom Inc. and subsidiaries",
            ["168C"] = "Qualcomm Atheros",
            ["17CB"] = "Qualcomm Technologies, Inc.",
            ["1814"] = "Ralink Corp.",
            ["1969"] = "Qualcomm Atheros",
            ["1A3B"] = "AzureWave",
            ["1B21"] = "ASMedia Technology Inc.",
            ["1B4B"] = "Marvell Technology Group Ltd.",
            ["8086"] = "Intel Corporation",
        };
        // SAFE TEXT FALL BACK
        // ======================================================================================================
        private static string SafeTextFallBack(string s, string fallback) => string.IsNullOrWhiteSpace(s) ? fallback : s.Trim();
        // "RADIO POSSIBILITY" TAG (DOES NOT PREVENT LISTING)
        // ======================================================================================================
        private static bool LikelyRadioHeuristic(string instanceId, string vendorId, string[] hardwareIds, string name, string manufacturer)
        {
            if (!string.IsNullOrWhiteSpace(instanceId) && (instanceId.IndexOf(@"USB\VID_", StringComparison.OrdinalIgnoreCase) >= 0 || instanceId.IndexOf(@"PCI\VEN_", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                return true;
            }
            if (!string.IsNullOrWhiteSpace(vendorId))
            {
                return true;
            }
            if (hardwareIds != null && hardwareIds.Length > 0)
            {
                return true;
            }
            if (!string.IsNullOrWhiteSpace(name) || !string.IsNullOrWhiteSpace(manufacturer))
            {
                return true;
            }
            return false;
        }
        // PRE-LOAD
        // ======================================================================================================
        public void GTool_BTFinder_Preloader()
        {
            try
            {
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                //
                BTSelector.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                BTSelector.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                BTSelector.HoverBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                BTSelector.ButtonColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                BTSelector.ArrowColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                BTSelector.HoverButtonColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                BTSelector.BorderColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "SelectBoxBorderColor");
                BTSelector.FocusedBorderColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "SelectBoxBorderColor");
                BTSelector.DisabledBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                BTSelector.DisabledForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                BTSelector.DisabledButtonColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor");
                BTSelector.HoverForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1");
                BTSelector.SelectedBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                BTSelector.SelectedForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                //
                foreach (Control ui_buttons in BackPanel.Controls)
                {
                    if (ui_buttons is Button bt_finder_btn)
                    {
                        bt_finder_btn.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                        bt_finder_btn.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                        bt_finder_btn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                        bt_finder_btn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor");
                        bt_finder_btn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "AccentColorHover");
                    }
                }
                //
                foreach (Control ui_panels in BackPanel.Controls)
                {
                    if (ui_panels is Panel bt_finder_panel)
                    {
                        bt_finder_panel.BackColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_BGColor2");
                    }
                }
                //
                Label[] left_labels = { BT_Adapter, BT_Version, BT_LMPVersion, BT_DriverVersion, BT_DriverDate, BT_Publisher, BT_HardwareID };
                Label[] right_labels = { BT_Adapter_V, BT_Version_V, BT_LMPVersion_V, BT_DriverVersion_V, BT_DriverDate_V, BT_Publisher_V, BT_HardwareID_V };
                left_labels.ToList().ForEach(l => l.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_LabelColor1"));
                right_labels.ToList().ForEach(l => l.ForeColor = TS_ThemeEngine.ColorMode(GlowMain.theme, "TSBT_AccentColor"));
                //
                TSImageRenderer(BTCopyInfoBtn, GlowMain.theme == 1 ? Resources.ct_copy_mc_light : Resources.ct_copy_mc_dark, 18, ContentAlignment.MiddleRight);
                // TEXT
                // ----------------------
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                BT_Adapter.Text = software_lang.TSReadLangs("BluetoothFinderTool", "bft_adapter");
                BT_Version.Text = software_lang.TSReadLangs("BluetoothFinderTool", "bft_bt_version");
                BT_LMPVersion.Text = software_lang.TSReadLangs("BluetoothFinderTool", "bft_lmp_version");
                BT_DriverVersion.Text = software_lang.TSReadLangs("BluetoothFinderTool", "bft_driver_version");
                BT_DriverDate.Text = software_lang.TSReadLangs("BluetoothFinderTool", "bft_driver_date");
                BT_Publisher.Text = software_lang.TSReadLangs("BluetoothFinderTool", "bft_publisher");
                BT_HardwareID.Text = software_lang.TSReadLangs("BluetoothFinderTool", "bft_hwid");
                BTCopyInfoBtn.Text = " " + software_lang.TSReadLangs("BluetoothFinderTool", "bft_copy_info_btn");
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "GTool_BTFinder_Preloader()"); }
            }
        }
        // UI DPI
        // ======================================================================================================
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                GTool_BTFinder_Preloader();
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
        private void GlowBluetoothFinderTool_Load(object sender, EventArgs e)
        {
            TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
            try
            {
                GTool_BTFinder_Preloader();
                //
                TSAdvancedBluetoothAdapterInfo.TextUnknownAdapter = software_lang.TSReadLangs("BluetoothFinderTool", "bft_unknown_adapter");
                TSAdvancedBluetoothAdapterInfo.TextSuspiciousTag = software_lang.TSReadLangs("BluetoothFinderTool", "bft_suspicious_tag");
                //
                Text = string.Format(software_lang.TSReadLangs("BluetoothFinderTool", "bft_title_load"), Application.ProductName);
                BT_Adapter_V.Text = software_lang.TSReadLangs("BluetoothFinderTool", "bft_load");
                BT_Version_V.Text = software_lang.TSReadLangs("BluetoothFinderTool", "bft_load");
                BT_LMPVersion_V.Text = software_lang.TSReadLangs("BluetoothFinderTool", "bft_load");
                BT_DriverVersion_V.Text = software_lang.TSReadLangs("BluetoothFinderTool", "bft_load");
                BT_DriverDate_V.Text = software_lang.TSReadLangs("BluetoothFinderTool", "bft_load");
                BT_Publisher_V.Text = software_lang.TSReadLangs("BluetoothFinderTool", "bft_load");
                BT_HardwareID_V.Text = software_lang.TSReadLangs("BluetoothFinderTool", "bft_load");
                //
                BT_Adapter.Focus();
                LoadBluetoothAdapters();
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "GlowBluetoothFinderTool_Load()"); }
                TS_MessageBoxEngine.TS_MessageBox(this, 3, software_lang.TSReadLangs("BluetoothFinderTool", "bft_loader_failed"));
            }
        }
        // BT ADAPTER CHANGER
        // ======================================================================================================
        private void BTSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                string unknown_msg = software_lang.TSReadLangs("BluetoothFinderTool", "bft_unknown");
                if (!(BTSelector.SelectedItem is TSAdvancedBluetoothAdapterInfo selectedAdapter)) { return; }
                BT_Adapter_V.Text = SafeTextFallBack(selectedAdapter.AdapterName, unknown_msg);
                BT_Version_V.Text = SafeTextFallBack(selectedAdapter.BluetoothVersion, unknown_msg);
                BT_LMPVersion_V.Text = selectedAdapter.LmpVersion >= 0 ? selectedAdapter.LmpVersion.ToString() : unknown_msg;
                BT_DriverVersion_V.Text = SafeTextFallBack(selectedAdapter.DriverVersion, unknown_msg);
                BT_DriverDate_V.Text = SafeTextFallBack(selectedAdapter.DriverDate, unknown_msg);
                // The Windows manufacturer property takes precedence; a registered ID holder is only a labeled fallback.
                string publisher = selectedAdapter.Manufacturer;
                if (string.IsNullOrWhiteSpace(publisher))
                    publisher = BluetoothVendorDisplay(selectedAdapter.HardwareId, selectedAdapter.VendorId, software_lang);
                BT_Publisher_V.Text = SafeTextFallBack(publisher, unknown_msg);
                BT_HardwareID_V.Text = SafeTextFallBack(selectedAdapter.HardwareId, unknown_msg);
            }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) { TSErrorLog.LogException(ex, "BTSelector_SelectedIndexChanged()"); }
            }
        }
        // Read the same present physical Bluetooth radio properties directly, without a child process.
        private static string BluetoothVendorId(string instanceId, string[] hardwareIds)
        {
            string prefix = instanceId.StartsWith("USB\\", StringComparison.OrdinalIgnoreCase) ? "USB\\VID_" :
                instanceId.StartsWith("PCI\\", StringComparison.OrdinalIgnoreCase) ? "PCI\\VEN_" : null;
            if (prefix == null) return string.Empty;
            foreach (string id in new[] { instanceId }.Concat(hardwareIds ?? Array.Empty<string>()))
            {
                Match match = Regex.Match(id ?? string.Empty, "^" + Regex.Escape(prefix) + @"([0-9A-F]{4})(?:&|\\|$)",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                if (match.Success) return match.Groups[1].Value.ToUpperInvariant();
            }
            return string.Empty;
        }

        private static string RegisteredBluetoothVendor(string instanceId, string vendorId)
        {
            if (string.IsNullOrWhiteSpace(instanceId) || string.IsNullOrWhiteSpace(vendorId)) return string.Empty;
            Dictionary<string, string> map = instanceId.StartsWith("USB\\", StringComparison.OrdinalIgnoreCase) ? UsbVendorIdMap :
                instanceId.StartsWith("PCI\\", StringComparison.OrdinalIgnoreCase) ? PciVendorIdMap : null;
            return map != null && map.TryGetValue(vendorId, out string owner) ? owner : string.Empty;
        }
        private static string BluetoothVendorDisplay(string instanceId, string vendorId, TSGetLangs language)
        {
            string owner = RegisteredBluetoothVendor(instanceId, vendorId);
            return owner.Length == 0 ? string.Empty : owner + " [" + language.TSReadLangs("BluetoothFinderTool", "bft_vidven_tag") + "]";
        }
        private static TSAdvancedBluetoothAdapterInfo[] BuildBluetoothAdapters(GlowStartupData.PropertyRow[] rows, TSGetLangs softwareLang)
        {
            var result = new List<TSAdvancedBluetoothAdapterInfo>();
            foreach (var row in rows ?? Array.Empty<GlowStartupData.PropertyRow>())
            {
                string id = row.Text("DeviceID");
                if (!GlowPnpNative.IsBluetoothRadioInstanceId(id)) continue;
                string name = row.Text("FriendlyName"), manufacturer = row.Text("Manufacturer");
                string[] hardwareIds = row["HardwareID"] as string[] ?? (row["HardwareID"] is string oneId && !string.IsNullOrWhiteSpace(oneId) ? new[] { oneId } : Array.Empty<string>());
                string vendorId = BluetoothVendorId(id, hardwareIds);
                bool likelyRadio = LikelyRadioHeuristic(id, vendorId, hardwareIds, name, manufacturer);
                if (string.IsNullOrWhiteSpace(name))
                {
                    if (!string.IsNullOrWhiteSpace(manufacturer)) name = manufacturer;
                    else
                    {
                        string owner = BluetoothVendorDisplay(id, vendorId, softwareLang);
                        name = owner.Length != 0 ? owner : softwareLang.TSReadLangs("BluetoothFinderTool", "bft_default_radio_name");
                    }
                }
                string rawDate = row.Text("DriverDate");
                string date = rawDate.Length >= 8 && DateTime.TryParseExact(rawDate.Substring(0, 8), "yyyyMMdd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime calendar) ? calendar.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : string.Empty;
                int lmp = row["LmpVersion"] is byte value ? value : -1;
                result.Add(new TSAdvancedBluetoothAdapterInfo
                {
                    AdapterName = name,
                    Manufacturer = manufacturer,
                    VendorId = vendorId,
                    HardwareId = id,
                    IsLikelyRadio = likelyRadio,
                    DriverVersion = row.Text("DriverVersion"),
                    DriverDate = date,
                    LmpVersion = lmp,
                    BluetoothVersion = MapBluetoothVersion(lmp) ?? softwareLang.TSReadLangs("BluetoothFinderTool", "bft_lmp_unknown")
                });
            }
            return result.ToArray();
        }

        private void PublishBluetoothAdapters(TSAdvancedBluetoothAdapterInfo[] adapters)
        {
            BluetoothAdaptersList.Clear();
            BluetoothAdaptersList.AddRange(adapters);
            BTSelector.Items.Clear();
            foreach (var adapter in BluetoothAdaptersList) BTSelector.Items.Add(adapter);
            bool available = BTSelector.Items.Count > 0;
            BTSelector.Enabled = available;
            BTCopyInfoBtn.Enabled = available;
            if (available) BTSelector.SelectedIndex = 0;
        }

        private async void LoadBluetoothAdapters()
        {
            BluetoothAdaptersList.Clear();
            BTSelector.Items.Clear();
            BTSelector.Enabled = false;
            BTCopyInfoBtn.Enabled = false;
            GlowMain.BTfinderMode = true;
            TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
            try
            {
                var rows = await Task.Run(() => GlowPnpNative.ReadBluetoothRadios(CancellationToken.None));
                if (IsDisposed || !IsHandleCreated) return;
                Text = string.Format(software_lang.TSReadLangs("BluetoothFinderTool", "bft_title"), Application.ProductName);
                GlowMain.BTfinderMode = false;
                try { PublishBluetoothAdapters(BuildBluetoothAdapters(rows, software_lang)); }
                catch (Exception ex)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("BluetoothFinderTool", "bft_bt_finder_parse_error"), "\n\n", ex.Message));
                    return;
                }
                if (BTSelector.Items.Count > 0)
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("BluetoothFinderTool", "bft_bt_finder_success"));
                else
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("BluetoothFinderTool", "bft_bt_finder_failed"));
                    Close();
                }
            }
            catch (Exception ex)
            {
                GlowMain.BTfinderMode = false;
                if (IsDisposed || !IsHandleCreated) return;
                TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("BluetoothFinderTool", "bft_bt_finder_error"), "\n\n", ex.Message));
            }
            finally { GlowMain.BTfinderMode = false; }
        }
        // COPY BT INFO
        // ======================================================================================================
        private void BTCopyInfoBtn_Click(object sender, EventArgs e)
        {
            TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
            try
            {
                var pairs = new (Label Desc, Label Value)[]{
                    (BT_Adapter, BT_Adapter_V),
                    (BT_Version, BT_Version_V),
                    (BT_LMPVersion, BT_LMPVersion_V),
                    (BT_DriverVersion, BT_DriverVersion_V),
                    (BT_DriverDate, BT_DriverDate_V),
                    (BT_Publisher, BT_Publisher_V),
                    (BT_HardwareID, BT_HardwareID_V)
                };
                int maxDesc = pairs.Max(p => (p.Desc.Text ?? "").Length);
                string header = string.Format(software_lang.TSReadLangs("BluetoothFinderTool", "bfy_copy_head_text"), Application.ProductName);
                int lineLen = Math.Max(header.Length, pairs.Max(p => (p.Desc.Text ?? "").PadRight(maxDesc + 5).Length + (p.Value?.Text ?? "").Length));
                var sb = new StringBuilder(768).AppendLine(header).AppendLine(Environment.NewLine + new string('-', lineLen) + Environment.NewLine);
                foreach (var (d, v) in pairs)
                {
                    sb.AppendLine($"{(d.Text ?? "").PadRight(maxDesc + 5)}{v?.Text ?? ""}");
                }
                Clipboard.SetText(sb.ToString());
                TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("BluetoothFinderTool", "bft_copy_sucess"));
            }
            catch (Exception ex)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("BluetoothFinderTool", "bft_copy_failed"), "\n\n", ex.Message));
            }
        }
        // CHECK PROCESS STATUS TO EXIT
        // ======================================================================================================
        private void GlowBluetoothFinderTool_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (GlowMain.BTfinderMode)
            {
                TSGetLangs software_lang = new TSGetLangs(GlowMain.lang_path);
                TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("GToolsMessage", "gtm_bt_finder_prs_msg"));
                e.Cancel = true;
            }
        }
    }
}
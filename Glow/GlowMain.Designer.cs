using System.ComponentModel;
using Microsoft.Win32;
using System.Windows.Forms;
using System.Drawing;
using System;
using Glow.Properties;
namespace Glow
{
    partial class GlowMain
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try { SystemEvents.UserPreferenceChanged -= SystemEvents_UserPreferenceChanged; } catch { }
                try { if (_resizeCts != null){ _resizeCts.Cancel(); _resizeCts.Dispose(); _resizeCts = null; } } catch { }
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            this.LeftMenuPanel = new Panel();
            this.PRINT_RotateBtn = new Button();
            this.INSTALLED_RotateBtn = new Button();
            this.SERVICES_RotateBtn = new Button();
            this.OSD_RotateBtn = new Button();
            this.BATTERY_RotateBtn = new Button();
            this.SOUND_RotateBtn = new Button();
            this.USB_RotateBtn = new Button();
            this.NET_RotateBtn = new Button();
            this.DISK_RotateBtn = new Button();
            this.GPU_RotateBtn = new Button();
            this.RAM_RotateBtn = new Button();
            this.CPU_RotateBtn = new Button();
            this.MB_RotateBtn = new Button();
            this.OS_RotateBtn = new Button();
            this.MenuGapPanel = new Panel();
            this.HeaderMenu = new MenuStrip();
            this.settingsToolStripMenuItem = new ToolStripMenuItem();
            this.themeToolStripMenuItem = new ToolStripMenuItem();
            this.lightThemeToolStripMenuItem = new ToolStripMenuItem();
            this.darkThemeToolStripMenuItem = new ToolStripMenuItem();
            this.systemThemeToolStripMenuItem = new ToolStripMenuItem();
            this.languageToolStripMenuItem = new ToolStripMenuItem();
            this.arabicToolStripMenuItem = new ToolStripMenuItem();
            this.chineseToolStripMenuItem = new ToolStripMenuItem();
            this.chineseTaiwanToolStripMenuItem = new ToolStripMenuItem();
            this.englishToolStripMenuItem = new ToolStripMenuItem();
            this.dutchToolStripMenuItem = new ToolStripMenuItem();
            this.frenchToolStripMenuItem = new ToolStripMenuItem();
            this.germanToolStripMenuItem = new ToolStripMenuItem();
            this.hindiToolStripMenuItem = new ToolStripMenuItem();
            this.italianToolStripMenuItem = new ToolStripMenuItem();
            this.japaneseToolStripMenuItem = new ToolStripMenuItem();
            this.koreanToolStripMenuItem = new ToolStripMenuItem();
            this.polishToolStripMenuItem = new ToolStripMenuItem();
            this.portugueseToolStripMenuItem = new ToolStripMenuItem();
            this.russianToolStripMenuItem = new ToolStripMenuItem();
            this.slovenianToolStripMenuItem = new ToolStripMenuItem();
            this.spanishToolStripMenuItem = new ToolStripMenuItem();
            this.turkishToolStripMenuItem = new ToolStripMenuItem();
            this.startupToolStripMenuItem = new ToolStripMenuItem();
            this.windowedToolStripMenuItem = new ToolStripMenuItem();
            this.fullScreenToolStripMenuItem = new ToolStripMenuItem();
            this.stealthModeToolStripMenuItem = new ToolStripMenuItem();
            this.stealthModeOnToolStripMenuItem = new ToolStripMenuItem();
            this.stealthModeOffToolStripMenuItem = new ToolStripMenuItem();
            this.debugModeToolStripMenuItem = new ToolStripMenuItem();
            this.debugOnToolStripMenuItem = new ToolStripMenuItem();
            this.debugOffToolStripMenuItem = new ToolStripMenuItem();
            this.debugFolderToolStripMenuItem = new ToolStripMenuItem();
            this.debugZIPToolStripMenuItem = new ToolStripMenuItem();
            this.debugDeleteToolStripMenuItem = new ToolStripMenuItem();
            this.checkForUpdatesToolStripMenuItem = new ToolStripMenuItem();
            this.toolsToolStripMenuItem = new ToolStripMenuItem();
            this.sFCandDISMAutoTool = new ToolStripMenuItem();
            this.benchCPUTool = new ToolStripMenuItem();
            this.benchRAMTool = new ToolStripMenuItem();
            this.benchDiskTool = new ToolStripMenuItem();
            this.cacheCleaningTool = new ToolStripMenuItem();
            this.systemIdAnalysisTool = new ToolStripMenuItem();
            this.hsAuditorTool = new ToolStripMenuItem();
            this.bluetoothFinderToolToolStripMenuItem = new ToolStripMenuItem();
            this.dnsTestTool = new ToolStripMenuItem();
            this.networkFixTool = new ToolStripMenuItem();
            this.showWiFiPasswordTool = new ToolStripMenuItem();
            this.portScannerTool = new ToolStripMenuItem();
            this.monitorTestTool = new ToolStripMenuItem();
            this.monitorDeadPixelTestTool = new ToolStripMenuItem();
            this.monitorDynamicRangeTestTool = new ToolStripMenuItem();
            this.monitorStuckPixelFixerTool = new ToolStripMenuItem();
            this.donateToolStripMenuItem = new ToolStripMenuItem();
            this.aboutToolStripMenuItem = new ToolStripMenuItem();
            this.MainContent = new TSCustomTabControl();
            this.OS = new TabPage();
            this.OS_TLP = new TableLayoutPanel();
            this.os_panel_1 = new Panel();
            this.OS_SystemUser = new Label();
            this.OS_Name = new Label();
            this.OS_Name_V = new Label();
            this.OS_SystemUser_V = new Label();
            this.OS_ComputerName = new Label();
            this.OS_ComputerName_V = new Label();
            this.OS_SystemArchitectural = new Label();
            this.OS_SystemArchitectural_V = new Label();
            this.OS_SavedUser = new Label();
            this.OS_SavedUser_V = new Label();
            this.OS_Manufacturer = new Label();
            this.OS_Manufacturer_V = new Label();
            this.OS_SystemVersion = new Label();
            this.OS_SystemVersion_V = new Label();
            this.os_panel_5 = new Panel();
            this.OS_WinLicenseTime = new Label();
            this.OS_ActivePowerScreenTimeOutB_V = new Label();
            this.OS_ActivePowerSleepTimeB_V = new Label();
            this.OS_ActivePowerSleepTimeP_V = new Label();
            this.OS_ActivePowerScreenTimeOutB = new Label();
            this.OS_ActivePowerSleepTimeP = new Label();
            this.OS_ActivePowerSleepTimeB = new Label();
            this.OS_WinLicenseTime_V = new Label();
            this.OS_MSOfficeVersion = new Label();
            this.OS_MSOfficeVersion_V = new Label();
            this.OS_WinKey = new Label();
            this.OS_WinActiveChannel_V = new Label();
            this.OS_WinActiveChannel = new Label();
            this.OS_WinKey_V = new Label();
            this.os_panel_2 = new Panel();
            this.OS_WinMachineID = new Label();
            this.OS_WinMachineID_V = new Label();
            this.OS_ExperienceVersion = new Label();
            this.OS_ExperienceVersion_V = new Label();
            this.OS_TimeZone = new Label();
            this.OS_TimeZone_V = new Label();
            this.OS_DeviceID = new Label();
            this.OS_SystemTime_V = new Label();
            this.OS_DeviceID_V = new Label();
            this.OS_Country = new Label();
            this.OS_SystemTime = new Label();
            this.OS_Country_V = new Label();
            this.OS_Serial = new Label();
            this.OS_Serial_V = new Label();
            this.os_panel_4 = new Panel();
            this.OS_WinDefCoreIsolation = new Label();
            this.OS_WinDefCoreIsolation_V = new Label();
            this.OS_FirewallProgram = new Label();
            this.OS_FirewallProgram_V = new Label();
            this.OS_AntiSpywareProgram = new Label();
            this.OS_AVProgram = new Label();
            this.OS_ActivePowerScreenTimeOutP_V = new Label();
            this.OS_AntiSpywareProgram_V = new Label();
            this.OS_AVProgram_V = new Label();
            this.OS_ActivePower = new Label();
            this.OS_ActivePowerScreenTimeOutP = new Label();
            this.OS_ActivePower_V = new Label();
            this.OS_ActivePowerGUID = new Label();
            this.OS_ActivePowerGUID_V = new Label();
            this.os_panel_3 = new Panel();
            this.OS_PrimaryOS_V = new Label();
            this.OS_SystemWorkTime_V = new Label();
            this.OS_FastBoot_V = new Label();
            this.OS_PrimaryOS = new Label();
            this.OS_FastBoot = new Label();
            this.OS_Install_V = new Label();
            this.OS_SystemLastShutDown_V = new Label();
            this.OS_LastBootTime = new Label();
            this.OS_SystemWorkTime = new Label();
            this.OS_SystemLastShutDown = new Label();
            this.OS_LastBootTime_V = new Label();
            this.OS_PortableOS = new Label();
            this.OS_PortableOS_V = new Label();
            this.OS_Install = new Label();
            this.os_panel_6 = new Panel();
            this.OS_ScrollTop = new TSCustomButton();
            this.OS_RecoveryModeBtn = new TSCustomButton();
            this.os_minidump_panel_1 = new FlowLayoutPanel();
            this.OS_Minidump = new Label();
            this.OS_MinidumpOpen = new PictureBox();
            this.OS_BSoDZIP = new PictureBox();
            this.OS_Wallpaper_V = new Label();
            this.OS_WinLicenseVerifiURL = new Label();
            this.OS_WinLicenseURL = new Label();
            this.os_wallpaper_panel_1 = new FlowLayoutPanel();
            this.OS_Wallpaper = new Label();
            this.OS_WallpaperPreview = new PictureBox();
            this.OS_WallpaperOpen = new PictureBox();
            this.OS_BSODDate = new Label();
            this.OS_WinLicenseURL_V = new Label();
            this.OS_WinLicenseVerifiURL_V = new Label();
            this.OS_NETFrameworkVersion = new Label();
            this.OS_NETFrameworkVersion_V = new Label();
            this.OS_Minidump_V = new Label();
            this.OS_BSODDate_V = new Label();
            this.MB = new TabPage();
            this.MB_TLP = new TableLayoutPanel();
            this.mb_panel_1 = new Panel();
            this.MB_DeviceSerialNumber = new Label();
            this.MB_DeviceSerialNumber_V = new Label();
            this.MB_SystemModel_V = new Label();
            this.MB_SystemModel = new Label();
            this.MB_SystemModelFamily = new Label();
            this.MB_SystemModelFamily_V = new Label();
            this.MB_SystemModelMan = new Label();
            this.MB_SystemModelMan_V = new Label();
            this.MB_SystemSKU = new Label();
            this.MB_SystemSKU_V = new Label();
            this.MB_SystemFamily = new Label();
            this.MB_SystemFamily_V = new Label();
            this.MB_MotherBoardName = new Label();
            this.MB_MotherBoardName_V = new Label();
            this.MB_Chipset = new Label();
            this.MB_MotherBoardMan = new Label();
            this.MB_Chipset_V = new Label();
            this.MB_MotherBoardMan_V = new Label();
            this.MB_MotherBoardSerial = new Label();
            this.MB_MotherBoardSerial_V = new Label();
            this.mb_panel_3 = new Panel();
            this.MB_TPMPPIAltVersion = new Label();
            this.MB_TPMPPIAltVersion_V = new Label();
            this.MB_ScrollTop = new TSCustomButton();
            this.MB_TPMMan = new Label();
            this.MB_TPMMan_V = new Label();
            this.MB_TPMStatus = new Label();
            this.MB_TPMStatus_V = new Label();
            this.MB_TPMPPIVersion = new Label();
            this.MB_SecureBoot = new Label();
            this.MB_SecureBoot_V = new Label();
            this.MB_TPMPPIVersion_V = new Label();
            this.MB_TPMManPublisher = new Label();
            this.MB_TPMManPublisher_V = new Label();
            this.MB_TPMManFullVersion = new Label();
            this.MB_TPMManFullVersion_V = new Label();
            this.MB_TPMManVersion = new Label();
            this.MB_TPMManVersion_V = new Label();
            this.MB_TPMManID = new Label();
            this.MB_TPMManID_V = new Label();
            this.mb_panel_2 = new Panel();
            this.MB_BIOSOpenBtn = new TSCustomButton();
            this.MB_BIOSUpdateBtn = new TSCustomButton();
            this.MB_LastBIOSTime = new Label();
            this.MB_LastBIOSTime_V = new Label();
            this.MB_BiosMode = new Label();
            this.MB_BiosMode_V = new Label();
            this.MB_BiosDate = new Label();
            this.MB_BiosDate_V = new Label();
            this.MB_SmBiosVersion = new Label();
            this.MB_BiosVersion = new Label();
            this.MB_SmBiosVersion_V = new Label();
            this.MB_BiosVersion_V = new Label();
            this.MB_BiosManufacturer = new Label();
            this.MB_BiosManufacturer_V = new Label();
            this.CPU = new TabPage();
            this.CPU_TLP = new TableLayoutPanel();
            this.cpu_panel_1 = new Panel();
            this.CPU_ActiveCoreCount = new Label();
            this.CPU_ActiveCoreCount_V = new Label();
            this.CPU_Slot = new Label();
            this.CPU_Selector_List = new TSCustomComboBox();
            this.CPU_Slot_V = new Label();
            this.CPU_L1 = new Label();
            this.CPU_L1_V = new Label();
            this.CPU_Name = new Label();
            this.CPU_Manufacturer = new Label();
            this.CPU_Manufacturer_V = new Label();
            this.CPU_SerialName = new Label();
            this.CPU_SerialName_V = new Label();
            this.CPU_Architectural = new Label();
            this.CPU_Family_V = new Label();
            this.CPU_Architectural_V = new Label();
            this.CPU_Family = new Label();
            this.CPU_Speed = new Label();
            this.CPU_CurrentSpeed = new Label();
            this.CPU_CurrentSpeed_V = new Label();
            this.CPU_SocketDefinition = new Label();
            this.CPU_Speed_V = new Label();
            this.CPU_SocketDefinition_V = new Label();
            this.CPU_L2 = new Label();
            this.CPU_L2_V = new Label();
            this.CPU_L3_V = new Label();
            this.CPU_L3 = new Label();
            this.CPU_CoreCount = new Label();
            this.CPU_LogicalCore_V = new Label();
            this.CPU_CoreCount_V = new Label();
            this.CPU_LogicalCore = new Label();
            this.cpu_panel_2 = new Panel();
            this.CPU_ScrollTop = new TSCustomButton();
            this.CPU_Features_V = new Label();
            this.CPU_AllCPUHead = new Label();
            this.CPU_Usage = new Label();
            this.CPU_Threads = new Label();
            this.CPU_Process_V = new Label();
            this.CPU_Process = new Label();
            this.CPU_Threads_V = new Label();
            this.CPU_Virtualization = new Label();
            this.CPU_Usage_V = new Label();
            this.CPU_Virtualization_V = new Label();
            this.CPU_Handles = new Label();
            this.CPU_Handles_V = new Label();
            this.CPU_Features = new Label();
            this.RAM = new TabPage();
            this.RAM_TLP = new TableLayoutPanel();
            this.ram_panel_1 = new Panel();
            this.RAM_ProgressLabel = new Label();
            this.RAM_ProgressBGPanel = new TSCustomPanel();
            this.RAM_ProgressFEPanel = new TSCustomPanel();
            this.RAM_UsageVirtualRam = new Label();
            this.RAM_UsageVirtualRam_V = new Label();
            this.RAM_EmptyVirtualRam = new Label();
            this.RAM_EmptyVirtualRam_V = new Label();
            this.RAM_TotalVirtualRam = new Label();
            this.RAM_TotalVirtualRam_V = new Label();
            this.RAM_TotalRAM = new Label();
            this.RAM_TotalRAM_V = new Label();
            this.RAM_SlotStatus = new Label();
            this.RAM_SlotStatus_V = new Label();
            this.RAM_UsageRAMCount_V = new Label();
            this.RAM_EmptyRamCount_V = new Label();
            this.RAM_UsageRAMCount = new Label();
            this.RAM_EmptyRamCount = new Label();
            this.ram_panel_2 = new Panel();
            this.RAM_ScrollTop = new TSCustomButton();
            this.RAM_Selector_List = new TSCustomComboBox();
            this.RAM_DataWidth_V = new Label();
            this.RAM_DataWidth = new Label();
            this.RAM_BankLabel_V = new Label();
            this.RAM_PartNumber_V = new Label();
            this.RAM_BellekType_V = new Label();
            this.RAM_Manufacturer_V = new Label();
            this.RAM_Serial_V = new Label();
            this.RAM_Amount = new Label();
            this.RAM_Amount_V = new Label();
            this.RAM_Selector = new Label();
            this.RAM_BankLabel = new Label();
            this.RAM_Volt = new Label();
            this.RAM_PartNumber = new Label();
            this.RAM_Volt_V = new Label();
            this.RAM_FormFactor_V = new Label();
            this.RAM_Serial = new Label();
            this.RAM_FormFactor = new Label();
            this.RAM_BellekType = new Label();
            this.RAM_Frequency = new Label();
            this.RAM_Manufacturer = new Label();
            this.RAM_Frequency_V = new Label();
            this.RAM_Type = new Label();
            this.RAM_Type_V = new Label();
            this.GPU = new TabPage();
            this.GPU_TLP = new TableLayoutPanel();
            this.gpu_panel_1 = new Panel();
            this.GPU_DirectXMax = new Label();
            this.GPU_DirectXAll = new Label();
            this.GPU_DirectXMax_V = new Label();
            this.GPU_DirectXAll_V = new Label();
            this.GPU_Selector_List = new TSCustomComboBox();
            this.GPU_VRAM = new Label();
            this.GPU_VRAM_V = new Label();
            this.GPU_CurrentColor = new Label();
            this.GPU_CurrentColor_V = new Label();
            this.GPU_DeviceID = new Label();
            this.GPU_DeviceID_V = new Label();
            this.GPU_INFSectionFile = new Label();
            this.GPU_INFSectionFile_V = new Label();
            this.GPU_Status = new Label();
            this.GPU_Status_V = new Label();
            this.GPU_InfFileName = new Label();
            this.GPU_InfFileName_V = new Label();
            this.GPU_GraphicDriversName = new Label();
            this.GPU_GraphicDriversName_V = new Label();
            this.GPU_Selector = new Label();
            this.GPU_DriverDate = new Label();
            this.GPU_DriverDate_V = new Label();
            this.GPU_DacType = new Label();
            this.GPU_DacType_V = new Label();
            this.GPU_Manufacturer = new Label();
            this.GPU_Manufacturer_V = new Label();
            this.GPU_Version = new Label();
            this.GPU_Version_V = new Label();
            this.gpu_panel_2 = new Panel();
            this.GPU_ScrollTop = new TSCustomButton();
            this.GPU_MonitorHID = new Label();
            this.GPU_MonitorHID_V = new Label();
            this.GPU_MonitorConType = new Label();
            this.GPU_MonitorConType_V = new Label();
            this.GPU_MonitorManfDateWeek = new Label();
            this.GPU_MonitorManfDateWeek_V = new Label();
            this.GPU_MonitorManfDate = new Label();
            this.GPU_MonitorManfDate_V = new Label();
            this.GPU_MonitorSerialNumberID = new Label();
            this.GPU_MonitorSerialNumberID_V = new Label();
            this.GPU_MonitorProductCodeID = new Label();
            this.GPU_MonitorProductCodeID_V = new Label();
            this.GPU_MonitorManName = new Label();
            this.GPU_MonitorManName_V = new Label();
            this.GPU_MonitorUserFriendlyName = new Label();
            this.GPU_MonitorUserFriendlyName_V = new Label();
            this.GPU_MonitorSelector_List = new TSCustomComboBox();
            this.GPU_ScreenBit = new Label();
            this.GPU_ScreenBit_V = new Label();
            this.GPU_ScreenRefreshRate = new Label();
            this.GPU_ScreenRefreshRate_V = new Label();
            this.GPU_MonitorVirtualRes = new Label();
            this.GPU_MonitorVirtualRes_V = new Label();
            this.GPU_MonitorResLabel = new Label();
            this.GPU_MonitorResLabel_V = new Label();
            this.GPU_MonitorPrimary = new Label();
            this.GPU_MonitorPrimary_V = new Label();
            this.GPU_MonitorSelector = new Label();
            this.GPU_MonitorBounds_V = new Label();
            this.GPU_MonitorWorking = new Label();
            this.GPU_MonitorWorking_V = new Label();
            this.GPU_MonitorBounds = new Label();
            this.DISK = new TabPage();
            this.DISK_TLP = new TableLayoutPanel();
            this.disk_panel_3 = new Panel();
            this.DISK_ScrollTop = new TSCustomButton();
            this.DISK_BitLockerEncryptMehod_V = new Label();
            this.DISK_BitLockerEncryptMehod = new Label();
            this.DISK_BitLockerConversionStatus_V = new Label();
            this.DISK_BitLockerConversionStatus = new Label();
            this.DISK_BitLockerStatus_V = new Label();
            this.DISK_BitLockerStatus = new Label();
            this.DISK_Bootable_V = new Label();
            this.DISK_Bootable = new Label();
            this.DISK_Boot_V = new Label();
            this.DISK_Boot = new Label();
            this.DISK_Health_V = new Label();
            this.DISK_Health = new Label();
            this.DISK_Type = new Label();
            this.DISK_Type_V = new Label();
            this.DISK_FormattingType = new Label();
            this.DISK_FormattingType_V = new Label();
            this.DISK_DriveType = new Label();
            this.DISK_DriveType_V = new Label();
            this.DISK_FileSystem = new Label();
            this.DISK_FileSystem_V = new Label();
            this.DISK_DriveCompressed_V = new Label();
            this.DISK_PartitionCount = new Label();
            this.DISK_DriveCompressed = new Label();
            this.DISK_PartitionCount_V = new Label();
            this.DISK_InterFace = new Label();
            this.DISK_InterFace_V = new Label();
            this.DISK_MediaStatus_V = new Label();
            this.DISK_MediaLoaded = new Label();
            this.DISK_MediaStatus = new Label();
            this.DISK_MediaLoaded_V = new Label();
            this.disk_panel_2 = new Panel();
            this.DISK_UsedSpace_V = new Label();
            this.DISK_UsedSpace = new Label();
            this.DISK_PBar_Label = new Label();
            this.DISK_Selector_List = new TSCustomComboBox();
            this.DISK_PBar_BG = new TSCustomPanel();
            this.DISK_PBar_FE = new TSCustomPanel();
            this.DISK_Man_V = new Label();
            this.DISK_Man = new Label();
            this.DISK_VolumeName_V = new Label();
            this.DISK_VolumeName = new Label();
            this.DISK_FreeSpace_V = new Label();
            this.DISK_FreeSpace = new Label();
            this.DISK_VolumeID_V = new Label();
            this.DISK_VolumeID = new Label();
            this.DISK_Model_V = new Label();
            this.DISK_Model = new Label();
            this.DISK_Size = new Label();
            this.DISK_Size_V = new Label();
            this.DISK_Selector = new Label();
            this.DISK_Firmware = new Label();
            this.DISK_Firmware_V = new Label();
            this.DISK_Serial = new Label();
            this.DISK_VolumeSerial_V = new Label();
            this.DISK_Serial_V = new Label();
            this.DISK_VolumeSerial = new Label();
            this.disk_panel_1 = new Panel();
            this.DISK_MainTLP = new TableLayoutPanel();
            this.DISK_TTLP_Panel_1 = new TSCustomPanel();
            this.DISK_TTLP_P1_L2 = new Label();
            this.DISK_TTLP_P1_L1 = new Label();
            this.DISK_TLP_PB_1 = new TSCustomPanel();
            this.DISK_TTLP_Panel_4 = new TSCustomPanel();
            this.DISK_TTLP_P4_L2 = new Label();
            this.DISK_TTLP_P4_L1 = new Label();
            this.DISK_TLP_PB_4 = new TSCustomPanel();
            this.DISK_TTLP_Panel_2 = new TSCustomPanel();
            this.DISK_TTLP_P2_L2 = new Label();
            this.DISK_TTLP_P2_L1 = new Label();
            this.DISK_TLP_PB_2 = new TSCustomPanel();
            this.DISK_TTLP_Panel_3 = new TSCustomPanel();
            this.DISK_TTLP_P3_L2 = new Label();
            this.DISK_TTLP_P3_L1 = new Label();
            this.DISK_TLP_PB_3 = new TSCustomPanel();
            this.DISK_TTLP_L1 = new Label();
            this.NETWORK = new TabPage();
            this.NET_TLP = new TableLayoutPanel();
            this.network_panel_1 = new Panel();
            this.NET_DHCPLastIpTime_V = new Label();
            this.NET_DHCPLastIpTime = new Label();
            this.NET_DHCPFirstIpTime_V = new Label();
            this.NET_DHCPFirstIpTime = new Label();
            this.NET_DriverDate = new Label();
            this.NET_DNS_v6_2_V = new Label();
            this.NET_DriverDate_V = new Label();
            this.NET_DNS_v6_1 = new Label();
            this.NET_DriverVersion = new Label();
            this.NET_DNS_v6_2 = new Label();
            this.NET_DriverVersion_V = new Label();
            this.NET_DNS_v6_1_V = new Label();
            this.NET_Selector_List = new TSCustomComboBox();
            this.NET_DNS_v4_2_V = new Label();
            this.NET_IPv6Adress_V = new Label();
            this.NET_SubnetMask_V = new Label();
            this.NET_SubnetMask = new Label();
            this.NET_DNS_v4_1 = new Label();
            this.NET_DNS_v4_2 = new Label();
            this.NET_Physical_V = new Label();
            this.NET_DNS_v4_1_V = new Label();
            this.NET_IPv4Adress = new Label();
            this.NET_IPv6Adress = new Label();
            this.NET_Physical = new Label();
            this.NET_IPv4Adress_V = new Label();
            this.NET_DeviceID_V = new Label();
            this.NET_DeviceID = new Label();
            this.NET_LocalConSpeed_V = new Label();
            this.NET_LocalConSpeed = new Label();
            this.NET_Dhcp_server_V = new Label();
            this.NET_Dhcp_server = new Label();
            this.NET_Dhcp_status_V = new Label();
            this.NET_Dhcp_status = new Label();
            this.NET_ServiceName_V = new Label();
            this.NET_ServiceName = new Label();
            this.NET_ConnectionType_V = new Label();
            this.NET_Selector = new Label();
            this.NET_ConnectionType = new Label();
            this.NET_Guid_V = new Label();
            this.NET_NetMan = new Label();
            this.NET_Guid = new Label();
            this.NET_NetMan_V = new Label();
            this.NET_AdapterType_V = new Label();
            this.NET_AdapterType = new Label();
            this.NET_MacAdress = new Label();
            this.NET_MacAdress_V = new Label();
            this.network_panel_2 = new Panel();
            this.network_gateway_flp = new FlowLayoutPanel();
            this.NET_LT_GatewayIP = new Label();
            this.NET_RotateGateway = new PictureBox();
            this.NET_LT_LocalIP = new Label();
            this.NET_LT_LocalIP_V = new Label();
            this.NET_LT_GatewayIP_V = new Label();
            this.NET_LT_BandWidth = new Label();
            this.NET_LT_BandWidth_V = new Label();
            this.NET_LT_TLP = new TableLayoutPanel();
            this.NET_LT_P2 = new TSCustomPanel();
            this.NET_LT_UL2 = new Label();
            this.NET_LT_UL1 = new Label();
            this.NET_LT_P1 = new TSCustomPanel();
            this.NET_LT_DL2 = new Label();
            this.NET_LT_DL1 = new Label();
            this.NET_LT_Device = new Label();
            this.NET_LT_Device_V = new Label();
            this.network_panel_3 = new Panel();
            this.NET_P_ISP_V = new Label();
            this.NET_P_IP_Adress = new Label();
            this.NET_P_ISP = new Label();
            this.NET_P_IP_Adress_V = new Label();
            this.NET_ScrollTop = new TSCustomButton();
            this.USB = new TabPage();
            this.USB_TLP = new TableLayoutPanel();
            this.usb_panel_2 = new Panel();
            this.USB_DeviceGUID = new Label();
            this.USB_DeviceGUID_V = new Label();
            this.USB_HardwareID = new Label();
            this.USB_HardwareID_V = new Label();
            this.USB_DeviceID = new Label();
            this.USB_DeviceID_V = new Label();
            this.USB_InfFile = new Label();
            this.USB_InfFile_V = new Label();
            this.USB_DeviceSelector_List = new TSCustomComboBox();
            this.USB_DriverDate = new Label();
            this.USB_DriverDate_V = new Label();
            this.USB_DriverVersion = new Label();
            this.USB_DriverVersion_V = new Label();
            this.USB_DeviceMan = new Label();
            this.USB_DeviceMan_V = new Label();
            this.USB_DeviceName = new Label();
            this.USB_DeviceName_V = new Label();
            this.USB_DeviceSelector = new Label();
            this.usb_panel_1 = new Panel();
            this.USB_Selector_List = new TSCustomComboBox();
            this.USB_ConMan = new Label();
            this.USB_ConMan_V = new Label();
            this.USB_ConDeviceStatus = new Label();
            this.USB_ConDeviceStatus_V = new Label();
            this.USB_ConPNPDeviceID = new Label();
            this.USB_ConPNPDeviceID_V = new Label();
            this.USB_ConDeviceID = new Label();
            this.USB_ConDeviceID_V = new Label();
            this.USB_ConName = new Label();
            this.USB_ConName_V = new Label();
            this.USB_Selector = new Label();
            this.SOUND = new TabPage();
            this.SOUND_TLP = new TableLayoutPanel();
            this.sound_panel_1 = new Panel();
            this.SOUND_DriverDate = new Label();
            this.SOUND_DriverDate_V = new Label();
            this.SOUND_DriverVersion = new Label();
            this.SOUND_DriverVersion_V = new Label();
            this.SOUND_Selector_List = new TSCustomComboBox();
            this.SOUND_DeviceManufacturer = new Label();
            this.SOUND_DeviceManufacturer_V = new Label();
            this.SOUND_DeviceStatus = new Label();
            this.SOUND_DeviceStatus_V = new Label();
            this.SOUND_PNPDeviceID = new Label();
            this.SOUND_PNPDeviceID_V = new Label();
            this.SOUND_DeviceID = new Label();
            this.SOUND_DeviceID_V = new Label();
            this.SOUND_DeviceName = new Label();
            this.SOUND_DeviceName_V = new Label();
            this.SOUND_Selector = new Label();
            this.BATTERY = new TabPage();
            this.BATTERY_TLP = new TableLayoutPanel();
            this.battery_panel_1 = new Panel();
            this.BATTERY_ProgressLabel = new Label();
            this.BATTERY_PBG_Panel = new TSCustomPanel();
            this.BATTERY_PFE_Panel = new TSCustomPanel();
            this.BATTERY_Chemistry_V = new Label();
            this.BATTERY_Chemistry = new Label();
            this.BATTERY_Status = new Label();
            this.BATTERY_Status_V = new Label();
            this.BATTERY_Serial_V = new Label();
            this.BATTERY_Serial = new Label();
            this.BATTERY_Model = new Label();
            this.BATTERY_Model_V = new Label();
            this.BATTERY_DesignCapacity = new Label();
            this.BATTERY_DesignCapacity_V = new Label();
            this.BATTERY_FullChargeCapacity = new Label();
            this.BATTERY_FullChargeCapacity_V = new Label();
            this.battery_panel_2 = new Panel();
            this.BATTERY_DeChargeCurrent = new Label();
            this.BATTERY_DeChargeCurrent_V = new Label();
            this.BATTERY_DeChargePower = new Label();
            this.BATTERY_DeChargePower_V = new Label();
            this.BATTERY_ChargeCurrent = new Label();
            this.BATTERY_ChargeCurrent_V = new Label();
            this.BATTERY_ChargePower = new Label();
            this.BATTERY_ChargePower_V = new Label();
            this.BATTERY_Voltage = new Label();
            this.BATTERY_Voltage_V = new Label();
            this.BATTERY_RemainingChargeCapacity = new Label();
            this.BATTERY_RemainingChargeCapacity_V = new Label();
            this.BATTERY_ReportBtn = new TSCustomButton();
            this.DRIVERS = new TabPage();
            this.OSD_TLP = new TableLayoutPanel();
            this.osd_panel_1 = new Panel();
            this.OSD_TextBoxClearBtn = new TSCustomButton();
            this.OSD_SortMode = new TSCustomCheckBox();
            this.OSD_TYSS = new Label();
            this.OSD_SearchDriverLabel = new Label();
            this.OSD_DataMainTable = new DataGridView();
            this.OSD_TextBox = new TextBox();
            this.OSD_TYSS_V = new Label();
            this.SERVICES = new TabPage();
            this.SERVICE_TLP = new TableLayoutPanel();
            this.service_panel_1 = new Panel();
            this.SERVICE_TextBoxClearBtn = new TSCustomButton();
            this.SERVICE_SortMode = new TSCustomCheckBox();
            this.SERVICE_TYS = new Label();
            this.SERVICE_SearchLabel = new Label();
            this.SERVICE_DataMainTable = new DataGridView();
            this.SERVICE_TextBox = new TextBox();
            this.SERVICE_TYS_V = new Label();
            this.INSTAPPS = new TabPage();
            this.INSTAPPS_TLP = new TableLayoutPanel();
            this.instapps_panel_1 = new Panel();
            this.INSTAPPS_TextBoxClearBtn = new TSCustomButton();
            this.INSTAPPS_SortMode = new TSCustomCheckBox();
            this.INSTAPPS_TYUS = new Label();
            this.INSTAPPS_SearchAppsLabel = new Label();
            this.INSTAPPS_DataMainTable = new DataGridView();
            this.INSTAPPS_TextBox = new TextBox();
            this.INSTAPPS_TYUS_V = new Label();
            this.EXPORT = new TabPage();
            this.EXPORT_TLP = new TableLayoutPanel();
            this.print_panel_1 = new Panel();
            this.EXPORT_ModeSelector_List = new TSCustomComboBox();
            this.Export_ModeTitle = new Label();
            this.EXPORT_CB_FLP = new TSCustomFLP();
            this.EXPORT_CB_OS = new TSCustomCheckBox();
            this.EXPORT_CB_MB = new TSCustomCheckBox();
            this.EXPORT_CB_CPU = new TSCustomCheckBox();
            this.EXPORT_CB_RAM = new TSCustomCheckBox();
            this.EXPORT_CB_GPU = new TSCustomCheckBox();
            this.EXPORT_CB_STORAGE = new TSCustomCheckBox();
            this.EXPORT_CB_NETWORK = new TSCustomCheckBox();
            this.EXPORT_CB_USB = new TSCustomCheckBox();
            this.EXPORT_CB_SOUND = new TSCustomCheckBox();
            this.EXPORT_CB_BATTERY = new TSCustomCheckBox();
            this.EXPORT_CB_DRIVERS = new TSCustomCheckBox();
            this.EXPORT_CB_SERVICES = new TSCustomCheckBox();
            this.EXPORT_CB_APPS = new TSCustomCheckBox();
            this.EXPORT_StartEngineBtn = new TSCustomButton();
            this.EXPORT_Selector_List = new TSCustomComboBox();
            this.EXPORT_ProgressBGPanel = new TSCustomPanel();
            this.EXPORT_ProgressFEPanel = new TSCustomPanel();
            this.EXPORT_Selector = new Label();
            this.EXPORT_ProgessLabel = new Label();
            this.print_panel_2 = new Panel();
            this.EXPORT_Donate = new TSCustomButton();
            this.EXPORT_DonateLabel = new TSCustomLabel();
            this.Header_InPanel = new Panel();
            this.HeaderImage = new PictureBox();
            this.HeaderText = new Label();
            this.MainToolTip = new ToolTip(this.components);
            this.HeaderPanel = new TableLayoutPanel();
            this.ukrainianToolStripMenuItem = new ToolStripMenuItem();
            this.LeftMenuPanel.SuspendLayout();
            this.HeaderMenu.SuspendLayout();
            this.MainContent.SuspendLayout();
            this.OS.SuspendLayout();
            this.OS_TLP.SuspendLayout();
            this.os_panel_1.SuspendLayout();
            this.os_panel_5.SuspendLayout();
            this.os_panel_2.SuspendLayout();
            this.os_panel_4.SuspendLayout();
            this.os_panel_3.SuspendLayout();
            this.os_panel_6.SuspendLayout();
            this.os_minidump_panel_1.SuspendLayout();
            ((ISupportInitialize)(this.OS_MinidumpOpen)).BeginInit();
            ((ISupportInitialize)(this.OS_BSoDZIP)).BeginInit();
            this.os_wallpaper_panel_1.SuspendLayout();
            ((ISupportInitialize)(this.OS_WallpaperPreview)).BeginInit();
            ((ISupportInitialize)(this.OS_WallpaperOpen)).BeginInit();
            this.MB.SuspendLayout();
            this.MB_TLP.SuspendLayout();
            this.mb_panel_1.SuspendLayout();
            this.mb_panel_3.SuspendLayout();
            this.mb_panel_2.SuspendLayout();
            this.CPU.SuspendLayout();
            this.CPU_TLP.SuspendLayout();
            this.cpu_panel_1.SuspendLayout();
            this.cpu_panel_2.SuspendLayout();
            this.RAM.SuspendLayout();
            this.RAM_TLP.SuspendLayout();
            this.ram_panel_1.SuspendLayout();
            this.RAM_ProgressBGPanel.SuspendLayout();
            this.ram_panel_2.SuspendLayout();
            this.GPU.SuspendLayout();
            this.GPU_TLP.SuspendLayout();
            this.gpu_panel_1.SuspendLayout();
            this.gpu_panel_2.SuspendLayout();
            this.DISK.SuspendLayout();
            this.DISK_TLP.SuspendLayout();
            this.disk_panel_3.SuspendLayout();
            this.disk_panel_2.SuspendLayout();
            this.DISK_PBar_BG.SuspendLayout();
            this.disk_panel_1.SuspendLayout();
            this.DISK_MainTLP.SuspendLayout();
            this.DISK_TTLP_Panel_1.SuspendLayout();
            this.DISK_TTLP_Panel_4.SuspendLayout();
            this.DISK_TTLP_Panel_2.SuspendLayout();
            this.DISK_TTLP_Panel_3.SuspendLayout();
            this.NETWORK.SuspendLayout();
            this.NET_TLP.SuspendLayout();
            this.network_panel_1.SuspendLayout();
            this.network_panel_2.SuspendLayout();
            this.network_gateway_flp.SuspendLayout();
            ((ISupportInitialize)(this.NET_RotateGateway)).BeginInit();
            this.NET_LT_TLP.SuspendLayout();
            this.NET_LT_P2.SuspendLayout();
            this.NET_LT_P1.SuspendLayout();
            this.network_panel_3.SuspendLayout();
            this.USB.SuspendLayout();
            this.USB_TLP.SuspendLayout();
            this.usb_panel_2.SuspendLayout();
            this.usb_panel_1.SuspendLayout();
            this.SOUND.SuspendLayout();
            this.SOUND_TLP.SuspendLayout();
            this.sound_panel_1.SuspendLayout();
            this.BATTERY.SuspendLayout();
            this.BATTERY_TLP.SuspendLayout();
            this.battery_panel_1.SuspendLayout();
            this.BATTERY_PBG_Panel.SuspendLayout();
            this.battery_panel_2.SuspendLayout();
            this.DRIVERS.SuspendLayout();
            this.OSD_TLP.SuspendLayout();
            this.osd_panel_1.SuspendLayout();
            ((ISupportInitialize)(this.OSD_DataMainTable)).BeginInit();
            this.SERVICES.SuspendLayout();
            this.SERVICE_TLP.SuspendLayout();
            this.service_panel_1.SuspendLayout();
            ((ISupportInitialize)(this.SERVICE_DataMainTable)).BeginInit();
            this.INSTAPPS.SuspendLayout();
            this.INSTAPPS_TLP.SuspendLayout();
            this.instapps_panel_1.SuspendLayout();
            ((ISupportInitialize)(this.INSTAPPS_DataMainTable)).BeginInit();
            this.EXPORT.SuspendLayout();
            this.EXPORT_TLP.SuspendLayout();
            this.print_panel_1.SuspendLayout();
            this.EXPORT_CB_FLP.SuspendLayout();
            this.EXPORT_ProgressBGPanel.SuspendLayout();
            this.print_panel_2.SuspendLayout();
            this.Header_InPanel.SuspendLayout();
            ((ISupportInitialize)(this.HeaderImage)).BeginInit();
            this.HeaderPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // LeftMenuPanel
            // 
            this.LeftMenuPanel.AutoScroll = true;
            this.LeftMenuPanel.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.LeftMenuPanel.Controls.Add(this.PRINT_RotateBtn);
            this.LeftMenuPanel.Controls.Add(this.INSTALLED_RotateBtn);
            this.LeftMenuPanel.Controls.Add(this.SERVICES_RotateBtn);
            this.LeftMenuPanel.Controls.Add(this.OSD_RotateBtn);
            this.LeftMenuPanel.Controls.Add(this.BATTERY_RotateBtn);
            this.LeftMenuPanel.Controls.Add(this.SOUND_RotateBtn);
            this.LeftMenuPanel.Controls.Add(this.USB_RotateBtn);
            this.LeftMenuPanel.Controls.Add(this.NET_RotateBtn);
            this.LeftMenuPanel.Controls.Add(this.DISK_RotateBtn);
            this.LeftMenuPanel.Controls.Add(this.GPU_RotateBtn);
            this.LeftMenuPanel.Controls.Add(this.RAM_RotateBtn);
            this.LeftMenuPanel.Controls.Add(this.CPU_RotateBtn);
            this.LeftMenuPanel.Controls.Add(this.MB_RotateBtn);
            this.LeftMenuPanel.Controls.Add(this.OS_RotateBtn);
            this.LeftMenuPanel.Dock = DockStyle.Left;
            this.LeftMenuPanel.Location = new Point(0, 0);
            this.LeftMenuPanel.Name = "LeftMenuPanel";
            this.LeftMenuPanel.Size = new Size(191, 601);
            this.LeftMenuPanel.TabIndex = 0;
            // 
            // PRINT_RotateBtn
            // 
            this.PRINT_RotateBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.PRINT_RotateBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.PRINT_RotateBtn.Cursor = Cursors.Hand;
            this.PRINT_RotateBtn.Dock = DockStyle.Top;
            this.PRINT_RotateBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.PRINT_RotateBtn.FlatAppearance.BorderSize = 0;
            this.PRINT_RotateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.PRINT_RotateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.PRINT_RotateBtn.FlatStyle = FlatStyle.Flat;
            this.PRINT_RotateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.PRINT_RotateBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.PRINT_RotateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.PRINT_RotateBtn.Location = new Point(0, 546);
            this.PRINT_RotateBtn.Name = "PRINT_RotateBtn";
            this.PRINT_RotateBtn.Padding = new Padding(7, 0, 0, 0);
            this.PRINT_RotateBtn.Size = new Size(191, 42);
            this.PRINT_RotateBtn.TabIndex = 13;
            this.PRINT_RotateBtn.Text = " Dışa Aktar";
            this.PRINT_RotateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.PRINT_RotateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.PRINT_RotateBtn.UseVisualStyleBackColor = false;
            this.PRINT_RotateBtn.Click += new EventHandler(this.PRINT_RotateBtn_Click);
            // 
            // INSTALLED_RotateBtn
            // 
            this.INSTALLED_RotateBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.INSTALLED_RotateBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.INSTALLED_RotateBtn.Cursor = Cursors.Hand;
            this.INSTALLED_RotateBtn.Dock = DockStyle.Top;
            this.INSTALLED_RotateBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.INSTALLED_RotateBtn.FlatAppearance.BorderSize = 0;
            this.INSTALLED_RotateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.INSTALLED_RotateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.INSTALLED_RotateBtn.FlatStyle = FlatStyle.Flat;
            this.INSTALLED_RotateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.INSTALLED_RotateBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.INSTALLED_RotateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.INSTALLED_RotateBtn.Location = new Point(0, 504);
            this.INSTALLED_RotateBtn.Name = "INSTALLED_RotateBtn";
            this.INSTALLED_RotateBtn.Padding = new Padding(7, 0, 0, 0);
            this.INSTALLED_RotateBtn.Size = new Size(191, 42);
            this.INSTALLED_RotateBtn.TabIndex = 12;
            this.INSTALLED_RotateBtn.Text = " Yüklü Uygulamalar";
            this.INSTALLED_RotateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.INSTALLED_RotateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.INSTALLED_RotateBtn.UseVisualStyleBackColor = false;
            this.INSTALLED_RotateBtn.Click += new EventHandler(this.INSTALLED_RotateBtn_Click);
            // 
            // SERVICES_RotateBtn
            // 
            this.SERVICES_RotateBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.SERVICES_RotateBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.SERVICES_RotateBtn.Cursor = Cursors.Hand;
            this.SERVICES_RotateBtn.Dock = DockStyle.Top;
            this.SERVICES_RotateBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.SERVICES_RotateBtn.FlatAppearance.BorderSize = 0;
            this.SERVICES_RotateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.SERVICES_RotateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.SERVICES_RotateBtn.FlatStyle = FlatStyle.Flat;
            this.SERVICES_RotateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.SERVICES_RotateBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.SERVICES_RotateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.SERVICES_RotateBtn.Location = new Point(0, 462);
            this.SERVICES_RotateBtn.Name = "SERVICES_RotateBtn";
            this.SERVICES_RotateBtn.Padding = new Padding(7, 0, 0, 0);
            this.SERVICES_RotateBtn.Size = new Size(191, 42);
            this.SERVICES_RotateBtn.TabIndex = 11;
            this.SERVICES_RotateBtn.Text = " Yüklü Hizmetler";
            this.SERVICES_RotateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.SERVICES_RotateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.SERVICES_RotateBtn.UseVisualStyleBackColor = false;
            this.SERVICES_RotateBtn.Click += new EventHandler(this.ServicesRotateBtn_Click);
            // 
            // OSD_RotateBtn
            // 
            this.OSD_RotateBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.OSD_RotateBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.OSD_RotateBtn.Cursor = Cursors.Hand;
            this.OSD_RotateBtn.Dock = DockStyle.Top;
            this.OSD_RotateBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.OSD_RotateBtn.FlatAppearance.BorderSize = 0;
            this.OSD_RotateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.OSD_RotateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.OSD_RotateBtn.FlatStyle = FlatStyle.Flat;
            this.OSD_RotateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.OSD_RotateBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.OSD_RotateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.OSD_RotateBtn.Location = new Point(0, 420);
            this.OSD_RotateBtn.Name = "OSD_RotateBtn";
            this.OSD_RotateBtn.Padding = new Padding(7, 0, 0, 0);
            this.OSD_RotateBtn.Size = new Size(191, 42);
            this.OSD_RotateBtn.TabIndex = 10;
            this.OSD_RotateBtn.Text = " Yüklü Sürücüler";
            this.OSD_RotateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.OSD_RotateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.OSD_RotateBtn.UseVisualStyleBackColor = false;
            this.OSD_RotateBtn.Click += new EventHandler(this.OSDRotateBtn_Click);
            // 
            // BATTERY_RotateBtn
            // 
            this.BATTERY_RotateBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.BATTERY_RotateBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.BATTERY_RotateBtn.Cursor = Cursors.Hand;
            this.BATTERY_RotateBtn.Dock = DockStyle.Top;
            this.BATTERY_RotateBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.BATTERY_RotateBtn.FlatAppearance.BorderSize = 0;
            this.BATTERY_RotateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.BATTERY_RotateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.BATTERY_RotateBtn.FlatStyle = FlatStyle.Flat;
            this.BATTERY_RotateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.BATTERY_RotateBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.BATTERY_RotateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.BATTERY_RotateBtn.Location = new Point(0, 378);
            this.BATTERY_RotateBtn.Name = "BATTERY_RotateBtn";
            this.BATTERY_RotateBtn.Padding = new Padding(7, 0, 0, 0);
            this.BATTERY_RotateBtn.Size = new Size(191, 42);
            this.BATTERY_RotateBtn.TabIndex = 9;
            this.BATTERY_RotateBtn.Text = " Pil";
            this.BATTERY_RotateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.BATTERY_RotateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BATTERY_RotateBtn.UseVisualStyleBackColor = false;
            this.BATTERY_RotateBtn.Click += new EventHandler(this.PILRotateBtn_Click);
            // 
            // SOUND_RotateBtn
            // 
            this.SOUND_RotateBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.SOUND_RotateBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.SOUND_RotateBtn.Cursor = Cursors.Hand;
            this.SOUND_RotateBtn.Dock = DockStyle.Top;
            this.SOUND_RotateBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.SOUND_RotateBtn.FlatAppearance.BorderSize = 0;
            this.SOUND_RotateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.SOUND_RotateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.SOUND_RotateBtn.FlatStyle = FlatStyle.Flat;
            this.SOUND_RotateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.SOUND_RotateBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.SOUND_RotateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.SOUND_RotateBtn.Location = new Point(0, 336);
            this.SOUND_RotateBtn.Name = "SOUND_RotateBtn";
            this.SOUND_RotateBtn.Padding = new Padding(7, 0, 0, 0);
            this.SOUND_RotateBtn.Size = new Size(191, 42);
            this.SOUND_RotateBtn.TabIndex = 8;
            this.SOUND_RotateBtn.Text = " Ses";
            this.SOUND_RotateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.SOUND_RotateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.SOUND_RotateBtn.UseVisualStyleBackColor = false;
            this.SOUND_RotateBtn.Click += new EventHandler(this.SOUND_RotateBtn_Click);
            // 
            // USB_RotateBtn
            // 
            this.USB_RotateBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.USB_RotateBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.USB_RotateBtn.Cursor = Cursors.Hand;
            this.USB_RotateBtn.Dock = DockStyle.Top;
            this.USB_RotateBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.USB_RotateBtn.FlatAppearance.BorderSize = 0;
            this.USB_RotateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.USB_RotateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.USB_RotateBtn.FlatStyle = FlatStyle.Flat;
            this.USB_RotateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.USB_RotateBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.USB_RotateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.USB_RotateBtn.Location = new Point(0, 294);
            this.USB_RotateBtn.Name = "USB_RotateBtn";
            this.USB_RotateBtn.Padding = new Padding(7, 0, 0, 0);
            this.USB_RotateBtn.Size = new Size(191, 42);
            this.USB_RotateBtn.TabIndex = 7;
            this.USB_RotateBtn.Text = " USB";
            this.USB_RotateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.USB_RotateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.USB_RotateBtn.UseVisualStyleBackColor = false;
            this.USB_RotateBtn.Click += new EventHandler(this.USB_RotateBtn_Click);
            // 
            // NET_RotateBtn
            // 
            this.NET_RotateBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.NET_RotateBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.NET_RotateBtn.Cursor = Cursors.Hand;
            this.NET_RotateBtn.Dock = DockStyle.Top;
            this.NET_RotateBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.NET_RotateBtn.FlatAppearance.BorderSize = 0;
            this.NET_RotateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.NET_RotateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.NET_RotateBtn.FlatStyle = FlatStyle.Flat;
            this.NET_RotateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.NET_RotateBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.NET_RotateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.NET_RotateBtn.Location = new Point(0, 252);
            this.NET_RotateBtn.Name = "NET_RotateBtn";
            this.NET_RotateBtn.Padding = new Padding(7, 0, 0, 0);
            this.NET_RotateBtn.Size = new Size(191, 42);
            this.NET_RotateBtn.TabIndex = 6;
            this.NET_RotateBtn.Text = " Ağ";
            this.NET_RotateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.NET_RotateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.NET_RotateBtn.UseVisualStyleBackColor = false;
            this.NET_RotateBtn.Click += new EventHandler(this.NETWORKRotateBtn_Click);
            // 
            // DISK_RotateBtn
            // 
            this.DISK_RotateBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.DISK_RotateBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.DISK_RotateBtn.Cursor = Cursors.Hand;
            this.DISK_RotateBtn.Dock = DockStyle.Top;
            this.DISK_RotateBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.DISK_RotateBtn.FlatAppearance.BorderSize = 0;
            this.DISK_RotateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.DISK_RotateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.DISK_RotateBtn.FlatStyle = FlatStyle.Flat;
            this.DISK_RotateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.DISK_RotateBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.DISK_RotateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.DISK_RotateBtn.Location = new Point(0, 210);
            this.DISK_RotateBtn.Name = "DISK_RotateBtn";
            this.DISK_RotateBtn.Padding = new Padding(7, 0, 0, 0);
            this.DISK_RotateBtn.Size = new Size(191, 42);
            this.DISK_RotateBtn.TabIndex = 5;
            this.DISK_RotateBtn.Text = " Depolama";
            this.DISK_RotateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.DISK_RotateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.DISK_RotateBtn.UseVisualStyleBackColor = false;
            this.DISK_RotateBtn.Click += new EventHandler(this.DISKRotateBtn_Click);
            // 
            // GPU_RotateBtn
            // 
            this.GPU_RotateBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.GPU_RotateBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.GPU_RotateBtn.Cursor = Cursors.Hand;
            this.GPU_RotateBtn.Dock = DockStyle.Top;
            this.GPU_RotateBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.GPU_RotateBtn.FlatAppearance.BorderSize = 0;
            this.GPU_RotateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.GPU_RotateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.GPU_RotateBtn.FlatStyle = FlatStyle.Flat;
            this.GPU_RotateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.GPU_RotateBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.GPU_RotateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.GPU_RotateBtn.Location = new Point(0, 168);
            this.GPU_RotateBtn.Name = "GPU_RotateBtn";
            this.GPU_RotateBtn.Padding = new Padding(7, 0, 0, 0);
            this.GPU_RotateBtn.Size = new Size(191, 42);
            this.GPU_RotateBtn.TabIndex = 4;
            this.GPU_RotateBtn.Text = " Ekran Kartı";
            this.GPU_RotateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.GPU_RotateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.GPU_RotateBtn.UseVisualStyleBackColor = false;
            this.GPU_RotateBtn.Click += new EventHandler(this.GPURotateBtn_Click);
            // 
            // RAM_RotateBtn
            // 
            this.RAM_RotateBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.RAM_RotateBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.RAM_RotateBtn.Cursor = Cursors.Hand;
            this.RAM_RotateBtn.Dock = DockStyle.Top;
            this.RAM_RotateBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.RAM_RotateBtn.FlatAppearance.BorderSize = 0;
            this.RAM_RotateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.RAM_RotateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.RAM_RotateBtn.FlatStyle = FlatStyle.Flat;
            this.RAM_RotateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.RAM_RotateBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.RAM_RotateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.RAM_RotateBtn.Location = new Point(0, 126);
            this.RAM_RotateBtn.Name = "RAM_RotateBtn";
            this.RAM_RotateBtn.Padding = new Padding(7, 0, 0, 0);
            this.RAM_RotateBtn.Size = new Size(191, 42);
            this.RAM_RotateBtn.TabIndex = 3;
            this.RAM_RotateBtn.Text = " Bellek";
            this.RAM_RotateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.RAM_RotateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.RAM_RotateBtn.UseVisualStyleBackColor = false;
            this.RAM_RotateBtn.Click += new EventHandler(this.RAMRotateBtn_Click);
            // 
            // CPU_RotateBtn
            // 
            this.CPU_RotateBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.CPU_RotateBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.CPU_RotateBtn.Cursor = Cursors.Hand;
            this.CPU_RotateBtn.Dock = DockStyle.Top;
            this.CPU_RotateBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.CPU_RotateBtn.FlatAppearance.BorderSize = 0;
            this.CPU_RotateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.CPU_RotateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.CPU_RotateBtn.FlatStyle = FlatStyle.Flat;
            this.CPU_RotateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.CPU_RotateBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.CPU_RotateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.CPU_RotateBtn.Location = new Point(0, 84);
            this.CPU_RotateBtn.Name = "CPU_RotateBtn";
            this.CPU_RotateBtn.Padding = new Padding(7, 0, 0, 0);
            this.CPU_RotateBtn.Size = new Size(191, 42);
            this.CPU_RotateBtn.TabIndex = 2;
            this.CPU_RotateBtn.Text = " İşlemci";
            this.CPU_RotateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.CPU_RotateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.CPU_RotateBtn.UseVisualStyleBackColor = false;
            this.CPU_RotateBtn.Click += new EventHandler(this.CPURotateBtn_Click);
            // 
            // MB_RotateBtn
            // 
            this.MB_RotateBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.MB_RotateBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.MB_RotateBtn.Cursor = Cursors.Hand;
            this.MB_RotateBtn.Dock = DockStyle.Top;
            this.MB_RotateBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.MB_RotateBtn.FlatAppearance.BorderSize = 0;
            this.MB_RotateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.MB_RotateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.MB_RotateBtn.FlatStyle = FlatStyle.Flat;
            this.MB_RotateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.MB_RotateBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.MB_RotateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.MB_RotateBtn.Location = new Point(0, 42);
            this.MB_RotateBtn.Name = "MB_RotateBtn";
            this.MB_RotateBtn.Padding = new Padding(7, 0, 0, 0);
            this.MB_RotateBtn.Size = new Size(191, 42);
            this.MB_RotateBtn.TabIndex = 1;
            this.MB_RotateBtn.Text = " Anakart";
            this.MB_RotateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.MB_RotateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.MB_RotateBtn.UseVisualStyleBackColor = false;
            this.MB_RotateBtn.Click += new EventHandler(this.MBRotateBtn_Click);
            // 
            // OS_RotateBtn
            // 
            this.OS_RotateBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.OS_RotateBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.OS_RotateBtn.Cursor = Cursors.Default;
            this.OS_RotateBtn.Dock = DockStyle.Top;
            this.OS_RotateBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.OS_RotateBtn.FlatAppearance.BorderSize = 0;
            this.OS_RotateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.OS_RotateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.OS_RotateBtn.FlatStyle = FlatStyle.Flat;
            this.OS_RotateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.OS_RotateBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.OS_RotateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.OS_RotateBtn.Location = new Point(0, 0);
            this.OS_RotateBtn.Name = "OS_RotateBtn";
            this.OS_RotateBtn.Padding = new Padding(7, 0, 0, 0);
            this.OS_RotateBtn.Size = new Size(191, 42);
            this.OS_RotateBtn.TabIndex = 0;
            this.OS_RotateBtn.Text = " İşletim Sistemi";
            this.OS_RotateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.OS_RotateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.OS_RotateBtn.UseVisualStyleBackColor = false;
            this.OS_RotateBtn.Click += new EventHandler(this.OSRotateBtn_Click);
            // 
            // MenuGapPanel
            // 
            this.MenuGapPanel.BackColor = Color.Transparent;
            this.MenuGapPanel.Location = new Point(191, 0);
            this.MenuGapPanel.Name = "MenuGapPanel";
            this.MenuGapPanel.Size = new Size(4, 42);
            this.MenuGapPanel.TabIndex = 2;
            // 
            // HeaderMenu
            // 
            this.HeaderMenu.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.HeaderMenu.BackColor = Color.Transparent;
            this.HeaderMenu.Dock = DockStyle.None;
            this.HeaderMenu.Items.AddRange(new ToolStripItem[] {
            this.settingsToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.donateToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.HeaderMenu.Location = new Point(580, 9);
            this.HeaderMenu.Name = "HeaderMenu";
            this.HeaderMenu.Size = new Size(225, 24);
            this.HeaderMenu.TabIndex = 1;
            this.HeaderMenu.Text = "menuStrip1";
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.themeToolStripMenuItem,
            this.languageToolStripMenuItem,
            this.startupToolStripMenuItem,
            this.stealthModeToolStripMenuItem,
            this.debugModeToolStripMenuItem,
            this.checkForUpdatesToolStripMenuItem});
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new Size(61, 20);
            this.settingsToolStripMenuItem.Text = "Settings";
            // 
            // themeToolStripMenuItem
            // 
            this.themeToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.themeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.lightThemeToolStripMenuItem,
            this.darkThemeToolStripMenuItem,
            this.systemThemeToolStripMenuItem});
            this.themeToolStripMenuItem.Name = "themeToolStripMenuItem";
            this.themeToolStripMenuItem.Size = new Size(190, 22);
            this.themeToolStripMenuItem.Text = "Theme";
            // 
            // lightThemeToolStripMenuItem
            // 
            this.lightThemeToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lightThemeToolStripMenuItem.Name = "lightThemeToolStripMenuItem";
            this.lightThemeToolStripMenuItem.ShortcutKeyDisplayString = "";
            this.lightThemeToolStripMenuItem.ShortcutKeys = Keys.F1;
            this.lightThemeToolStripMenuItem.Size = new Size(171, 22);
            this.lightThemeToolStripMenuItem.Text = "Light Theme";
            this.lightThemeToolStripMenuItem.Click += new EventHandler(this.LightThemeToolStripMenuItem_Click);
            // 
            // darkThemeToolStripMenuItem
            // 
            this.darkThemeToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.darkThemeToolStripMenuItem.Name = "darkThemeToolStripMenuItem";
            this.darkThemeToolStripMenuItem.ShortcutKeyDisplayString = "";
            this.darkThemeToolStripMenuItem.ShortcutKeys = Keys.F2;
            this.darkThemeToolStripMenuItem.Size = new Size(171, 22);
            this.darkThemeToolStripMenuItem.Text = "Dark Theme";
            this.darkThemeToolStripMenuItem.Click += new EventHandler(this.DarkThemeToolStripMenuItem_Click);
            // 
            // systemThemeToolStripMenuItem
            // 
            this.systemThemeToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.systemThemeToolStripMenuItem.Name = "systemThemeToolStripMenuItem";
            this.systemThemeToolStripMenuItem.ShortcutKeys = Keys.F3;
            this.systemThemeToolStripMenuItem.Size = new Size(171, 22);
            this.systemThemeToolStripMenuItem.Text = "System Theme";
            this.systemThemeToolStripMenuItem.Click += new EventHandler(this.SystemThemeToolStripMenuItem_Click);
            // 
            // languageToolStripMenuItem
            // 
            this.languageToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.languageToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.arabicToolStripMenuItem,
            this.chineseToolStripMenuItem,
            this.chineseTaiwanToolStripMenuItem,
            this.englishToolStripMenuItem,
            this.dutchToolStripMenuItem,
            this.frenchToolStripMenuItem,
            this.germanToolStripMenuItem,
            this.hindiToolStripMenuItem,
            this.italianToolStripMenuItem,
            this.japaneseToolStripMenuItem,
            this.koreanToolStripMenuItem,
            this.polishToolStripMenuItem,
            this.portugueseToolStripMenuItem,
            this.russianToolStripMenuItem,
            this.slovenianToolStripMenuItem,
            this.spanishToolStripMenuItem,
            this.turkishToolStripMenuItem,
            this.ukrainianToolStripMenuItem});
            this.languageToolStripMenuItem.Name = "languageToolStripMenuItem";
            this.languageToolStripMenuItem.Size = new Size(190, 22);
            this.languageToolStripMenuItem.Text = "Language";
            this.languageToolStripMenuItem.Click += new EventHandler(this.LanguageToolStripMenuItem_Click);
            // 
            // arabicToolStripMenuItem
            // 
            this.arabicToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.arabicToolStripMenuItem.Name = "arabicToolStripMenuItem";
            this.arabicToolStripMenuItem.Size = new Size(180, 22);
            this.arabicToolStripMenuItem.Text = "Arabic";
            // 
            // chineseToolStripMenuItem
            // 
            this.chineseToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.chineseToolStripMenuItem.Name = "chineseToolStripMenuItem";
            this.chineseToolStripMenuItem.Size = new Size(180, 22);
            this.chineseToolStripMenuItem.Text = "Chinese";
            // 
            // chineseTaiwanToolStripMenuItem
            // 
            this.chineseTaiwanToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.chineseTaiwanToolStripMenuItem.Name = "chineseTaiwanToolStripMenuItem";
            this.chineseTaiwanToolStripMenuItem.Size = new Size(180, 22);
            this.chineseTaiwanToolStripMenuItem.Text = "Chinese Taiwan";
            // 
            // englishToolStripMenuItem
            // 
            this.englishToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.englishToolStripMenuItem.Name = "englishToolStripMenuItem";
            this.englishToolStripMenuItem.ShortcutKeyDisplayString = "";
            this.englishToolStripMenuItem.Size = new Size(180, 22);
            this.englishToolStripMenuItem.Text = "English";
            // 
            // dutchToolStripMenuItem
            // 
            this.dutchToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.dutchToolStripMenuItem.Name = "dutchToolStripMenuItem";
            this.dutchToolStripMenuItem.Size = new Size(180, 22);
            this.dutchToolStripMenuItem.Text = "Dutch";
            // 
            // frenchToolStripMenuItem
            // 
            this.frenchToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.frenchToolStripMenuItem.Name = "frenchToolStripMenuItem";
            this.frenchToolStripMenuItem.Size = new Size(180, 22);
            this.frenchToolStripMenuItem.Text = "French";
            // 
            // germanToolStripMenuItem
            // 
            this.germanToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.germanToolStripMenuItem.Name = "germanToolStripMenuItem";
            this.germanToolStripMenuItem.Size = new Size(180, 22);
            this.germanToolStripMenuItem.Text = "German";
            // 
            // hindiToolStripMenuItem
            // 
            this.hindiToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.hindiToolStripMenuItem.Name = "hindiToolStripMenuItem";
            this.hindiToolStripMenuItem.Size = new Size(180, 22);
            this.hindiToolStripMenuItem.Text = "Hindi";
            // 
            // italianToolStripMenuItem
            // 
            this.italianToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.italianToolStripMenuItem.Name = "italianToolStripMenuItem";
            this.italianToolStripMenuItem.Size = new Size(180, 22);
            this.italianToolStripMenuItem.Text = "Italian";
            // 
            // japaneseToolStripMenuItem
            // 
            this.japaneseToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.japaneseToolStripMenuItem.Name = "japaneseToolStripMenuItem";
            this.japaneseToolStripMenuItem.Size = new Size(180, 22);
            this.japaneseToolStripMenuItem.Text = "Japanese";
            // 
            // koreanToolStripMenuItem
            // 
            this.koreanToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.koreanToolStripMenuItem.Name = "koreanToolStripMenuItem";
            this.koreanToolStripMenuItem.Size = new Size(180, 22);
            this.koreanToolStripMenuItem.Text = "Korean";
            // 
            // polishToolStripMenuItem
            // 
            this.polishToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.polishToolStripMenuItem.Name = "polishToolStripMenuItem";
            this.polishToolStripMenuItem.Size = new Size(180, 22);
            this.polishToolStripMenuItem.Text = "Polish";
            // 
            // portugueseToolStripMenuItem
            // 
            this.portugueseToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.portugueseToolStripMenuItem.Name = "portugueseToolStripMenuItem";
            this.portugueseToolStripMenuItem.Size = new Size(180, 22);
            this.portugueseToolStripMenuItem.Text = "Portuguese";
            // 
            // russianToolStripMenuItem
            // 
            this.russianToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.russianToolStripMenuItem.Name = "russianToolStripMenuItem";
            this.russianToolStripMenuItem.Size = new Size(180, 22);
            this.russianToolStripMenuItem.Text = "Russian";
            // 
            // slovenianToolStripMenuItem
            // 
            this.slovenianToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.slovenianToolStripMenuItem.Name = "slovenianToolStripMenuItem";
            this.slovenianToolStripMenuItem.Size = new Size(180, 22);
            this.slovenianToolStripMenuItem.Text = "Slovenian";
            // 
            // spanishToolStripMenuItem
            // 
            this.spanishToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.spanishToolStripMenuItem.Name = "spanishToolStripMenuItem";
            this.spanishToolStripMenuItem.Size = new Size(180, 22);
            this.spanishToolStripMenuItem.Text = "Spanish";
            // 
            // turkishToolStripMenuItem
            // 
            this.turkishToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.turkishToolStripMenuItem.Name = "turkishToolStripMenuItem";
            this.turkishToolStripMenuItem.ShortcutKeyDisplayString = "";
            this.turkishToolStripMenuItem.Size = new Size(180, 22);
            this.turkishToolStripMenuItem.Text = "Turkish";
            // 
            // startupToolStripMenuItem
            // 
            this.startupToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.startupToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.windowedToolStripMenuItem,
            this.fullScreenToolStripMenuItem});
            this.startupToolStripMenuItem.Name = "startupToolStripMenuItem";
            this.startupToolStripMenuItem.Size = new Size(190, 22);
            this.startupToolStripMenuItem.Text = "Startup";
            // 
            // windowedToolStripMenuItem
            // 
            this.windowedToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.windowedToolStripMenuItem.Name = "windowedToolStripMenuItem";
            this.windowedToolStripMenuItem.ShortcutKeys = Keys.F4;
            this.windowedToolStripMenuItem.Size = new Size(150, 22);
            this.windowedToolStripMenuItem.Text = "Windowed";
            this.windowedToolStripMenuItem.Click += new EventHandler(this.WindowedToolStripMenuItem_Click);
            // 
            // fullScreenToolStripMenuItem
            // 
            this.fullScreenToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.fullScreenToolStripMenuItem.Name = "fullScreenToolStripMenuItem";
            this.fullScreenToolStripMenuItem.ShortcutKeys = Keys.F5;
            this.fullScreenToolStripMenuItem.Size = new Size(150, 22);
            this.fullScreenToolStripMenuItem.Text = "Full Screen";
            this.fullScreenToolStripMenuItem.Click += new EventHandler(this.FullScreenToolStripMenuItem_Click);
            // 
            // stealthModeToolStripMenuItem
            // 
            this.stealthModeToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.stealthModeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.stealthModeOnToolStripMenuItem,
            this.stealthModeOffToolStripMenuItem});
            this.stealthModeToolStripMenuItem.Name = "stealthModeToolStripMenuItem";
            this.stealthModeToolStripMenuItem.Size = new Size(190, 22);
            this.stealthModeToolStripMenuItem.Text = "Stealth Mode";
            // 
            // stealthModeOnToolStripMenuItem
            // 
            this.stealthModeOnToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.stealthModeOnToolStripMenuItem.Name = "stealthModeOnToolStripMenuItem";
            this.stealthModeOnToolStripMenuItem.ShortcutKeys = Keys.F6;
            this.stealthModeOnToolStripMenuItem.Size = new Size(183, 22);
            this.stealthModeOnToolStripMenuItem.Text = "Stealth Mode On";
            this.stealthModeOnToolStripMenuItem.Click += new EventHandler(this.StealthModeOnToolStripMenuItem_Click);
            // 
            // stealthModeOffToolStripMenuItem
            // 
            this.stealthModeOffToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.stealthModeOffToolStripMenuItem.Name = "stealthModeOffToolStripMenuItem";
            this.stealthModeOffToolStripMenuItem.ShortcutKeys = Keys.F7;
            this.stealthModeOffToolStripMenuItem.Size = new Size(183, 22);
            this.stealthModeOffToolStripMenuItem.Text = "Stealth Mode Off";
            this.stealthModeOffToolStripMenuItem.Click += new EventHandler(this.StealthModeOffToolStripMenuItem_Click);
            // 
            // debugModeToolStripMenuItem
            // 
            this.debugModeToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.debugModeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.debugOnToolStripMenuItem,
            this.debugOffToolStripMenuItem,
            this.debugFolderToolStripMenuItem,
            this.debugZIPToolStripMenuItem,
            this.debugDeleteToolStripMenuItem});
            this.debugModeToolStripMenuItem.Name = "debugModeToolStripMenuItem";
            this.debugModeToolStripMenuItem.Size = new Size(190, 22);
            this.debugModeToolStripMenuItem.Text = "DebugMode";
            // 
            // debugOnToolStripMenuItem
            // 
            this.debugOnToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.debugOnToolStripMenuItem.Enabled = false;
            this.debugOnToolStripMenuItem.Name = "debugOnToolStripMenuItem";
            this.debugOnToolStripMenuItem.ShortcutKeys = Keys.F8;
            this.debugOnToolStripMenuItem.Size = new Size(167, 22);
            this.debugOnToolStripMenuItem.Text = "DebugOn";
            this.debugOnToolStripMenuItem.Click += new EventHandler(this.DebugOnToolStripMenuItem_Click);
            // 
            // debugOffToolStripMenuItem
            // 
            this.debugOffToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.debugOffToolStripMenuItem.Enabled = false;
            this.debugOffToolStripMenuItem.Name = "debugOffToolStripMenuItem";
            this.debugOffToolStripMenuItem.ShortcutKeys = Keys.F9;
            this.debugOffToolStripMenuItem.Size = new Size(167, 22);
            this.debugOffToolStripMenuItem.Text = "DebugOff";
            this.debugOffToolStripMenuItem.Click += new EventHandler(this.DebugOffToolStripMenuItem_Click);
            // 
            // debugFolderToolStripMenuItem
            // 
            this.debugFolderToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.debugFolderToolStripMenuItem.Name = "debugFolderToolStripMenuItem";
            this.debugFolderToolStripMenuItem.ShortcutKeys = Keys.F10;
            this.debugFolderToolStripMenuItem.Size = new Size(167, 22);
            this.debugFolderToolStripMenuItem.Text = "DebugFolder";
            this.debugFolderToolStripMenuItem.Click += new EventHandler(this.DebugFolderToolStripMenuItem_Click);
            // 
            // debugZIPToolStripMenuItem
            // 
            this.debugZIPToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.debugZIPToolStripMenuItem.Enabled = false;
            this.debugZIPToolStripMenuItem.Name = "debugZIPToolStripMenuItem";
            this.debugZIPToolStripMenuItem.Size = new Size(167, 22);
            this.debugZIPToolStripMenuItem.Text = "DebugZIP";
            this.debugZIPToolStripMenuItem.Click += new EventHandler(this.DebugZIPToolStripMenuItem_Click);
            // 
            // debugDeleteToolStripMenuItem
            // 
            this.debugDeleteToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.debugDeleteToolStripMenuItem.Enabled = false;
            this.debugDeleteToolStripMenuItem.Name = "debugDeleteToolStripMenuItem";
            this.debugDeleteToolStripMenuItem.Size = new Size(167, 22);
            this.debugDeleteToolStripMenuItem.Text = "DebugDelete";
            this.debugDeleteToolStripMenuItem.Click += new EventHandler(this.DebugDeleteToolStripMenuItem_Click);
            // 
            // checkForUpdatesToolStripMenuItem
            // 
            this.checkForUpdatesToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.checkForUpdatesToolStripMenuItem.Name = "checkForUpdatesToolStripMenuItem";
            this.checkForUpdatesToolStripMenuItem.ShortcutKeys = Keys.F11;
            this.checkForUpdatesToolStripMenuItem.Size = new Size(190, 22);
            this.checkForUpdatesToolStripMenuItem.Text = "CheckforUpdates";
            this.checkForUpdatesToolStripMenuItem.Click += new EventHandler(this.CheckForUpdatesToolStripMenuItem_Click);
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.sFCandDISMAutoTool,
            this.benchCPUTool,
            this.benchRAMTool,
            this.benchDiskTool,
            this.cacheCleaningTool,
            this.systemIdAnalysisTool,
            this.hsAuditorTool,
            this.bluetoothFinderToolToolStripMenuItem,
            this.dnsTestTool,
            this.networkFixTool,
            this.showWiFiPasswordTool,
            this.portScannerTool,
            this.monitorTestTool});
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new Size(47, 20);
            this.toolsToolStripMenuItem.Text = "Tools";
            // 
            // sFCandDISMAutoTool
            // 
            this.sFCandDISMAutoTool.Name = "sFCandDISMAutoTool";
            this.sFCandDISMAutoTool.ShortcutKeys = ((Keys)((Keys.Control | Keys.D1)));
            this.sFCandDISMAutoTool.Size = new Size(275, 22);
            this.sFCandDISMAutoTool.Text = "DISMandSFCAutoTool";
            this.sFCandDISMAutoTool.Click += new EventHandler(this.SFCandDISMAutoTool_Click);
            // 
            // benchCPUTool
            // 
            this.benchCPUTool.Name = "benchCPUTool";
            this.benchCPUTool.ShortcutKeys = ((Keys)((Keys.Control | Keys.D2)));
            this.benchCPUTool.Size = new Size(275, 22);
            this.benchCPUTool.Text = "benchCPUTool";
            this.benchCPUTool.Click += new EventHandler(this.BenchCPUTool_Click);
            // 
            // benchRAMTool
            // 
            this.benchRAMTool.Name = "benchRAMTool";
            this.benchRAMTool.ShortcutKeys = ((Keys)((Keys.Control | Keys.D3)));
            this.benchRAMTool.Size = new Size(275, 22);
            this.benchRAMTool.Text = "benchRAMTool";
            this.benchRAMTool.Click += new EventHandler(this.BenchRAMTool_Click);
            // 
            // benchDiskTool
            // 
            this.benchDiskTool.Name = "benchDiskTool";
            this.benchDiskTool.ShortcutKeys = ((Keys)((Keys.Control | Keys.D4)));
            this.benchDiskTool.Size = new Size(275, 22);
            this.benchDiskTool.Text = "benchDiskTool";
            this.benchDiskTool.Click += new EventHandler(this.BenchDiskTool_Click);
            // 
            // cacheCleaningTool
            // 
            this.cacheCleaningTool.Name = "cacheCleaningTool";
            this.cacheCleaningTool.ShortcutKeys = ((Keys)((Keys.Control | Keys.D5)));
            this.cacheCleaningTool.Size = new Size(275, 22);
            this.cacheCleaningTool.Text = "cacheCleaningTool";
            this.cacheCleaningTool.Click += new EventHandler(this.CacheCleaningTool_Click);
            // 
            // systemIdAnalysisTool
            // 
            this.systemIdAnalysisTool.Name = "systemIdAnalysisTool";
            this.systemIdAnalysisTool.ShortcutKeys = ((Keys)((Keys.Control | Keys.D6)));
            this.systemIdAnalysisTool.Size = new Size(275, 22);
            this.systemIdAnalysisTool.Text = "systemIdAnalysis";
            this.systemIdAnalysisTool.Click += new EventHandler(this.SystemIdAnalysisTool_Click);
            // 
            // hsAuditorTool
            // 
            this.hsAuditorTool.Name = "hsAuditorTool";
            this.hsAuditorTool.ShortcutKeys = ((Keys)((Keys.Control | Keys.D7)));
            this.hsAuditorTool.Size = new Size(275, 22);
            this.hsAuditorTool.Text = "hsAuditorTool";
            this.hsAuditorTool.Click += new EventHandler(this.HsAuditorToolTool_Click);
            // 
            // bluetoothFinderToolToolStripMenuItem
            // 
            this.bluetoothFinderToolToolStripMenuItem.Name = "bluetoothFinderToolToolStripMenuItem";
            this.bluetoothFinderToolToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.B)));
            this.bluetoothFinderToolToolStripMenuItem.Size = new Size(275, 22);
            this.bluetoothFinderToolToolStripMenuItem.Text = "bluetoothFinderTool";
            this.bluetoothFinderToolToolStripMenuItem.Click += new EventHandler(this.BluetoothFinderTool);
            // 
            // dnsTestTool
            // 
            this.dnsTestTool.Name = "dnsTestTool";
            this.dnsTestTool.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.D)));
            this.dnsTestTool.Size = new Size(275, 22);
            this.dnsTestTool.Text = "dnsTestTool";
            this.dnsTestTool.Click += new EventHandler(this.DnsTestTool_Click);
            // 
            // networkFixTool
            // 
            this.networkFixTool.Name = "networkFixTool";
            this.networkFixTool.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.N)));
            this.networkFixTool.Size = new Size(275, 22);
            this.networkFixTool.Text = "networkFixTool";
            this.networkFixTool.Click += new EventHandler(this.NetworkFixTool_Click);
            // 
            // showWiFiPasswordTool
            // 
            this.showWiFiPasswordTool.Name = "showWiFiPasswordTool";
            this.showWiFiPasswordTool.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.W)));
            this.showWiFiPasswordTool.Size = new Size(275, 22);
            this.showWiFiPasswordTool.Text = "showWiFiPasswordTool";
            this.showWiFiPasswordTool.Click += new EventHandler(this.ShowWiFiPasswordTool_Click);
            // 
            // portScannerTool
            // 
            this.portScannerTool.Name = "portScannerTool";
            this.portScannerTool.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.P)));
            this.portScannerTool.Size = new Size(275, 22);
            this.portScannerTool.Text = "portScannerTool";
            this.portScannerTool.Click += new EventHandler(this.PortScannerTool_Click);
            // 
            // monitorTestTool
            // 
            this.monitorTestTool.DropDownItems.AddRange(new ToolStripItem[] {
            this.monitorDeadPixelTestTool,
            this.monitorDynamicRangeTestTool,
            this.monitorStuckPixelFixerTool});
            this.monitorTestTool.Name = "monitorTestTool";
            this.monitorTestTool.Size = new Size(275, 22);
            this.monitorTestTool.Text = "monitorTestTool";
            // 
            // monitorDeadPixelTestTool
            // 
            this.monitorDeadPixelTestTool.Name = "monitorDeadPixelTestTool";
            this.monitorDeadPixelTestTool.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.M)));
            this.monitorDeadPixelTestTool.Size = new Size(317, 22);
            this.monitorDeadPixelTestTool.Text = "monitorDeadPixelTestTool";
            this.monitorDeadPixelTestTool.Click += new EventHandler(this.MonitorDeadPixelTestTool_Click);
            // 
            // monitorDynamicRangeTestTool
            // 
            this.monitorDynamicRangeTestTool.Name = "monitorDynamicRangeTestTool";
            this.monitorDynamicRangeTestTool.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Alt) 
            | Keys.M)));
            this.monitorDynamicRangeTestTool.Size = new Size(317, 22);
            this.monitorDynamicRangeTestTool.Text = "monitorDynamicRangeTestTool";
            this.monitorDynamicRangeTestTool.Click += new EventHandler(this.MonitorDynamicRangeTestTool_Click);
            // 
            // monitorStuckPixelFixerTool
            // 
            this.monitorStuckPixelFixerTool.Name = "monitorStuckPixelFixerTool";
            this.monitorStuckPixelFixerTool.ShortcutKeys = ((Keys)((((Keys.Control | Keys.Alt) 
            | Keys.Shift) 
            | Keys.M)));
            this.monitorStuckPixelFixerTool.Size = new Size(317, 22);
            this.monitorStuckPixelFixerTool.Text = "monitorStuckPixelFixerTool";
            this.monitorStuckPixelFixerTool.Click += new EventHandler(this.MonitorStuckPixelFixerTool);
            // 
            // donateToolStripMenuItem
            // 
            this.donateToolStripMenuItem.Name = "donateToolStripMenuItem";
            this.donateToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Alt) 
            | Keys.D)));
            this.donateToolStripMenuItem.Size = new Size(57, 20);
            this.donateToolStripMenuItem.Text = "Donate";
            this.donateToolStripMenuItem.Click += new EventHandler(this.DonateToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.ShortcutKeys = Keys.F12;
            this.aboutToolStripMenuItem.Size = new Size(52, 20);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new EventHandler(this.AboutToolStripMenuItem_Click);
            // 
            // MainContent
            // 
            this.MainContent.Appearance = TabAppearance.FlatButtons;
            this.MainContent.Controls.Add(this.OS);
            this.MainContent.Controls.Add(this.MB);
            this.MainContent.Controls.Add(this.CPU);
            this.MainContent.Controls.Add(this.RAM);
            this.MainContent.Controls.Add(this.GPU);
            this.MainContent.Controls.Add(this.DISK);
            this.MainContent.Controls.Add(this.NETWORK);
            this.MainContent.Controls.Add(this.USB);
            this.MainContent.Controls.Add(this.SOUND);
            this.MainContent.Controls.Add(this.BATTERY);
            this.MainContent.Controls.Add(this.DRIVERS);
            this.MainContent.Controls.Add(this.SERVICES);
            this.MainContent.Controls.Add(this.INSTAPPS);
            this.MainContent.Controls.Add(this.EXPORT);
            this.MainContent.Dock = DockStyle.Fill;
            this.MainContent.ItemSize = new Size(0, 1);
            this.MainContent.Location = new Point(191, 42);
            this.MainContent.Name = "MainContent";
            this.MainContent.SelectedIndex = 0;
            this.MainContent.Size = new Size(817, 559);
            this.MainContent.SizeMode = TabSizeMode.Fixed;
            this.MainContent.TabIndex = 0;
            this.MainContent.SelectedIndexChanged += new EventHandler(this.MainContent_SelectedIndexChanged);
            this.MainContent.Selecting += new TabControlCancelEventHandler(this.MainContent_Selecting);
            // 
            // OS
            // 
            this.OS.AutoScroll = true;
            this.OS.Controls.Add(this.OS_TLP);
            this.OS.Location = new Point(4, 5);
            this.OS.Name = "OS";
            this.OS.Size = new Size(809, 550);
            this.OS.TabIndex = 0;
            this.OS.Text = "OS";
            this.OS.UseVisualStyleBackColor = true;
            // 
            // OS_TLP
            // 
            this.OS_TLP.AutoSize = true;
            this.OS_TLP.ColumnCount = 1;
            this.OS_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.OS_TLP.Controls.Add(this.os_panel_1, 0, 0);
            this.OS_TLP.Controls.Add(this.os_panel_5, 0, 4);
            this.OS_TLP.Controls.Add(this.os_panel_2, 0, 1);
            this.OS_TLP.Controls.Add(this.os_panel_4, 0, 3);
            this.OS_TLP.Controls.Add(this.os_panel_3, 0, 2);
            this.OS_TLP.Controls.Add(this.os_panel_6, 0, 5);
            this.OS_TLP.Dock = DockStyle.Top;
            this.OS_TLP.Location = new Point(0, 0);
            this.OS_TLP.Name = "OS_TLP";
            this.OS_TLP.Padding = new Padding(2, 3, 2, 3);
            this.OS_TLP.RowCount = 6;
            this.OS_TLP.RowStyles.Add(new RowStyle());
            this.OS_TLP.RowStyles.Add(new RowStyle());
            this.OS_TLP.RowStyles.Add(new RowStyle());
            this.OS_TLP.RowStyles.Add(new RowStyle());
            this.OS_TLP.RowStyles.Add(new RowStyle());
            this.OS_TLP.RowStyles.Add(new RowStyle());
            this.OS_TLP.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            this.OS_TLP.Size = new Size(792, 1958);
            this.OS_TLP.TabIndex = 2;
            // 
            // os_panel_1
            // 
            this.os_panel_1.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.os_panel_1.Controls.Add(this.OS_SystemUser);
            this.os_panel_1.Controls.Add(this.OS_Name);
            this.os_panel_1.Controls.Add(this.OS_Name_V);
            this.os_panel_1.Controls.Add(this.OS_SystemUser_V);
            this.os_panel_1.Controls.Add(this.OS_ComputerName);
            this.os_panel_1.Controls.Add(this.OS_ComputerName_V);
            this.os_panel_1.Controls.Add(this.OS_SystemArchitectural);
            this.os_panel_1.Controls.Add(this.OS_SystemArchitectural_V);
            this.os_panel_1.Controls.Add(this.OS_SavedUser);
            this.os_panel_1.Controls.Add(this.OS_SavedUser_V);
            this.os_panel_1.Controls.Add(this.OS_Manufacturer);
            this.os_panel_1.Controls.Add(this.OS_Manufacturer_V);
            this.os_panel_1.Controls.Add(this.OS_SystemVersion);
            this.os_panel_1.Controls.Add(this.OS_SystemVersion_V);
            this.os_panel_1.Dock = DockStyle.Top;
            this.os_panel_1.Location = new Point(4, 4);
            this.os_panel_1.Margin = new Padding(2, 1, 2, 1);
            this.os_panel_1.Name = "os_panel_1";
            this.os_panel_1.Size = new Size(784, 320);
            this.os_panel_1.TabIndex = 0;
            // 
            // OS_SystemUser
            // 
            this.OS_SystemUser.AutoSize = true;
            this.OS_SystemUser.BackColor = Color.Transparent;
            this.OS_SystemUser.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_SystemUser.ImeMode = ImeMode.NoControl;
            this.OS_SystemUser.Location = new Point(10, 13);
            this.OS_SystemUser.Margin = new Padding(3, 0, 3, 25);
            this.OS_SystemUser.Name = "OS_SystemUser";
            this.OS_SystemUser.Size = new Size(129, 20);
            this.OS_SystemUser.TabIndex = 0;
            this.OS_SystemUser.Text = "Sistem Kullanıcısı:";
            // 
            // OS_Name
            // 
            this.OS_Name.AutoSize = true;
            this.OS_Name.BackColor = Color.Transparent;
            this.OS_Name.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_Name.ImeMode = ImeMode.NoControl;
            this.OS_Name.Location = new Point(10, 148);
            this.OS_Name.Margin = new Padding(3, 0, 3, 25);
            this.OS_Name.Name = "OS_Name";
            this.OS_Name.Size = new Size(109, 20);
            this.OS_Name.TabIndex = 6;
            this.OS_Name.Text = "İşletim Sistemi:";
            // 
            // OS_Name_V
            // 
            this.OS_Name_V.AutoSize = true;
            this.OS_Name_V.BackColor = Color.Transparent;
            this.OS_Name_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_Name_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_Name_V.ImeMode = ImeMode.NoControl;
            this.OS_Name_V.Location = new Point(382, 148);
            this.OS_Name_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_Name_V.Name = "OS_Name_V";
            this.OS_Name_V.Size = new Size(37, 20);
            this.OS_Name_V.TabIndex = 7;
            this.OS_Name_V.Text = "N/A";
            this.OS_Name_V.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // OS_SystemUser_V
            // 
            this.OS_SystemUser_V.AutoSize = true;
            this.OS_SystemUser_V.BackColor = Color.Transparent;
            this.OS_SystemUser_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_SystemUser_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_SystemUser_V.ImeMode = ImeMode.NoControl;
            this.OS_SystemUser_V.Location = new Point(382, 13);
            this.OS_SystemUser_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_SystemUser_V.Name = "OS_SystemUser_V";
            this.OS_SystemUser_V.Size = new Size(37, 20);
            this.OS_SystemUser_V.TabIndex = 1;
            this.OS_SystemUser_V.Text = "N/A";
            this.OS_SystemUser_V.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // OS_ComputerName
            // 
            this.OS_ComputerName.AutoSize = true;
            this.OS_ComputerName.BackColor = Color.Transparent;
            this.OS_ComputerName.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ComputerName.ImeMode = ImeMode.NoControl;
            this.OS_ComputerName.Location = new Point(10, 58);
            this.OS_ComputerName.Margin = new Padding(3, 0, 3, 25);
            this.OS_ComputerName.Name = "OS_ComputerName";
            this.OS_ComputerName.Size = new Size(106, 20);
            this.OS_ComputerName.TabIndex = 2;
            this.OS_ComputerName.Text = "Bilgisayar Adı:";
            // 
            // OS_ComputerName_V
            // 
            this.OS_ComputerName_V.AutoSize = true;
            this.OS_ComputerName_V.BackColor = Color.Transparent;
            this.OS_ComputerName_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ComputerName_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_ComputerName_V.ImeMode = ImeMode.NoControl;
            this.OS_ComputerName_V.Location = new Point(382, 58);
            this.OS_ComputerName_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_ComputerName_V.Name = "OS_ComputerName_V";
            this.OS_ComputerName_V.Size = new Size(37, 20);
            this.OS_ComputerName_V.TabIndex = 3;
            this.OS_ComputerName_V.Text = "N/A";
            this.OS_ComputerName_V.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // OS_SystemArchitectural
            // 
            this.OS_SystemArchitectural.AutoSize = true;
            this.OS_SystemArchitectural.BackColor = Color.Transparent;
            this.OS_SystemArchitectural.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_SystemArchitectural.ImeMode = ImeMode.NoControl;
            this.OS_SystemArchitectural.Location = new Point(10, 283);
            this.OS_SystemArchitectural.Margin = new Padding(3, 0, 3, 25);
            this.OS_SystemArchitectural.Name = "OS_SystemArchitectural";
            this.OS_SystemArchitectural.Size = new Size(120, 20);
            this.OS_SystemArchitectural.TabIndex = 12;
            this.OS_SystemArchitectural.Text = "Sistem Mimarisi:";
            // 
            // OS_SystemArchitectural_V
            // 
            this.OS_SystemArchitectural_V.AutoSize = true;
            this.OS_SystemArchitectural_V.BackColor = Color.Transparent;
            this.OS_SystemArchitectural_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_SystemArchitectural_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_SystemArchitectural_V.ImeMode = ImeMode.NoControl;
            this.OS_SystemArchitectural_V.Location = new Point(382, 283);
            this.OS_SystemArchitectural_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_SystemArchitectural_V.Name = "OS_SystemArchitectural_V";
            this.OS_SystemArchitectural_V.Size = new Size(37, 20);
            this.OS_SystemArchitectural_V.TabIndex = 13;
            this.OS_SystemArchitectural_V.Text = "N/A";
            // 
            // OS_SavedUser
            // 
            this.OS_SavedUser.AutoSize = true;
            this.OS_SavedUser.BackColor = Color.Transparent;
            this.OS_SavedUser.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_SavedUser.ImeMode = ImeMode.NoControl;
            this.OS_SavedUser.Location = new Point(10, 103);
            this.OS_SavedUser.Margin = new Padding(3, 0, 3, 25);
            this.OS_SavedUser.Name = "OS_SavedUser";
            this.OS_SavedUser.Size = new Size(117, 20);
            this.OS_SavedUser.TabIndex = 4;
            this.OS_SavedUser.Text = "Kayıtlı Kullanıcı:";
            // 
            // OS_SavedUser_V
            // 
            this.OS_SavedUser_V.AutoSize = true;
            this.OS_SavedUser_V.BackColor = Color.Transparent;
            this.OS_SavedUser_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_SavedUser_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_SavedUser_V.ImeMode = ImeMode.NoControl;
            this.OS_SavedUser_V.Location = new Point(382, 103);
            this.OS_SavedUser_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_SavedUser_V.Name = "OS_SavedUser_V";
            this.OS_SavedUser_V.Size = new Size(37, 20);
            this.OS_SavedUser_V.TabIndex = 5;
            this.OS_SavedUser_V.Text = "N/A";
            // 
            // OS_Manufacturer
            // 
            this.OS_Manufacturer.AutoSize = true;
            this.OS_Manufacturer.BackColor = Color.Transparent;
            this.OS_Manufacturer.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_Manufacturer.ImeMode = ImeMode.NoControl;
            this.OS_Manufacturer.Location = new Point(10, 193);
            this.OS_Manufacturer.Margin = new Padding(3, 0, 3, 25);
            this.OS_Manufacturer.Name = "OS_Manufacturer";
            this.OS_Manufacturer.Size = new Size(98, 20);
            this.OS_Manufacturer.TabIndex = 8;
            this.OS_Manufacturer.Text = "OS Yayımcısı:";
            // 
            // OS_Manufacturer_V
            // 
            this.OS_Manufacturer_V.AutoSize = true;
            this.OS_Manufacturer_V.BackColor = Color.Transparent;
            this.OS_Manufacturer_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_Manufacturer_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_Manufacturer_V.ImeMode = ImeMode.NoControl;
            this.OS_Manufacturer_V.Location = new Point(382, 193);
            this.OS_Manufacturer_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_Manufacturer_V.Name = "OS_Manufacturer_V";
            this.OS_Manufacturer_V.Size = new Size(37, 20);
            this.OS_Manufacturer_V.TabIndex = 9;
            this.OS_Manufacturer_V.Text = "N/A";
            this.OS_Manufacturer_V.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // OS_SystemVersion
            // 
            this.OS_SystemVersion.AutoSize = true;
            this.OS_SystemVersion.BackColor = Color.Transparent;
            this.OS_SystemVersion.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_SystemVersion.ImeMode = ImeMode.NoControl;
            this.OS_SystemVersion.Location = new Point(10, 238);
            this.OS_SystemVersion.Margin = new Padding(3, 0, 3, 25);
            this.OS_SystemVersion.Name = "OS_SystemVersion";
            this.OS_SystemVersion.Size = new Size(129, 20);
            this.OS_SystemVersion.TabIndex = 10;
            this.OS_SystemVersion.Text = "Sistem Versiyonu:";
            // 
            // OS_SystemVersion_V
            // 
            this.OS_SystemVersion_V.AutoSize = true;
            this.OS_SystemVersion_V.BackColor = Color.Transparent;
            this.OS_SystemVersion_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_SystemVersion_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_SystemVersion_V.ImeMode = ImeMode.NoControl;
            this.OS_SystemVersion_V.Location = new Point(382, 238);
            this.OS_SystemVersion_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_SystemVersion_V.Name = "OS_SystemVersion_V";
            this.OS_SystemVersion_V.Size = new Size(37, 20);
            this.OS_SystemVersion_V.TabIndex = 11;
            this.OS_SystemVersion_V.Text = "N/A";
            this.OS_SystemVersion_V.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // os_panel_5
            // 
            this.os_panel_5.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.os_panel_5.Controls.Add(this.OS_WinLicenseTime);
            this.os_panel_5.Controls.Add(this.OS_ActivePowerScreenTimeOutB_V);
            this.os_panel_5.Controls.Add(this.OS_ActivePowerSleepTimeB_V);
            this.os_panel_5.Controls.Add(this.OS_ActivePowerSleepTimeP_V);
            this.os_panel_5.Controls.Add(this.OS_ActivePowerScreenTimeOutB);
            this.os_panel_5.Controls.Add(this.OS_ActivePowerSleepTimeP);
            this.os_panel_5.Controls.Add(this.OS_ActivePowerSleepTimeB);
            this.os_panel_5.Controls.Add(this.OS_WinLicenseTime_V);
            this.os_panel_5.Controls.Add(this.OS_MSOfficeVersion);
            this.os_panel_5.Controls.Add(this.OS_MSOfficeVersion_V);
            this.os_panel_5.Controls.Add(this.OS_WinKey);
            this.os_panel_5.Controls.Add(this.OS_WinActiveChannel_V);
            this.os_panel_5.Controls.Add(this.OS_WinActiveChannel);
            this.os_panel_5.Controls.Add(this.OS_WinKey_V);
            this.os_panel_5.Dock = DockStyle.Top;
            this.os_panel_5.Location = new Point(4, 1292);
            this.os_panel_5.Margin = new Padding(2, 1, 2, 1);
            this.os_panel_5.Name = "os_panel_5";
            this.os_panel_5.Size = new Size(784, 320);
            this.os_panel_5.TabIndex = 4;
            // 
            // OS_WinLicenseTime
            // 
            this.OS_WinLicenseTime.AutoSize = true;
            this.OS_WinLicenseTime.BackColor = Color.Transparent;
            this.OS_WinLicenseTime.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_WinLicenseTime.ImeMode = ImeMode.NoControl;
            this.OS_WinLicenseTime.Location = new Point(10, 194);
            this.OS_WinLicenseTime.Margin = new Padding(3, 0, 3, 25);
            this.OS_WinLicenseTime.Name = "OS_WinLicenseTime";
            this.OS_WinLicenseTime.Size = new Size(164, 20);
            this.OS_WinLicenseTime.TabIndex = 8;
            this.OS_WinLicenseTime.Text = "Windows Lisans Süresi:";
            // 
            // OS_ActivePowerScreenTimeOutB_V
            // 
            this.OS_ActivePowerScreenTimeOutB_V.AutoSize = true;
            this.OS_ActivePowerScreenTimeOutB_V.BackColor = Color.Transparent;
            this.OS_ActivePowerScreenTimeOutB_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ActivePowerScreenTimeOutB_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_ActivePowerScreenTimeOutB_V.ImeMode = ImeMode.NoControl;
            this.OS_ActivePowerScreenTimeOutB_V.Location = new Point(382, 14);
            this.OS_ActivePowerScreenTimeOutB_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_ActivePowerScreenTimeOutB_V.Name = "OS_ActivePowerScreenTimeOutB_V";
            this.OS_ActivePowerScreenTimeOutB_V.Size = new Size(37, 20);
            this.OS_ActivePowerScreenTimeOutB_V.TabIndex = 1;
            this.OS_ActivePowerScreenTimeOutB_V.Text = "N/A";
            // 
            // OS_ActivePowerSleepTimeB_V
            // 
            this.OS_ActivePowerSleepTimeB_V.AutoSize = true;
            this.OS_ActivePowerSleepTimeB_V.BackColor = Color.Transparent;
            this.OS_ActivePowerSleepTimeB_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ActivePowerSleepTimeB_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_ActivePowerSleepTimeB_V.ImeMode = ImeMode.NoControl;
            this.OS_ActivePowerSleepTimeB_V.Location = new Point(382, 104);
            this.OS_ActivePowerSleepTimeB_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_ActivePowerSleepTimeB_V.Name = "OS_ActivePowerSleepTimeB_V";
            this.OS_ActivePowerSleepTimeB_V.Size = new Size(37, 20);
            this.OS_ActivePowerSleepTimeB_V.TabIndex = 5;
            this.OS_ActivePowerSleepTimeB_V.Text = "N/A";
            // 
            // OS_ActivePowerSleepTimeP_V
            // 
            this.OS_ActivePowerSleepTimeP_V.AutoSize = true;
            this.OS_ActivePowerSleepTimeP_V.BackColor = Color.Transparent;
            this.OS_ActivePowerSleepTimeP_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ActivePowerSleepTimeP_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_ActivePowerSleepTimeP_V.ImeMode = ImeMode.NoControl;
            this.OS_ActivePowerSleepTimeP_V.Location = new Point(382, 59);
            this.OS_ActivePowerSleepTimeP_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_ActivePowerSleepTimeP_V.Name = "OS_ActivePowerSleepTimeP_V";
            this.OS_ActivePowerSleepTimeP_V.Size = new Size(37, 20);
            this.OS_ActivePowerSleepTimeP_V.TabIndex = 3;
            this.OS_ActivePowerSleepTimeP_V.Text = "N/A";
            // 
            // OS_ActivePowerScreenTimeOutB
            // 
            this.OS_ActivePowerScreenTimeOutB.AutoSize = true;
            this.OS_ActivePowerScreenTimeOutB.BackColor = Color.Transparent;
            this.OS_ActivePowerScreenTimeOutB.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ActivePowerScreenTimeOutB.ImeMode = ImeMode.NoControl;
            this.OS_ActivePowerScreenTimeOutB.Location = new Point(10, 14);
            this.OS_ActivePowerScreenTimeOutB.Margin = new Padding(3, 0, 3, 25);
            this.OS_ActivePowerScreenTimeOutB.Name = "OS_ActivePowerScreenTimeOutB";
            this.OS_ActivePowerScreenTimeOutB.Size = new Size(196, 20);
            this.OS_ActivePowerScreenTimeOutB.TabIndex = 0;
            this.OS_ActivePowerScreenTimeOutB.Text = "Ekran Kapanma Süresi (Pil):";
            // 
            // OS_ActivePowerSleepTimeP
            // 
            this.OS_ActivePowerSleepTimeP.AutoSize = true;
            this.OS_ActivePowerSleepTimeP.BackColor = Color.Transparent;
            this.OS_ActivePowerSleepTimeP.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ActivePowerSleepTimeP.ImeMode = ImeMode.NoControl;
            this.OS_ActivePowerSleepTimeP.Location = new Point(10, 59);
            this.OS_ActivePowerSleepTimeP.Margin = new Padding(3, 0, 3, 25);
            this.OS_ActivePowerSleepTimeP.Name = "OS_ActivePowerSleepTimeP";
            this.OS_ActivePowerSleepTimeP.Size = new Size(210, 20);
            this.OS_ActivePowerSleepTimeP.TabIndex = 2;
            this.OS_ActivePowerSleepTimeP.Text = "Uykuya Geçme Zamanı (Priz):";
            // 
            // OS_ActivePowerSleepTimeB
            // 
            this.OS_ActivePowerSleepTimeB.AutoSize = true;
            this.OS_ActivePowerSleepTimeB.BackColor = Color.Transparent;
            this.OS_ActivePowerSleepTimeB.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ActivePowerSleepTimeB.ImeMode = ImeMode.NoControl;
            this.OS_ActivePowerSleepTimeB.Location = new Point(10, 104);
            this.OS_ActivePowerSleepTimeB.Margin = new Padding(3, 0, 3, 25);
            this.OS_ActivePowerSleepTimeB.Name = "OS_ActivePowerSleepTimeB";
            this.OS_ActivePowerSleepTimeB.Size = new Size(201, 20);
            this.OS_ActivePowerSleepTimeB.TabIndex = 4;
            this.OS_ActivePowerSleepTimeB.Text = "Uykuya Geçme Zamanı (Pil):";
            // 
            // OS_WinLicenseTime_V
            // 
            this.OS_WinLicenseTime_V.AutoSize = true;
            this.OS_WinLicenseTime_V.BackColor = Color.Transparent;
            this.OS_WinLicenseTime_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_WinLicenseTime_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_WinLicenseTime_V.ImeMode = ImeMode.NoControl;
            this.OS_WinLicenseTime_V.Location = new Point(382, 194);
            this.OS_WinLicenseTime_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_WinLicenseTime_V.Name = "OS_WinLicenseTime_V";
            this.OS_WinLicenseTime_V.Size = new Size(37, 20);
            this.OS_WinLicenseTime_V.TabIndex = 9;
            this.OS_WinLicenseTime_V.Text = "N/A";
            // 
            // OS_MSOfficeVersion
            // 
            this.OS_MSOfficeVersion.AutoSize = true;
            this.OS_MSOfficeVersion.BackColor = Color.Transparent;
            this.OS_MSOfficeVersion.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_MSOfficeVersion.ImeMode = ImeMode.NoControl;
            this.OS_MSOfficeVersion.Location = new Point(10, 149);
            this.OS_MSOfficeVersion.Margin = new Padding(3, 0, 3, 25);
            this.OS_MSOfficeVersion.Name = "OS_MSOfficeVersion";
            this.OS_MSOfficeVersion.Size = new Size(180, 20);
            this.OS_MSOfficeVersion.TabIndex = 6;
            this.OS_MSOfficeVersion.Text = "Microsoft Office Sürümü:";
            // 
            // OS_MSOfficeVersion_V
            // 
            this.OS_MSOfficeVersion_V.AutoSize = true;
            this.OS_MSOfficeVersion_V.BackColor = Color.Transparent;
            this.OS_MSOfficeVersion_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_MSOfficeVersion_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_MSOfficeVersion_V.ImeMode = ImeMode.NoControl;
            this.OS_MSOfficeVersion_V.Location = new Point(382, 149);
            this.OS_MSOfficeVersion_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_MSOfficeVersion_V.Name = "OS_MSOfficeVersion_V";
            this.OS_MSOfficeVersion_V.Size = new Size(37, 20);
            this.OS_MSOfficeVersion_V.TabIndex = 7;
            this.OS_MSOfficeVersion_V.Text = "N/A";
            // 
            // OS_WinKey
            // 
            this.OS_WinKey.AutoSize = true;
            this.OS_WinKey.BackColor = Color.Transparent;
            this.OS_WinKey.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_WinKey.ImeMode = ImeMode.NoControl;
            this.OS_WinKey.Location = new Point(10, 239);
            this.OS_WinKey.Margin = new Padding(3, 0, 3, 25);
            this.OS_WinKey.Name = "OS_WinKey";
            this.OS_WinKey.Size = new Size(177, 20);
            this.OS_WinKey.TabIndex = 10;
            this.OS_WinKey.Text = "Windows Ürün Anahtarı:";
            this.OS_WinKey.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // OS_WinActiveChannel_V
            // 
            this.OS_WinActiveChannel_V.AutoSize = true;
            this.OS_WinActiveChannel_V.BackColor = Color.Transparent;
            this.OS_WinActiveChannel_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_WinActiveChannel_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_WinActiveChannel_V.ImeMode = ImeMode.NoControl;
            this.OS_WinActiveChannel_V.Location = new Point(382, 284);
            this.OS_WinActiveChannel_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_WinActiveChannel_V.Name = "OS_WinActiveChannel_V";
            this.OS_WinActiveChannel_V.Size = new Size(37, 20);
            this.OS_WinActiveChannel_V.TabIndex = 13;
            this.OS_WinActiveChannel_V.Text = "N/A";
            // 
            // OS_WinActiveChannel
            // 
            this.OS_WinActiveChannel.AutoSize = true;
            this.OS_WinActiveChannel.BackColor = Color.Transparent;
            this.OS_WinActiveChannel.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_WinActiveChannel.ImeMode = ImeMode.NoControl;
            this.OS_WinActiveChannel.Location = new Point(10, 284);
            this.OS_WinActiveChannel.Margin = new Padding(3, 0, 3, 25);
            this.OS_WinActiveChannel.Name = "OS_WinActiveChannel";
            this.OS_WinActiveChannel.Size = new Size(213, 20);
            this.OS_WinActiveChannel.TabIndex = 12;
            this.OS_WinActiveChannel.Text = "Windows Etkinleştirme Kanalı:";
            // 
            // OS_WinKey_V
            // 
            this.OS_WinKey_V.AutoSize = true;
            this.OS_WinKey_V.BackColor = Color.Transparent;
            this.OS_WinKey_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_WinKey_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_WinKey_V.ImeMode = ImeMode.NoControl;
            this.OS_WinKey_V.Location = new Point(382, 239);
            this.OS_WinKey_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_WinKey_V.Name = "OS_WinKey_V";
            this.OS_WinKey_V.Size = new Size(37, 20);
            this.OS_WinKey_V.TabIndex = 11;
            this.OS_WinKey_V.Text = "N/A";
            // 
            // os_panel_2
            // 
            this.os_panel_2.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.os_panel_2.Controls.Add(this.OS_WinMachineID);
            this.os_panel_2.Controls.Add(this.OS_WinMachineID_V);
            this.os_panel_2.Controls.Add(this.OS_ExperienceVersion);
            this.os_panel_2.Controls.Add(this.OS_ExperienceVersion_V);
            this.os_panel_2.Controls.Add(this.OS_TimeZone);
            this.os_panel_2.Controls.Add(this.OS_TimeZone_V);
            this.os_panel_2.Controls.Add(this.OS_DeviceID);
            this.os_panel_2.Controls.Add(this.OS_SystemTime_V);
            this.os_panel_2.Controls.Add(this.OS_DeviceID_V);
            this.os_panel_2.Controls.Add(this.OS_Country);
            this.os_panel_2.Controls.Add(this.OS_SystemTime);
            this.os_panel_2.Controls.Add(this.OS_Country_V);
            this.os_panel_2.Controls.Add(this.OS_Serial);
            this.os_panel_2.Controls.Add(this.OS_Serial_V);
            this.os_panel_2.Dock = DockStyle.Top;
            this.os_panel_2.Location = new Point(4, 326);
            this.os_panel_2.Margin = new Padding(2, 1, 2, 1);
            this.os_panel_2.Name = "os_panel_2";
            this.os_panel_2.Size = new Size(784, 320);
            this.os_panel_2.TabIndex = 1;
            // 
            // OS_WinMachineID
            // 
            this.OS_WinMachineID.AutoSize = true;
            this.OS_WinMachineID.BackColor = Color.Transparent;
            this.OS_WinMachineID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_WinMachineID.ImeMode = ImeMode.NoControl;
            this.OS_WinMachineID.Location = new Point(10, 104);
            this.OS_WinMachineID.Margin = new Padding(3, 0, 3, 25);
            this.OS_WinMachineID.Name = "OS_WinMachineID";
            this.OS_WinMachineID.Size = new Size(181, 20);
            this.OS_WinMachineID.TabIndex = 4;
            this.OS_WinMachineID.Text = "Windows Makine Kimliği:";
            // 
            // OS_WinMachineID_V
            // 
            this.OS_WinMachineID_V.AutoSize = true;
            this.OS_WinMachineID_V.BackColor = Color.Transparent;
            this.OS_WinMachineID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_WinMachineID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_WinMachineID_V.ImeMode = ImeMode.NoControl;
            this.OS_WinMachineID_V.Location = new Point(382, 104);
            this.OS_WinMachineID_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_WinMachineID_V.Name = "OS_WinMachineID_V";
            this.OS_WinMachineID_V.Size = new Size(37, 20);
            this.OS_WinMachineID_V.TabIndex = 5;
            this.OS_WinMachineID_V.Text = "N/A";
            // 
            // OS_ExperienceVersion
            // 
            this.OS_ExperienceVersion.AutoSize = true;
            this.OS_ExperienceVersion.BackColor = Color.Transparent;
            this.OS_ExperienceVersion.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ExperienceVersion.ImeMode = ImeMode.NoControl;
            this.OS_ExperienceVersion.Location = new Point(10, 149);
            this.OS_ExperienceVersion.Margin = new Padding(3, 0, 3, 25);
            this.OS_ExperienceVersion.Name = "OS_ExperienceVersion";
            this.OS_ExperienceVersion.Size = new Size(117, 20);
            this.OS_ExperienceVersion.TabIndex = 6;
            this.OS_ExperienceVersion.Text = "Özellik Sürümü:";
            // 
            // OS_ExperienceVersion_V
            // 
            this.OS_ExperienceVersion_V.AutoSize = true;
            this.OS_ExperienceVersion_V.BackColor = Color.Transparent;
            this.OS_ExperienceVersion_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ExperienceVersion_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_ExperienceVersion_V.ImeMode = ImeMode.NoControl;
            this.OS_ExperienceVersion_V.Location = new Point(382, 149);
            this.OS_ExperienceVersion_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_ExperienceVersion_V.Name = "OS_ExperienceVersion_V";
            this.OS_ExperienceVersion_V.Size = new Size(37, 20);
            this.OS_ExperienceVersion_V.TabIndex = 7;
            this.OS_ExperienceVersion_V.Text = "N/A";
            // 
            // OS_TimeZone
            // 
            this.OS_TimeZone.AutoSize = true;
            this.OS_TimeZone.BackColor = Color.Transparent;
            this.OS_TimeZone.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_TimeZone.ImeMode = ImeMode.NoControl;
            this.OS_TimeZone.Location = new Point(10, 239);
            this.OS_TimeZone.Margin = new Padding(3, 0, 3, 25);
            this.OS_TimeZone.Name = "OS_TimeZone";
            this.OS_TimeZone.Size = new Size(186, 20);
            this.OS_TimeZone.TabIndex = 10;
            this.OS_TimeZone.Text = "İşletim Sistemi Saat Dilimi:";
            // 
            // OS_TimeZone_V
            // 
            this.OS_TimeZone_V.AutoSize = true;
            this.OS_TimeZone_V.BackColor = Color.Transparent;
            this.OS_TimeZone_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_TimeZone_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_TimeZone_V.ImeMode = ImeMode.NoControl;
            this.OS_TimeZone_V.Location = new Point(382, 239);
            this.OS_TimeZone_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_TimeZone_V.Name = "OS_TimeZone_V";
            this.OS_TimeZone_V.Size = new Size(37, 20);
            this.OS_TimeZone_V.TabIndex = 11;
            this.OS_TimeZone_V.Text = "N/A";
            // 
            // OS_DeviceID
            // 
            this.OS_DeviceID.AutoSize = true;
            this.OS_DeviceID.BackColor = Color.Transparent;
            this.OS_DeviceID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_DeviceID.ImeMode = ImeMode.NoControl;
            this.OS_DeviceID.Location = new Point(10, 14);
            this.OS_DeviceID.Margin = new Padding(3, 0, 3, 25);
            this.OS_DeviceID.Name = "OS_DeviceID";
            this.OS_DeviceID.Size = new Size(101, 20);
            this.OS_DeviceID.TabIndex = 0;
            this.OS_DeviceID.Text = "Cihaz Kimliği:";
            // 
            // OS_SystemTime_V
            // 
            this.OS_SystemTime_V.AutoSize = true;
            this.OS_SystemTime_V.BackColor = Color.Transparent;
            this.OS_SystemTime_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_SystemTime_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_SystemTime_V.ImeMode = ImeMode.NoControl;
            this.OS_SystemTime_V.Location = new Point(382, 284);
            this.OS_SystemTime_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_SystemTime_V.Name = "OS_SystemTime_V";
            this.OS_SystemTime_V.Size = new Size(37, 20);
            this.OS_SystemTime_V.TabIndex = 13;
            this.OS_SystemTime_V.Text = "N/A";
            // 
            // OS_DeviceID_V
            // 
            this.OS_DeviceID_V.AutoSize = true;
            this.OS_DeviceID_V.BackColor = Color.Transparent;
            this.OS_DeviceID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_DeviceID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_DeviceID_V.ImeMode = ImeMode.NoControl;
            this.OS_DeviceID_V.Location = new Point(382, 14);
            this.OS_DeviceID_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_DeviceID_V.Name = "OS_DeviceID_V";
            this.OS_DeviceID_V.Size = new Size(37, 20);
            this.OS_DeviceID_V.TabIndex = 1;
            this.OS_DeviceID_V.Text = "N/A";
            // 
            // OS_Country
            // 
            this.OS_Country.AutoSize = true;
            this.OS_Country.BackColor = Color.Transparent;
            this.OS_Country.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_Country.ImeMode = ImeMode.NoControl;
            this.OS_Country.Location = new Point(10, 194);
            this.OS_Country.Margin = new Padding(3, 0, 3, 25);
            this.OS_Country.Name = "OS_Country";
            this.OS_Country.Size = new Size(121, 20);
            this.OS_Country.TabIndex = 8;
            this.OS_Country.Text = "Ayarlı Ülke / Dil:";
            // 
            // OS_SystemTime
            // 
            this.OS_SystemTime.AutoSize = true;
            this.OS_SystemTime.BackColor = Color.Transparent;
            this.OS_SystemTime.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_SystemTime.ImeMode = ImeMode.NoControl;
            this.OS_SystemTime.Location = new Point(10, 284);
            this.OS_SystemTime.Margin = new Padding(3, 0, 3, 25);
            this.OS_SystemTime.Name = "OS_SystemTime";
            this.OS_SystemTime.Size = new Size(99, 20);
            this.OS_SystemTime.TabIndex = 12;
            this.OS_SystemTime.Text = "Sistem Tarihi:";
            // 
            // OS_Country_V
            // 
            this.OS_Country_V.AutoSize = true;
            this.OS_Country_V.BackColor = Color.Transparent;
            this.OS_Country_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_Country_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_Country_V.ImeMode = ImeMode.NoControl;
            this.OS_Country_V.Location = new Point(382, 194);
            this.OS_Country_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_Country_V.Name = "OS_Country_V";
            this.OS_Country_V.Size = new Size(37, 20);
            this.OS_Country_V.TabIndex = 9;
            this.OS_Country_V.Text = "N/A";
            // 
            // OS_Serial
            // 
            this.OS_Serial.AutoSize = true;
            this.OS_Serial.BackColor = Color.Transparent;
            this.OS_Serial.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_Serial.ImeMode = ImeMode.NoControl;
            this.OS_Serial.Location = new Point(10, 59);
            this.OS_Serial.Margin = new Padding(3, 0, 3, 25);
            this.OS_Serial.Name = "OS_Serial";
            this.OS_Serial.Size = new Size(99, 20);
            this.OS_Serial.TabIndex = 2;
            this.OS_Serial.Text = "Ürün Kimliği:";
            // 
            // OS_Serial_V
            // 
            this.OS_Serial_V.AutoSize = true;
            this.OS_Serial_V.BackColor = Color.Transparent;
            this.OS_Serial_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_Serial_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_Serial_V.ImeMode = ImeMode.NoControl;
            this.OS_Serial_V.Location = new Point(382, 59);
            this.OS_Serial_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_Serial_V.Name = "OS_Serial_V";
            this.OS_Serial_V.Size = new Size(37, 20);
            this.OS_Serial_V.TabIndex = 3;
            this.OS_Serial_V.Text = "N/A";
            // 
            // os_panel_4
            // 
            this.os_panel_4.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.os_panel_4.Controls.Add(this.OS_WinDefCoreIsolation);
            this.os_panel_4.Controls.Add(this.OS_WinDefCoreIsolation_V);
            this.os_panel_4.Controls.Add(this.OS_FirewallProgram);
            this.os_panel_4.Controls.Add(this.OS_FirewallProgram_V);
            this.os_panel_4.Controls.Add(this.OS_AntiSpywareProgram);
            this.os_panel_4.Controls.Add(this.OS_AVProgram);
            this.os_panel_4.Controls.Add(this.OS_ActivePowerScreenTimeOutP_V);
            this.os_panel_4.Controls.Add(this.OS_AntiSpywareProgram_V);
            this.os_panel_4.Controls.Add(this.OS_AVProgram_V);
            this.os_panel_4.Controls.Add(this.OS_ActivePower);
            this.os_panel_4.Controls.Add(this.OS_ActivePowerScreenTimeOutP);
            this.os_panel_4.Controls.Add(this.OS_ActivePower_V);
            this.os_panel_4.Controls.Add(this.OS_ActivePowerGUID);
            this.os_panel_4.Controls.Add(this.OS_ActivePowerGUID_V);
            this.os_panel_4.Dock = DockStyle.Top;
            this.os_panel_4.Location = new Point(4, 970);
            this.os_panel_4.Margin = new Padding(2, 1, 2, 1);
            this.os_panel_4.Name = "os_panel_4";
            this.os_panel_4.Size = new Size(784, 320);
            this.os_panel_4.TabIndex = 3;
            // 
            // OS_WinDefCoreIsolation
            // 
            this.OS_WinDefCoreIsolation.AutoSize = true;
            this.OS_WinDefCoreIsolation.BackColor = Color.Transparent;
            this.OS_WinDefCoreIsolation.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_WinDefCoreIsolation.ImeMode = ImeMode.NoControl;
            this.OS_WinDefCoreIsolation.Location = new Point(10, 149);
            this.OS_WinDefCoreIsolation.Margin = new Padding(3, 0, 3, 25);
            this.OS_WinDefCoreIsolation.Name = "OS_WinDefCoreIsolation";
            this.OS_WinDefCoreIsolation.Size = new Size(261, 20);
            this.OS_WinDefCoreIsolation.TabIndex = 6;
            this.OS_WinDefCoreIsolation.Text = "Windows Defender Çekirdek Yalıtımı:";
            // 
            // OS_WinDefCoreIsolation_V
            // 
            this.OS_WinDefCoreIsolation_V.AutoSize = true;
            this.OS_WinDefCoreIsolation_V.BackColor = Color.Transparent;
            this.OS_WinDefCoreIsolation_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_WinDefCoreIsolation_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_WinDefCoreIsolation_V.ImeMode = ImeMode.NoControl;
            this.OS_WinDefCoreIsolation_V.Location = new Point(382, 149);
            this.OS_WinDefCoreIsolation_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_WinDefCoreIsolation_V.Name = "OS_WinDefCoreIsolation_V";
            this.OS_WinDefCoreIsolation_V.Size = new Size(37, 20);
            this.OS_WinDefCoreIsolation_V.TabIndex = 7;
            this.OS_WinDefCoreIsolation_V.Text = "N/A";
            // 
            // OS_FirewallProgram
            // 
            this.OS_FirewallProgram.AutoSize = true;
            this.OS_FirewallProgram.BackColor = Color.Transparent;
            this.OS_FirewallProgram.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_FirewallProgram.ImeMode = ImeMode.NoControl;
            this.OS_FirewallProgram.Location = new Point(10, 59);
            this.OS_FirewallProgram.Margin = new Padding(3, 0, 3, 25);
            this.OS_FirewallProgram.Name = "OS_FirewallProgram";
            this.OS_FirewallProgram.Size = new Size(251, 20);
            this.OS_FirewallProgram.TabIndex = 2;
            this.OS_FirewallProgram.Text = "Yüklü Güvenlik Duvarı Programları:";
            // 
            // OS_FirewallProgram_V
            // 
            this.OS_FirewallProgram_V.AutoSize = true;
            this.OS_FirewallProgram_V.BackColor = Color.Transparent;
            this.OS_FirewallProgram_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_FirewallProgram_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_FirewallProgram_V.ImeMode = ImeMode.NoControl;
            this.OS_FirewallProgram_V.Location = new Point(382, 59);
            this.OS_FirewallProgram_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_FirewallProgram_V.Name = "OS_FirewallProgram_V";
            this.OS_FirewallProgram_V.Size = new Size(37, 20);
            this.OS_FirewallProgram_V.TabIndex = 3;
            this.OS_FirewallProgram_V.Text = "N/A";
            // 
            // OS_AntiSpywareProgram
            // 
            this.OS_AntiSpywareProgram.AutoSize = true;
            this.OS_AntiSpywareProgram.BackColor = Color.Transparent;
            this.OS_AntiSpywareProgram.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_AntiSpywareProgram.ImeMode = ImeMode.NoControl;
            this.OS_AntiSpywareProgram.Location = new Point(10, 104);
            this.OS_AntiSpywareProgram.Margin = new Padding(3, 0, 3, 25);
            this.OS_AntiSpywareProgram.Name = "OS_AntiSpywareProgram";
            this.OS_AntiSpywareProgram.Size = new Size(267, 20);
            this.OS_AntiSpywareProgram.TabIndex = 4;
            this.OS_AntiSpywareProgram.Text = "Yüklü Anti Casus Yazılımı Programları:";
            // 
            // OS_AVProgram
            // 
            this.OS_AVProgram.AutoSize = true;
            this.OS_AVProgram.BackColor = Color.Transparent;
            this.OS_AVProgram.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_AVProgram.ImeMode = ImeMode.NoControl;
            this.OS_AVProgram.Location = new Point(10, 14);
            this.OS_AVProgram.Margin = new Padding(3, 0, 3, 25);
            this.OS_AVProgram.Name = "OS_AVProgram";
            this.OS_AVProgram.Size = new Size(192, 20);
            this.OS_AVProgram.TabIndex = 0;
            this.OS_AVProgram.Text = "Yüklü Anti-Virüs Programı:";
            // 
            // OS_ActivePowerScreenTimeOutP_V
            // 
            this.OS_ActivePowerScreenTimeOutP_V.AutoSize = true;
            this.OS_ActivePowerScreenTimeOutP_V.BackColor = Color.Transparent;
            this.OS_ActivePowerScreenTimeOutP_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ActivePowerScreenTimeOutP_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_ActivePowerScreenTimeOutP_V.ImeMode = ImeMode.NoControl;
            this.OS_ActivePowerScreenTimeOutP_V.Location = new Point(382, 284);
            this.OS_ActivePowerScreenTimeOutP_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_ActivePowerScreenTimeOutP_V.Name = "OS_ActivePowerScreenTimeOutP_V";
            this.OS_ActivePowerScreenTimeOutP_V.Size = new Size(37, 20);
            this.OS_ActivePowerScreenTimeOutP_V.TabIndex = 13;
            this.OS_ActivePowerScreenTimeOutP_V.Text = "N/A";
            // 
            // OS_AntiSpywareProgram_V
            // 
            this.OS_AntiSpywareProgram_V.AutoSize = true;
            this.OS_AntiSpywareProgram_V.BackColor = Color.Transparent;
            this.OS_AntiSpywareProgram_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_AntiSpywareProgram_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_AntiSpywareProgram_V.ImeMode = ImeMode.NoControl;
            this.OS_AntiSpywareProgram_V.Location = new Point(382, 104);
            this.OS_AntiSpywareProgram_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_AntiSpywareProgram_V.Name = "OS_AntiSpywareProgram_V";
            this.OS_AntiSpywareProgram_V.Size = new Size(37, 20);
            this.OS_AntiSpywareProgram_V.TabIndex = 5;
            this.OS_AntiSpywareProgram_V.Text = "N/A";
            // 
            // OS_AVProgram_V
            // 
            this.OS_AVProgram_V.AutoSize = true;
            this.OS_AVProgram_V.BackColor = Color.Transparent;
            this.OS_AVProgram_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_AVProgram_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_AVProgram_V.ImeMode = ImeMode.NoControl;
            this.OS_AVProgram_V.Location = new Point(382, 14);
            this.OS_AVProgram_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_AVProgram_V.Name = "OS_AVProgram_V";
            this.OS_AVProgram_V.Size = new Size(37, 20);
            this.OS_AVProgram_V.TabIndex = 1;
            this.OS_AVProgram_V.Text = "N/A";
            // 
            // OS_ActivePower
            // 
            this.OS_ActivePower.AutoSize = true;
            this.OS_ActivePower.BackColor = Color.Transparent;
            this.OS_ActivePower.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ActivePower.ImeMode = ImeMode.NoControl;
            this.OS_ActivePower.Location = new Point(10, 194);
            this.OS_ActivePower.Margin = new Padding(3, 0, 3, 25);
            this.OS_ActivePower.Name = "OS_ActivePower";
            this.OS_ActivePower.Size = new Size(113, 20);
            this.OS_ActivePower.TabIndex = 8;
            this.OS_ActivePower.Text = "Aktif Güç Planı:";
            // 
            // OS_ActivePowerScreenTimeOutP
            // 
            this.OS_ActivePowerScreenTimeOutP.AutoSize = true;
            this.OS_ActivePowerScreenTimeOutP.BackColor = Color.Transparent;
            this.OS_ActivePowerScreenTimeOutP.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ActivePowerScreenTimeOutP.ImeMode = ImeMode.NoControl;
            this.OS_ActivePowerScreenTimeOutP.Location = new Point(10, 284);
            this.OS_ActivePowerScreenTimeOutP.Margin = new Padding(3, 0, 3, 25);
            this.OS_ActivePowerScreenTimeOutP.Name = "OS_ActivePowerScreenTimeOutP";
            this.OS_ActivePowerScreenTimeOutP.Size = new Size(205, 20);
            this.OS_ActivePowerScreenTimeOutP.TabIndex = 12;
            this.OS_ActivePowerScreenTimeOutP.Text = "Ekran Kapanma Süresi (Priz):";
            // 
            // OS_ActivePower_V
            // 
            this.OS_ActivePower_V.AutoSize = true;
            this.OS_ActivePower_V.BackColor = Color.Transparent;
            this.OS_ActivePower_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ActivePower_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_ActivePower_V.ImeMode = ImeMode.NoControl;
            this.OS_ActivePower_V.Location = new Point(382, 194);
            this.OS_ActivePower_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_ActivePower_V.Name = "OS_ActivePower_V";
            this.OS_ActivePower_V.Size = new Size(37, 20);
            this.OS_ActivePower_V.TabIndex = 9;
            this.OS_ActivePower_V.Text = "N/A";
            // 
            // OS_ActivePowerGUID
            // 
            this.OS_ActivePowerGUID.AutoSize = true;
            this.OS_ActivePowerGUID.BackColor = Color.Transparent;
            this.OS_ActivePowerGUID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ActivePowerGUID.ImeMode = ImeMode.NoControl;
            this.OS_ActivePowerGUID.Location = new Point(10, 239);
            this.OS_ActivePowerGUID.Margin = new Padding(3, 0, 3, 25);
            this.OS_ActivePowerGUID.Name = "OS_ActivePowerGUID";
            this.OS_ActivePowerGUID.Size = new Size(153, 20);
            this.OS_ActivePowerGUID.TabIndex = 10;
            this.OS_ActivePowerGUID.Text = "Aktif Güç Planı GUID:";
            // 
            // OS_ActivePowerGUID_V
            // 
            this.OS_ActivePowerGUID_V.AutoSize = true;
            this.OS_ActivePowerGUID_V.BackColor = Color.Transparent;
            this.OS_ActivePowerGUID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_ActivePowerGUID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_ActivePowerGUID_V.ImeMode = ImeMode.NoControl;
            this.OS_ActivePowerGUID_V.Location = new Point(382, 239);
            this.OS_ActivePowerGUID_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_ActivePowerGUID_V.Name = "OS_ActivePowerGUID_V";
            this.OS_ActivePowerGUID_V.Size = new Size(37, 20);
            this.OS_ActivePowerGUID_V.TabIndex = 11;
            this.OS_ActivePowerGUID_V.Text = "N/A";
            // 
            // os_panel_3
            // 
            this.os_panel_3.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.os_panel_3.BackgroundImageLayout = ImageLayout.Zoom;
            this.os_panel_3.Controls.Add(this.OS_PrimaryOS_V);
            this.os_panel_3.Controls.Add(this.OS_SystemWorkTime_V);
            this.os_panel_3.Controls.Add(this.OS_FastBoot_V);
            this.os_panel_3.Controls.Add(this.OS_PrimaryOS);
            this.os_panel_3.Controls.Add(this.OS_FastBoot);
            this.os_panel_3.Controls.Add(this.OS_Install_V);
            this.os_panel_3.Controls.Add(this.OS_SystemLastShutDown_V);
            this.os_panel_3.Controls.Add(this.OS_LastBootTime);
            this.os_panel_3.Controls.Add(this.OS_SystemWorkTime);
            this.os_panel_3.Controls.Add(this.OS_SystemLastShutDown);
            this.os_panel_3.Controls.Add(this.OS_LastBootTime_V);
            this.os_panel_3.Controls.Add(this.OS_PortableOS);
            this.os_panel_3.Controls.Add(this.OS_PortableOS_V);
            this.os_panel_3.Controls.Add(this.OS_Install);
            this.os_panel_3.Dock = DockStyle.Top;
            this.os_panel_3.Location = new Point(4, 648);
            this.os_panel_3.Margin = new Padding(2, 1, 2, 1);
            this.os_panel_3.Name = "os_panel_3";
            this.os_panel_3.Size = new Size(784, 320);
            this.os_panel_3.TabIndex = 2;
            // 
            // OS_PrimaryOS_V
            // 
            this.OS_PrimaryOS_V.AutoSize = true;
            this.OS_PrimaryOS_V.BackColor = Color.Transparent;
            this.OS_PrimaryOS_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_PrimaryOS_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_PrimaryOS_V.ImeMode = ImeMode.NoControl;
            this.OS_PrimaryOS_V.Location = new Point(382, 194);
            this.OS_PrimaryOS_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_PrimaryOS_V.Name = "OS_PrimaryOS_V";
            this.OS_PrimaryOS_V.Size = new Size(37, 20);
            this.OS_PrimaryOS_V.TabIndex = 9;
            this.OS_PrimaryOS_V.Text = "N/A";
            // 
            // OS_SystemWorkTime_V
            // 
            this.OS_SystemWorkTime_V.AutoSize = true;
            this.OS_SystemWorkTime_V.BackColor = Color.Transparent;
            this.OS_SystemWorkTime_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_SystemWorkTime_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_SystemWorkTime_V.ImeMode = ImeMode.NoControl;
            this.OS_SystemWorkTime_V.Location = new Point(382, 14);
            this.OS_SystemWorkTime_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_SystemWorkTime_V.Name = "OS_SystemWorkTime_V";
            this.OS_SystemWorkTime_V.Size = new Size(37, 20);
            this.OS_SystemWorkTime_V.TabIndex = 1;
            this.OS_SystemWorkTime_V.Text = "N/A";
            // 
            // OS_FastBoot_V
            // 
            this.OS_FastBoot_V.AutoSize = true;
            this.OS_FastBoot_V.BackColor = Color.Transparent;
            this.OS_FastBoot_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_FastBoot_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_FastBoot_V.ImeMode = ImeMode.NoControl;
            this.OS_FastBoot_V.Location = new Point(382, 284);
            this.OS_FastBoot_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_FastBoot_V.Name = "OS_FastBoot_V";
            this.OS_FastBoot_V.Size = new Size(37, 20);
            this.OS_FastBoot_V.TabIndex = 13;
            this.OS_FastBoot_V.Text = "N/A";
            // 
            // OS_PrimaryOS
            // 
            this.OS_PrimaryOS.AutoSize = true;
            this.OS_PrimaryOS.BackColor = Color.Transparent;
            this.OS_PrimaryOS.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_PrimaryOS.ImeMode = ImeMode.NoControl;
            this.OS_PrimaryOS.Location = new Point(10, 194);
            this.OS_PrimaryOS.Margin = new Padding(3, 0, 3, 25);
            this.OS_PrimaryOS.Name = "OS_PrimaryOS";
            this.OS_PrimaryOS.Size = new Size(160, 20);
            this.OS_PrimaryOS.TabIndex = 8;
            this.OS_PrimaryOS.Text = "Birincil İşletim Sistemi:";
            // 
            // OS_FastBoot
            // 
            this.OS_FastBoot.AutoSize = true;
            this.OS_FastBoot.BackColor = Color.Transparent;
            this.OS_FastBoot.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_FastBoot.ImeMode = ImeMode.NoControl;
            this.OS_FastBoot.Location = new Point(10, 284);
            this.OS_FastBoot.Margin = new Padding(3, 0, 3, 25);
            this.OS_FastBoot.Name = "OS_FastBoot";
            this.OS_FastBoot.Size = new Size(169, 20);
            this.OS_FastBoot.TabIndex = 12;
            this.OS_FastBoot.Text = "Hızlı Başlatma Durumu:";
            // 
            // OS_Install_V
            // 
            this.OS_Install_V.AutoSize = true;
            this.OS_Install_V.BackColor = Color.Transparent;
            this.OS_Install_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_Install_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_Install_V.ImeMode = ImeMode.NoControl;
            this.OS_Install_V.Location = new Point(382, 149);
            this.OS_Install_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_Install_V.Name = "OS_Install_V";
            this.OS_Install_V.Size = new Size(37, 20);
            this.OS_Install_V.TabIndex = 7;
            this.OS_Install_V.Text = "N/A";
            // 
            // OS_SystemLastShutDown_V
            // 
            this.OS_SystemLastShutDown_V.AutoSize = true;
            this.OS_SystemLastShutDown_V.BackColor = Color.Transparent;
            this.OS_SystemLastShutDown_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_SystemLastShutDown_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_SystemLastShutDown_V.ImeMode = ImeMode.NoControl;
            this.OS_SystemLastShutDown_V.Location = new Point(382, 104);
            this.OS_SystemLastShutDown_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_SystemLastShutDown_V.Name = "OS_SystemLastShutDown_V";
            this.OS_SystemLastShutDown_V.Size = new Size(37, 20);
            this.OS_SystemLastShutDown_V.TabIndex = 5;
            this.OS_SystemLastShutDown_V.Text = "N/A";
            // 
            // OS_LastBootTime
            // 
            this.OS_LastBootTime.AutoSize = true;
            this.OS_LastBootTime.BackColor = Color.Transparent;
            this.OS_LastBootTime.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_LastBootTime.ImeMode = ImeMode.NoControl;
            this.OS_LastBootTime.Location = new Point(10, 59);
            this.OS_LastBootTime.Margin = new Padding(3, 0, 3, 25);
            this.OS_LastBootTime.Name = "OS_LastBootTime";
            this.OS_LastBootTime.Size = new Size(176, 20);
            this.OS_LastBootTime.TabIndex = 2;
            this.OS_LastBootTime.Text = "Son Önyükleme Zamanı:";
            // 
            // OS_SystemWorkTime
            // 
            this.OS_SystemWorkTime.AutoSize = true;
            this.OS_SystemWorkTime.BackColor = Color.Transparent;
            this.OS_SystemWorkTime.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_SystemWorkTime.ImeMode = ImeMode.NoControl;
            this.OS_SystemWorkTime.Location = new Point(10, 14);
            this.OS_SystemWorkTime.Margin = new Padding(3, 0, 3, 25);
            this.OS_SystemWorkTime.Name = "OS_SystemWorkTime";
            this.OS_SystemWorkTime.Size = new Size(168, 20);
            this.OS_SystemWorkTime.TabIndex = 0;
            this.OS_SystemWorkTime.Text = "Sistem Çalışma Zamanı:";
            // 
            // OS_SystemLastShutDown
            // 
            this.OS_SystemLastShutDown.AutoSize = true;
            this.OS_SystemLastShutDown.BackColor = Color.Transparent;
            this.OS_SystemLastShutDown.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_SystemLastShutDown.ImeMode = ImeMode.NoControl;
            this.OS_SystemLastShutDown.Location = new Point(10, 104);
            this.OS_SystemLastShutDown.Margin = new Padding(3, 0, 3, 25);
            this.OS_SystemLastShutDown.Name = "OS_SystemLastShutDown";
            this.OS_SystemLastShutDown.Size = new Size(206, 20);
            this.OS_SystemLastShutDown.TabIndex = 4;
            this.OS_SystemLastShutDown.Text = "Sistem Son Kapatma Zamanı:";
            // 
            // OS_LastBootTime_V
            // 
            this.OS_LastBootTime_V.AutoSize = true;
            this.OS_LastBootTime_V.BackColor = Color.Transparent;
            this.OS_LastBootTime_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_LastBootTime_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_LastBootTime_V.ImeMode = ImeMode.NoControl;
            this.OS_LastBootTime_V.Location = new Point(382, 59);
            this.OS_LastBootTime_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_LastBootTime_V.Name = "OS_LastBootTime_V";
            this.OS_LastBootTime_V.Size = new Size(37, 20);
            this.OS_LastBootTime_V.TabIndex = 3;
            this.OS_LastBootTime_V.Text = "N/A";
            // 
            // OS_PortableOS
            // 
            this.OS_PortableOS.AutoSize = true;
            this.OS_PortableOS.BackColor = Color.Transparent;
            this.OS_PortableOS.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_PortableOS.ImeMode = ImeMode.NoControl;
            this.OS_PortableOS.Location = new Point(10, 239);
            this.OS_PortableOS.Margin = new Padding(3, 0, 3, 25);
            this.OS_PortableOS.Name = "OS_PortableOS";
            this.OS_PortableOS.Size = new Size(182, 20);
            this.OS_PortableOS.TabIndex = 10;
            this.OS_PortableOS.Text = "Taşınabilir İşletim Sistemi:";
            // 
            // OS_PortableOS_V
            // 
            this.OS_PortableOS_V.AutoSize = true;
            this.OS_PortableOS_V.BackColor = Color.Transparent;
            this.OS_PortableOS_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_PortableOS_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_PortableOS_V.ImeMode = ImeMode.NoControl;
            this.OS_PortableOS_V.Location = new Point(382, 239);
            this.OS_PortableOS_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_PortableOS_V.Name = "OS_PortableOS_V";
            this.OS_PortableOS_V.Size = new Size(37, 20);
            this.OS_PortableOS_V.TabIndex = 11;
            this.OS_PortableOS_V.Text = "N/A";
            // 
            // OS_Install
            // 
            this.OS_Install.AutoSize = true;
            this.OS_Install.BackColor = Color.Transparent;
            this.OS_Install.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_Install.ImeMode = ImeMode.NoControl;
            this.OS_Install.Location = new Point(10, 149);
            this.OS_Install.Margin = new Padding(3, 0, 3, 25);
            this.OS_Install.Name = "OS_Install";
            this.OS_Install.Size = new Size(161, 20);
            this.OS_Install.TabIndex = 6;
            this.OS_Install.Text = "Sistem Yükleme Tarihi:";
            // 
            // os_panel_6
            // 
            this.os_panel_6.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.os_panel_6.Controls.Add(this.OS_ScrollTop);
            this.os_panel_6.Controls.Add(this.OS_RecoveryModeBtn);
            this.os_panel_6.Controls.Add(this.os_minidump_panel_1);
            this.os_panel_6.Controls.Add(this.OS_Wallpaper_V);
            this.os_panel_6.Controls.Add(this.OS_WinLicenseVerifiURL);
            this.os_panel_6.Controls.Add(this.OS_WinLicenseURL);
            this.os_panel_6.Controls.Add(this.os_wallpaper_panel_1);
            this.os_panel_6.Controls.Add(this.OS_BSODDate);
            this.os_panel_6.Controls.Add(this.OS_WinLicenseURL_V);
            this.os_panel_6.Controls.Add(this.OS_WinLicenseVerifiURL_V);
            this.os_panel_6.Controls.Add(this.OS_NETFrameworkVersion);
            this.os_panel_6.Controls.Add(this.OS_NETFrameworkVersion_V);
            this.os_panel_6.Controls.Add(this.OS_Minidump_V);
            this.os_panel_6.Controls.Add(this.OS_BSODDate_V);
            this.os_panel_6.Dock = DockStyle.Top;
            this.os_panel_6.Location = new Point(4, 1614);
            this.os_panel_6.Margin = new Padding(2, 1, 2, 1);
            this.os_panel_6.Name = "os_panel_6";
            this.os_panel_6.Size = new Size(784, 340);
            this.os_panel_6.TabIndex = 5;
            // 
            // OS_ScrollTop
            // 
            this.OS_ScrollTop.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.OS_ScrollTop.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_ScrollTop.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_ScrollTop.BorderColor = Color.DodgerBlue;
            this.OS_ScrollTop.BorderRadius = 10;
            this.OS_ScrollTop.BorderSize = 0;
            this.OS_ScrollTop.Cursor = Cursors.Hand;
            this.OS_ScrollTop.FlatAppearance.BorderSize = 0;
            this.OS_ScrollTop.FlatStyle = FlatStyle.Flat;
            this.OS_ScrollTop.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.OS_ScrollTop.ForeColor = Color.White;
            this.OS_ScrollTop.ImageAlign = ContentAlignment.MiddleLeft;
            this.OS_ScrollTop.Location = new Point(754, 293);
            this.OS_ScrollTop.Name = "OS_ScrollTop";
            this.OS_ScrollTop.Padding = new Padding(5, 0, 5, 0);
            this.OS_ScrollTop.Size = new Size(34, 34);
            this.OS_ScrollTop.TabIndex = 13;
            this.OS_ScrollTop.TextColor = Color.White;
            this.OS_ScrollTop.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.OS_ScrollTop.UseVisualStyleBackColor = false;
            // 
            // OS_RecoveryModeBtn
            // 
            this.OS_RecoveryModeBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_RecoveryModeBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_RecoveryModeBtn.BorderColor = Color.DodgerBlue;
            this.OS_RecoveryModeBtn.BorderRadius = 10;
            this.OS_RecoveryModeBtn.BorderSize = 0;
            this.OS_RecoveryModeBtn.Cursor = Cursors.Hand;
            this.OS_RecoveryModeBtn.FlatAppearance.BorderSize = 0;
            this.OS_RecoveryModeBtn.FlatStyle = FlatStyle.Flat;
            this.OS_RecoveryModeBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.OS_RecoveryModeBtn.ForeColor = Color.White;
            this.OS_RecoveryModeBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.OS_RecoveryModeBtn.Location = new Point(14, 287);
            this.OS_RecoveryModeBtn.Name = "OS_RecoveryModeBtn";
            this.OS_RecoveryModeBtn.Padding = new Padding(5, 0, 5, 0);
            this.OS_RecoveryModeBtn.Size = new Size(190, 36);
            this.OS_RecoveryModeBtn.TabIndex = 12;
            this.OS_RecoveryModeBtn.Text = "Recovery Mode Open";
            this.OS_RecoveryModeBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.OS_RecoveryModeBtn.TextColor = Color.White;
            this.OS_RecoveryModeBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.OS_RecoveryModeBtn.UseVisualStyleBackColor = false;
            this.OS_RecoveryModeBtn.Click += new EventHandler(this.OS_RecoveryModeBtn_Click);
            // 
            // os_minidump_panel_1
            // 
            this.os_minidump_panel_1.Controls.Add(this.OS_Minidump);
            this.os_minidump_panel_1.Controls.Add(this.OS_MinidumpOpen);
            this.os_minidump_panel_1.Controls.Add(this.OS_BSoDZIP);
            this.os_minidump_panel_1.Location = new Point(10, 149);
            this.os_minidump_panel_1.Name = "os_minidump_panel_1";
            this.os_minidump_panel_1.Size = new Size(360, 20);
            this.os_minidump_panel_1.TabIndex = 6;
            // 
            // OS_Minidump
            // 
            this.OS_Minidump.AutoSize = true;
            this.OS_Minidump.BackColor = Color.Transparent;
            this.OS_Minidump.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_Minidump.ImeMode = ImeMode.NoControl;
            this.OS_Minidump.Location = new Point(0, 0);
            this.OS_Minidump.Margin = new Padding(0);
            this.OS_Minidump.Name = "OS_Minidump";
            this.OS_Minidump.Size = new Size(132, 20);
            this.OS_Minidump.TabIndex = 0;
            this.OS_Minidump.Text = "Mavi Ekran Sayısı:";
            this.OS_Minidump.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // OS_MinidumpOpen
            // 
            this.OS_MinidumpOpen.BackColor = Color.Transparent;
            this.OS_MinidumpOpen.BackgroundImageLayout = ImageLayout.Zoom;
            this.OS_MinidumpOpen.Cursor = Cursors.Hand;
            this.OS_MinidumpOpen.Dock = DockStyle.Left;
            this.OS_MinidumpOpen.ImeMode = ImeMode.NoControl;
            this.OS_MinidumpOpen.Location = new Point(135, 0);
            this.OS_MinidumpOpen.Margin = new Padding(3, 0, 3, 0);
            this.OS_MinidumpOpen.Name = "OS_MinidumpOpen";
            this.OS_MinidumpOpen.Size = new Size(20, 20);
            this.OS_MinidumpOpen.SizeMode = PictureBoxSizeMode.Zoom;
            this.OS_MinidumpOpen.TabIndex = 76;
            this.OS_MinidumpOpen.TabStop = false;
            this.OS_MinidumpOpen.Visible = false;
            this.OS_MinidumpOpen.Click += new EventHandler(this.OS_MinidumpOpen_Click);
            // 
            // OS_BSoDZIP
            // 
            this.OS_BSoDZIP.BackColor = Color.Transparent;
            this.OS_BSoDZIP.BackgroundImageLayout = ImageLayout.Zoom;
            this.OS_BSoDZIP.Cursor = Cursors.Hand;
            this.OS_BSoDZIP.Dock = DockStyle.Left;
            this.OS_BSoDZIP.ImeMode = ImeMode.NoControl;
            this.OS_BSoDZIP.Location = new Point(161, 0);
            this.OS_BSoDZIP.Margin = new Padding(3, 0, 3, 0);
            this.OS_BSoDZIP.Name = "OS_BSoDZIP";
            this.OS_BSoDZIP.Size = new Size(20, 20);
            this.OS_BSoDZIP.SizeMode = PictureBoxSizeMode.Zoom;
            this.OS_BSoDZIP.TabIndex = 77;
            this.OS_BSoDZIP.TabStop = false;
            this.OS_BSoDZIP.Visible = false;
            this.OS_BSoDZIP.Click += new EventHandler(this.OS_BSoDZIP_Click);
            // 
            // OS_Wallpaper_V
            // 
            this.OS_Wallpaper_V.AutoSize = true;
            this.OS_Wallpaper_V.BackColor = Color.Transparent;
            this.OS_Wallpaper_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_Wallpaper_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_Wallpaper_V.ImeMode = ImeMode.NoControl;
            this.OS_Wallpaper_V.Location = new Point(382, 239);
            this.OS_Wallpaper_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_Wallpaper_V.Name = "OS_Wallpaper_V";
            this.OS_Wallpaper_V.Size = new Size(37, 20);
            this.OS_Wallpaper_V.TabIndex = 11;
            this.OS_Wallpaper_V.Text = "N/A";
            // 
            // OS_WinLicenseVerifiURL
            // 
            this.OS_WinLicenseVerifiURL.AutoSize = true;
            this.OS_WinLicenseVerifiURL.BackColor = Color.Transparent;
            this.OS_WinLicenseVerifiURL.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_WinLicenseVerifiURL.ImeMode = ImeMode.NoControl;
            this.OS_WinLicenseVerifiURL.Location = new Point(10, 59);
            this.OS_WinLicenseVerifiURL.Margin = new Padding(3, 0, 3, 25);
            this.OS_WinLicenseVerifiURL.Name = "OS_WinLicenseVerifiURL";
            this.OS_WinLicenseVerifiURL.Size = new Size(239, 20);
            this.OS_WinLicenseVerifiURL.TabIndex = 2;
            this.OS_WinLicenseVerifiURL.Text = "Aktivasyon Doğrulama Sunucusu:";
            // 
            // OS_WinLicenseURL
            // 
            this.OS_WinLicenseURL.AutoSize = true;
            this.OS_WinLicenseURL.BackColor = Color.Transparent;
            this.OS_WinLicenseURL.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_WinLicenseURL.ImeMode = ImeMode.NoControl;
            this.OS_WinLicenseURL.Location = new Point(10, 14);
            this.OS_WinLicenseURL.Margin = new Padding(3, 0, 3, 25);
            this.OS_WinLicenseURL.Name = "OS_WinLicenseURL";
            this.OS_WinLicenseURL.Size = new Size(158, 20);
            this.OS_WinLicenseURL.TabIndex = 0;
            this.OS_WinLicenseURL.Text = "Aktivasyon Sunucusu:";
            this.OS_WinLicenseURL.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // os_wallpaper_panel_1
            // 
            this.os_wallpaper_panel_1.Controls.Add(this.OS_Wallpaper);
            this.os_wallpaper_panel_1.Controls.Add(this.OS_WallpaperPreview);
            this.os_wallpaper_panel_1.Controls.Add(this.OS_WallpaperOpen);
            this.os_wallpaper_panel_1.Location = new Point(10, 239);
            this.os_wallpaper_panel_1.Margin = new Padding(3, 0, 3, 25);
            this.os_wallpaper_panel_1.Name = "os_wallpaper_panel_1";
            this.os_wallpaper_panel_1.Size = new Size(360, 20);
            this.os_wallpaper_panel_1.TabIndex = 10;
            // 
            // OS_Wallpaper
            // 
            this.OS_Wallpaper.AutoSize = true;
            this.OS_Wallpaper.BackColor = Color.Transparent;
            this.OS_Wallpaper.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_Wallpaper.ImeMode = ImeMode.NoControl;
            this.OS_Wallpaper.Location = new Point(0, 0);
            this.OS_Wallpaper.Margin = new Padding(0);
            this.OS_Wallpaper.Name = "OS_Wallpaper";
            this.OS_Wallpaper.Size = new Size(102, 20);
            this.OS_Wallpaper.TabIndex = 0;
            this.OS_Wallpaper.Text = "Duvar Kağıdı:";
            this.OS_Wallpaper.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // OS_WallpaperPreview
            // 
            this.OS_WallpaperPreview.BackColor = Color.Transparent;
            this.OS_WallpaperPreview.BackgroundImageLayout = ImageLayout.Zoom;
            this.OS_WallpaperPreview.Cursor = Cursors.Hand;
            this.OS_WallpaperPreview.Dock = DockStyle.Left;
            this.OS_WallpaperPreview.ImeMode = ImeMode.NoControl;
            this.OS_WallpaperPreview.Location = new Point(105, 0);
            this.OS_WallpaperPreview.Margin = new Padding(3, 0, 3, 0);
            this.OS_WallpaperPreview.Name = "OS_WallpaperPreview";
            this.OS_WallpaperPreview.Size = new Size(20, 20);
            this.OS_WallpaperPreview.SizeMode = PictureBoxSizeMode.Zoom;
            this.OS_WallpaperPreview.TabIndex = 77;
            this.OS_WallpaperPreview.TabStop = false;
            this.OS_WallpaperPreview.Click += new EventHandler(this.OS_WallpaperPreview_Click);
            // 
            // OS_WallpaperOpen
            // 
            this.OS_WallpaperOpen.BackColor = Color.Transparent;
            this.OS_WallpaperOpen.BackgroundImageLayout = ImageLayout.Zoom;
            this.OS_WallpaperOpen.Cursor = Cursors.Hand;
            this.OS_WallpaperOpen.Dock = DockStyle.Left;
            this.OS_WallpaperOpen.ImeMode = ImeMode.NoControl;
            this.OS_WallpaperOpen.Location = new Point(131, 0);
            this.OS_WallpaperOpen.Margin = new Padding(3, 0, 3, 0);
            this.OS_WallpaperOpen.Name = "OS_WallpaperOpen";
            this.OS_WallpaperOpen.Size = new Size(20, 20);
            this.OS_WallpaperOpen.SizeMode = PictureBoxSizeMode.Zoom;
            this.OS_WallpaperOpen.TabIndex = 76;
            this.OS_WallpaperOpen.TabStop = false;
            this.OS_WallpaperOpen.Click += new EventHandler(this.OS_WallpaperOpen_Click);
            // 
            // OS_BSODDate
            // 
            this.OS_BSODDate.AutoSize = true;
            this.OS_BSODDate.BackColor = Color.Transparent;
            this.OS_BSODDate.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_BSODDate.ImeMode = ImeMode.NoControl;
            this.OS_BSODDate.Location = new Point(10, 194);
            this.OS_BSODDate.Margin = new Padding(3, 0, 3, 25);
            this.OS_BSODDate.Name = "OS_BSODDate";
            this.OS_BSODDate.Size = new Size(175, 20);
            this.OS_BSODDate.TabIndex = 8;
            this.OS_BSODDate.Text = "Son Mavi Ekran Zamanı:";
            // 
            // OS_WinLicenseURL_V
            // 
            this.OS_WinLicenseURL_V.AutoSize = true;
            this.OS_WinLicenseURL_V.BackColor = Color.Transparent;
            this.OS_WinLicenseURL_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_WinLicenseURL_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_WinLicenseURL_V.ImeMode = ImeMode.NoControl;
            this.OS_WinLicenseURL_V.Location = new Point(382, 14);
            this.OS_WinLicenseURL_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_WinLicenseURL_V.Name = "OS_WinLicenseURL_V";
            this.OS_WinLicenseURL_V.Size = new Size(37, 20);
            this.OS_WinLicenseURL_V.TabIndex = 1;
            this.OS_WinLicenseURL_V.Text = "N/A";
            // 
            // OS_WinLicenseVerifiURL_V
            // 
            this.OS_WinLicenseVerifiURL_V.AutoSize = true;
            this.OS_WinLicenseVerifiURL_V.BackColor = Color.Transparent;
            this.OS_WinLicenseVerifiURL_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_WinLicenseVerifiURL_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_WinLicenseVerifiURL_V.ImeMode = ImeMode.NoControl;
            this.OS_WinLicenseVerifiURL_V.Location = new Point(382, 59);
            this.OS_WinLicenseVerifiURL_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_WinLicenseVerifiURL_V.Name = "OS_WinLicenseVerifiURL_V";
            this.OS_WinLicenseVerifiURL_V.Size = new Size(37, 20);
            this.OS_WinLicenseVerifiURL_V.TabIndex = 3;
            this.OS_WinLicenseVerifiURL_V.Text = "N/A";
            // 
            // OS_NETFrameworkVersion
            // 
            this.OS_NETFrameworkVersion.AutoSize = true;
            this.OS_NETFrameworkVersion.BackColor = Color.Transparent;
            this.OS_NETFrameworkVersion.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_NETFrameworkVersion.ImeMode = ImeMode.NoControl;
            this.OS_NETFrameworkVersion.Location = new Point(10, 104);
            this.OS_NETFrameworkVersion.Margin = new Padding(3, 0, 3, 25);
            this.OS_NETFrameworkVersion.Name = "OS_NETFrameworkVersion";
            this.OS_NETFrameworkVersion.Size = new Size(184, 20);
            this.OS_NETFrameworkVersion.TabIndex = 4;
            this.OS_NETFrameworkVersion.Text = ".NET Framework Sürümü:";
            // 
            // OS_NETFrameworkVersion_V
            // 
            this.OS_NETFrameworkVersion_V.AutoSize = true;
            this.OS_NETFrameworkVersion_V.BackColor = Color.Transparent;
            this.OS_NETFrameworkVersion_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_NETFrameworkVersion_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_NETFrameworkVersion_V.ImeMode = ImeMode.NoControl;
            this.OS_NETFrameworkVersion_V.Location = new Point(382, 104);
            this.OS_NETFrameworkVersion_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_NETFrameworkVersion_V.Name = "OS_NETFrameworkVersion_V";
            this.OS_NETFrameworkVersion_V.Size = new Size(37, 20);
            this.OS_NETFrameworkVersion_V.TabIndex = 5;
            this.OS_NETFrameworkVersion_V.Text = "N/A";
            // 
            // OS_Minidump_V
            // 
            this.OS_Minidump_V.AutoSize = true;
            this.OS_Minidump_V.BackColor = Color.Transparent;
            this.OS_Minidump_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_Minidump_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_Minidump_V.ImeMode = ImeMode.NoControl;
            this.OS_Minidump_V.Location = new Point(382, 149);
            this.OS_Minidump_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_Minidump_V.Name = "OS_Minidump_V";
            this.OS_Minidump_V.Size = new Size(37, 20);
            this.OS_Minidump_V.TabIndex = 7;
            this.OS_Minidump_V.Text = "N/A";
            // 
            // OS_BSODDate_V
            // 
            this.OS_BSODDate_V.AutoSize = true;
            this.OS_BSODDate_V.BackColor = Color.Transparent;
            this.OS_BSODDate_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.OS_BSODDate_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OS_BSODDate_V.ImeMode = ImeMode.NoControl;
            this.OS_BSODDate_V.Location = new Point(382, 194);
            this.OS_BSODDate_V.Margin = new Padding(3, 0, 3, 25);
            this.OS_BSODDate_V.Name = "OS_BSODDate_V";
            this.OS_BSODDate_V.Size = new Size(37, 20);
            this.OS_BSODDate_V.TabIndex = 9;
            this.OS_BSODDate_V.Text = "N/A";
            // 
            // MB
            // 
            this.MB.AutoScroll = true;
            this.MB.Controls.Add(this.MB_TLP);
            this.MB.Location = new Point(4, 5);
            this.MB.Name = "MB";
            this.MB.Size = new Size(809, 550);
            this.MB.TabIndex = 1;
            this.MB.Text = "MB";
            this.MB.UseVisualStyleBackColor = true;
            // 
            // MB_TLP
            // 
            this.MB_TLP.AutoSize = true;
            this.MB_TLP.ColumnCount = 1;
            this.MB_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.MB_TLP.Controls.Add(this.mb_panel_1, 0, 0);
            this.MB_TLP.Controls.Add(this.mb_panel_3, 0, 2);
            this.MB_TLP.Controls.Add(this.mb_panel_2, 0, 1);
            this.MB_TLP.Dock = DockStyle.Top;
            this.MB_TLP.Location = new Point(0, 0);
            this.MB_TLP.Name = "MB_TLP";
            this.MB_TLP.Padding = new Padding(2, 3, 2, 3);
            this.MB_TLP.RowCount = 3;
            this.MB_TLP.RowStyles.Add(new RowStyle());
            this.MB_TLP.RowStyles.Add(new RowStyle());
            this.MB_TLP.RowStyles.Add(new RowStyle());
            this.MB_TLP.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            this.MB_TLP.Size = new Size(792, 1267);
            this.MB_TLP.TabIndex = 2;
            // 
            // mb_panel_1
            // 
            this.mb_panel_1.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.mb_panel_1.BackgroundImageLayout = ImageLayout.Zoom;
            this.mb_panel_1.Controls.Add(this.MB_DeviceSerialNumber);
            this.mb_panel_1.Controls.Add(this.MB_DeviceSerialNumber_V);
            this.mb_panel_1.Controls.Add(this.MB_SystemModel_V);
            this.mb_panel_1.Controls.Add(this.MB_SystemModel);
            this.mb_panel_1.Controls.Add(this.MB_SystemModelFamily);
            this.mb_panel_1.Controls.Add(this.MB_SystemModelFamily_V);
            this.mb_panel_1.Controls.Add(this.MB_SystemModelMan);
            this.mb_panel_1.Controls.Add(this.MB_SystemModelMan_V);
            this.mb_panel_1.Controls.Add(this.MB_SystemSKU);
            this.mb_panel_1.Controls.Add(this.MB_SystemSKU_V);
            this.mb_panel_1.Controls.Add(this.MB_SystemFamily);
            this.mb_panel_1.Controls.Add(this.MB_SystemFamily_V);
            this.mb_panel_1.Controls.Add(this.MB_MotherBoardName);
            this.mb_panel_1.Controls.Add(this.MB_MotherBoardName_V);
            this.mb_panel_1.Controls.Add(this.MB_Chipset);
            this.mb_panel_1.Controls.Add(this.MB_MotherBoardMan);
            this.mb_panel_1.Controls.Add(this.MB_Chipset_V);
            this.mb_panel_1.Controls.Add(this.MB_MotherBoardMan_V);
            this.mb_panel_1.Controls.Add(this.MB_MotherBoardSerial);
            this.mb_panel_1.Controls.Add(this.MB_MotherBoardSerial_V);
            this.mb_panel_1.Dock = DockStyle.Top;
            this.mb_panel_1.Location = new Point(4, 4);
            this.mb_panel_1.Margin = new Padding(2, 1, 2, 1);
            this.mb_panel_1.Name = "mb_panel_1";
            this.mb_panel_1.Size = new Size(784, 458);
            this.mb_panel_1.TabIndex = 0;
            // 
            // MB_DeviceSerialNumber
            // 
            this.MB_DeviceSerialNumber.AutoSize = true;
            this.MB_DeviceSerialNumber.BackColor = Color.Transparent;
            this.MB_DeviceSerialNumber.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_DeviceSerialNumber.ImeMode = ImeMode.NoControl;
            this.MB_DeviceSerialNumber.Location = new Point(10, 283);
            this.MB_DeviceSerialNumber.Margin = new Padding(3, 0, 3, 25);
            this.MB_DeviceSerialNumber.Name = "MB_DeviceSerialNumber";
            this.MB_DeviceSerialNumber.Size = new Size(150, 20);
            this.MB_DeviceSerialNumber.TabIndex = 12;
            this.MB_DeviceSerialNumber.Text = "Cihaz Seri Numarası:";
            // 
            // MB_DeviceSerialNumber_V
            // 
            this.MB_DeviceSerialNumber_V.AutoSize = true;
            this.MB_DeviceSerialNumber_V.BackColor = Color.Transparent;
            this.MB_DeviceSerialNumber_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_DeviceSerialNumber_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_DeviceSerialNumber_V.ImeMode = ImeMode.NoControl;
            this.MB_DeviceSerialNumber_V.Location = new Point(382, 283);
            this.MB_DeviceSerialNumber_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_DeviceSerialNumber_V.Name = "MB_DeviceSerialNumber_V";
            this.MB_DeviceSerialNumber_V.Size = new Size(37, 20);
            this.MB_DeviceSerialNumber_V.TabIndex = 13;
            this.MB_DeviceSerialNumber_V.Text = "N/A";
            // 
            // MB_SystemModel_V
            // 
            this.MB_SystemModel_V.AutoSize = true;
            this.MB_SystemModel_V.BackColor = Color.Transparent;
            this.MB_SystemModel_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_SystemModel_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_SystemModel_V.ImeMode = ImeMode.NoControl;
            this.MB_SystemModel_V.Location = new Point(382, 238);
            this.MB_SystemModel_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_SystemModel_V.Name = "MB_SystemModel_V";
            this.MB_SystemModel_V.Size = new Size(37, 20);
            this.MB_SystemModel_V.TabIndex = 11;
            this.MB_SystemModel_V.Text = "N/A";
            // 
            // MB_SystemModel
            // 
            this.MB_SystemModel.AutoSize = true;
            this.MB_SystemModel.BackColor = Color.Transparent;
            this.MB_SystemModel.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_SystemModel.ImeMode = ImeMode.NoControl;
            this.MB_SystemModel.Location = new Point(10, 238);
            this.MB_SystemModel.Margin = new Padding(3, 0, 3, 25);
            this.MB_SystemModel.Name = "MB_SystemModel";
            this.MB_SystemModel.Size = new Size(109, 20);
            this.MB_SystemModel.TabIndex = 10;
            this.MB_SystemModel.Text = "Sistem Modeli:";
            // 
            // MB_SystemModelFamily
            // 
            this.MB_SystemModelFamily.AutoSize = true;
            this.MB_SystemModelFamily.BackColor = Color.Transparent;
            this.MB_SystemModelFamily.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_SystemModelFamily.ImeMode = ImeMode.NoControl;
            this.MB_SystemModelFamily.Location = new Point(10, 148);
            this.MB_SystemModelFamily.Margin = new Padding(3, 0, 3, 25);
            this.MB_SystemModelFamily.Name = "MB_SystemModelFamily";
            this.MB_SystemModelFamily.Size = new Size(145, 20);
            this.MB_SystemModelFamily.TabIndex = 6;
            this.MB_SystemModelFamily.Text = "Sistem Model Ailesi:";
            // 
            // MB_SystemModelFamily_V
            // 
            this.MB_SystemModelFamily_V.AutoSize = true;
            this.MB_SystemModelFamily_V.BackColor = Color.Transparent;
            this.MB_SystemModelFamily_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_SystemModelFamily_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_SystemModelFamily_V.ImeMode = ImeMode.NoControl;
            this.MB_SystemModelFamily_V.Location = new Point(382, 148);
            this.MB_SystemModelFamily_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_SystemModelFamily_V.Name = "MB_SystemModelFamily_V";
            this.MB_SystemModelFamily_V.Size = new Size(37, 20);
            this.MB_SystemModelFamily_V.TabIndex = 7;
            this.MB_SystemModelFamily_V.Text = "N/A";
            // 
            // MB_SystemModelMan
            // 
            this.MB_SystemModelMan.AutoSize = true;
            this.MB_SystemModelMan.BackColor = Color.Transparent;
            this.MB_SystemModelMan.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_SystemModelMan.ImeMode = ImeMode.NoControl;
            this.MB_SystemModelMan.Location = new Point(10, 103);
            this.MB_SystemModelMan.Margin = new Padding(3, 0, 3, 25);
            this.MB_SystemModelMan.Name = "MB_SystemModelMan";
            this.MB_SystemModelMan.Size = new Size(168, 20);
            this.MB_SystemModelMan.TabIndex = 4;
            this.MB_SystemModelMan.Text = "Sistem Modeli Üreticisi:";
            // 
            // MB_SystemModelMan_V
            // 
            this.MB_SystemModelMan_V.AutoSize = true;
            this.MB_SystemModelMan_V.BackColor = Color.Transparent;
            this.MB_SystemModelMan_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_SystemModelMan_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_SystemModelMan_V.ImeMode = ImeMode.NoControl;
            this.MB_SystemModelMan_V.Location = new Point(382, 103);
            this.MB_SystemModelMan_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_SystemModelMan_V.Name = "MB_SystemModelMan_V";
            this.MB_SystemModelMan_V.Size = new Size(37, 20);
            this.MB_SystemModelMan_V.TabIndex = 5;
            this.MB_SystemModelMan_V.Text = "N/A";
            // 
            // MB_SystemSKU
            // 
            this.MB_SystemSKU.AutoSize = true;
            this.MB_SystemSKU.BackColor = Color.Transparent;
            this.MB_SystemSKU.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_SystemSKU.ImeMode = ImeMode.NoControl;
            this.MB_SystemSKU.Location = new Point(10, 373);
            this.MB_SystemSKU.Margin = new Padding(3, 0, 3, 25);
            this.MB_SystemSKU.Name = "MB_SystemSKU";
            this.MB_SystemSKU.Size = new Size(131, 20);
            this.MB_SystemSKU.TabIndex = 16;
            this.MB_SystemSKU.Text = "Sistem Stok Kodu:";
            // 
            // MB_SystemSKU_V
            // 
            this.MB_SystemSKU_V.AutoSize = true;
            this.MB_SystemSKU_V.BackColor = Color.Transparent;
            this.MB_SystemSKU_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_SystemSKU_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_SystemSKU_V.ImeMode = ImeMode.NoControl;
            this.MB_SystemSKU_V.Location = new Point(382, 373);
            this.MB_SystemSKU_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_SystemSKU_V.Name = "MB_SystemSKU_V";
            this.MB_SystemSKU_V.Size = new Size(37, 20);
            this.MB_SystemSKU_V.TabIndex = 17;
            this.MB_SystemSKU_V.Text = "N/A";
            // 
            // MB_SystemFamily
            // 
            this.MB_SystemFamily.AutoSize = true;
            this.MB_SystemFamily.BackColor = Color.Transparent;
            this.MB_SystemFamily.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_SystemFamily.ImeMode = ImeMode.NoControl;
            this.MB_SystemFamily.Location = new Point(10, 193);
            this.MB_SystemFamily.Margin = new Padding(3, 0, 3, 25);
            this.MB_SystemFamily.Name = "MB_SystemFamily";
            this.MB_SystemFamily.Size = new Size(97, 20);
            this.MB_SystemFamily.TabIndex = 8;
            this.MB_SystemFamily.Text = "Sistem Ailesi:";
            // 
            // MB_SystemFamily_V
            // 
            this.MB_SystemFamily_V.AutoSize = true;
            this.MB_SystemFamily_V.BackColor = Color.Transparent;
            this.MB_SystemFamily_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_SystemFamily_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_SystemFamily_V.ImeMode = ImeMode.NoControl;
            this.MB_SystemFamily_V.Location = new Point(382, 193);
            this.MB_SystemFamily_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_SystemFamily_V.Name = "MB_SystemFamily_V";
            this.MB_SystemFamily_V.Size = new Size(37, 20);
            this.MB_SystemFamily_V.TabIndex = 9;
            this.MB_SystemFamily_V.Text = "N/A";
            // 
            // MB_MotherBoardName
            // 
            this.MB_MotherBoardName.AutoSize = true;
            this.MB_MotherBoardName.BackColor = Color.Transparent;
            this.MB_MotherBoardName.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_MotherBoardName.ImeMode = ImeMode.NoControl;
            this.MB_MotherBoardName.Location = new Point(10, 13);
            this.MB_MotherBoardName.Margin = new Padding(3, 0, 3, 25);
            this.MB_MotherBoardName.Name = "MB_MotherBoardName";
            this.MB_MotherBoardName.Size = new Size(119, 20);
            this.MB_MotherBoardName.TabIndex = 0;
            this.MB_MotherBoardName.Text = "Anakart Modeli:";
            // 
            // MB_MotherBoardName_V
            // 
            this.MB_MotherBoardName_V.AutoSize = true;
            this.MB_MotherBoardName_V.BackColor = Color.Transparent;
            this.MB_MotherBoardName_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_MotherBoardName_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_MotherBoardName_V.ImeMode = ImeMode.NoControl;
            this.MB_MotherBoardName_V.Location = new Point(382, 13);
            this.MB_MotherBoardName_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_MotherBoardName_V.Name = "MB_MotherBoardName_V";
            this.MB_MotherBoardName_V.Size = new Size(37, 20);
            this.MB_MotherBoardName_V.TabIndex = 1;
            this.MB_MotherBoardName_V.Text = "N/A";
            // 
            // MB_Chipset
            // 
            this.MB_Chipset.AutoSize = true;
            this.MB_Chipset.BackColor = Color.Transparent;
            this.MB_Chipset.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_Chipset.ImeMode = ImeMode.NoControl;
            this.MB_Chipset.Location = new Point(10, 418);
            this.MB_Chipset.Margin = new Padding(3, 0, 3, 25);
            this.MB_Chipset.Name = "MB_Chipset";
            this.MB_Chipset.Size = new Size(54, 20);
            this.MB_Chipset.TabIndex = 18;
            this.MB_Chipset.Text = "Çipset:";
            // 
            // MB_MotherBoardMan
            // 
            this.MB_MotherBoardMan.AutoSize = true;
            this.MB_MotherBoardMan.BackColor = Color.Transparent;
            this.MB_MotherBoardMan.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_MotherBoardMan.ImeMode = ImeMode.NoControl;
            this.MB_MotherBoardMan.Location = new Point(10, 58);
            this.MB_MotherBoardMan.Margin = new Padding(3, 0, 3, 25);
            this.MB_MotherBoardMan.Name = "MB_MotherBoardMan";
            this.MB_MotherBoardMan.Size = new Size(126, 20);
            this.MB_MotherBoardMan.TabIndex = 2;
            this.MB_MotherBoardMan.Text = "Anakart Üreticisi:";
            // 
            // MB_Chipset_V
            // 
            this.MB_Chipset_V.AutoSize = true;
            this.MB_Chipset_V.BackColor = Color.Transparent;
            this.MB_Chipset_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_Chipset_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_Chipset_V.ImeMode = ImeMode.NoControl;
            this.MB_Chipset_V.Location = new Point(382, 418);
            this.MB_Chipset_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_Chipset_V.Name = "MB_Chipset_V";
            this.MB_Chipset_V.Size = new Size(37, 20);
            this.MB_Chipset_V.TabIndex = 19;
            this.MB_Chipset_V.Text = "N/A";
            // 
            // MB_MotherBoardMan_V
            // 
            this.MB_MotherBoardMan_V.AutoSize = true;
            this.MB_MotherBoardMan_V.BackColor = Color.Transparent;
            this.MB_MotherBoardMan_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_MotherBoardMan_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_MotherBoardMan_V.ImeMode = ImeMode.NoControl;
            this.MB_MotherBoardMan_V.Location = new Point(382, 58);
            this.MB_MotherBoardMan_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_MotherBoardMan_V.Name = "MB_MotherBoardMan_V";
            this.MB_MotherBoardMan_V.Size = new Size(37, 20);
            this.MB_MotherBoardMan_V.TabIndex = 3;
            this.MB_MotherBoardMan_V.Text = "N/A";
            // 
            // MB_MotherBoardSerial
            // 
            this.MB_MotherBoardSerial.AutoSize = true;
            this.MB_MotherBoardSerial.BackColor = Color.Transparent;
            this.MB_MotherBoardSerial.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_MotherBoardSerial.ImeMode = ImeMode.NoControl;
            this.MB_MotherBoardSerial.Location = new Point(10, 328);
            this.MB_MotherBoardSerial.Margin = new Padding(3, 0, 3, 25);
            this.MB_MotherBoardSerial.Name = "MB_MotherBoardSerial";
            this.MB_MotherBoardSerial.Size = new Size(163, 20);
            this.MB_MotherBoardSerial.TabIndex = 14;
            this.MB_MotherBoardSerial.Text = "Anakart Seri Numarası";
            // 
            // MB_MotherBoardSerial_V
            // 
            this.MB_MotherBoardSerial_V.AutoSize = true;
            this.MB_MotherBoardSerial_V.BackColor = Color.Transparent;
            this.MB_MotherBoardSerial_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_MotherBoardSerial_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_MotherBoardSerial_V.ImeMode = ImeMode.NoControl;
            this.MB_MotherBoardSerial_V.Location = new Point(382, 328);
            this.MB_MotherBoardSerial_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_MotherBoardSerial_V.Name = "MB_MotherBoardSerial_V";
            this.MB_MotherBoardSerial_V.Size = new Size(37, 20);
            this.MB_MotherBoardSerial_V.TabIndex = 15;
            this.MB_MotherBoardSerial_V.Text = "N/A";
            // 
            // mb_panel_3
            // 
            this.mb_panel_3.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.mb_panel_3.Controls.Add(this.MB_TPMPPIAltVersion);
            this.mb_panel_3.Controls.Add(this.MB_TPMPPIAltVersion_V);
            this.mb_panel_3.Controls.Add(this.MB_ScrollTop);
            this.mb_panel_3.Controls.Add(this.MB_TPMMan);
            this.mb_panel_3.Controls.Add(this.MB_TPMMan_V);
            this.mb_panel_3.Controls.Add(this.MB_TPMStatus);
            this.mb_panel_3.Controls.Add(this.MB_TPMStatus_V);
            this.mb_panel_3.Controls.Add(this.MB_TPMPPIVersion);
            this.mb_panel_3.Controls.Add(this.MB_SecureBoot);
            this.mb_panel_3.Controls.Add(this.MB_SecureBoot_V);
            this.mb_panel_3.Controls.Add(this.MB_TPMPPIVersion_V);
            this.mb_panel_3.Controls.Add(this.MB_TPMManPublisher);
            this.mb_panel_3.Controls.Add(this.MB_TPMManPublisher_V);
            this.mb_panel_3.Controls.Add(this.MB_TPMManFullVersion);
            this.mb_panel_3.Controls.Add(this.MB_TPMManFullVersion_V);
            this.mb_panel_3.Controls.Add(this.MB_TPMManVersion);
            this.mb_panel_3.Controls.Add(this.MB_TPMManVersion_V);
            this.mb_panel_3.Controls.Add(this.MB_TPMManID);
            this.mb_panel_3.Controls.Add(this.MB_TPMManID_V);
            this.mb_panel_3.Dock = DockStyle.Top;
            this.mb_panel_3.Location = new Point(4, 851);
            this.mb_panel_3.Margin = new Padding(2, 1, 2, 1);
            this.mb_panel_3.Name = "mb_panel_3";
            this.mb_panel_3.Size = new Size(784, 412);
            this.mb_panel_3.TabIndex = 0;
            // 
            // MB_TPMPPIAltVersion
            // 
            this.MB_TPMPPIAltVersion.AutoSize = true;
            this.MB_TPMPPIAltVersion.BackColor = Color.Transparent;
            this.MB_TPMPPIAltVersion.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMPPIAltVersion.ImeMode = ImeMode.NoControl;
            this.MB_TPMPPIAltVersion.Location = new Point(11, 148);
            this.MB_TPMPPIAltVersion.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMPPIAltVersion.Name = "MB_TPMPPIAltVersion";
            this.MB_TPMPPIAltVersion.Size = new Size(186, 20);
            this.MB_TPMPPIAltVersion.TabIndex = 6;
            this.MB_TPMPPIAltVersion.Text = "TPM Belirtimi Alt Sürümü:";
            // 
            // MB_TPMPPIAltVersion_V
            // 
            this.MB_TPMPPIAltVersion_V.AutoSize = true;
            this.MB_TPMPPIAltVersion_V.BackColor = Color.Transparent;
            this.MB_TPMPPIAltVersion_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMPPIAltVersion_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_TPMPPIAltVersion_V.ImeMode = ImeMode.NoControl;
            this.MB_TPMPPIAltVersion_V.Location = new Point(383, 148);
            this.MB_TPMPPIAltVersion_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMPPIAltVersion_V.Name = "MB_TPMPPIAltVersion_V";
            this.MB_TPMPPIAltVersion_V.Size = new Size(37, 20);
            this.MB_TPMPPIAltVersion_V.TabIndex = 7;
            this.MB_TPMPPIAltVersion_V.Text = "N/A";
            // 
            // MB_ScrollTop
            // 
            this.MB_ScrollTop.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.MB_ScrollTop.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_ScrollTop.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_ScrollTop.BorderColor = Color.DodgerBlue;
            this.MB_ScrollTop.BorderRadius = 10;
            this.MB_ScrollTop.BorderSize = 0;
            this.MB_ScrollTop.Cursor = Cursors.Hand;
            this.MB_ScrollTop.FlatAppearance.BorderSize = 0;
            this.MB_ScrollTop.FlatStyle = FlatStyle.Flat;
            this.MB_ScrollTop.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.MB_ScrollTop.ForeColor = Color.White;
            this.MB_ScrollTop.ImageAlign = ContentAlignment.MiddleLeft;
            this.MB_ScrollTop.Location = new Point(754, 365);
            this.MB_ScrollTop.Name = "MB_ScrollTop";
            this.MB_ScrollTop.Padding = new Padding(5, 0, 5, 0);
            this.MB_ScrollTop.Size = new Size(34, 34);
            this.MB_ScrollTop.TabIndex = 18;
            this.MB_ScrollTop.TextColor = Color.White;
            this.MB_ScrollTop.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.MB_ScrollTop.UseVisualStyleBackColor = false;
            // 
            // MB_TPMMan
            // 
            this.MB_TPMMan.AutoSize = true;
            this.MB_TPMMan.BackColor = Color.Transparent;
            this.MB_TPMMan.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMMan.ImeMode = ImeMode.NoControl;
            this.MB_TPMMan.Location = new Point(11, 193);
            this.MB_TPMMan.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMMan.Name = "MB_TPMMan";
            this.MB_TPMMan.Size = new Size(103, 20);
            this.MB_TPMMan.TabIndex = 8;
            this.MB_TPMMan.Text = "TPM Üreticisi:";
            // 
            // MB_TPMMan_V
            // 
            this.MB_TPMMan_V.AutoSize = true;
            this.MB_TPMMan_V.BackColor = Color.Transparent;
            this.MB_TPMMan_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMMan_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_TPMMan_V.ImeMode = ImeMode.NoControl;
            this.MB_TPMMan_V.Location = new Point(383, 193);
            this.MB_TPMMan_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMMan_V.Name = "MB_TPMMan_V";
            this.MB_TPMMan_V.Size = new Size(37, 20);
            this.MB_TPMMan_V.TabIndex = 9;
            this.MB_TPMMan_V.Text = "N/A";
            // 
            // MB_TPMStatus
            // 
            this.MB_TPMStatus.AutoSize = true;
            this.MB_TPMStatus.BackColor = Color.Transparent;
            this.MB_TPMStatus.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMStatus.ImeMode = ImeMode.NoControl;
            this.MB_TPMStatus.Location = new Point(11, 58);
            this.MB_TPMStatus.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMStatus.Name = "MB_TPMStatus";
            this.MB_TPMStatus.Size = new Size(105, 20);
            this.MB_TPMStatus.TabIndex = 2;
            this.MB_TPMStatus.Text = "TPM Durumu:";
            // 
            // MB_TPMStatus_V
            // 
            this.MB_TPMStatus_V.AutoSize = true;
            this.MB_TPMStatus_V.BackColor = Color.Transparent;
            this.MB_TPMStatus_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMStatus_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_TPMStatus_V.ImeMode = ImeMode.NoControl;
            this.MB_TPMStatus_V.Location = new Point(383, 58);
            this.MB_TPMStatus_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMStatus_V.Name = "MB_TPMStatus_V";
            this.MB_TPMStatus_V.Size = new Size(37, 20);
            this.MB_TPMStatus_V.TabIndex = 3;
            this.MB_TPMStatus_V.Text = "N/A";
            // 
            // MB_TPMPPIVersion
            // 
            this.MB_TPMPPIVersion.AutoSize = true;
            this.MB_TPMPPIVersion.BackColor = Color.Transparent;
            this.MB_TPMPPIVersion.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMPPIVersion.ImeMode = ImeMode.NoControl;
            this.MB_TPMPPIVersion.Location = new Point(11, 103);
            this.MB_TPMPPIVersion.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMPPIVersion.Name = "MB_TPMPPIVersion";
            this.MB_TPMPPIVersion.Size = new Size(185, 20);
            this.MB_TPMPPIVersion.TabIndex = 4;
            this.MB_TPMPPIVersion.Text = "TPM PPI Belirtim Sürümü:";
            // 
            // MB_SecureBoot
            // 
            this.MB_SecureBoot.AutoSize = true;
            this.MB_SecureBoot.BackColor = Color.Transparent;
            this.MB_SecureBoot.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_SecureBoot.ImeMode = ImeMode.NoControl;
            this.MB_SecureBoot.Location = new Point(10, 13);
            this.MB_SecureBoot.Margin = new Padding(3, 0, 3, 25);
            this.MB_SecureBoot.Name = "MB_SecureBoot";
            this.MB_SecureBoot.Size = new Size(208, 20);
            this.MB_SecureBoot.TabIndex = 0;
            this.MB_SecureBoot.Text = "Güvenli Önyükleme Durumu:";
            // 
            // MB_SecureBoot_V
            // 
            this.MB_SecureBoot_V.AutoSize = true;
            this.MB_SecureBoot_V.BackColor = Color.Transparent;
            this.MB_SecureBoot_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_SecureBoot_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_SecureBoot_V.ImeMode = ImeMode.NoControl;
            this.MB_SecureBoot_V.Location = new Point(382, 13);
            this.MB_SecureBoot_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_SecureBoot_V.Name = "MB_SecureBoot_V";
            this.MB_SecureBoot_V.Size = new Size(37, 20);
            this.MB_SecureBoot_V.TabIndex = 1;
            this.MB_SecureBoot_V.Text = "N/A";
            // 
            // MB_TPMPPIVersion_V
            // 
            this.MB_TPMPPIVersion_V.AutoSize = true;
            this.MB_TPMPPIVersion_V.BackColor = Color.Transparent;
            this.MB_TPMPPIVersion_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMPPIVersion_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_TPMPPIVersion_V.ImeMode = ImeMode.NoControl;
            this.MB_TPMPPIVersion_V.Location = new Point(383, 103);
            this.MB_TPMPPIVersion_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMPPIVersion_V.Name = "MB_TPMPPIVersion_V";
            this.MB_TPMPPIVersion_V.Size = new Size(37, 20);
            this.MB_TPMPPIVersion_V.TabIndex = 5;
            this.MB_TPMPPIVersion_V.Text = "N/A";
            // 
            // MB_TPMManPublisher
            // 
            this.MB_TPMManPublisher.AutoSize = true;
            this.MB_TPMManPublisher.BackColor = Color.Transparent;
            this.MB_TPMManPublisher.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMManPublisher.ImeMode = ImeMode.NoControl;
            this.MB_TPMManPublisher.Location = new Point(11, 375);
            this.MB_TPMManPublisher.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMManPublisher.Name = "MB_TPMManPublisher";
            this.MB_TPMManPublisher.Size = new Size(159, 20);
            this.MB_TPMManPublisher.TabIndex = 16;
            this.MB_TPMManPublisher.Text = "TPM Üretici Yayımcısı:";
            // 
            // MB_TPMManPublisher_V
            // 
            this.MB_TPMManPublisher_V.AutoSize = true;
            this.MB_TPMManPublisher_V.BackColor = Color.Transparent;
            this.MB_TPMManPublisher_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMManPublisher_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_TPMManPublisher_V.ImeMode = ImeMode.NoControl;
            this.MB_TPMManPublisher_V.Location = new Point(383, 375);
            this.MB_TPMManPublisher_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMManPublisher_V.Name = "MB_TPMManPublisher_V";
            this.MB_TPMManPublisher_V.Size = new Size(37, 20);
            this.MB_TPMManPublisher_V.TabIndex = 17;
            this.MB_TPMManPublisher_V.Text = "N/A";
            // 
            // MB_TPMManFullVersion
            // 
            this.MB_TPMManFullVersion.AutoSize = true;
            this.MB_TPMManFullVersion.BackColor = Color.Transparent;
            this.MB_TPMManFullVersion.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMManFullVersion.ImeMode = ImeMode.NoControl;
            this.MB_TPMManFullVersion.Location = new Point(11, 330);
            this.MB_TPMManFullVersion.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMManFullVersion.Name = "MB_TPMManFullVersion";
            this.MB_TPMManFullVersion.Size = new Size(183, 20);
            this.MB_TPMManFullVersion.TabIndex = 14;
            this.MB_TPMManFullVersion.Text = "TPM Tam Üretici Sürümü:";
            // 
            // MB_TPMManFullVersion_V
            // 
            this.MB_TPMManFullVersion_V.AutoSize = true;
            this.MB_TPMManFullVersion_V.BackColor = Color.Transparent;
            this.MB_TPMManFullVersion_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMManFullVersion_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_TPMManFullVersion_V.ImeMode = ImeMode.NoControl;
            this.MB_TPMManFullVersion_V.Location = new Point(383, 330);
            this.MB_TPMManFullVersion_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMManFullVersion_V.Name = "MB_TPMManFullVersion_V";
            this.MB_TPMManFullVersion_V.Size = new Size(37, 20);
            this.MB_TPMManFullVersion_V.TabIndex = 15;
            this.MB_TPMManFullVersion_V.Text = "N/A";
            // 
            // MB_TPMManVersion
            // 
            this.MB_TPMManVersion.AutoSize = true;
            this.MB_TPMManVersion.BackColor = Color.Transparent;
            this.MB_TPMManVersion.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMManVersion.ImeMode = ImeMode.NoControl;
            this.MB_TPMManVersion.Location = new Point(11, 285);
            this.MB_TPMManVersion.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMManVersion.Name = "MB_TPMManVersion";
            this.MB_TPMManVersion.Size = new Size(151, 20);
            this.MB_TPMManVersion.TabIndex = 12;
            this.MB_TPMManVersion.Text = "TPM Üretici Sürümü:";
            // 
            // MB_TPMManVersion_V
            // 
            this.MB_TPMManVersion_V.AutoSize = true;
            this.MB_TPMManVersion_V.BackColor = Color.Transparent;
            this.MB_TPMManVersion_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMManVersion_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_TPMManVersion_V.ImeMode = ImeMode.NoControl;
            this.MB_TPMManVersion_V.Location = new Point(383, 285);
            this.MB_TPMManVersion_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMManVersion_V.Name = "MB_TPMManVersion_V";
            this.MB_TPMManVersion_V.Size = new Size(37, 20);
            this.MB_TPMManVersion_V.TabIndex = 13;
            this.MB_TPMManVersion_V.Text = "N/A";
            // 
            // MB_TPMManID
            // 
            this.MB_TPMManID.AutoSize = true;
            this.MB_TPMManID.BackColor = Color.Transparent;
            this.MB_TPMManID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMManID.ImeMode = ImeMode.NoControl;
            this.MB_TPMManID.Location = new Point(11, 238);
            this.MB_TPMManID.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMManID.Name = "MB_TPMManID";
            this.MB_TPMManID.Size = new Size(144, 20);
            this.MB_TPMManID.TabIndex = 10;
            this.MB_TPMManID.Text = "TPM Üretici Kimliği:";
            // 
            // MB_TPMManID_V
            // 
            this.MB_TPMManID_V.AutoSize = true;
            this.MB_TPMManID_V.BackColor = Color.Transparent;
            this.MB_TPMManID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_TPMManID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_TPMManID_V.ImeMode = ImeMode.NoControl;
            this.MB_TPMManID_V.Location = new Point(383, 238);
            this.MB_TPMManID_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_TPMManID_V.Name = "MB_TPMManID_V";
            this.MB_TPMManID_V.Size = new Size(37, 20);
            this.MB_TPMManID_V.TabIndex = 11;
            this.MB_TPMManID_V.Text = "N/A";
            // 
            // mb_panel_2
            // 
            this.mb_panel_2.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.mb_panel_2.BackgroundImageLayout = ImageLayout.Zoom;
            this.mb_panel_2.Controls.Add(this.MB_BIOSOpenBtn);
            this.mb_panel_2.Controls.Add(this.MB_BIOSUpdateBtn);
            this.mb_panel_2.Controls.Add(this.MB_LastBIOSTime);
            this.mb_panel_2.Controls.Add(this.MB_LastBIOSTime_V);
            this.mb_panel_2.Controls.Add(this.MB_BiosMode);
            this.mb_panel_2.Controls.Add(this.MB_BiosMode_V);
            this.mb_panel_2.Controls.Add(this.MB_BiosDate);
            this.mb_panel_2.Controls.Add(this.MB_BiosDate_V);
            this.mb_panel_2.Controls.Add(this.MB_SmBiosVersion);
            this.mb_panel_2.Controls.Add(this.MB_BiosVersion);
            this.mb_panel_2.Controls.Add(this.MB_SmBiosVersion_V);
            this.mb_panel_2.Controls.Add(this.MB_BiosVersion_V);
            this.mb_panel_2.Controls.Add(this.MB_BiosManufacturer);
            this.mb_panel_2.Controls.Add(this.MB_BiosManufacturer_V);
            this.mb_panel_2.Dock = DockStyle.Top;
            this.mb_panel_2.Location = new Point(4, 464);
            this.mb_panel_2.Margin = new Padding(2, 1, 2, 1);
            this.mb_panel_2.Name = "mb_panel_2";
            this.mb_panel_2.Size = new Size(784, 385);
            this.mb_panel_2.TabIndex = 1;
            // 
            // MB_BIOSOpenBtn
            // 
            this.MB_BIOSOpenBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_BIOSOpenBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_BIOSOpenBtn.BorderColor = Color.DodgerBlue;
            this.MB_BIOSOpenBtn.BorderRadius = 10;
            this.MB_BIOSOpenBtn.BorderSize = 0;
            this.MB_BIOSOpenBtn.Cursor = Cursors.Hand;
            this.MB_BIOSOpenBtn.FlatAppearance.BorderSize = 0;
            this.MB_BIOSOpenBtn.FlatStyle = FlatStyle.Flat;
            this.MB_BIOSOpenBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.MB_BIOSOpenBtn.ForeColor = Color.White;
            this.MB_BIOSOpenBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.MB_BIOSOpenBtn.Location = new Point(15, 328);
            this.MB_BIOSOpenBtn.Name = "MB_BIOSOpenBtn";
            this.MB_BIOSOpenBtn.Padding = new Padding(5, 0, 5, 0);
            this.MB_BIOSOpenBtn.Size = new Size(190, 36);
            this.MB_BIOSOpenBtn.TabIndex = 13;
            this.MB_BIOSOpenBtn.Text = "BIOS Open";
            this.MB_BIOSOpenBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.MB_BIOSOpenBtn.TextColor = Color.White;
            this.MB_BIOSOpenBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.MB_BIOSOpenBtn.UseVisualStyleBackColor = false;
            this.MB_BIOSOpenBtn.Click += new EventHandler(this.MB_BIOSOpenBtn_Click);
            // 
            // MB_BIOSUpdateBtn
            // 
            this.MB_BIOSUpdateBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_BIOSUpdateBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_BIOSUpdateBtn.BorderColor = Color.DodgerBlue;
            this.MB_BIOSUpdateBtn.BorderRadius = 10;
            this.MB_BIOSUpdateBtn.BorderSize = 0;
            this.MB_BIOSUpdateBtn.Cursor = Cursors.Hand;
            this.MB_BIOSUpdateBtn.FlatAppearance.BorderSize = 0;
            this.MB_BIOSUpdateBtn.FlatStyle = FlatStyle.Flat;
            this.MB_BIOSUpdateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.MB_BIOSUpdateBtn.ForeColor = Color.White;
            this.MB_BIOSUpdateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.MB_BIOSUpdateBtn.Location = new Point(15, 286);
            this.MB_BIOSUpdateBtn.Name = "MB_BIOSUpdateBtn";
            this.MB_BIOSUpdateBtn.Padding = new Padding(5, 0, 5, 0);
            this.MB_BIOSUpdateBtn.Size = new Size(190, 36);
            this.MB_BIOSUpdateBtn.TabIndex = 12;
            this.MB_BIOSUpdateBtn.Text = "BIOS Update";
            this.MB_BIOSUpdateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.MB_BIOSUpdateBtn.TextColor = Color.White;
            this.MB_BIOSUpdateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.MB_BIOSUpdateBtn.UseVisualStyleBackColor = false;
            this.MB_BIOSUpdateBtn.Click += new EventHandler(this.MB_BIOSUpdateBtn_Click);
            // 
            // MB_LastBIOSTime
            // 
            this.MB_LastBIOSTime.AutoSize = true;
            this.MB_LastBIOSTime.BackColor = Color.Transparent;
            this.MB_LastBIOSTime.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_LastBIOSTime.ImeMode = ImeMode.NoControl;
            this.MB_LastBIOSTime.Location = new Point(10, 238);
            this.MB_LastBIOSTime.Margin = new Padding(3, 0, 3, 25);
            this.MB_LastBIOSTime.Name = "MB_LastBIOSTime";
            this.MB_LastBIOSTime.Size = new Size(130, 20);
            this.MB_LastBIOSTime.TabIndex = 10;
            this.MB_LastBIOSTime.Text = "Son BIOS Zamanı:";
            // 
            // MB_LastBIOSTime_V
            // 
            this.MB_LastBIOSTime_V.AutoSize = true;
            this.MB_LastBIOSTime_V.BackColor = Color.Transparent;
            this.MB_LastBIOSTime_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_LastBIOSTime_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_LastBIOSTime_V.ImeMode = ImeMode.NoControl;
            this.MB_LastBIOSTime_V.Location = new Point(382, 238);
            this.MB_LastBIOSTime_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_LastBIOSTime_V.Name = "MB_LastBIOSTime_V";
            this.MB_LastBIOSTime_V.Size = new Size(37, 20);
            this.MB_LastBIOSTime_V.TabIndex = 11;
            this.MB_LastBIOSTime_V.Text = "N/A";
            // 
            // MB_BiosMode
            // 
            this.MB_BiosMode.AutoSize = true;
            this.MB_BiosMode.BackColor = Color.Transparent;
            this.MB_BiosMode.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_BiosMode.ImeMode = ImeMode.NoControl;
            this.MB_BiosMode.Location = new Point(10, 193);
            this.MB_BiosMode.Margin = new Padding(3, 0, 3, 25);
            this.MB_BiosMode.Name = "MB_BiosMode";
            this.MB_BiosMode.Size = new Size(90, 20);
            this.MB_BiosMode.TabIndex = 8;
            this.MB_BiosMode.Text = "BIOS Modu:";
            // 
            // MB_BiosMode_V
            // 
            this.MB_BiosMode_V.AutoSize = true;
            this.MB_BiosMode_V.BackColor = Color.Transparent;
            this.MB_BiosMode_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_BiosMode_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_BiosMode_V.ImeMode = ImeMode.NoControl;
            this.MB_BiosMode_V.Location = new Point(382, 193);
            this.MB_BiosMode_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_BiosMode_V.Name = "MB_BiosMode_V";
            this.MB_BiosMode_V.Size = new Size(37, 20);
            this.MB_BiosMode_V.TabIndex = 9;
            this.MB_BiosMode_V.Text = "N/A";
            // 
            // MB_BiosDate
            // 
            this.MB_BiosDate.AutoSize = true;
            this.MB_BiosDate.BackColor = Color.Transparent;
            this.MB_BiosDate.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_BiosDate.ImeMode = ImeMode.NoControl;
            this.MB_BiosDate.Location = new Point(10, 58);
            this.MB_BiosDate.Margin = new Padding(3, 0, 3, 25);
            this.MB_BiosDate.Name = "MB_BiosDate";
            this.MB_BiosDate.Size = new Size(87, 20);
            this.MB_BiosDate.TabIndex = 2;
            this.MB_BiosDate.Text = "BIOS Tarihi:";
            // 
            // MB_BiosDate_V
            // 
            this.MB_BiosDate_V.AutoSize = true;
            this.MB_BiosDate_V.BackColor = Color.Transparent;
            this.MB_BiosDate_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_BiosDate_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_BiosDate_V.ImeMode = ImeMode.NoControl;
            this.MB_BiosDate_V.Location = new Point(382, 58);
            this.MB_BiosDate_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_BiosDate_V.Name = "MB_BiosDate_V";
            this.MB_BiosDate_V.Size = new Size(37, 20);
            this.MB_BiosDate_V.TabIndex = 3;
            this.MB_BiosDate_V.Text = "N/A";
            // 
            // MB_SmBiosVersion
            // 
            this.MB_SmBiosVersion.AutoSize = true;
            this.MB_SmBiosVersion.BackColor = Color.Transparent;
            this.MB_SmBiosVersion.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_SmBiosVersion.ImeMode = ImeMode.NoControl;
            this.MB_SmBiosVersion.Location = new Point(10, 148);
            this.MB_SmBiosVersion.Margin = new Padding(3, 0, 3, 25);
            this.MB_SmBiosVersion.Name = "MB_SmBiosVersion";
            this.MB_SmBiosVersion.Size = new Size(136, 20);
            this.MB_SmBiosVersion.TabIndex = 6;
            this.MB_SmBiosVersion.Text = "SM-BIOS Versiyon:";
            // 
            // MB_BiosVersion
            // 
            this.MB_BiosVersion.AutoSize = true;
            this.MB_BiosVersion.BackColor = Color.Transparent;
            this.MB_BiosVersion.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_BiosVersion.ImeMode = ImeMode.NoControl;
            this.MB_BiosVersion.Location = new Point(10, 103);
            this.MB_BiosVersion.Margin = new Padding(3, 0, 3, 25);
            this.MB_BiosVersion.Name = "MB_BiosVersion";
            this.MB_BiosVersion.Size = new Size(108, 20);
            this.MB_BiosVersion.TabIndex = 4;
            this.MB_BiosVersion.Text = "BIOS Versiyon:";
            // 
            // MB_SmBiosVersion_V
            // 
            this.MB_SmBiosVersion_V.AutoSize = true;
            this.MB_SmBiosVersion_V.BackColor = Color.Transparent;
            this.MB_SmBiosVersion_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_SmBiosVersion_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_SmBiosVersion_V.ImeMode = ImeMode.NoControl;
            this.MB_SmBiosVersion_V.Location = new Point(382, 148);
            this.MB_SmBiosVersion_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_SmBiosVersion_V.Name = "MB_SmBiosVersion_V";
            this.MB_SmBiosVersion_V.Size = new Size(37, 20);
            this.MB_SmBiosVersion_V.TabIndex = 7;
            this.MB_SmBiosVersion_V.Text = "N/A";
            // 
            // MB_BiosVersion_V
            // 
            this.MB_BiosVersion_V.AutoSize = true;
            this.MB_BiosVersion_V.BackColor = Color.Transparent;
            this.MB_BiosVersion_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_BiosVersion_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_BiosVersion_V.ImeMode = ImeMode.NoControl;
            this.MB_BiosVersion_V.Location = new Point(382, 103);
            this.MB_BiosVersion_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_BiosVersion_V.Name = "MB_BiosVersion_V";
            this.MB_BiosVersion_V.Size = new Size(37, 20);
            this.MB_BiosVersion_V.TabIndex = 5;
            this.MB_BiosVersion_V.Text = "N/A";
            // 
            // MB_BiosManufacturer
            // 
            this.MB_BiosManufacturer.AutoSize = true;
            this.MB_BiosManufacturer.BackColor = Color.Transparent;
            this.MB_BiosManufacturer.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_BiosManufacturer.ImeMode = ImeMode.NoControl;
            this.MB_BiosManufacturer.Location = new Point(11, 13);
            this.MB_BiosManufacturer.Margin = new Padding(3, 0, 3, 25);
            this.MB_BiosManufacturer.Name = "MB_BiosManufacturer";
            this.MB_BiosManufacturer.Size = new Size(111, 20);
            this.MB_BiosManufacturer.TabIndex = 0;
            this.MB_BiosManufacturer.Text = "BIOS Yayımcısı:";
            // 
            // MB_BiosManufacturer_V
            // 
            this.MB_BiosManufacturer_V.AutoSize = true;
            this.MB_BiosManufacturer_V.BackColor = Color.Transparent;
            this.MB_BiosManufacturer_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.MB_BiosManufacturer_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.MB_BiosManufacturer_V.ImeMode = ImeMode.NoControl;
            this.MB_BiosManufacturer_V.Location = new Point(382, 13);
            this.MB_BiosManufacturer_V.Margin = new Padding(3, 0, 3, 25);
            this.MB_BiosManufacturer_V.Name = "MB_BiosManufacturer_V";
            this.MB_BiosManufacturer_V.Size = new Size(37, 20);
            this.MB_BiosManufacturer_V.TabIndex = 1;
            this.MB_BiosManufacturer_V.Text = "N/A";
            // 
            // CPU
            // 
            this.CPU.AutoScroll = true;
            this.CPU.Controls.Add(this.CPU_TLP);
            this.CPU.Location = new Point(4, 5);
            this.CPU.Name = "CPU";
            this.CPU.Size = new Size(809, 550);
            this.CPU.TabIndex = 2;
            this.CPU.Text = "CPU";
            this.CPU.UseVisualStyleBackColor = true;
            // 
            // CPU_TLP
            // 
            this.CPU_TLP.AutoSize = true;
            this.CPU_TLP.ColumnCount = 1;
            this.CPU_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.CPU_TLP.Controls.Add(this.cpu_panel_1, 0, 0);
            this.CPU_TLP.Controls.Add(this.cpu_panel_2, 0, 1);
            this.CPU_TLP.Dock = DockStyle.Top;
            this.CPU_TLP.Location = new Point(0, 0);
            this.CPU_TLP.Name = "CPU_TLP";
            this.CPU_TLP.Padding = new Padding(2, 3, 2, 3);
            this.CPU_TLP.RowCount = 2;
            this.CPU_TLP.RowStyles.Add(new RowStyle());
            this.CPU_TLP.RowStyles.Add(new RowStyle());
            this.CPU_TLP.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            this.CPU_TLP.Size = new Size(792, 1010);
            this.CPU_TLP.TabIndex = 0;
            // 
            // cpu_panel_1
            // 
            this.cpu_panel_1.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.cpu_panel_1.BackgroundImageLayout = ImageLayout.Zoom;
            this.cpu_panel_1.Controls.Add(this.CPU_ActiveCoreCount);
            this.cpu_panel_1.Controls.Add(this.CPU_ActiveCoreCount_V);
            this.cpu_panel_1.Controls.Add(this.CPU_Slot);
            this.cpu_panel_1.Controls.Add(this.CPU_Selector_List);
            this.cpu_panel_1.Controls.Add(this.CPU_Slot_V);
            this.cpu_panel_1.Controls.Add(this.CPU_L1);
            this.cpu_panel_1.Controls.Add(this.CPU_L1_V);
            this.cpu_panel_1.Controls.Add(this.CPU_Name);
            this.cpu_panel_1.Controls.Add(this.CPU_Manufacturer);
            this.cpu_panel_1.Controls.Add(this.CPU_Manufacturer_V);
            this.cpu_panel_1.Controls.Add(this.CPU_SerialName);
            this.cpu_panel_1.Controls.Add(this.CPU_SerialName_V);
            this.cpu_panel_1.Controls.Add(this.CPU_Architectural);
            this.cpu_panel_1.Controls.Add(this.CPU_Family_V);
            this.cpu_panel_1.Controls.Add(this.CPU_Architectural_V);
            this.cpu_panel_1.Controls.Add(this.CPU_Family);
            this.cpu_panel_1.Controls.Add(this.CPU_Speed);
            this.cpu_panel_1.Controls.Add(this.CPU_CurrentSpeed);
            this.cpu_panel_1.Controls.Add(this.CPU_CurrentSpeed_V);
            this.cpu_panel_1.Controls.Add(this.CPU_SocketDefinition);
            this.cpu_panel_1.Controls.Add(this.CPU_Speed_V);
            this.cpu_panel_1.Controls.Add(this.CPU_SocketDefinition_V);
            this.cpu_panel_1.Controls.Add(this.CPU_L2);
            this.cpu_panel_1.Controls.Add(this.CPU_L2_V);
            this.cpu_panel_1.Controls.Add(this.CPU_L3_V);
            this.cpu_panel_1.Controls.Add(this.CPU_L3);
            this.cpu_panel_1.Controls.Add(this.CPU_CoreCount);
            this.cpu_panel_1.Controls.Add(this.CPU_LogicalCore_V);
            this.cpu_panel_1.Controls.Add(this.CPU_CoreCount_V);
            this.cpu_panel_1.Controls.Add(this.CPU_LogicalCore);
            this.cpu_panel_1.Dock = DockStyle.Top;
            this.cpu_panel_1.Location = new Point(4, 4);
            this.cpu_panel_1.Margin = new Padding(2, 1, 2, 1);
            this.cpu_panel_1.Name = "cpu_panel_1";
            this.cpu_panel_1.Size = new Size(784, 680);
            this.cpu_panel_1.TabIndex = 0;
            // 
            // CPU_ActiveCoreCount
            // 
            this.CPU_ActiveCoreCount.AutoSize = true;
            this.CPU_ActiveCoreCount.BackColor = Color.Transparent;
            this.CPU_ActiveCoreCount.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_ActiveCoreCount.ImeMode = ImeMode.NoControl;
            this.CPU_ActiveCoreCount.Location = new Point(10, 283);
            this.CPU_ActiveCoreCount.Margin = new Padding(3, 0, 3, 25);
            this.CPU_ActiveCoreCount.Name = "CPU_ActiveCoreCount";
            this.CPU_ActiveCoreCount.Size = new Size(151, 20);
            this.CPU_ActiveCoreCount.TabIndex = 12;
            this.CPU_ActiveCoreCount.Text = "Aktif Çekirdek Sayısı:";
            // 
            // CPU_ActiveCoreCount_V
            // 
            this.CPU_ActiveCoreCount_V.AutoSize = true;
            this.CPU_ActiveCoreCount_V.BackColor = Color.Transparent;
            this.CPU_ActiveCoreCount_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_ActiveCoreCount_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_ActiveCoreCount_V.ImeMode = ImeMode.NoControl;
            this.CPU_ActiveCoreCount_V.Location = new Point(382, 283);
            this.CPU_ActiveCoreCount_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_ActiveCoreCount_V.Name = "CPU_ActiveCoreCount_V";
            this.CPU_ActiveCoreCount_V.Size = new Size(37, 20);
            this.CPU_ActiveCoreCount_V.TabIndex = 13;
            this.CPU_ActiveCoreCount_V.Text = "N/A";
            // 
            // CPU_Slot
            // 
            this.CPU_Slot.AutoSize = true;
            this.CPU_Slot.BackColor = Color.Transparent;
            this.CPU_Slot.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Slot.ImeMode = ImeMode.NoControl;
            this.CPU_Slot.Location = new Point(10, 598);
            this.CPU_Slot.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Slot.Name = "CPU_Slot";
            this.CPU_Slot.Size = new Size(98, 20);
            this.CPU_Slot.TabIndex = 26;
            this.CPU_Slot.Text = "İşlemci Slotu:";
            // 
            // CPU_Selector_List
            // 
            this.CPU_Selector_List.Cursor = Cursors.Hand;
            this.CPU_Selector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.CPU_Selector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.CPU_Selector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Selector_List.FormattingEnabled = true;
            this.CPU_Selector_List.ItemHeight = 27;
            this.CPU_Selector_List.Location = new Point(386, 7);
            this.CPU_Selector_List.Margin = new Padding(3, 3, 3, 25);
            this.CPU_Selector_List.Name = "CPU_Selector_List";
            this.CPU_Selector_List.Size = new Size(350, 33);
            this.CPU_Selector_List.TabIndex = 1;
            this.CPU_Selector_List.SelectedIndexChanged += new EventHandler(this.CPU_Selector_List_SelectedIndexChanged);
            // 
            // CPU_Slot_V
            // 
            this.CPU_Slot_V.AutoSize = true;
            this.CPU_Slot_V.BackColor = Color.Transparent;
            this.CPU_Slot_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Slot_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_Slot_V.ImeMode = ImeMode.NoControl;
            this.CPU_Slot_V.Location = new Point(382, 598);
            this.CPU_Slot_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Slot_V.Name = "CPU_Slot_V";
            this.CPU_Slot_V.Size = new Size(37, 20);
            this.CPU_Slot_V.TabIndex = 27;
            this.CPU_Slot_V.Text = "N/A";
            // 
            // CPU_L1
            // 
            this.CPU_L1.AutoSize = true;
            this.CPU_L1.BackColor = Color.Transparent;
            this.CPU_L1.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_L1.ImeMode = ImeMode.NoControl;
            this.CPU_L1.Location = new Point(10, 373);
            this.CPU_L1.Margin = new Padding(3, 0, 3, 25);
            this.CPU_L1.Name = "CPU_L1";
            this.CPU_L1.Size = new Size(144, 20);
            this.CPU_L1.TabIndex = 16;
            this.CPU_L1.Text = "L1 Önbellek Boyutu:";
            // 
            // CPU_L1_V
            // 
            this.CPU_L1_V.AutoSize = true;
            this.CPU_L1_V.BackColor = Color.Transparent;
            this.CPU_L1_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_L1_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_L1_V.ImeMode = ImeMode.NoControl;
            this.CPU_L1_V.Location = new Point(382, 373);
            this.CPU_L1_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_L1_V.Name = "CPU_L1_V";
            this.CPU_L1_V.Size = new Size(37, 20);
            this.CPU_L1_V.TabIndex = 17;
            this.CPU_L1_V.Text = "N/A";
            // 
            // CPU_Name
            // 
            this.CPU_Name.AutoSize = true;
            this.CPU_Name.BackColor = Color.Transparent;
            this.CPU_Name.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Name.ImeMode = ImeMode.NoControl;
            this.CPU_Name.Location = new Point(10, 13);
            this.CPU_Name.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Name.Name = "CPU_Name";
            this.CPU_Name.Size = new Size(111, 20);
            this.CPU_Name.TabIndex = 0;
            this.CPU_Name.Text = "İşlemci Modeli:";
            // 
            // CPU_Manufacturer
            // 
            this.CPU_Manufacturer.AutoSize = true;
            this.CPU_Manufacturer.BackColor = Color.Transparent;
            this.CPU_Manufacturer.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Manufacturer.ImeMode = ImeMode.NoControl;
            this.CPU_Manufacturer.Location = new Point(10, 58);
            this.CPU_Manufacturer.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Manufacturer.Name = "CPU_Manufacturer";
            this.CPU_Manufacturer.Size = new Size(118, 20);
            this.CPU_Manufacturer.TabIndex = 2;
            this.CPU_Manufacturer.Text = "İşlemci Üreticisi:";
            // 
            // CPU_Manufacturer_V
            // 
            this.CPU_Manufacturer_V.AutoSize = true;
            this.CPU_Manufacturer_V.BackColor = Color.Transparent;
            this.CPU_Manufacturer_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Manufacturer_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_Manufacturer_V.ImeMode = ImeMode.NoControl;
            this.CPU_Manufacturer_V.Location = new Point(382, 58);
            this.CPU_Manufacturer_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Manufacturer_V.Name = "CPU_Manufacturer_V";
            this.CPU_Manufacturer_V.Size = new Size(37, 20);
            this.CPU_Manufacturer_V.TabIndex = 3;
            this.CPU_Manufacturer_V.Text = "N/A";
            // 
            // CPU_SerialName
            // 
            this.CPU_SerialName.AutoSize = true;
            this.CPU_SerialName.BackColor = Color.Transparent;
            this.CPU_SerialName.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_SerialName.ImeMode = ImeMode.NoControl;
            this.CPU_SerialName.Location = new Point(10, 508);
            this.CPU_SerialName.Margin = new Padding(3, 0, 3, 25);
            this.CPU_SerialName.Name = "CPU_SerialName";
            this.CPU_SerialName.Size = new Size(178, 20);
            this.CPU_SerialName.TabIndex = 22;
            this.CPU_SerialName.Text = "Benzersiz İşlemci Kimliği:";
            // 
            // CPU_SerialName_V
            // 
            this.CPU_SerialName_V.AutoSize = true;
            this.CPU_SerialName_V.BackColor = Color.Transparent;
            this.CPU_SerialName_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_SerialName_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_SerialName_V.ImeMode = ImeMode.NoControl;
            this.CPU_SerialName_V.Location = new Point(382, 508);
            this.CPU_SerialName_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_SerialName_V.Name = "CPU_SerialName_V";
            this.CPU_SerialName_V.Size = new Size(37, 20);
            this.CPU_SerialName_V.TabIndex = 23;
            this.CPU_SerialName_V.Text = "N/A";
            // 
            // CPU_Architectural
            // 
            this.CPU_Architectural.AutoSize = true;
            this.CPU_Architectural.BackColor = Color.Transparent;
            this.CPU_Architectural.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Architectural.ImeMode = ImeMode.NoControl;
            this.CPU_Architectural.Location = new Point(10, 103);
            this.CPU_Architectural.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Architectural.Name = "CPU_Architectural";
            this.CPU_Architectural.Size = new Size(122, 20);
            this.CPU_Architectural.TabIndex = 4;
            this.CPU_Architectural.Text = "İşlemci Mimarisi:";
            // 
            // CPU_Family_V
            // 
            this.CPU_Family_V.AutoSize = true;
            this.CPU_Family_V.BackColor = Color.Transparent;
            this.CPU_Family_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Family_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_Family_V.ImeMode = ImeMode.NoControl;
            this.CPU_Family_V.Location = new Point(382, 553);
            this.CPU_Family_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Family_V.Name = "CPU_Family_V";
            this.CPU_Family_V.Size = new Size(37, 20);
            this.CPU_Family_V.TabIndex = 25;
            this.CPU_Family_V.Text = "N/A";
            // 
            // CPU_Architectural_V
            // 
            this.CPU_Architectural_V.AutoSize = true;
            this.CPU_Architectural_V.BackColor = Color.Transparent;
            this.CPU_Architectural_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Architectural_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_Architectural_V.ImeMode = ImeMode.NoControl;
            this.CPU_Architectural_V.Location = new Point(382, 103);
            this.CPU_Architectural_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Architectural_V.Name = "CPU_Architectural_V";
            this.CPU_Architectural_V.Size = new Size(37, 20);
            this.CPU_Architectural_V.TabIndex = 5;
            this.CPU_Architectural_V.Text = "N/A";
            // 
            // CPU_Family
            // 
            this.CPU_Family.AutoSize = true;
            this.CPU_Family.BackColor = Color.Transparent;
            this.CPU_Family.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Family.ImeMode = ImeMode.NoControl;
            this.CPU_Family.Location = new Point(10, 553);
            this.CPU_Family.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Family.Name = "CPU_Family";
            this.CPU_Family.Size = new Size(99, 20);
            this.CPU_Family.TabIndex = 24;
            this.CPU_Family.Text = "İşlemci Ailesi:";
            // 
            // CPU_Speed
            // 
            this.CPU_Speed.AutoSize = true;
            this.CPU_Speed.BackColor = Color.Transparent;
            this.CPU_Speed.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Speed.ImeMode = ImeMode.NoControl;
            this.CPU_Speed.Location = new Point(10, 148);
            this.CPU_Speed.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Speed.Name = "CPU_Speed";
            this.CPU_Speed.Size = new Size(163, 20);
            this.CPU_Speed.TabIndex = 6;
            this.CPU_Speed.Text = "Varsayılan İşlemci Hızı:";
            // 
            // CPU_CurrentSpeed
            // 
            this.CPU_CurrentSpeed.AutoSize = true;
            this.CPU_CurrentSpeed.BackColor = Color.Transparent;
            this.CPU_CurrentSpeed.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_CurrentSpeed.ImeMode = ImeMode.NoControl;
            this.CPU_CurrentSpeed.Location = new Point(10, 193);
            this.CPU_CurrentSpeed.Margin = new Padding(3, 0, 3, 25);
            this.CPU_CurrentSpeed.Name = "CPU_CurrentSpeed";
            this.CPU_CurrentSpeed.Size = new Size(128, 20);
            this.CPU_CurrentSpeed.TabIndex = 8;
            this.CPU_CurrentSpeed.Text = "Anlık İşlemci Hızı:";
            // 
            // CPU_CurrentSpeed_V
            // 
            this.CPU_CurrentSpeed_V.AutoSize = true;
            this.CPU_CurrentSpeed_V.BackColor = Color.Transparent;
            this.CPU_CurrentSpeed_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_CurrentSpeed_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_CurrentSpeed_V.ImeMode = ImeMode.NoControl;
            this.CPU_CurrentSpeed_V.Location = new Point(382, 193);
            this.CPU_CurrentSpeed_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_CurrentSpeed_V.Name = "CPU_CurrentSpeed_V";
            this.CPU_CurrentSpeed_V.Size = new Size(37, 20);
            this.CPU_CurrentSpeed_V.TabIndex = 9;
            this.CPU_CurrentSpeed_V.Text = "N/A";
            // 
            // CPU_SocketDefinition
            // 
            this.CPU_SocketDefinition.AutoSize = true;
            this.CPU_SocketDefinition.BackColor = Color.Transparent;
            this.CPU_SocketDefinition.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_SocketDefinition.ImeMode = ImeMode.NoControl;
            this.CPU_SocketDefinition.Location = new Point(10, 643);
            this.CPU_SocketDefinition.Margin = new Padding(3, 0, 3, 25);
            this.CPU_SocketDefinition.Name = "CPU_SocketDefinition";
            this.CPU_SocketDefinition.Size = new Size(100, 20);
            this.CPU_SocketDefinition.TabIndex = 28;
            this.CPU_SocketDefinition.Text = "Soket Tanımı:";
            // 
            // CPU_Speed_V
            // 
            this.CPU_Speed_V.AutoSize = true;
            this.CPU_Speed_V.BackColor = Color.Transparent;
            this.CPU_Speed_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Speed_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_Speed_V.ImeMode = ImeMode.NoControl;
            this.CPU_Speed_V.Location = new Point(382, 148);
            this.CPU_Speed_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Speed_V.Name = "CPU_Speed_V";
            this.CPU_Speed_V.Size = new Size(37, 20);
            this.CPU_Speed_V.TabIndex = 7;
            this.CPU_Speed_V.Text = "N/A";
            // 
            // CPU_SocketDefinition_V
            // 
            this.CPU_SocketDefinition_V.AutoSize = true;
            this.CPU_SocketDefinition_V.BackColor = Color.Transparent;
            this.CPU_SocketDefinition_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_SocketDefinition_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_SocketDefinition_V.ImeMode = ImeMode.NoControl;
            this.CPU_SocketDefinition_V.Location = new Point(382, 643);
            this.CPU_SocketDefinition_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_SocketDefinition_V.Name = "CPU_SocketDefinition_V";
            this.CPU_SocketDefinition_V.Size = new Size(37, 20);
            this.CPU_SocketDefinition_V.TabIndex = 29;
            this.CPU_SocketDefinition_V.Text = "N/A";
            // 
            // CPU_L2
            // 
            this.CPU_L2.AutoSize = true;
            this.CPU_L2.BackColor = Color.Transparent;
            this.CPU_L2.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_L2.ImeMode = ImeMode.NoControl;
            this.CPU_L2.Location = new Point(10, 418);
            this.CPU_L2.Margin = new Padding(3, 0, 3, 25);
            this.CPU_L2.Name = "CPU_L2";
            this.CPU_L2.Size = new Size(146, 20);
            this.CPU_L2.TabIndex = 18;
            this.CPU_L2.Text = "L2 Önbellek Boyutu:";
            // 
            // CPU_L2_V
            // 
            this.CPU_L2_V.AutoSize = true;
            this.CPU_L2_V.BackColor = Color.Transparent;
            this.CPU_L2_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_L2_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_L2_V.ImeMode = ImeMode.NoControl;
            this.CPU_L2_V.Location = new Point(382, 418);
            this.CPU_L2_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_L2_V.Name = "CPU_L2_V";
            this.CPU_L2_V.Size = new Size(37, 20);
            this.CPU_L2_V.TabIndex = 19;
            this.CPU_L2_V.Text = "N/A";
            // 
            // CPU_L3_V
            // 
            this.CPU_L3_V.AutoSize = true;
            this.CPU_L3_V.BackColor = Color.Transparent;
            this.CPU_L3_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_L3_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_L3_V.ImeMode = ImeMode.NoControl;
            this.CPU_L3_V.Location = new Point(382, 463);
            this.CPU_L3_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_L3_V.Name = "CPU_L3_V";
            this.CPU_L3_V.Size = new Size(37, 20);
            this.CPU_L3_V.TabIndex = 21;
            this.CPU_L3_V.Text = "N/A";
            // 
            // CPU_L3
            // 
            this.CPU_L3.AutoSize = true;
            this.CPU_L3.BackColor = Color.Transparent;
            this.CPU_L3.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_L3.ImeMode = ImeMode.NoControl;
            this.CPU_L3.Location = new Point(10, 463);
            this.CPU_L3.Margin = new Padding(3, 0, 3, 25);
            this.CPU_L3.Name = "CPU_L3";
            this.CPU_L3.Size = new Size(146, 20);
            this.CPU_L3.TabIndex = 20;
            this.CPU_L3.Text = "L3 Önbellek Boyutu:";
            // 
            // CPU_CoreCount
            // 
            this.CPU_CoreCount.AutoSize = true;
            this.CPU_CoreCount.BackColor = Color.Transparent;
            this.CPU_CoreCount.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_CoreCount.ImeMode = ImeMode.NoControl;
            this.CPU_CoreCount.Location = new Point(10, 238);
            this.CPU_CoreCount.Margin = new Padding(3, 0, 3, 25);
            this.CPU_CoreCount.Name = "CPU_CoreCount";
            this.CPU_CoreCount.Size = new Size(115, 20);
            this.CPU_CoreCount.TabIndex = 10;
            this.CPU_CoreCount.Text = "Çekirdek Sayısı:";
            // 
            // CPU_LogicalCore_V
            // 
            this.CPU_LogicalCore_V.AutoSize = true;
            this.CPU_LogicalCore_V.BackColor = Color.Transparent;
            this.CPU_LogicalCore_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_LogicalCore_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_LogicalCore_V.ImeMode = ImeMode.NoControl;
            this.CPU_LogicalCore_V.Location = new Point(382, 328);
            this.CPU_LogicalCore_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_LogicalCore_V.Name = "CPU_LogicalCore_V";
            this.CPU_LogicalCore_V.Size = new Size(37, 20);
            this.CPU_LogicalCore_V.TabIndex = 15;
            this.CPU_LogicalCore_V.Text = "N/A";
            // 
            // CPU_CoreCount_V
            // 
            this.CPU_CoreCount_V.AutoSize = true;
            this.CPU_CoreCount_V.BackColor = Color.Transparent;
            this.CPU_CoreCount_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_CoreCount_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_CoreCount_V.ImeMode = ImeMode.NoControl;
            this.CPU_CoreCount_V.Location = new Point(382, 238);
            this.CPU_CoreCount_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_CoreCount_V.Name = "CPU_CoreCount_V";
            this.CPU_CoreCount_V.Size = new Size(37, 20);
            this.CPU_CoreCount_V.TabIndex = 11;
            this.CPU_CoreCount_V.Text = "N/A";
            // 
            // CPU_LogicalCore
            // 
            this.CPU_LogicalCore.AutoSize = true;
            this.CPU_LogicalCore.BackColor = Color.Transparent;
            this.CPU_LogicalCore.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_LogicalCore.ImeMode = ImeMode.NoControl;
            this.CPU_LogicalCore.Location = new Point(10, 328);
            this.CPU_LogicalCore.Margin = new Padding(3, 0, 3, 25);
            this.CPU_LogicalCore.Name = "CPU_LogicalCore";
            this.CPU_LogicalCore.Size = new Size(185, 20);
            this.CPU_LogicalCore.TabIndex = 14;
            this.CPU_LogicalCore.Text = "Mantıksal Çekirdek Sayısı:";
            // 
            // cpu_panel_2
            // 
            this.cpu_panel_2.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.cpu_panel_2.Controls.Add(this.CPU_ScrollTop);
            this.cpu_panel_2.Controls.Add(this.CPU_Features_V);
            this.cpu_panel_2.Controls.Add(this.CPU_AllCPUHead);
            this.cpu_panel_2.Controls.Add(this.CPU_Usage);
            this.cpu_panel_2.Controls.Add(this.CPU_Threads);
            this.cpu_panel_2.Controls.Add(this.CPU_Process_V);
            this.cpu_panel_2.Controls.Add(this.CPU_Process);
            this.cpu_panel_2.Controls.Add(this.CPU_Threads_V);
            this.cpu_panel_2.Controls.Add(this.CPU_Virtualization);
            this.cpu_panel_2.Controls.Add(this.CPU_Usage_V);
            this.cpu_panel_2.Controls.Add(this.CPU_Virtualization_V);
            this.cpu_panel_2.Controls.Add(this.CPU_Handles);
            this.cpu_panel_2.Controls.Add(this.CPU_Handles_V);
            this.cpu_panel_2.Controls.Add(this.CPU_Features);
            this.cpu_panel_2.Dock = DockStyle.Top;
            this.cpu_panel_2.Location = new Point(4, 686);
            this.cpu_panel_2.Margin = new Padding(2, 1, 2, 1);
            this.cpu_panel_2.Name = "cpu_panel_2";
            this.cpu_panel_2.Size = new Size(784, 320);
            this.cpu_panel_2.TabIndex = 1;
            // 
            // CPU_ScrollTop
            // 
            this.CPU_ScrollTop.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.CPU_ScrollTop.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.CPU_ScrollTop.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.CPU_ScrollTop.BorderColor = Color.DodgerBlue;
            this.CPU_ScrollTop.BorderRadius = 10;
            this.CPU_ScrollTop.BorderSize = 0;
            this.CPU_ScrollTop.Cursor = Cursors.Hand;
            this.CPU_ScrollTop.FlatAppearance.BorderSize = 0;
            this.CPU_ScrollTop.FlatStyle = FlatStyle.Flat;
            this.CPU_ScrollTop.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.CPU_ScrollTop.ForeColor = Color.White;
            this.CPU_ScrollTop.ImageAlign = ContentAlignment.MiddleLeft;
            this.CPU_ScrollTop.Location = new Point(754, 273);
            this.CPU_ScrollTop.Name = "CPU_ScrollTop";
            this.CPU_ScrollTop.Padding = new Padding(5, 0, 5, 0);
            this.CPU_ScrollTop.Size = new Size(34, 34);
            this.CPU_ScrollTop.TabIndex = 13;
            this.CPU_ScrollTop.TextColor = Color.White;
            this.CPU_ScrollTop.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.CPU_ScrollTop.UseVisualStyleBackColor = false;
            // 
            // CPU_Features_V
            // 
            this.CPU_Features_V.AutoSize = true;
            this.CPU_Features_V.BackColor = Color.Transparent;
            this.CPU_Features_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Features_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_Features_V.ImeMode = ImeMode.NoControl;
            this.CPU_Features_V.Location = new Point(382, 284);
            this.CPU_Features_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Features_V.Name = "CPU_Features_V";
            this.CPU_Features_V.Size = new Size(37, 20);
            this.CPU_Features_V.TabIndex = 12;
            this.CPU_Features_V.Text = "N/A";
            // 
            // CPU_AllCPUHead
            // 
            this.CPU_AllCPUHead.AutoSize = true;
            this.CPU_AllCPUHead.BackColor = Color.Transparent;
            this.CPU_AllCPUHead.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_AllCPUHead.ImeMode = ImeMode.NoControl;
            this.CPU_AllCPUHead.Location = new Point(10, 14);
            this.CPU_AllCPUHead.Margin = new Padding(3, 0, 3, 25);
            this.CPU_AllCPUHead.Name = "CPU_AllCPUHead";
            this.CPU_AllCPUHead.Size = new Size(229, 20);
            this.CPU_AllCPUHead.TabIndex = 0;
            this.CPU_AllCPUHead.Text = "Tüm İşlemcilerin Ortak Değerleri";
            // 
            // CPU_Usage
            // 
            this.CPU_Usage.AutoSize = true;
            this.CPU_Usage.BackColor = Color.Transparent;
            this.CPU_Usage.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Usage.ImeMode = ImeMode.NoControl;
            this.CPU_Usage.Location = new Point(10, 104);
            this.CPU_Usage.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Usage.Name = "CPU_Usage";
            this.CPU_Usage.Size = new Size(127, 20);
            this.CPU_Usage.TabIndex = 3;
            this.CPU_Usage.Text = "İşlemci Kullanımı:";
            // 
            // CPU_Threads
            // 
            this.CPU_Threads.AutoSize = true;
            this.CPU_Threads.BackColor = Color.Transparent;
            this.CPU_Threads.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Threads.ImeMode = ImeMode.NoControl;
            this.CPU_Threads.Location = new Point(10, 194);
            this.CPU_Threads.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Threads.Name = "CPU_Threads";
            this.CPU_Threads.Size = new Size(139, 20);
            this.CPU_Threads.TabIndex = 7;
            this.CPU_Threads.Text = "İşlemci İş Parçacığı:";
            // 
            // CPU_Process_V
            // 
            this.CPU_Process_V.AutoSize = true;
            this.CPU_Process_V.BackColor = Color.Transparent;
            this.CPU_Process_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Process_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_Process_V.ImeMode = ImeMode.NoControl;
            this.CPU_Process_V.Location = new Point(382, 149);
            this.CPU_Process_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Process_V.Name = "CPU_Process_V";
            this.CPU_Process_V.Size = new Size(37, 20);
            this.CPU_Process_V.TabIndex = 6;
            this.CPU_Process_V.Text = "N/A";
            // 
            // CPU_Process
            // 
            this.CPU_Process.AutoSize = true;
            this.CPU_Process.BackColor = Color.Transparent;
            this.CPU_Process.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Process.ImeMode = ImeMode.NoControl;
            this.CPU_Process.Location = new Point(10, 149);
            this.CPU_Process.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Process.Name = "CPU_Process";
            this.CPU_Process.Size = new Size(120, 20);
            this.CPU_Process.TabIndex = 5;
            this.CPU_Process.Text = "İşlemci İşlemleri:";
            // 
            // CPU_Threads_V
            // 
            this.CPU_Threads_V.AutoSize = true;
            this.CPU_Threads_V.BackColor = Color.Transparent;
            this.CPU_Threads_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Threads_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_Threads_V.ImeMode = ImeMode.NoControl;
            this.CPU_Threads_V.Location = new Point(382, 194);
            this.CPU_Threads_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Threads_V.Name = "CPU_Threads_V";
            this.CPU_Threads_V.Size = new Size(37, 20);
            this.CPU_Threads_V.TabIndex = 8;
            this.CPU_Threads_V.Text = "N/A";
            // 
            // CPU_Virtualization
            // 
            this.CPU_Virtualization.AutoSize = true;
            this.CPU_Virtualization.BackColor = Color.Transparent;
            this.CPU_Virtualization.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Virtualization.ImeMode = ImeMode.NoControl;
            this.CPU_Virtualization.Location = new Point(10, 59);
            this.CPU_Virtualization.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Virtualization.Name = "CPU_Virtualization";
            this.CPU_Virtualization.Size = new Size(104, 20);
            this.CPU_Virtualization.TabIndex = 1;
            this.CPU_Virtualization.Text = "Sanallaştırma:";
            // 
            // CPU_Usage_V
            // 
            this.CPU_Usage_V.AutoSize = true;
            this.CPU_Usage_V.BackColor = Color.Transparent;
            this.CPU_Usage_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Usage_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_Usage_V.ImeMode = ImeMode.NoControl;
            this.CPU_Usage_V.Location = new Point(382, 104);
            this.CPU_Usage_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Usage_V.Name = "CPU_Usage_V";
            this.CPU_Usage_V.Size = new Size(37, 20);
            this.CPU_Usage_V.TabIndex = 4;
            this.CPU_Usage_V.Text = "N/A";
            // 
            // CPU_Virtualization_V
            // 
            this.CPU_Virtualization_V.AutoSize = true;
            this.CPU_Virtualization_V.BackColor = Color.Transparent;
            this.CPU_Virtualization_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Virtualization_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_Virtualization_V.ImeMode = ImeMode.NoControl;
            this.CPU_Virtualization_V.Location = new Point(382, 59);
            this.CPU_Virtualization_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Virtualization_V.Name = "CPU_Virtualization_V";
            this.CPU_Virtualization_V.Size = new Size(37, 20);
            this.CPU_Virtualization_V.TabIndex = 2;
            this.CPU_Virtualization_V.Text = "N/A";
            // 
            // CPU_Handles
            // 
            this.CPU_Handles.AutoSize = true;
            this.CPU_Handles.BackColor = Color.Transparent;
            this.CPU_Handles.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Handles.ImeMode = ImeMode.NoControl;
            this.CPU_Handles.Location = new Point(10, 239);
            this.CPU_Handles.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Handles.Name = "CPU_Handles";
            this.CPU_Handles.Size = new Size(153, 20);
            this.CPU_Handles.TabIndex = 9;
            this.CPU_Handles.Text = "İşlemci Tanıtıcı Sayısı:";
            // 
            // CPU_Handles_V
            // 
            this.CPU_Handles_V.AutoSize = true;
            this.CPU_Handles_V.BackColor = Color.Transparent;
            this.CPU_Handles_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Handles_V.ForeColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            this.CPU_Handles_V.ImeMode = ImeMode.NoControl;
            this.CPU_Handles_V.Location = new Point(382, 239);
            this.CPU_Handles_V.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Handles_V.Name = "CPU_Handles_V";
            this.CPU_Handles_V.Size = new Size(37, 20);
            this.CPU_Handles_V.TabIndex = 10;
            this.CPU_Handles_V.Text = "N/A";
            // 
            // CPU_Features
            // 
            this.CPU_Features.AutoSize = true;
            this.CPU_Features.BackColor = Color.Transparent;
            this.CPU_Features.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CPU_Features.ImeMode = ImeMode.NoControl;
            this.CPU_Features.Location = new Point(10, 284);
            this.CPU_Features.Margin = new Padding(3, 0, 3, 25);
            this.CPU_Features.Name = "CPU_Features";
            this.CPU_Features.Size = new Size(131, 20);
            this.CPU_Features.TabIndex = 11;
            this.CPU_Features.Text = "İşlemci Özellikleri:";
            // 
            // RAM
            // 
            this.RAM.AutoScroll = true;
            this.RAM.Controls.Add(this.RAM_TLP);
            this.RAM.Location = new Point(4, 5);
            this.RAM.Name = "RAM";
            this.RAM.Size = new Size(809, 550);
            this.RAM.TabIndex = 3;
            this.RAM.Text = "RAM";
            this.RAM.UseVisualStyleBackColor = true;
            // 
            // RAM_TLP
            // 
            this.RAM_TLP.AutoSize = true;
            this.RAM_TLP.ColumnCount = 1;
            this.RAM_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.RAM_TLP.Controls.Add(this.ram_panel_1, 0, 0);
            this.RAM_TLP.Controls.Add(this.ram_panel_2, 0, 1);
            this.RAM_TLP.Dock = DockStyle.Top;
            this.RAM_TLP.Location = new Point(0, 0);
            this.RAM_TLP.Name = "RAM_TLP";
            this.RAM_TLP.Padding = new Padding(2, 3, 2, 3);
            this.RAM_TLP.RowCount = 2;
            this.RAM_TLP.RowStyles.Add(new RowStyle());
            this.RAM_TLP.RowStyles.Add(new RowStyle());
            this.RAM_TLP.Size = new Size(792, 876);
            this.RAM_TLP.TabIndex = 0;
            // 
            // ram_panel_1
            // 
            this.ram_panel_1.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.ram_panel_1.BackgroundImageLayout = ImageLayout.Zoom;
            this.ram_panel_1.Controls.Add(this.RAM_ProgressLabel);
            this.ram_panel_1.Controls.Add(this.RAM_ProgressBGPanel);
            this.ram_panel_1.Controls.Add(this.RAM_UsageVirtualRam);
            this.ram_panel_1.Controls.Add(this.RAM_UsageVirtualRam_V);
            this.ram_panel_1.Controls.Add(this.RAM_EmptyVirtualRam);
            this.ram_panel_1.Controls.Add(this.RAM_EmptyVirtualRam_V);
            this.ram_panel_1.Controls.Add(this.RAM_TotalVirtualRam);
            this.ram_panel_1.Controls.Add(this.RAM_TotalVirtualRam_V);
            this.ram_panel_1.Controls.Add(this.RAM_TotalRAM);
            this.ram_panel_1.Controls.Add(this.RAM_TotalRAM_V);
            this.ram_panel_1.Controls.Add(this.RAM_SlotStatus);
            this.ram_panel_1.Controls.Add(this.RAM_SlotStatus_V);
            this.ram_panel_1.Controls.Add(this.RAM_UsageRAMCount_V);
            this.ram_panel_1.Controls.Add(this.RAM_EmptyRamCount_V);
            this.ram_panel_1.Controls.Add(this.RAM_UsageRAMCount);
            this.ram_panel_1.Controls.Add(this.RAM_EmptyRamCount);
            this.ram_panel_1.Dock = DockStyle.Top;
            this.ram_panel_1.Location = new Point(4, 4);
            this.ram_panel_1.Margin = new Padding(2, 1, 2, 1);
            this.ram_panel_1.Name = "ram_panel_1";
            this.ram_panel_1.Padding = new Padding(10);
            this.ram_panel_1.Size = new Size(784, 321);
            this.ram_panel_1.TabIndex = 0;
            // 
            // RAM_ProgressLabel
            // 
            this.RAM_ProgressLabel.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.RAM_ProgressLabel.BackColor = Color.Transparent;
            this.RAM_ProgressLabel.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_ProgressLabel.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_ProgressLabel.ImeMode = ImeMode.NoControl;
            this.RAM_ProgressLabel.Location = new Point(681, 291);
            this.RAM_ProgressLabel.Margin = new Padding(3, 0, 3, 25);
            this.RAM_ProgressLabel.Name = "RAM_ProgressLabel";
            this.RAM_ProgressLabel.Size = new Size(78, 20);
            this.RAM_ProgressLabel.TabIndex = 14;
            this.RAM_ProgressLabel.Text = "N/A";
            this.RAM_ProgressLabel.TextAlign = ContentAlignment.BottomRight;
            // 
            // RAM_ProgressBGPanel
            // 
            this.RAM_ProgressBGPanel.BackColor = Color.White;
            this.RAM_ProgressBGPanel.BorderColor = Color.DodgerBlue;
            this.RAM_ProgressBGPanel.BorderRadius = 4;
            this.RAM_ProgressBGPanel.BorderSize = 0;
            this.RAM_ProgressBGPanel.Controls.Add(this.RAM_ProgressFEPanel);
            this.RAM_ProgressBGPanel.Dock = DockStyle.Right;
            this.RAM_ProgressBGPanel.Location = new Point(765, 10);
            this.RAM_ProgressBGPanel.Name = "RAM_ProgressBGPanel";
            this.RAM_ProgressBGPanel.Size = new Size(9, 301);
            this.RAM_ProgressBGPanel.TabIndex = 15;
            // 
            // RAM_ProgressFEPanel
            // 
            this.RAM_ProgressFEPanel.BackColor = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(103)))), ((int)(((byte)(192)))));
            this.RAM_ProgressFEPanel.BorderColor = Color.DodgerBlue;
            this.RAM_ProgressFEPanel.BorderRadius = 4;
            this.RAM_ProgressFEPanel.BorderSize = 0;
            this.RAM_ProgressFEPanel.Dock = DockStyle.Bottom;
            this.RAM_ProgressFEPanel.Location = new Point(0, 301);
            this.RAM_ProgressFEPanel.Name = "RAM_ProgressFEPanel";
            this.RAM_ProgressFEPanel.Size = new Size(9, 0);
            this.RAM_ProgressFEPanel.TabIndex = 0;
            // 
            // RAM_UsageVirtualRam
            // 
            this.RAM_UsageVirtualRam.AutoSize = true;
            this.RAM_UsageVirtualRam.BackColor = Color.Transparent;
            this.RAM_UsageVirtualRam.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_UsageVirtualRam.ImeMode = ImeMode.NoControl;
            this.RAM_UsageVirtualRam.Location = new Point(10, 193);
            this.RAM_UsageVirtualRam.Margin = new Padding(3, 0, 3, 25);
            this.RAM_UsageVirtualRam.Name = "RAM_UsageVirtualRam";
            this.RAM_UsageVirtualRam.Size = new Size(220, 20);
            this.RAM_UsageVirtualRam.TabIndex = 8;
            this.RAM_UsageVirtualRam.Text = "Kullanılan Sanal Bellek Miktarı:";
            // 
            // RAM_UsageVirtualRam_V
            // 
            this.RAM_UsageVirtualRam_V.AutoSize = true;
            this.RAM_UsageVirtualRam_V.BackColor = Color.Transparent;
            this.RAM_UsageVirtualRam_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_UsageVirtualRam_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_UsageVirtualRam_V.ImeMode = ImeMode.NoControl;
            this.RAM_UsageVirtualRam_V.Location = new Point(382, 193);
            this.RAM_UsageVirtualRam_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_UsageVirtualRam_V.Name = "RAM_UsageVirtualRam_V";
            this.RAM_UsageVirtualRam_V.Size = new Size(37, 20);
            this.RAM_UsageVirtualRam_V.TabIndex = 9;
            this.RAM_UsageVirtualRam_V.Text = "N/A";
            // 
            // RAM_EmptyVirtualRam
            // 
            this.RAM_EmptyVirtualRam.AutoSize = true;
            this.RAM_EmptyVirtualRam.BackColor = Color.Transparent;
            this.RAM_EmptyVirtualRam.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_EmptyVirtualRam.ImeMode = ImeMode.NoControl;
            this.RAM_EmptyVirtualRam.Location = new Point(10, 238);
            this.RAM_EmptyVirtualRam.Margin = new Padding(3, 0, 3, 25);
            this.RAM_EmptyVirtualRam.Name = "RAM_EmptyVirtualRam";
            this.RAM_EmptyVirtualRam.Size = new Size(176, 20);
            this.RAM_EmptyVirtualRam.TabIndex = 10;
            this.RAM_EmptyVirtualRam.Text = "Boş Sanal Bellek Miktarı:";
            // 
            // RAM_EmptyVirtualRam_V
            // 
            this.RAM_EmptyVirtualRam_V.AutoSize = true;
            this.RAM_EmptyVirtualRam_V.BackColor = Color.Transparent;
            this.RAM_EmptyVirtualRam_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_EmptyVirtualRam_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_EmptyVirtualRam_V.ImeMode = ImeMode.NoControl;
            this.RAM_EmptyVirtualRam_V.Location = new Point(382, 238);
            this.RAM_EmptyVirtualRam_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_EmptyVirtualRam_V.Name = "RAM_EmptyVirtualRam_V";
            this.RAM_EmptyVirtualRam_V.Size = new Size(37, 20);
            this.RAM_EmptyVirtualRam_V.TabIndex = 11;
            this.RAM_EmptyVirtualRam_V.Text = "N/A";
            // 
            // RAM_TotalVirtualRam
            // 
            this.RAM_TotalVirtualRam.AutoSize = true;
            this.RAM_TotalVirtualRam.BackColor = Color.Transparent;
            this.RAM_TotalVirtualRam.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_TotalVirtualRam.ImeMode = ImeMode.NoControl;
            this.RAM_TotalVirtualRam.Location = new Point(10, 148);
            this.RAM_TotalVirtualRam.Margin = new Padding(3, 0, 3, 25);
            this.RAM_TotalVirtualRam.Name = "RAM_TotalVirtualRam";
            this.RAM_TotalVirtualRam.Size = new Size(148, 20);
            this.RAM_TotalVirtualRam.TabIndex = 6;
            this.RAM_TotalVirtualRam.Text = "Sanal Bellek Miktarı:";
            // 
            // RAM_TotalVirtualRam_V
            // 
            this.RAM_TotalVirtualRam_V.AutoSize = true;
            this.RAM_TotalVirtualRam_V.BackColor = Color.Transparent;
            this.RAM_TotalVirtualRam_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_TotalVirtualRam_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_TotalVirtualRam_V.ImeMode = ImeMode.NoControl;
            this.RAM_TotalVirtualRam_V.Location = new Point(382, 148);
            this.RAM_TotalVirtualRam_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_TotalVirtualRam_V.Name = "RAM_TotalVirtualRam_V";
            this.RAM_TotalVirtualRam_V.Size = new Size(37, 20);
            this.RAM_TotalVirtualRam_V.TabIndex = 7;
            this.RAM_TotalVirtualRam_V.Text = "N/A";
            // 
            // RAM_TotalRAM
            // 
            this.RAM_TotalRAM.AutoSize = true;
            this.RAM_TotalRAM.BackColor = Color.Transparent;
            this.RAM_TotalRAM.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_TotalRAM.ImeMode = ImeMode.NoControl;
            this.RAM_TotalRAM.Location = new Point(10, 13);
            this.RAM_TotalRAM.Margin = new Padding(3, 0, 3, 25);
            this.RAM_TotalRAM.Name = "RAM_TotalRAM";
            this.RAM_TotalRAM.Size = new Size(153, 20);
            this.RAM_TotalRAM.TabIndex = 0;
            this.RAM_TotalRAM.Text = "Toplam RAM Miktarı:";
            // 
            // RAM_TotalRAM_V
            // 
            this.RAM_TotalRAM_V.AutoSize = true;
            this.RAM_TotalRAM_V.BackColor = Color.Transparent;
            this.RAM_TotalRAM_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_TotalRAM_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_TotalRAM_V.ImeMode = ImeMode.NoControl;
            this.RAM_TotalRAM_V.Location = new Point(382, 13);
            this.RAM_TotalRAM_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_TotalRAM_V.Name = "RAM_TotalRAM_V";
            this.RAM_TotalRAM_V.Size = new Size(37, 20);
            this.RAM_TotalRAM_V.TabIndex = 1;
            this.RAM_TotalRAM_V.Text = "N/A";
            // 
            // RAM_SlotStatus
            // 
            this.RAM_SlotStatus.AutoSize = true;
            this.RAM_SlotStatus.BackColor = Color.Transparent;
            this.RAM_SlotStatus.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_SlotStatus.ImeMode = ImeMode.NoControl;
            this.RAM_SlotStatus.Location = new Point(10, 283);
            this.RAM_SlotStatus.Margin = new Padding(3, 0, 3, 25);
            this.RAM_SlotStatus.Name = "RAM_SlotStatus";
            this.RAM_SlotStatus.Size = new Size(137, 20);
            this.RAM_SlotStatus.TabIndex = 12;
            this.RAM_SlotStatus.Text = "RAM Slot Durumu:";
            // 
            // RAM_SlotStatus_V
            // 
            this.RAM_SlotStatus_V.AutoSize = true;
            this.RAM_SlotStatus_V.BackColor = Color.Transparent;
            this.RAM_SlotStatus_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_SlotStatus_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_SlotStatus_V.ImeMode = ImeMode.NoControl;
            this.RAM_SlotStatus_V.Location = new Point(382, 283);
            this.RAM_SlotStatus_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_SlotStatus_V.Name = "RAM_SlotStatus_V";
            this.RAM_SlotStatus_V.Size = new Size(37, 20);
            this.RAM_SlotStatus_V.TabIndex = 13;
            this.RAM_SlotStatus_V.Text = "N/A";
            // 
            // RAM_UsageRAMCount_V
            // 
            this.RAM_UsageRAMCount_V.AutoSize = true;
            this.RAM_UsageRAMCount_V.BackColor = Color.Transparent;
            this.RAM_UsageRAMCount_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_UsageRAMCount_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_UsageRAMCount_V.ImeMode = ImeMode.NoControl;
            this.RAM_UsageRAMCount_V.Location = new Point(382, 58);
            this.RAM_UsageRAMCount_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_UsageRAMCount_V.Name = "RAM_UsageRAMCount_V";
            this.RAM_UsageRAMCount_V.Size = new Size(37, 20);
            this.RAM_UsageRAMCount_V.TabIndex = 3;
            this.RAM_UsageRAMCount_V.Text = "N/A";
            // 
            // RAM_EmptyRamCount_V
            // 
            this.RAM_EmptyRamCount_V.AutoSize = true;
            this.RAM_EmptyRamCount_V.BackColor = Color.Transparent;
            this.RAM_EmptyRamCount_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_EmptyRamCount_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_EmptyRamCount_V.ImeMode = ImeMode.NoControl;
            this.RAM_EmptyRamCount_V.Location = new Point(382, 103);
            this.RAM_EmptyRamCount_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_EmptyRamCount_V.Name = "RAM_EmptyRamCount_V";
            this.RAM_EmptyRamCount_V.Size = new Size(37, 20);
            this.RAM_EmptyRamCount_V.TabIndex = 5;
            this.RAM_EmptyRamCount_V.Text = "N/A";
            // 
            // RAM_UsageRAMCount
            // 
            this.RAM_UsageRAMCount.AutoSize = true;
            this.RAM_UsageRAMCount.BackColor = Color.Transparent;
            this.RAM_UsageRAMCount.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_UsageRAMCount.ImeMode = ImeMode.NoControl;
            this.RAM_UsageRAMCount.Location = new Point(10, 58);
            this.RAM_UsageRAMCount.Margin = new Padding(3, 0, 3, 25);
            this.RAM_UsageRAMCount.Name = "RAM_UsageRAMCount";
            this.RAM_UsageRAMCount.Size = new Size(171, 20);
            this.RAM_UsageRAMCount.TabIndex = 2;
            this.RAM_UsageRAMCount.Text = "Kullanılan RAM Miktarı:";
            // 
            // RAM_EmptyRamCount
            // 
            this.RAM_EmptyRamCount.AutoSize = true;
            this.RAM_EmptyRamCount.BackColor = Color.Transparent;
            this.RAM_EmptyRamCount.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_EmptyRamCount.ImeMode = ImeMode.NoControl;
            this.RAM_EmptyRamCount.Location = new Point(10, 103);
            this.RAM_EmptyRamCount.Margin = new Padding(3, 0, 3, 25);
            this.RAM_EmptyRamCount.Name = "RAM_EmptyRamCount";
            this.RAM_EmptyRamCount.Size = new Size(127, 20);
            this.RAM_EmptyRamCount.TabIndex = 4;
            this.RAM_EmptyRamCount.Text = "Boş RAM Miktarı:";
            // 
            // ram_panel_2
            // 
            this.ram_panel_2.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.ram_panel_2.BackgroundImageLayout = ImageLayout.Zoom;
            this.ram_panel_2.Controls.Add(this.RAM_ScrollTop);
            this.ram_panel_2.Controls.Add(this.RAM_Selector_List);
            this.ram_panel_2.Controls.Add(this.RAM_DataWidth_V);
            this.ram_panel_2.Controls.Add(this.RAM_DataWidth);
            this.ram_panel_2.Controls.Add(this.RAM_BankLabel_V);
            this.ram_panel_2.Controls.Add(this.RAM_PartNumber_V);
            this.ram_panel_2.Controls.Add(this.RAM_BellekType_V);
            this.ram_panel_2.Controls.Add(this.RAM_Manufacturer_V);
            this.ram_panel_2.Controls.Add(this.RAM_Serial_V);
            this.ram_panel_2.Controls.Add(this.RAM_Amount);
            this.ram_panel_2.Controls.Add(this.RAM_Amount_V);
            this.ram_panel_2.Controls.Add(this.RAM_Selector);
            this.ram_panel_2.Controls.Add(this.RAM_BankLabel);
            this.ram_panel_2.Controls.Add(this.RAM_Volt);
            this.ram_panel_2.Controls.Add(this.RAM_PartNumber);
            this.ram_panel_2.Controls.Add(this.RAM_Volt_V);
            this.ram_panel_2.Controls.Add(this.RAM_FormFactor_V);
            this.ram_panel_2.Controls.Add(this.RAM_Serial);
            this.ram_panel_2.Controls.Add(this.RAM_FormFactor);
            this.ram_panel_2.Controls.Add(this.RAM_BellekType);
            this.ram_panel_2.Controls.Add(this.RAM_Frequency);
            this.ram_panel_2.Controls.Add(this.RAM_Manufacturer);
            this.ram_panel_2.Controls.Add(this.RAM_Frequency_V);
            this.ram_panel_2.Controls.Add(this.RAM_Type);
            this.ram_panel_2.Controls.Add(this.RAM_Type_V);
            this.ram_panel_2.Dock = DockStyle.Top;
            this.ram_panel_2.Location = new Point(4, 327);
            this.ram_panel_2.Margin = new Padding(2, 1, 2, 1);
            this.ram_panel_2.Name = "ram_panel_2";
            this.ram_panel_2.Size = new Size(784, 545);
            this.ram_panel_2.TabIndex = 0;
            // 
            // RAM_ScrollTop
            // 
            this.RAM_ScrollTop.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.RAM_ScrollTop.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_ScrollTop.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_ScrollTop.BorderColor = Color.DodgerBlue;
            this.RAM_ScrollTop.BorderRadius = 10;
            this.RAM_ScrollTop.BorderSize = 0;
            this.RAM_ScrollTop.Cursor = Cursors.Hand;
            this.RAM_ScrollTop.FlatAppearance.BorderSize = 0;
            this.RAM_ScrollTop.FlatStyle = FlatStyle.Flat;
            this.RAM_ScrollTop.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.RAM_ScrollTop.ForeColor = Color.White;
            this.RAM_ScrollTop.ImageAlign = ContentAlignment.MiddleLeft;
            this.RAM_ScrollTop.Location = new Point(754, 498);
            this.RAM_ScrollTop.Name = "RAM_ScrollTop";
            this.RAM_ScrollTop.Padding = new Padding(5, 0, 5, 0);
            this.RAM_ScrollTop.Size = new Size(34, 34);
            this.RAM_ScrollTop.TabIndex = 24;
            this.RAM_ScrollTop.TextColor = Color.White;
            this.RAM_ScrollTop.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.RAM_ScrollTop.UseVisualStyleBackColor = false;
            // 
            // RAM_Selector_List
            // 
            this.RAM_Selector_List.Cursor = Cursors.Hand;
            this.RAM_Selector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.RAM_Selector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.RAM_Selector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_Selector_List.FormattingEnabled = true;
            this.RAM_Selector_List.ItemHeight = 27;
            this.RAM_Selector_List.Location = new Point(386, 7);
            this.RAM_Selector_List.Margin = new Padding(3, 3, 3, 25);
            this.RAM_Selector_List.Name = "RAM_Selector_List";
            this.RAM_Selector_List.Size = new Size(325, 33);
            this.RAM_Selector_List.TabIndex = 1;
            this.RAM_Selector_List.SelectedIndexChanged += new EventHandler(this.RAM_Selector_List_SelectedIndexChanged);
            // 
            // RAM_DataWidth_V
            // 
            this.RAM_DataWidth_V.AutoSize = true;
            this.RAM_DataWidth_V.BackColor = Color.Transparent;
            this.RAM_DataWidth_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_DataWidth_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_DataWidth_V.ImeMode = ImeMode.NoControl;
            this.RAM_DataWidth_V.Location = new Point(382, 418);
            this.RAM_DataWidth_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_DataWidth_V.Name = "RAM_DataWidth_V";
            this.RAM_DataWidth_V.Size = new Size(37, 20);
            this.RAM_DataWidth_V.TabIndex = 19;
            this.RAM_DataWidth_V.Text = "N/A";
            // 
            // RAM_DataWidth
            // 
            this.RAM_DataWidth.AutoSize = true;
            this.RAM_DataWidth.BackColor = Color.Transparent;
            this.RAM_DataWidth.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_DataWidth.ImeMode = ImeMode.NoControl;
            this.RAM_DataWidth.Location = new Point(10, 418);
            this.RAM_DataWidth.Margin = new Padding(3, 0, 3, 25);
            this.RAM_DataWidth.Name = "RAM_DataWidth";
            this.RAM_DataWidth.Size = new Size(116, 20);
            this.RAM_DataWidth.TabIndex = 18;
            this.RAM_DataWidth.Text = "Bellek Genişliği:";
            // 
            // RAM_BankLabel_V
            // 
            this.RAM_BankLabel_V.AutoSize = true;
            this.RAM_BankLabel_V.BackColor = Color.Transparent;
            this.RAM_BankLabel_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_BankLabel_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_BankLabel_V.ImeMode = ImeMode.NoControl;
            this.RAM_BankLabel_V.Location = new Point(382, 373);
            this.RAM_BankLabel_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_BankLabel_V.Name = "RAM_BankLabel_V";
            this.RAM_BankLabel_V.Size = new Size(37, 20);
            this.RAM_BankLabel_V.TabIndex = 17;
            this.RAM_BankLabel_V.Text = "N/A";
            // 
            // RAM_PartNumber_V
            // 
            this.RAM_PartNumber_V.AutoSize = true;
            this.RAM_PartNumber_V.BackColor = Color.Transparent;
            this.RAM_PartNumber_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_PartNumber_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_PartNumber_V.ImeMode = ImeMode.NoControl;
            this.RAM_PartNumber_V.Location = new Point(382, 508);
            this.RAM_PartNumber_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_PartNumber_V.Name = "RAM_PartNumber_V";
            this.RAM_PartNumber_V.Size = new Size(37, 20);
            this.RAM_PartNumber_V.TabIndex = 23;
            this.RAM_PartNumber_V.Text = "N/A";
            // 
            // RAM_BellekType_V
            // 
            this.RAM_BellekType_V.AutoSize = true;
            this.RAM_BellekType_V.BackColor = Color.Transparent;
            this.RAM_BellekType_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_BellekType_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_BellekType_V.ImeMode = ImeMode.NoControl;
            this.RAM_BellekType_V.Location = new Point(382, 463);
            this.RAM_BellekType_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_BellekType_V.Name = "RAM_BellekType_V";
            this.RAM_BellekType_V.Size = new Size(37, 20);
            this.RAM_BellekType_V.TabIndex = 21;
            this.RAM_BellekType_V.Text = "N/A";
            // 
            // RAM_Manufacturer_V
            // 
            this.RAM_Manufacturer_V.AutoSize = true;
            this.RAM_Manufacturer_V.BackColor = Color.Transparent;
            this.RAM_Manufacturer_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_Manufacturer_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_Manufacturer_V.ImeMode = ImeMode.NoControl;
            this.RAM_Manufacturer_V.Location = new Point(382, 328);
            this.RAM_Manufacturer_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_Manufacturer_V.Name = "RAM_Manufacturer_V";
            this.RAM_Manufacturer_V.Size = new Size(37, 20);
            this.RAM_Manufacturer_V.TabIndex = 15;
            this.RAM_Manufacturer_V.Text = "N/A";
            // 
            // RAM_Serial_V
            // 
            this.RAM_Serial_V.AutoSize = true;
            this.RAM_Serial_V.BackColor = Color.Transparent;
            this.RAM_Serial_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_Serial_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_Serial_V.ImeMode = ImeMode.NoControl;
            this.RAM_Serial_V.Location = new Point(382, 283);
            this.RAM_Serial_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_Serial_V.Name = "RAM_Serial_V";
            this.RAM_Serial_V.Size = new Size(37, 20);
            this.RAM_Serial_V.TabIndex = 13;
            this.RAM_Serial_V.Text = "N/A";
            // 
            // RAM_Amount
            // 
            this.RAM_Amount.AutoSize = true;
            this.RAM_Amount.BackColor = Color.Transparent;
            this.RAM_Amount.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_Amount.ImeMode = ImeMode.NoControl;
            this.RAM_Amount.Location = new Point(10, 58);
            this.RAM_Amount.Margin = new Padding(3, 0, 3, 25);
            this.RAM_Amount.Name = "RAM_Amount";
            this.RAM_Amount.Size = new Size(99, 20);
            this.RAM_Amount.TabIndex = 2;
            this.RAM_Amount.Text = "RAM Miktarı:";
            // 
            // RAM_Amount_V
            // 
            this.RAM_Amount_V.AutoSize = true;
            this.RAM_Amount_V.BackColor = Color.Transparent;
            this.RAM_Amount_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_Amount_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_Amount_V.ImeMode = ImeMode.NoControl;
            this.RAM_Amount_V.Location = new Point(382, 58);
            this.RAM_Amount_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_Amount_V.Name = "RAM_Amount_V";
            this.RAM_Amount_V.Size = new Size(37, 20);
            this.RAM_Amount_V.TabIndex = 3;
            this.RAM_Amount_V.Text = "N/A";
            // 
            // RAM_Selector
            // 
            this.RAM_Selector.AutoSize = true;
            this.RAM_Selector.BackColor = Color.Transparent;
            this.RAM_Selector.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_Selector.ImeMode = ImeMode.NoControl;
            this.RAM_Selector.Location = new Point(10, 13);
            this.RAM_Selector.Margin = new Padding(3, 0, 3, 25);
            this.RAM_Selector.Name = "RAM_Selector";
            this.RAM_Selector.Size = new Size(136, 20);
            this.RAM_Selector.TabIndex = 0;
            this.RAM_Selector.Text = "RAM Slotu Seçiniz:";
            // 
            // RAM_BankLabel
            // 
            this.RAM_BankLabel.AutoSize = true;
            this.RAM_BankLabel.BackColor = Color.Transparent;
            this.RAM_BankLabel.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_BankLabel.ImeMode = ImeMode.NoControl;
            this.RAM_BankLabel.Location = new Point(10, 373);
            this.RAM_BankLabel.Margin = new Padding(3, 0, 3, 25);
            this.RAM_BankLabel.Name = "RAM_BankLabel";
            this.RAM_BankLabel.Size = new Size(91, 20);
            this.RAM_BankLabel.TabIndex = 16;
            this.RAM_BankLabel.Text = "Bank Labeli:";
            // 
            // RAM_Volt
            // 
            this.RAM_Volt.AutoSize = true;
            this.RAM_Volt.BackColor = Color.Transparent;
            this.RAM_Volt.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_Volt.ImeMode = ImeMode.NoControl;
            this.RAM_Volt.Location = new Point(10, 193);
            this.RAM_Volt.Margin = new Padding(3, 0, 3, 25);
            this.RAM_Volt.Name = "RAM_Volt";
            this.RAM_Volt.Size = new Size(93, 20);
            this.RAM_Volt.TabIndex = 8;
            this.RAM_Volt.Text = "RAM Voltajı:";
            // 
            // RAM_PartNumber
            // 
            this.RAM_PartNumber.AutoSize = true;
            this.RAM_PartNumber.BackColor = Color.Transparent;
            this.RAM_PartNumber.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_PartNumber.ImeMode = ImeMode.NoControl;
            this.RAM_PartNumber.Location = new Point(10, 508);
            this.RAM_PartNumber.Margin = new Padding(3, 0, 3, 25);
            this.RAM_PartNumber.Name = "RAM_PartNumber";
            this.RAM_PartNumber.Size = new Size(127, 20);
            this.RAM_PartNumber.TabIndex = 22;
            this.RAM_PartNumber.Text = "Bölüm Numarası:";
            // 
            // RAM_Volt_V
            // 
            this.RAM_Volt_V.AutoSize = true;
            this.RAM_Volt_V.BackColor = Color.Transparent;
            this.RAM_Volt_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_Volt_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_Volt_V.ImeMode = ImeMode.NoControl;
            this.RAM_Volt_V.Location = new Point(382, 193);
            this.RAM_Volt_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_Volt_V.Name = "RAM_Volt_V";
            this.RAM_Volt_V.Size = new Size(37, 20);
            this.RAM_Volt_V.TabIndex = 9;
            this.RAM_Volt_V.Text = "N/A";
            // 
            // RAM_FormFactor_V
            // 
            this.RAM_FormFactor_V.AutoSize = true;
            this.RAM_FormFactor_V.BackColor = Color.Transparent;
            this.RAM_FormFactor_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_FormFactor_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_FormFactor_V.ImeMode = ImeMode.NoControl;
            this.RAM_FormFactor_V.Location = new Point(382, 238);
            this.RAM_FormFactor_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_FormFactor_V.Name = "RAM_FormFactor_V";
            this.RAM_FormFactor_V.Size = new Size(37, 20);
            this.RAM_FormFactor_V.TabIndex = 11;
            this.RAM_FormFactor_V.Text = "N/A";
            // 
            // RAM_Serial
            // 
            this.RAM_Serial.AutoSize = true;
            this.RAM_Serial.BackColor = Color.Transparent;
            this.RAM_Serial.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_Serial.ImeMode = ImeMode.NoControl;
            this.RAM_Serial.Location = new Point(10, 283);
            this.RAM_Serial.Margin = new Padding(3, 0, 3, 25);
            this.RAM_Serial.Name = "RAM_Serial";
            this.RAM_Serial.Size = new Size(146, 20);
            this.RAM_Serial.TabIndex = 12;
            this.RAM_Serial.Text = "RAM Seri Numarası:";
            // 
            // RAM_FormFactor
            // 
            this.RAM_FormFactor.AutoSize = true;
            this.RAM_FormFactor.BackColor = Color.Transparent;
            this.RAM_FormFactor.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_FormFactor.ImeMode = ImeMode.NoControl;
            this.RAM_FormFactor.Location = new Point(10, 238);
            this.RAM_FormFactor.Margin = new Padding(3, 0, 3, 25);
            this.RAM_FormFactor.Name = "RAM_FormFactor";
            this.RAM_FormFactor.Size = new Size(105, 20);
            this.RAM_FormFactor.TabIndex = 10;
            this.RAM_FormFactor.Text = "Form Faktorü:";
            // 
            // RAM_BellekType
            // 
            this.RAM_BellekType.AutoSize = true;
            this.RAM_BellekType.BackColor = Color.Transparent;
            this.RAM_BellekType.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_BellekType.ImeMode = ImeMode.NoControl;
            this.RAM_BellekType.Location = new Point(10, 463);
            this.RAM_BellekType.Margin = new Padding(3, 0, 3, 25);
            this.RAM_BellekType.Name = "RAM_BellekType";
            this.RAM_BellekType.Size = new Size(83, 20);
            this.RAM_BellekType.TabIndex = 20;
            this.RAM_BellekType.Text = "Bellek Tipi:";
            // 
            // RAM_Frequency
            // 
            this.RAM_Frequency.AutoSize = true;
            this.RAM_Frequency.BackColor = Color.Transparent;
            this.RAM_Frequency.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_Frequency.ImeMode = ImeMode.NoControl;
            this.RAM_Frequency.Location = new Point(10, 148);
            this.RAM_Frequency.Margin = new Padding(3, 0, 3, 25);
            this.RAM_Frequency.Name = "RAM_Frequency";
            this.RAM_Frequency.Size = new Size(107, 20);
            this.RAM_Frequency.TabIndex = 6;
            this.RAM_Frequency.Text = "RAM Frekansı:";
            // 
            // RAM_Manufacturer
            // 
            this.RAM_Manufacturer.AutoSize = true;
            this.RAM_Manufacturer.BackColor = Color.Transparent;
            this.RAM_Manufacturer.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_Manufacturer.ImeMode = ImeMode.NoControl;
            this.RAM_Manufacturer.Location = new Point(10, 328);
            this.RAM_Manufacturer.Margin = new Padding(3, 0, 3, 25);
            this.RAM_Manufacturer.Name = "RAM_Manufacturer";
            this.RAM_Manufacturer.Size = new Size(105, 20);
            this.RAM_Manufacturer.TabIndex = 14;
            this.RAM_Manufacturer.Text = "RAM Üreticisi:";
            // 
            // RAM_Frequency_V
            // 
            this.RAM_Frequency_V.AutoSize = true;
            this.RAM_Frequency_V.BackColor = Color.Transparent;
            this.RAM_Frequency_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_Frequency_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_Frequency_V.ImeMode = ImeMode.NoControl;
            this.RAM_Frequency_V.Location = new Point(382, 148);
            this.RAM_Frequency_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_Frequency_V.Name = "RAM_Frequency_V";
            this.RAM_Frequency_V.Size = new Size(37, 20);
            this.RAM_Frequency_V.TabIndex = 7;
            this.RAM_Frequency_V.Text = "N/A";
            // 
            // RAM_Type
            // 
            this.RAM_Type.AutoSize = true;
            this.RAM_Type.BackColor = Color.Transparent;
            this.RAM_Type.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_Type.ImeMode = ImeMode.NoControl;
            this.RAM_Type.Location = new Point(10, 103);
            this.RAM_Type.Margin = new Padding(3, 0, 3, 25);
            this.RAM_Type.Name = "RAM_Type";
            this.RAM_Type.Size = new Size(75, 20);
            this.RAM_Type.TabIndex = 4;
            this.RAM_Type.Text = "RAM Tipi:";
            // 
            // RAM_Type_V
            // 
            this.RAM_Type_V.AutoSize = true;
            this.RAM_Type_V.BackColor = Color.Transparent;
            this.RAM_Type_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.RAM_Type_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.RAM_Type_V.ImeMode = ImeMode.NoControl;
            this.RAM_Type_V.Location = new Point(382, 103);
            this.RAM_Type_V.Margin = new Padding(3, 0, 3, 25);
            this.RAM_Type_V.Name = "RAM_Type_V";
            this.RAM_Type_V.Size = new Size(37, 20);
            this.RAM_Type_V.TabIndex = 5;
            this.RAM_Type_V.Text = "N/A";
            // 
            // GPU
            // 
            this.GPU.AutoScroll = true;
            this.GPU.Controls.Add(this.GPU_TLP);
            this.GPU.Location = new Point(4, 5);
            this.GPU.Name = "GPU";
            this.GPU.Size = new Size(809, 550);
            this.GPU.TabIndex = 4;
            this.GPU.Text = "GPU";
            this.GPU.UseVisualStyleBackColor = true;
            // 
            // GPU_TLP
            // 
            this.GPU_TLP.AutoSize = true;
            this.GPU_TLP.ColumnCount = 1;
            this.GPU_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.GPU_TLP.Controls.Add(this.gpu_panel_1, 0, 0);
            this.GPU_TLP.Controls.Add(this.gpu_panel_2, 0, 1);
            this.GPU_TLP.Dock = DockStyle.Top;
            this.GPU_TLP.Location = new Point(0, 0);
            this.GPU_TLP.Name = "GPU_TLP";
            this.GPU_TLP.Padding = new Padding(2, 3, 2, 3);
            this.GPU_TLP.RowCount = 2;
            this.GPU_TLP.RowStyles.Add(new RowStyle());
            this.GPU_TLP.RowStyles.Add(new RowStyle());
            this.GPU_TLP.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            this.GPU_TLP.Size = new Size(792, 1365);
            this.GPU_TLP.TabIndex = 0;
            // 
            // gpu_panel_1
            // 
            this.gpu_panel_1.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.gpu_panel_1.BackgroundImageLayout = ImageLayout.Zoom;
            this.gpu_panel_1.Controls.Add(this.GPU_DirectXMax);
            this.gpu_panel_1.Controls.Add(this.GPU_DirectXAll);
            this.gpu_panel_1.Controls.Add(this.GPU_DirectXMax_V);
            this.gpu_panel_1.Controls.Add(this.GPU_DirectXAll_V);
            this.gpu_panel_1.Controls.Add(this.GPU_Selector_List);
            this.gpu_panel_1.Controls.Add(this.GPU_VRAM);
            this.gpu_panel_1.Controls.Add(this.GPU_VRAM_V);
            this.gpu_panel_1.Controls.Add(this.GPU_CurrentColor);
            this.gpu_panel_1.Controls.Add(this.GPU_CurrentColor_V);
            this.gpu_panel_1.Controls.Add(this.GPU_DeviceID);
            this.gpu_panel_1.Controls.Add(this.GPU_DeviceID_V);
            this.gpu_panel_1.Controls.Add(this.GPU_INFSectionFile);
            this.gpu_panel_1.Controls.Add(this.GPU_INFSectionFile_V);
            this.gpu_panel_1.Controls.Add(this.GPU_Status);
            this.gpu_panel_1.Controls.Add(this.GPU_Status_V);
            this.gpu_panel_1.Controls.Add(this.GPU_InfFileName);
            this.gpu_panel_1.Controls.Add(this.GPU_InfFileName_V);
            this.gpu_panel_1.Controls.Add(this.GPU_GraphicDriversName);
            this.gpu_panel_1.Controls.Add(this.GPU_GraphicDriversName_V);
            this.gpu_panel_1.Controls.Add(this.GPU_Selector);
            this.gpu_panel_1.Controls.Add(this.GPU_DriverDate);
            this.gpu_panel_1.Controls.Add(this.GPU_DriverDate_V);
            this.gpu_panel_1.Controls.Add(this.GPU_DacType);
            this.gpu_panel_1.Controls.Add(this.GPU_DacType_V);
            this.gpu_panel_1.Controls.Add(this.GPU_Manufacturer);
            this.gpu_panel_1.Controls.Add(this.GPU_Manufacturer_V);
            this.gpu_panel_1.Controls.Add(this.GPU_Version);
            this.gpu_panel_1.Controls.Add(this.GPU_Version_V);
            this.gpu_panel_1.Dock = DockStyle.Top;
            this.gpu_panel_1.Location = new Point(4, 4);
            this.gpu_panel_1.Margin = new Padding(2, 1, 2, 1);
            this.gpu_panel_1.Name = "gpu_panel_1";
            this.gpu_panel_1.Size = new Size(784, 635);
            this.gpu_panel_1.TabIndex = 0;
            // 
            // GPU_DirectXMax
            // 
            this.GPU_DirectXMax.AutoSize = true;
            this.GPU_DirectXMax.BackColor = Color.Transparent;
            this.GPU_DirectXMax.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_DirectXMax.ImeMode = ImeMode.NoControl;
            this.GPU_DirectXMax.Location = new Point(10, 463);
            this.GPU_DirectXMax.Margin = new Padding(3, 0, 3, 25);
            this.GPU_DirectXMax.Name = "GPU_DirectXMax";
            this.GPU_DirectXMax.Size = new Size(190, 20);
            this.GPU_DirectXMax.TabIndex = 20;
            this.GPU_DirectXMax.Text = "En Yüksek DirectX Desteği:";
            // 
            // GPU_DirectXAll
            // 
            this.GPU_DirectXAll.AutoSize = true;
            this.GPU_DirectXAll.BackColor = Color.Transparent;
            this.GPU_DirectXAll.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_DirectXAll.ImeMode = ImeMode.NoControl;
            this.GPU_DirectXAll.Location = new Point(10, 418);
            this.GPU_DirectXAll.Margin = new Padding(3, 0, 3, 25);
            this.GPU_DirectXAll.Name = "GPU_DirectXAll";
            this.GPU_DirectXAll.Size = new Size(118, 20);
            this.GPU_DirectXAll.TabIndex = 18;
            this.GPU_DirectXAll.Text = "DirectX Desteği:";
            // 
            // GPU_DirectXMax_V
            // 
            this.GPU_DirectXMax_V.AutoSize = true;
            this.GPU_DirectXMax_V.BackColor = Color.Transparent;
            this.GPU_DirectXMax_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_DirectXMax_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_DirectXMax_V.ImeMode = ImeMode.NoControl;
            this.GPU_DirectXMax_V.Location = new Point(382, 463);
            this.GPU_DirectXMax_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_DirectXMax_V.Name = "GPU_DirectXMax_V";
            this.GPU_DirectXMax_V.Size = new Size(37, 20);
            this.GPU_DirectXMax_V.TabIndex = 21;
            this.GPU_DirectXMax_V.Text = "N/A";
            // 
            // GPU_DirectXAll_V
            // 
            this.GPU_DirectXAll_V.AutoSize = true;
            this.GPU_DirectXAll_V.BackColor = Color.Transparent;
            this.GPU_DirectXAll_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_DirectXAll_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_DirectXAll_V.ImeMode = ImeMode.NoControl;
            this.GPU_DirectXAll_V.Location = new Point(382, 418);
            this.GPU_DirectXAll_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_DirectXAll_V.Name = "GPU_DirectXAll_V";
            this.GPU_DirectXAll_V.Size = new Size(37, 20);
            this.GPU_DirectXAll_V.TabIndex = 19;
            this.GPU_DirectXAll_V.Text = "N/A";
            // 
            // GPU_Selector_List
            // 
            this.GPU_Selector_List.Cursor = Cursors.Hand;
            this.GPU_Selector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.GPU_Selector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.GPU_Selector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_Selector_List.FormattingEnabled = true;
            this.GPU_Selector_List.ItemHeight = 27;
            this.GPU_Selector_List.Location = new Point(386, 7);
            this.GPU_Selector_List.Margin = new Padding(3, 3, 3, 25);
            this.GPU_Selector_List.Name = "GPU_Selector_List";
            this.GPU_Selector_List.Size = new Size(350, 33);
            this.GPU_Selector_List.TabIndex = 1;
            this.GPU_Selector_List.SelectedIndexChanged += new EventHandler(this.GPU_Selector_List_SelectedIndexChanged);
            // 
            // GPU_VRAM
            // 
            this.GPU_VRAM.AutoSize = true;
            this.GPU_VRAM.BackColor = Color.Transparent;
            this.GPU_VRAM.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_VRAM.ImeMode = ImeMode.NoControl;
            this.GPU_VRAM.Location = new Point(10, 103);
            this.GPU_VRAM.Margin = new Padding(3, 0, 3, 25);
            this.GPU_VRAM.Name = "GPU_VRAM";
            this.GPU_VRAM.Size = new Size(149, 20);
            this.GPU_VRAM.TabIndex = 4;
            this.GPU_VRAM.Text = "GPU VRAM Amount:";
            // 
            // GPU_VRAM_V
            // 
            this.GPU_VRAM_V.AutoSize = true;
            this.GPU_VRAM_V.BackColor = Color.Transparent;
            this.GPU_VRAM_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_VRAM_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_VRAM_V.ImeMode = ImeMode.NoControl;
            this.GPU_VRAM_V.Location = new Point(382, 103);
            this.GPU_VRAM_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_VRAM_V.Name = "GPU_VRAM_V";
            this.GPU_VRAM_V.Size = new Size(37, 20);
            this.GPU_VRAM_V.TabIndex = 5;
            this.GPU_VRAM_V.Text = "N/A";
            // 
            // GPU_CurrentColor
            // 
            this.GPU_CurrentColor.AutoSize = true;
            this.GPU_CurrentColor.BackColor = Color.Transparent;
            this.GPU_CurrentColor.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_CurrentColor.ImeMode = ImeMode.NoControl;
            this.GPU_CurrentColor.Location = new Point(10, 598);
            this.GPU_CurrentColor.Margin = new Padding(3, 0, 3, 25);
            this.GPU_CurrentColor.Name = "GPU_CurrentColor";
            this.GPU_CurrentColor.Size = new Size(123, 20);
            this.GPU_CurrentColor.TabIndex = 26;
            this.GPU_CurrentColor.Text = "GPU Renk Sayısı:";
            // 
            // GPU_CurrentColor_V
            // 
            this.GPU_CurrentColor_V.AutoSize = true;
            this.GPU_CurrentColor_V.BackColor = Color.Transparent;
            this.GPU_CurrentColor_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_CurrentColor_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_CurrentColor_V.ImeMode = ImeMode.NoControl;
            this.GPU_CurrentColor_V.Location = new Point(382, 598);
            this.GPU_CurrentColor_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_CurrentColor_V.Name = "GPU_CurrentColor_V";
            this.GPU_CurrentColor_V.Size = new Size(37, 20);
            this.GPU_CurrentColor_V.TabIndex = 27;
            this.GPU_CurrentColor_V.Text = "N/A";
            // 
            // GPU_DeviceID
            // 
            this.GPU_DeviceID.AutoSize = true;
            this.GPU_DeviceID.BackColor = Color.Transparent;
            this.GPU_DeviceID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_DeviceID.ImeMode = ImeMode.NoControl;
            this.GPU_DeviceID.Location = new Point(10, 283);
            this.GPU_DeviceID.Margin = new Padding(3, 0, 3, 25);
            this.GPU_DeviceID.Name = "GPU_DeviceID";
            this.GPU_DeviceID.Size = new Size(161, 20);
            this.GPU_DeviceID.TabIndex = 12;
            this.GPU_DeviceID.Text = "GPU Donanım Kimliği:";
            // 
            // GPU_DeviceID_V
            // 
            this.GPU_DeviceID_V.AutoSize = true;
            this.GPU_DeviceID_V.BackColor = Color.Transparent;
            this.GPU_DeviceID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_DeviceID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_DeviceID_V.ImeMode = ImeMode.NoControl;
            this.GPU_DeviceID_V.Location = new Point(382, 283);
            this.GPU_DeviceID_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_DeviceID_V.Name = "GPU_DeviceID_V";
            this.GPU_DeviceID_V.Size = new Size(37, 20);
            this.GPU_DeviceID_V.TabIndex = 13;
            this.GPU_DeviceID_V.Text = "N/A";
            // 
            // GPU_INFSectionFile
            // 
            this.GPU_INFSectionFile.AutoSize = true;
            this.GPU_INFSectionFile.BackColor = Color.Transparent;
            this.GPU_INFSectionFile.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_INFSectionFile.ImeMode = ImeMode.NoControl;
            this.GPU_INFSectionFile.Location = new Point(10, 553);
            this.GPU_INFSectionFile.Margin = new Padding(3, 0, 3, 25);
            this.GPU_INFSectionFile.Name = "GPU_INFSectionFile";
            this.GPU_INFSectionFile.Size = new Size(229, 20);
            this.GPU_INFSectionFile.TabIndex = 24;
            this.GPU_INFSectionFile.Text = "INF Dosyası Ekran Kartı Bölümü:";
            // 
            // GPU_INFSectionFile_V
            // 
            this.GPU_INFSectionFile_V.AutoSize = true;
            this.GPU_INFSectionFile_V.BackColor = Color.Transparent;
            this.GPU_INFSectionFile_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_INFSectionFile_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_INFSectionFile_V.ImeMode = ImeMode.NoControl;
            this.GPU_INFSectionFile_V.Location = new Point(382, 553);
            this.GPU_INFSectionFile_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_INFSectionFile_V.Name = "GPU_INFSectionFile_V";
            this.GPU_INFSectionFile_V.Size = new Size(37, 20);
            this.GPU_INFSectionFile_V.TabIndex = 25;
            this.GPU_INFSectionFile_V.Text = "N/A";
            // 
            // GPU_Status
            // 
            this.GPU_Status.AutoSize = true;
            this.GPU_Status.BackColor = Color.Transparent;
            this.GPU_Status.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_Status.ImeMode = ImeMode.NoControl;
            this.GPU_Status.Location = new Point(10, 238);
            this.GPU_Status.Margin = new Padding(3, 0, 3, 25);
            this.GPU_Status.Name = "GPU_Status";
            this.GPU_Status.Size = new Size(104, 20);
            this.GPU_Status.TabIndex = 10;
            this.GPU_Status.Text = "GPU Durumu:";
            // 
            // GPU_Status_V
            // 
            this.GPU_Status_V.AutoSize = true;
            this.GPU_Status_V.BackColor = Color.Transparent;
            this.GPU_Status_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_Status_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_Status_V.ImeMode = ImeMode.NoControl;
            this.GPU_Status_V.Location = new Point(382, 238);
            this.GPU_Status_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_Status_V.Name = "GPU_Status_V";
            this.GPU_Status_V.Size = new Size(37, 20);
            this.GPU_Status_V.TabIndex = 11;
            this.GPU_Status_V.Text = "N/A";
            // 
            // GPU_InfFileName
            // 
            this.GPU_InfFileName.AutoSize = true;
            this.GPU_InfFileName.BackColor = Color.Transparent;
            this.GPU_InfFileName.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_InfFileName.ImeMode = ImeMode.NoControl;
            this.GPU_InfFileName.Location = new Point(10, 508);
            this.GPU_InfFileName.Margin = new Padding(3, 0, 3, 25);
            this.GPU_InfFileName.Name = "GPU_InfFileName";
            this.GPU_InfFileName.Size = new Size(120, 20);
            this.GPU_InfFileName.TabIndex = 22;
            this.GPU_InfFileName.Text = "INF Dosyası Adı:";
            // 
            // GPU_InfFileName_V
            // 
            this.GPU_InfFileName_V.AutoSize = true;
            this.GPU_InfFileName_V.BackColor = Color.Transparent;
            this.GPU_InfFileName_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_InfFileName_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_InfFileName_V.ImeMode = ImeMode.NoControl;
            this.GPU_InfFileName_V.Location = new Point(382, 508);
            this.GPU_InfFileName_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_InfFileName_V.Name = "GPU_InfFileName_V";
            this.GPU_InfFileName_V.Size = new Size(37, 20);
            this.GPU_InfFileName_V.TabIndex = 23;
            this.GPU_InfFileName_V.Text = "N/A";
            // 
            // GPU_GraphicDriversName
            // 
            this.GPU_GraphicDriversName.AutoSize = true;
            this.GPU_GraphicDriversName.BackColor = Color.Transparent;
            this.GPU_GraphicDriversName.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_GraphicDriversName.ImeMode = ImeMode.NoControl;
            this.GPU_GraphicDriversName.Location = new Point(10, 373);
            this.GPU_GraphicDriversName.Margin = new Padding(3, 0, 3, 25);
            this.GPU_GraphicDriversName.Name = "GPU_GraphicDriversName";
            this.GPU_GraphicDriversName.Size = new Size(128, 20);
            this.GPU_GraphicDriversName.TabIndex = 16;
            this.GPU_GraphicDriversName.Text = "Grafik Sürücüleri:";
            // 
            // GPU_GraphicDriversName_V
            // 
            this.GPU_GraphicDriversName_V.AutoSize = true;
            this.GPU_GraphicDriversName_V.BackColor = Color.Transparent;
            this.GPU_GraphicDriversName_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_GraphicDriversName_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_GraphicDriversName_V.ImeMode = ImeMode.NoControl;
            this.GPU_GraphicDriversName_V.Location = new Point(382, 373);
            this.GPU_GraphicDriversName_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_GraphicDriversName_V.Name = "GPU_GraphicDriversName_V";
            this.GPU_GraphicDriversName_V.Size = new Size(37, 20);
            this.GPU_GraphicDriversName_V.TabIndex = 17;
            this.GPU_GraphicDriversName_V.Text = "N/A";
            // 
            // GPU_Selector
            // 
            this.GPU_Selector.AutoSize = true;
            this.GPU_Selector.BackColor = Color.Transparent;
            this.GPU_Selector.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_Selector.ImeMode = ImeMode.NoControl;
            this.GPU_Selector.Location = new Point(10, 13);
            this.GPU_Selector.Margin = new Padding(3, 0, 3, 25);
            this.GPU_Selector.Name = "GPU_Selector";
            this.GPU_Selector.Size = new Size(95, 20);
            this.GPU_Selector.TabIndex = 0;
            this.GPU_Selector.Text = "GPU Modeli:";
            // 
            // GPU_DriverDate
            // 
            this.GPU_DriverDate.AutoSize = true;
            this.GPU_DriverDate.BackColor = Color.Transparent;
            this.GPU_DriverDate.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_DriverDate.ImeMode = ImeMode.NoControl;
            this.GPU_DriverDate.Location = new Point(10, 193);
            this.GPU_DriverDate.Margin = new Padding(3, 0, 3, 25);
            this.GPU_DriverDate.Name = "GPU_DriverDate";
            this.GPU_DriverDate.Size = new Size(103, 20);
            this.GPU_DriverDate.TabIndex = 8;
            this.GPU_DriverDate.Text = "Sürücü Tarihi:";
            // 
            // GPU_DriverDate_V
            // 
            this.GPU_DriverDate_V.AutoSize = true;
            this.GPU_DriverDate_V.BackColor = Color.Transparent;
            this.GPU_DriverDate_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_DriverDate_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_DriverDate_V.ImeMode = ImeMode.NoControl;
            this.GPU_DriverDate_V.Location = new Point(382, 193);
            this.GPU_DriverDate_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_DriverDate_V.Name = "GPU_DriverDate_V";
            this.GPU_DriverDate_V.Size = new Size(37, 20);
            this.GPU_DriverDate_V.TabIndex = 9;
            this.GPU_DriverDate_V.Text = "N/A";
            // 
            // GPU_DacType
            // 
            this.GPU_DacType.AutoSize = true;
            this.GPU_DacType.BackColor = Color.Transparent;
            this.GPU_DacType.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_DacType.ImeMode = ImeMode.NoControl;
            this.GPU_DacType.Location = new Point(10, 328);
            this.GPU_DacType.Margin = new Padding(3, 0, 3, 25);
            this.GPU_DacType.Name = "GPU_DacType";
            this.GPU_DacType.Size = new Size(78, 20);
            this.GPU_DacType.TabIndex = 14;
            this.GPU_DacType.Text = "DAC Türü:";
            // 
            // GPU_DacType_V
            // 
            this.GPU_DacType_V.AutoSize = true;
            this.GPU_DacType_V.BackColor = Color.Transparent;
            this.GPU_DacType_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_DacType_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_DacType_V.ImeMode = ImeMode.NoControl;
            this.GPU_DacType_V.Location = new Point(382, 328);
            this.GPU_DacType_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_DacType_V.Name = "GPU_DacType_V";
            this.GPU_DacType_V.Size = new Size(37, 20);
            this.GPU_DacType_V.TabIndex = 15;
            this.GPU_DacType_V.Text = "N/A";
            // 
            // GPU_Manufacturer
            // 
            this.GPU_Manufacturer.AutoSize = true;
            this.GPU_Manufacturer.BackColor = Color.Transparent;
            this.GPU_Manufacturer.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_Manufacturer.ImeMode = ImeMode.NoControl;
            this.GPU_Manufacturer.Location = new Point(10, 58);
            this.GPU_Manufacturer.Margin = new Padding(3, 0, 3, 25);
            this.GPU_Manufacturer.Name = "GPU_Manufacturer";
            this.GPU_Manufacturer.Size = new Size(109, 20);
            this.GPU_Manufacturer.TabIndex = 2;
            this.GPU_Manufacturer.Text = "GPU Yayımcısı:";
            // 
            // GPU_Manufacturer_V
            // 
            this.GPU_Manufacturer_V.AutoSize = true;
            this.GPU_Manufacturer_V.BackColor = Color.Transparent;
            this.GPU_Manufacturer_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_Manufacturer_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_Manufacturer_V.ImeMode = ImeMode.NoControl;
            this.GPU_Manufacturer_V.Location = new Point(382, 58);
            this.GPU_Manufacturer_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_Manufacturer_V.Name = "GPU_Manufacturer_V";
            this.GPU_Manufacturer_V.Size = new Size(37, 20);
            this.GPU_Manufacturer_V.TabIndex = 3;
            this.GPU_Manufacturer_V.Text = "N/A";
            // 
            // GPU_Version
            // 
            this.GPU_Version.AutoSize = true;
            this.GPU_Version.BackColor = Color.Transparent;
            this.GPU_Version.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_Version.ImeMode = ImeMode.NoControl;
            this.GPU_Version.Location = new Point(10, 148);
            this.GPU_Version.Margin = new Padding(3, 0, 3, 25);
            this.GPU_Version.Name = "GPU_Version";
            this.GPU_Version.Size = new Size(153, 20);
            this.GPU_Version.TabIndex = 6;
            this.GPU_Version.Text = "GPU Sürücü Sürümü:";
            // 
            // GPU_Version_V
            // 
            this.GPU_Version_V.AutoSize = true;
            this.GPU_Version_V.BackColor = Color.Transparent;
            this.GPU_Version_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_Version_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_Version_V.ImeMode = ImeMode.NoControl;
            this.GPU_Version_V.Location = new Point(382, 148);
            this.GPU_Version_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_Version_V.Name = "GPU_Version_V";
            this.GPU_Version_V.Size = new Size(37, 20);
            this.GPU_Version_V.TabIndex = 7;
            this.GPU_Version_V.Text = "N/A";
            // 
            // gpu_panel_2
            // 
            this.gpu_panel_2.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.gpu_panel_2.BackgroundImageLayout = ImageLayout.Zoom;
            this.gpu_panel_2.Controls.Add(this.GPU_ScrollTop);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorHID);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorHID_V);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorConType);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorConType_V);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorManfDateWeek);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorManfDateWeek_V);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorManfDate);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorManfDate_V);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorSerialNumberID);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorSerialNumberID_V);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorProductCodeID);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorProductCodeID_V);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorManName);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorManName_V);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorUserFriendlyName);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorUserFriendlyName_V);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorSelector_List);
            this.gpu_panel_2.Controls.Add(this.GPU_ScreenBit);
            this.gpu_panel_2.Controls.Add(this.GPU_ScreenBit_V);
            this.gpu_panel_2.Controls.Add(this.GPU_ScreenRefreshRate);
            this.gpu_panel_2.Controls.Add(this.GPU_ScreenRefreshRate_V);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorVirtualRes);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorVirtualRes_V);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorResLabel);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorResLabel_V);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorPrimary);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorPrimary_V);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorSelector);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorBounds_V);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorWorking);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorWorking_V);
            this.gpu_panel_2.Controls.Add(this.GPU_MonitorBounds);
            this.gpu_panel_2.Dock = DockStyle.Top;
            this.gpu_panel_2.Location = new Point(4, 641);
            this.gpu_panel_2.Margin = new Padding(2, 1, 2, 1);
            this.gpu_panel_2.Name = "gpu_panel_2";
            this.gpu_panel_2.Size = new Size(784, 720);
            this.gpu_panel_2.TabIndex = 0;
            // 
            // GPU_ScrollTop
            // 
            this.GPU_ScrollTop.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.GPU_ScrollTop.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_ScrollTop.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_ScrollTop.BorderColor = Color.DodgerBlue;
            this.GPU_ScrollTop.BorderRadius = 10;
            this.GPU_ScrollTop.BorderSize = 0;
            this.GPU_ScrollTop.Cursor = Cursors.Hand;
            this.GPU_ScrollTop.FlatAppearance.BorderSize = 0;
            this.GPU_ScrollTop.FlatStyle = FlatStyle.Flat;
            this.GPU_ScrollTop.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.GPU_ScrollTop.ForeColor = Color.White;
            this.GPU_ScrollTop.ImageAlign = ContentAlignment.MiddleLeft;
            this.GPU_ScrollTop.Location = new Point(754, 673);
            this.GPU_ScrollTop.Name = "GPU_ScrollTop";
            this.GPU_ScrollTop.Padding = new Padding(5, 0, 5, 0);
            this.GPU_ScrollTop.Size = new Size(34, 34);
            this.GPU_ScrollTop.TabIndex = 32;
            this.GPU_ScrollTop.TextColor = Color.White;
            this.GPU_ScrollTop.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.GPU_ScrollTop.UseVisualStyleBackColor = false;
            // 
            // GPU_MonitorHID
            // 
            this.GPU_MonitorHID.AutoSize = true;
            this.GPU_MonitorHID.BackColor = Color.Transparent;
            this.GPU_MonitorHID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorHID.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorHID.Location = new Point(10, 373);
            this.GPU_MonitorHID.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorHID.Name = "GPU_MonitorHID";
            this.GPU_MonitorHID.Size = new Size(187, 20);
            this.GPU_MonitorHID.TabIndex = 16;
            this.GPU_MonitorHID.Text = "Monitör Donanım Kimliği:";
            // 
            // GPU_MonitorHID_V
            // 
            this.GPU_MonitorHID_V.AutoSize = true;
            this.GPU_MonitorHID_V.BackColor = Color.Transparent;
            this.GPU_MonitorHID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorHID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_MonitorHID_V.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorHID_V.Location = new Point(382, 373);
            this.GPU_MonitorHID_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorHID_V.Name = "GPU_MonitorHID_V";
            this.GPU_MonitorHID_V.Size = new Size(37, 20);
            this.GPU_MonitorHID_V.TabIndex = 17;
            this.GPU_MonitorHID_V.Text = "N/A";
            // 
            // GPU_MonitorConType
            // 
            this.GPU_MonitorConType.AutoSize = true;
            this.GPU_MonitorConType.BackColor = Color.Transparent;
            this.GPU_MonitorConType.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorConType.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorConType.Location = new Point(10, 238);
            this.GPU_MonitorConType.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorConType.Name = "GPU_MonitorConType";
            this.GPU_MonitorConType.Size = new Size(158, 20);
            this.GPU_MonitorConType.TabIndex = 10;
            this.GPU_MonitorConType.Text = "Monitör Bağlantı Tipi:";
            // 
            // GPU_MonitorConType_V
            // 
            this.GPU_MonitorConType_V.AutoSize = true;
            this.GPU_MonitorConType_V.BackColor = Color.Transparent;
            this.GPU_MonitorConType_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorConType_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_MonitorConType_V.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorConType_V.Location = new Point(382, 238);
            this.GPU_MonitorConType_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorConType_V.Name = "GPU_MonitorConType_V";
            this.GPU_MonitorConType_V.Size = new Size(37, 20);
            this.GPU_MonitorConType_V.TabIndex = 11;
            this.GPU_MonitorConType_V.Text = "N/A";
            // 
            // GPU_MonitorManfDateWeek
            // 
            this.GPU_MonitorManfDateWeek.AutoSize = true;
            this.GPU_MonitorManfDateWeek.BackColor = Color.Transparent;
            this.GPU_MonitorManfDateWeek.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorManfDateWeek.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorManfDateWeek.Location = new Point(10, 328);
            this.GPU_MonitorManfDateWeek.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorManfDateWeek.Name = "GPU_MonitorManfDateWeek";
            this.GPU_MonitorManfDateWeek.Size = new Size(171, 20);
            this.GPU_MonitorManfDateWeek.TabIndex = 14;
            this.GPU_MonitorManfDateWeek.Text = "Monitör Üretim Haftası:";
            // 
            // GPU_MonitorManfDateWeek_V
            // 
            this.GPU_MonitorManfDateWeek_V.AutoSize = true;
            this.GPU_MonitorManfDateWeek_V.BackColor = Color.Transparent;
            this.GPU_MonitorManfDateWeek_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorManfDateWeek_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_MonitorManfDateWeek_V.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorManfDateWeek_V.Location = new Point(382, 328);
            this.GPU_MonitorManfDateWeek_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorManfDateWeek_V.Name = "GPU_MonitorManfDateWeek_V";
            this.GPU_MonitorManfDateWeek_V.Size = new Size(37, 20);
            this.GPU_MonitorManfDateWeek_V.TabIndex = 15;
            this.GPU_MonitorManfDateWeek_V.Text = "N/A";
            // 
            // GPU_MonitorManfDate
            // 
            this.GPU_MonitorManfDate.AutoSize = true;
            this.GPU_MonitorManfDate.BackColor = Color.Transparent;
            this.GPU_MonitorManfDate.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorManfDate.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorManfDate.Location = new Point(10, 283);
            this.GPU_MonitorManfDate.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorManfDate.Name = "GPU_MonitorManfDate";
            this.GPU_MonitorManfDate.Size = new Size(145, 20);
            this.GPU_MonitorManfDate.TabIndex = 12;
            this.GPU_MonitorManfDate.Text = "Monitör Üretim Yılı:";
            // 
            // GPU_MonitorManfDate_V
            // 
            this.GPU_MonitorManfDate_V.AutoSize = true;
            this.GPU_MonitorManfDate_V.BackColor = Color.Transparent;
            this.GPU_MonitorManfDate_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorManfDate_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_MonitorManfDate_V.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorManfDate_V.Location = new Point(382, 283);
            this.GPU_MonitorManfDate_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorManfDate_V.Name = "GPU_MonitorManfDate_V";
            this.GPU_MonitorManfDate_V.Size = new Size(37, 20);
            this.GPU_MonitorManfDate_V.TabIndex = 13;
            this.GPU_MonitorManfDate_V.Text = "N/A";
            // 
            // GPU_MonitorSerialNumberID
            // 
            this.GPU_MonitorSerialNumberID.AutoSize = true;
            this.GPU_MonitorSerialNumberID.BackColor = Color.Transparent;
            this.GPU_MonitorSerialNumberID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorSerialNumberID.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorSerialNumberID.Location = new Point(10, 193);
            this.GPU_MonitorSerialNumberID.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorSerialNumberID.Name = "GPU_MonitorSerialNumberID";
            this.GPU_MonitorSerialNumberID.Size = new Size(169, 20);
            this.GPU_MonitorSerialNumberID.TabIndex = 8;
            this.GPU_MonitorSerialNumberID.Text = "Monitör Seri Numarası:";
            // 
            // GPU_MonitorSerialNumberID_V
            // 
            this.GPU_MonitorSerialNumberID_V.AutoSize = true;
            this.GPU_MonitorSerialNumberID_V.BackColor = Color.Transparent;
            this.GPU_MonitorSerialNumberID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorSerialNumberID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_MonitorSerialNumberID_V.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorSerialNumberID_V.Location = new Point(382, 193);
            this.GPU_MonitorSerialNumberID_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorSerialNumberID_V.Name = "GPU_MonitorSerialNumberID_V";
            this.GPU_MonitorSerialNumberID_V.Size = new Size(37, 20);
            this.GPU_MonitorSerialNumberID_V.TabIndex = 9;
            this.GPU_MonitorSerialNumberID_V.Text = "N/A";
            // 
            // GPU_MonitorProductCodeID
            // 
            this.GPU_MonitorProductCodeID.AutoSize = true;
            this.GPU_MonitorProductCodeID.BackColor = Color.Transparent;
            this.GPU_MonitorProductCodeID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorProductCodeID.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorProductCodeID.Location = new Point(10, 148);
            this.GPU_MonitorProductCodeID.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorProductCodeID.Name = "GPU_MonitorProductCodeID";
            this.GPU_MonitorProductCodeID.Size = new Size(198, 20);
            this.GPU_MonitorProductCodeID.TabIndex = 6;
            this.GPU_MonitorProductCodeID.Text = "Monitör Üreticisi Numarası:";
            // 
            // GPU_MonitorProductCodeID_V
            // 
            this.GPU_MonitorProductCodeID_V.AutoSize = true;
            this.GPU_MonitorProductCodeID_V.BackColor = Color.Transparent;
            this.GPU_MonitorProductCodeID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorProductCodeID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_MonitorProductCodeID_V.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorProductCodeID_V.Location = new Point(382, 148);
            this.GPU_MonitorProductCodeID_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorProductCodeID_V.Name = "GPU_MonitorProductCodeID_V";
            this.GPU_MonitorProductCodeID_V.Size = new Size(37, 20);
            this.GPU_MonitorProductCodeID_V.TabIndex = 7;
            this.GPU_MonitorProductCodeID_V.Text = "N/A";
            // 
            // GPU_MonitorManName
            // 
            this.GPU_MonitorManName.AutoSize = true;
            this.GPU_MonitorManName.BackColor = Color.Transparent;
            this.GPU_MonitorManName.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorManName.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorManName.Location = new Point(10, 103);
            this.GPU_MonitorManName.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorManName.Name = "GPU_MonitorManName";
            this.GPU_MonitorManName.Size = new Size(128, 20);
            this.GPU_MonitorManName.TabIndex = 4;
            this.GPU_MonitorManName.Text = "Monitör Üreticisi:";
            // 
            // GPU_MonitorManName_V
            // 
            this.GPU_MonitorManName_V.AutoSize = true;
            this.GPU_MonitorManName_V.BackColor = Color.Transparent;
            this.GPU_MonitorManName_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorManName_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_MonitorManName_V.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorManName_V.Location = new Point(382, 103);
            this.GPU_MonitorManName_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorManName_V.Name = "GPU_MonitorManName_V";
            this.GPU_MonitorManName_V.Size = new Size(37, 20);
            this.GPU_MonitorManName_V.TabIndex = 5;
            this.GPU_MonitorManName_V.Text = "N/A";
            // 
            // GPU_MonitorUserFriendlyName
            // 
            this.GPU_MonitorUserFriendlyName.AutoSize = true;
            this.GPU_MonitorUserFriendlyName.BackColor = Color.Transparent;
            this.GPU_MonitorUserFriendlyName.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorUserFriendlyName.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorUserFriendlyName.Location = new Point(10, 58);
            this.GPU_MonitorUserFriendlyName.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorUserFriendlyName.Name = "GPU_MonitorUserFriendlyName";
            this.GPU_MonitorUserFriendlyName.Size = new Size(96, 20);
            this.GPU_MonitorUserFriendlyName.TabIndex = 2;
            this.GPU_MonitorUserFriendlyName.Text = "Monitör Adı:";
            // 
            // GPU_MonitorUserFriendlyName_V
            // 
            this.GPU_MonitorUserFriendlyName_V.AutoSize = true;
            this.GPU_MonitorUserFriendlyName_V.BackColor = Color.Transparent;
            this.GPU_MonitorUserFriendlyName_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorUserFriendlyName_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_MonitorUserFriendlyName_V.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorUserFriendlyName_V.Location = new Point(382, 58);
            this.GPU_MonitorUserFriendlyName_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorUserFriendlyName_V.Name = "GPU_MonitorUserFriendlyName_V";
            this.GPU_MonitorUserFriendlyName_V.Size = new Size(37, 20);
            this.GPU_MonitorUserFriendlyName_V.TabIndex = 3;
            this.GPU_MonitorUserFriendlyName_V.Text = "N/A";
            // 
            // GPU_MonitorSelector_List
            // 
            this.GPU_MonitorSelector_List.Cursor = Cursors.Hand;
            this.GPU_MonitorSelector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.GPU_MonitorSelector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.GPU_MonitorSelector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorSelector_List.FormattingEnabled = true;
            this.GPU_MonitorSelector_List.ItemHeight = 27;
            this.GPU_MonitorSelector_List.Location = new Point(386, 7);
            this.GPU_MonitorSelector_List.Margin = new Padding(3, 3, 3, 25);
            this.GPU_MonitorSelector_List.Name = "GPU_MonitorSelector_List";
            this.GPU_MonitorSelector_List.Size = new Size(275, 33);
            this.GPU_MonitorSelector_List.TabIndex = 1;
            this.GPU_MonitorSelector_List.SelectedIndexChanged += new EventHandler(this.GPU_MonitorSelector_List_SelectedIndexChanged);
            // 
            // GPU_ScreenBit
            // 
            this.GPU_ScreenBit.AutoSize = true;
            this.GPU_ScreenBit.BackColor = Color.Transparent;
            this.GPU_ScreenBit.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_ScreenBit.ImeMode = ImeMode.NoControl;
            this.GPU_ScreenBit.Location = new Point(10, 643);
            this.GPU_ScreenBit.Margin = new Padding(3, 0, 3, 25);
            this.GPU_ScreenBit.Name = "GPU_ScreenBit";
            this.GPU_ScreenBit.Size = new Size(137, 20);
            this.GPU_ScreenBit.TabIndex = 28;
            this.GPU_ScreenBit.Text = "Ekran Bit Derinliği:";
            // 
            // GPU_ScreenBit_V
            // 
            this.GPU_ScreenBit_V.AutoSize = true;
            this.GPU_ScreenBit_V.BackColor = Color.Transparent;
            this.GPU_ScreenBit_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_ScreenBit_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_ScreenBit_V.ImeMode = ImeMode.NoControl;
            this.GPU_ScreenBit_V.Location = new Point(382, 643);
            this.GPU_ScreenBit_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_ScreenBit_V.Name = "GPU_ScreenBit_V";
            this.GPU_ScreenBit_V.Size = new Size(37, 20);
            this.GPU_ScreenBit_V.TabIndex = 29;
            this.GPU_ScreenBit_V.Text = "N/A";
            // 
            // GPU_ScreenRefreshRate
            // 
            this.GPU_ScreenRefreshRate.AutoSize = true;
            this.GPU_ScreenRefreshRate.BackColor = Color.Transparent;
            this.GPU_ScreenRefreshRate.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_ScreenRefreshRate.ImeMode = ImeMode.NoControl;
            this.GPU_ScreenRefreshRate.Location = new Point(10, 598);
            this.GPU_ScreenRefreshRate.Margin = new Padding(3, 0, 3, 25);
            this.GPU_ScreenRefreshRate.Name = "GPU_ScreenRefreshRate";
            this.GPU_ScreenRefreshRate.Size = new Size(148, 20);
            this.GPU_ScreenRefreshRate.TabIndex = 26;
            this.GPU_ScreenRefreshRate.Text = "Ekran Yenileme Hızı:";
            // 
            // GPU_ScreenRefreshRate_V
            // 
            this.GPU_ScreenRefreshRate_V.AutoSize = true;
            this.GPU_ScreenRefreshRate_V.BackColor = Color.Transparent;
            this.GPU_ScreenRefreshRate_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_ScreenRefreshRate_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_ScreenRefreshRate_V.ImeMode = ImeMode.NoControl;
            this.GPU_ScreenRefreshRate_V.Location = new Point(382, 598);
            this.GPU_ScreenRefreshRate_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_ScreenRefreshRate_V.Name = "GPU_ScreenRefreshRate_V";
            this.GPU_ScreenRefreshRate_V.Size = new Size(37, 20);
            this.GPU_ScreenRefreshRate_V.TabIndex = 27;
            this.GPU_ScreenRefreshRate_V.Text = "N/A";
            // 
            // GPU_MonitorVirtualRes
            // 
            this.GPU_MonitorVirtualRes.AutoSize = true;
            this.GPU_MonitorVirtualRes.BackColor = Color.Transparent;
            this.GPU_MonitorVirtualRes.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorVirtualRes.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorVirtualRes.Location = new Point(10, 463);
            this.GPU_MonitorVirtualRes.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorVirtualRes.Name = "GPU_MonitorVirtualRes";
            this.GPU_MonitorVirtualRes.Size = new Size(134, 20);
            this.GPU_MonitorVirtualRes.TabIndex = 20;
            this.GPU_MonitorVirtualRes.Text = "Sanal Çözünürlük:";
            // 
            // GPU_MonitorVirtualRes_V
            // 
            this.GPU_MonitorVirtualRes_V.AutoSize = true;
            this.GPU_MonitorVirtualRes_V.BackColor = Color.Transparent;
            this.GPU_MonitorVirtualRes_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorVirtualRes_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_MonitorVirtualRes_V.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorVirtualRes_V.Location = new Point(382, 463);
            this.GPU_MonitorVirtualRes_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorVirtualRes_V.Name = "GPU_MonitorVirtualRes_V";
            this.GPU_MonitorVirtualRes_V.Size = new Size(37, 20);
            this.GPU_MonitorVirtualRes_V.TabIndex = 21;
            this.GPU_MonitorVirtualRes_V.Text = "N/A";
            // 
            // GPU_MonitorResLabel
            // 
            this.GPU_MonitorResLabel.AutoSize = true;
            this.GPU_MonitorResLabel.BackColor = Color.Transparent;
            this.GPU_MonitorResLabel.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorResLabel.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorResLabel.Location = new Point(10, 418);
            this.GPU_MonitorResLabel.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorResLabel.Name = "GPU_MonitorResLabel";
            this.GPU_MonitorResLabel.Size = new Size(145, 20);
            this.GPU_MonitorResLabel.TabIndex = 18;
            this.GPU_MonitorResLabel.Text = "Ekran Çözünürlüğü:";
            // 
            // GPU_MonitorResLabel_V
            // 
            this.GPU_MonitorResLabel_V.AutoSize = true;
            this.GPU_MonitorResLabel_V.BackColor = Color.Transparent;
            this.GPU_MonitorResLabel_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorResLabel_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_MonitorResLabel_V.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorResLabel_V.Location = new Point(382, 418);
            this.GPU_MonitorResLabel_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorResLabel_V.Name = "GPU_MonitorResLabel_V";
            this.GPU_MonitorResLabel_V.Size = new Size(37, 20);
            this.GPU_MonitorResLabel_V.TabIndex = 19;
            this.GPU_MonitorResLabel_V.Text = "N/A";
            // 
            // GPU_MonitorPrimary
            // 
            this.GPU_MonitorPrimary.AutoSize = true;
            this.GPU_MonitorPrimary.BackColor = Color.Transparent;
            this.GPU_MonitorPrimary.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorPrimary.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorPrimary.Location = new Point(10, 685);
            this.GPU_MonitorPrimary.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorPrimary.Name = "GPU_MonitorPrimary";
            this.GPU_MonitorPrimary.Size = new Size(103, 20);
            this.GPU_MonitorPrimary.TabIndex = 30;
            this.GPU_MonitorPrimary.Text = "Birincil Ekran:";
            // 
            // GPU_MonitorPrimary_V
            // 
            this.GPU_MonitorPrimary_V.AutoSize = true;
            this.GPU_MonitorPrimary_V.BackColor = Color.Transparent;
            this.GPU_MonitorPrimary_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorPrimary_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_MonitorPrimary_V.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorPrimary_V.Location = new Point(382, 685);
            this.GPU_MonitorPrimary_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorPrimary_V.Name = "GPU_MonitorPrimary_V";
            this.GPU_MonitorPrimary_V.Size = new Size(37, 20);
            this.GPU_MonitorPrimary_V.TabIndex = 31;
            this.GPU_MonitorPrimary_V.Text = "N/A";
            // 
            // GPU_MonitorSelector
            // 
            this.GPU_MonitorSelector.AutoSize = true;
            this.GPU_MonitorSelector.BackColor = Color.Transparent;
            this.GPU_MonitorSelector.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorSelector.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorSelector.Location = new Point(10, 13);
            this.GPU_MonitorSelector.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorSelector.Name = "GPU_MonitorSelector";
            this.GPU_MonitorSelector.Size = new Size(120, 20);
            this.GPU_MonitorSelector.TabIndex = 0;
            this.GPU_MonitorSelector.Text = "Monitör Seçiniz:";
            // 
            // GPU_MonitorBounds_V
            // 
            this.GPU_MonitorBounds_V.AutoSize = true;
            this.GPU_MonitorBounds_V.BackColor = Color.Transparent;
            this.GPU_MonitorBounds_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorBounds_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_MonitorBounds_V.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorBounds_V.Location = new Point(382, 508);
            this.GPU_MonitorBounds_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorBounds_V.Name = "GPU_MonitorBounds_V";
            this.GPU_MonitorBounds_V.Size = new Size(37, 20);
            this.GPU_MonitorBounds_V.TabIndex = 23;
            this.GPU_MonitorBounds_V.Text = "N/A";
            // 
            // GPU_MonitorWorking
            // 
            this.GPU_MonitorWorking.AutoSize = true;
            this.GPU_MonitorWorking.BackColor = Color.Transparent;
            this.GPU_MonitorWorking.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorWorking.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorWorking.Location = new Point(10, 553);
            this.GPU_MonitorWorking.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorWorking.Name = "GPU_MonitorWorking";
            this.GPU_MonitorWorking.Size = new Size(157, 20);
            this.GPU_MonitorWorking.TabIndex = 24;
            this.GPU_MonitorWorking.Text = "Çalışma Alanı Boyutu:";
            // 
            // GPU_MonitorWorking_V
            // 
            this.GPU_MonitorWorking_V.AutoSize = true;
            this.GPU_MonitorWorking_V.BackColor = Color.Transparent;
            this.GPU_MonitorWorking_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorWorking_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.GPU_MonitorWorking_V.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorWorking_V.Location = new Point(382, 553);
            this.GPU_MonitorWorking_V.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorWorking_V.Name = "GPU_MonitorWorking_V";
            this.GPU_MonitorWorking_V.Size = new Size(37, 20);
            this.GPU_MonitorWorking_V.TabIndex = 25;
            this.GPU_MonitorWorking_V.Text = "N/A";
            // 
            // GPU_MonitorBounds
            // 
            this.GPU_MonitorBounds.AutoSize = true;
            this.GPU_MonitorBounds.BackColor = Color.Transparent;
            this.GPU_MonitorBounds.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.GPU_MonitorBounds.ImeMode = ImeMode.NoControl;
            this.GPU_MonitorBounds.Location = new Point(10, 508);
            this.GPU_MonitorBounds.Margin = new Padding(3, 0, 3, 25);
            this.GPU_MonitorBounds.Name = "GPU_MonitorBounds";
            this.GPU_MonitorBounds.Size = new Size(126, 20);
            this.GPU_MonitorBounds.TabIndex = 22;
            this.GPU_MonitorBounds.Text = "Monitör Sınırları:";
            // 
            // DISK
            // 
            this.DISK.AutoScroll = true;
            this.DISK.Controls.Add(this.DISK_TLP);
            this.DISK.Location = new Point(4, 5);
            this.DISK.Name = "DISK";
            this.DISK.Size = new Size(809, 550);
            this.DISK.TabIndex = 5;
            this.DISK.Text = "DISK";
            this.DISK.UseVisualStyleBackColor = true;
            // 
            // DISK_TLP
            // 
            this.DISK_TLP.AutoSize = true;
            this.DISK_TLP.ColumnCount = 1;
            this.DISK_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.DISK_TLP.Controls.Add(this.disk_panel_3, 0, 2);
            this.DISK_TLP.Controls.Add(this.disk_panel_2, 0, 1);
            this.DISK_TLP.Controls.Add(this.disk_panel_1, 0, 0);
            this.DISK_TLP.Dock = DockStyle.Top;
            this.DISK_TLP.Location = new Point(0, 0);
            this.DISK_TLP.Name = "DISK_TLP";
            this.DISK_TLP.Padding = new Padding(2, 3, 2, 3);
            this.DISK_TLP.RowCount = 3;
            this.DISK_TLP.RowStyles.Add(new RowStyle());
            this.DISK_TLP.RowStyles.Add(new RowStyle());
            this.DISK_TLP.RowStyles.Add(new RowStyle());
            this.DISK_TLP.Size = new Size(792, 1312);
            this.DISK_TLP.TabIndex = 0;
            // 
            // disk_panel_3
            // 
            this.disk_panel_3.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.disk_panel_3.Controls.Add(this.DISK_ScrollTop);
            this.disk_panel_3.Controls.Add(this.DISK_BitLockerEncryptMehod_V);
            this.disk_panel_3.Controls.Add(this.DISK_BitLockerEncryptMehod);
            this.disk_panel_3.Controls.Add(this.DISK_BitLockerConversionStatus_V);
            this.disk_panel_3.Controls.Add(this.DISK_BitLockerConversionStatus);
            this.disk_panel_3.Controls.Add(this.DISK_BitLockerStatus_V);
            this.disk_panel_3.Controls.Add(this.DISK_BitLockerStatus);
            this.disk_panel_3.Controls.Add(this.DISK_Bootable_V);
            this.disk_panel_3.Controls.Add(this.DISK_Bootable);
            this.disk_panel_3.Controls.Add(this.DISK_Boot_V);
            this.disk_panel_3.Controls.Add(this.DISK_Boot);
            this.disk_panel_3.Controls.Add(this.DISK_Health_V);
            this.disk_panel_3.Controls.Add(this.DISK_Health);
            this.disk_panel_3.Controls.Add(this.DISK_Type);
            this.disk_panel_3.Controls.Add(this.DISK_Type_V);
            this.disk_panel_3.Controls.Add(this.DISK_FormattingType);
            this.disk_panel_3.Controls.Add(this.DISK_FormattingType_V);
            this.disk_panel_3.Controls.Add(this.DISK_DriveType);
            this.disk_panel_3.Controls.Add(this.DISK_DriveType_V);
            this.disk_panel_3.Controls.Add(this.DISK_FileSystem);
            this.disk_panel_3.Controls.Add(this.DISK_FileSystem_V);
            this.disk_panel_3.Controls.Add(this.DISK_DriveCompressed_V);
            this.disk_panel_3.Controls.Add(this.DISK_PartitionCount);
            this.disk_panel_3.Controls.Add(this.DISK_DriveCompressed);
            this.disk_panel_3.Controls.Add(this.DISK_PartitionCount_V);
            this.disk_panel_3.Controls.Add(this.DISK_InterFace);
            this.disk_panel_3.Controls.Add(this.DISK_InterFace_V);
            this.disk_panel_3.Controls.Add(this.DISK_MediaStatus_V);
            this.disk_panel_3.Controls.Add(this.DISK_MediaLoaded);
            this.disk_panel_3.Controls.Add(this.DISK_MediaStatus);
            this.disk_panel_3.Controls.Add(this.DISK_MediaLoaded_V);
            this.disk_panel_3.Dock = DockStyle.Top;
            this.disk_panel_3.Location = new Point(4, 628);
            this.disk_panel_3.Margin = new Padding(2, 1, 2, 1);
            this.disk_panel_3.Name = "disk_panel_3";
            this.disk_panel_3.Size = new Size(784, 680);
            this.disk_panel_3.TabIndex = 0;
            // 
            // DISK_ScrollTop
            // 
            this.DISK_ScrollTop.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.DISK_ScrollTop.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_ScrollTop.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_ScrollTop.BorderColor = Color.DodgerBlue;
            this.DISK_ScrollTop.BorderRadius = 10;
            this.DISK_ScrollTop.BorderSize = 0;
            this.DISK_ScrollTop.Cursor = Cursors.Hand;
            this.DISK_ScrollTop.FlatAppearance.BorderSize = 0;
            this.DISK_ScrollTop.FlatStyle = FlatStyle.Flat;
            this.DISK_ScrollTop.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.DISK_ScrollTop.ForeColor = Color.White;
            this.DISK_ScrollTop.ImageAlign = ContentAlignment.MiddleLeft;
            this.DISK_ScrollTop.Location = new Point(737, 633);
            this.DISK_ScrollTop.Name = "DISK_ScrollTop";
            this.DISK_ScrollTop.Padding = new Padding(5, 0, 5, 0);
            this.DISK_ScrollTop.Size = new Size(34, 34);
            this.DISK_ScrollTop.TabIndex = 30;
            this.DISK_ScrollTop.TextColor = Color.White;
            this.DISK_ScrollTop.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.DISK_ScrollTop.UseVisualStyleBackColor = false;
            // 
            // DISK_BitLockerEncryptMehod_V
            // 
            this.DISK_BitLockerEncryptMehod_V.AutoSize = true;
            this.DISK_BitLockerEncryptMehod_V.BackColor = Color.Transparent;
            this.DISK_BitLockerEncryptMehod_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_BitLockerEncryptMehod_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_BitLockerEncryptMehod_V.ImeMode = ImeMode.NoControl;
            this.DISK_BitLockerEncryptMehod_V.Location = new Point(382, 598);
            this.DISK_BitLockerEncryptMehod_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_BitLockerEncryptMehod_V.Name = "DISK_BitLockerEncryptMehod_V";
            this.DISK_BitLockerEncryptMehod_V.Size = new Size(37, 20);
            this.DISK_BitLockerEncryptMehod_V.TabIndex = 27;
            this.DISK_BitLockerEncryptMehod_V.Text = "N/A";
            // 
            // DISK_BitLockerEncryptMehod
            // 
            this.DISK_BitLockerEncryptMehod.AutoSize = true;
            this.DISK_BitLockerEncryptMehod.BackColor = Color.Transparent;
            this.DISK_BitLockerEncryptMehod.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_BitLockerEncryptMehod.ImeMode = ImeMode.NoControl;
            this.DISK_BitLockerEncryptMehod.Location = new Point(10, 598);
            this.DISK_BitLockerEncryptMehod.Margin = new Padding(3, 0, 3, 25);
            this.DISK_BitLockerEncryptMehod.Name = "DISK_BitLockerEncryptMehod";
            this.DISK_BitLockerEncryptMehod.Size = new Size(235, 20);
            this.DISK_BitLockerEncryptMehod.TabIndex = 26;
            this.DISK_BitLockerEncryptMehod.Text = "Disk BitLocker Şifreleme Metodu:";
            // 
            // DISK_BitLockerConversionStatus_V
            // 
            this.DISK_BitLockerConversionStatus_V.AutoSize = true;
            this.DISK_BitLockerConversionStatus_V.BackColor = Color.Transparent;
            this.DISK_BitLockerConversionStatus_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_BitLockerConversionStatus_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_BitLockerConversionStatus_V.ImeMode = ImeMode.NoControl;
            this.DISK_BitLockerConversionStatus_V.Location = new Point(382, 553);
            this.DISK_BitLockerConversionStatus_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_BitLockerConversionStatus_V.Name = "DISK_BitLockerConversionStatus_V";
            this.DISK_BitLockerConversionStatus_V.Size = new Size(37, 20);
            this.DISK_BitLockerConversionStatus_V.TabIndex = 25;
            this.DISK_BitLockerConversionStatus_V.Text = "N/A";
            // 
            // DISK_BitLockerConversionStatus
            // 
            this.DISK_BitLockerConversionStatus.AutoSize = true;
            this.DISK_BitLockerConversionStatus.BackColor = Color.Transparent;
            this.DISK_BitLockerConversionStatus.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_BitLockerConversionStatus.ImeMode = ImeMode.NoControl;
            this.DISK_BitLockerConversionStatus.Location = new Point(10, 553);
            this.DISK_BitLockerConversionStatus.Margin = new Padding(3, 0, 3, 25);
            this.DISK_BitLockerConversionStatus.Name = "DISK_BitLockerConversionStatus";
            this.DISK_BitLockerConversionStatus.Size = new Size(238, 20);
            this.DISK_BitLockerConversionStatus.TabIndex = 24;
            this.DISK_BitLockerConversionStatus.Text = "Disk BitLocker Şifreleme Durumu:";
            // 
            // DISK_BitLockerStatus_V
            // 
            this.DISK_BitLockerStatus_V.AutoSize = true;
            this.DISK_BitLockerStatus_V.BackColor = Color.Transparent;
            this.DISK_BitLockerStatus_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_BitLockerStatus_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_BitLockerStatus_V.ImeMode = ImeMode.NoControl;
            this.DISK_BitLockerStatus_V.Location = new Point(382, 508);
            this.DISK_BitLockerStatus_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_BitLockerStatus_V.Name = "DISK_BitLockerStatus_V";
            this.DISK_BitLockerStatus_V.Size = new Size(37, 20);
            this.DISK_BitLockerStatus_V.TabIndex = 23;
            this.DISK_BitLockerStatus_V.Text = "N/A";
            // 
            // DISK_BitLockerStatus
            // 
            this.DISK_BitLockerStatus.AutoSize = true;
            this.DISK_BitLockerStatus.BackColor = Color.Transparent;
            this.DISK_BitLockerStatus.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_BitLockerStatus.ImeMode = ImeMode.NoControl;
            this.DISK_BitLockerStatus.Location = new Point(10, 508);
            this.DISK_BitLockerStatus.Margin = new Padding(3, 0, 3, 25);
            this.DISK_BitLockerStatus.Name = "DISK_BitLockerStatus";
            this.DISK_BitLockerStatus.Size = new Size(170, 20);
            this.DISK_BitLockerStatus.TabIndex = 22;
            this.DISK_BitLockerStatus.Text = "Disk BitLocker Durumu:";
            // 
            // DISK_Bootable_V
            // 
            this.DISK_Bootable_V.AutoSize = true;
            this.DISK_Bootable_V.BackColor = Color.Transparent;
            this.DISK_Bootable_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Bootable_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_Bootable_V.ImeMode = ImeMode.NoControl;
            this.DISK_Bootable_V.Location = new Point(382, 463);
            this.DISK_Bootable_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Bootable_V.Name = "DISK_Bootable_V";
            this.DISK_Bootable_V.Size = new Size(37, 20);
            this.DISK_Bootable_V.TabIndex = 21;
            this.DISK_Bootable_V.Text = "N/A";
            // 
            // DISK_Bootable
            // 
            this.DISK_Bootable.AutoSize = true;
            this.DISK_Bootable.BackColor = Color.Transparent;
            this.DISK_Bootable.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Bootable.ImeMode = ImeMode.NoControl;
            this.DISK_Bootable.Location = new Point(10, 463);
            this.DISK_Bootable.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Bootable.Name = "DISK_Bootable";
            this.DISK_Bootable.Size = new Size(168, 20);
            this.DISK_Bootable.TabIndex = 20;
            this.DISK_Bootable.Text = "Disk Önyüklenebilirliği:";
            // 
            // DISK_Boot_V
            // 
            this.DISK_Boot_V.AutoSize = true;
            this.DISK_Boot_V.BackColor = Color.Transparent;
            this.DISK_Boot_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Boot_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_Boot_V.ImeMode = ImeMode.NoControl;
            this.DISK_Boot_V.Location = new Point(382, 418);
            this.DISK_Boot_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Boot_V.Name = "DISK_Boot_V";
            this.DISK_Boot_V.Size = new Size(37, 20);
            this.DISK_Boot_V.TabIndex = 19;
            this.DISK_Boot_V.Text = "N/A";
            // 
            // DISK_Boot
            // 
            this.DISK_Boot.AutoSize = true;
            this.DISK_Boot.BackColor = Color.Transparent;
            this.DISK_Boot.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Boot.ImeMode = ImeMode.NoControl;
            this.DISK_Boot.Location = new Point(10, 418);
            this.DISK_Boot.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Boot.Name = "DISK_Boot";
            this.DISK_Boot.Size = new Size(179, 20);
            this.DISK_Boot.TabIndex = 18;
            this.DISK_Boot.Text = "Birincil Önyükleme Diski:";
            // 
            // DISK_Health_V
            // 
            this.DISK_Health_V.AutoSize = true;
            this.DISK_Health_V.BackColor = Color.Transparent;
            this.DISK_Health_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Health_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_Health_V.ImeMode = ImeMode.NoControl;
            this.DISK_Health_V.Location = new Point(382, 373);
            this.DISK_Health_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Health_V.Name = "DISK_Health_V";
            this.DISK_Health_V.Size = new Size(37, 20);
            this.DISK_Health_V.TabIndex = 17;
            this.DISK_Health_V.Text = "N/A";
            // 
            // DISK_Health
            // 
            this.DISK_Health.AutoSize = true;
            this.DISK_Health.BackColor = Color.Transparent;
            this.DISK_Health.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Health.ImeMode = ImeMode.NoControl;
            this.DISK_Health.Location = new Point(10, 373);
            this.DISK_Health.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Health.Name = "DISK_Health";
            this.DISK_Health.Size = new Size(92, 20);
            this.DISK_Health.TabIndex = 16;
            this.DISK_Health.Text = "Disk Sağlığı:";
            // 
            // DISK_Type
            // 
            this.DISK_Type.AutoSize = true;
            this.DISK_Type.BackColor = Color.Transparent;
            this.DISK_Type.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Type.ImeMode = ImeMode.NoControl;
            this.DISK_Type.Location = new Point(10, 103);
            this.DISK_Type.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Type.Name = "DISK_Type";
            this.DISK_Type.Size = new Size(71, 20);
            this.DISK_Type.TabIndex = 4;
            this.DISK_Type.Text = "Disk Tipi:";
            // 
            // DISK_Type_V
            // 
            this.DISK_Type_V.AutoSize = true;
            this.DISK_Type_V.BackColor = Color.Transparent;
            this.DISK_Type_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Type_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_Type_V.ImeMode = ImeMode.NoControl;
            this.DISK_Type_V.Location = new Point(382, 103);
            this.DISK_Type_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Type_V.Name = "DISK_Type_V";
            this.DISK_Type_V.Size = new Size(37, 20);
            this.DISK_Type_V.TabIndex = 5;
            this.DISK_Type_V.Text = "N/A";
            // 
            // DISK_FormattingType
            // 
            this.DISK_FormattingType.AutoSize = true;
            this.DISK_FormattingType.BackColor = Color.Transparent;
            this.DISK_FormattingType.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_FormattingType.ImeMode = ImeMode.NoControl;
            this.DISK_FormattingType.Location = new Point(10, 58);
            this.DISK_FormattingType.Margin = new Padding(3, 0, 3, 25);
            this.DISK_FormattingType.Name = "DISK_FormattingType";
            this.DISK_FormattingType.Size = new Size(173, 20);
            this.DISK_FormattingType.TabIndex = 2;
            this.DISK_FormattingType.Text = "Disk Biçimlendirme Tipi:";
            // 
            // DISK_FormattingType_V
            // 
            this.DISK_FormattingType_V.AutoSize = true;
            this.DISK_FormattingType_V.BackColor = Color.Transparent;
            this.DISK_FormattingType_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_FormattingType_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_FormattingType_V.ImeMode = ImeMode.NoControl;
            this.DISK_FormattingType_V.Location = new Point(382, 58);
            this.DISK_FormattingType_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_FormattingType_V.Name = "DISK_FormattingType_V";
            this.DISK_FormattingType_V.Size = new Size(37, 20);
            this.DISK_FormattingType_V.TabIndex = 3;
            this.DISK_FormattingType_V.Text = "N/A";
            // 
            // DISK_DriveType
            // 
            this.DISK_DriveType.AutoSize = true;
            this.DISK_DriveType.BackColor = Color.Transparent;
            this.DISK_DriveType.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_DriveType.ImeMode = ImeMode.NoControl;
            this.DISK_DriveType.Location = new Point(10, 148);
            this.DISK_DriveType.Margin = new Padding(3, 0, 3, 25);
            this.DISK_DriveType.Name = "DISK_DriveType";
            this.DISK_DriveType.Size = new Size(138, 20);
            this.DISK_DriveType.TabIndex = 6;
            this.DISK_DriveType.Text = "Disk Sürücüsü Tipi:";
            // 
            // DISK_DriveType_V
            // 
            this.DISK_DriveType_V.AutoSize = true;
            this.DISK_DriveType_V.BackColor = Color.Transparent;
            this.DISK_DriveType_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_DriveType_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_DriveType_V.ImeMode = ImeMode.NoControl;
            this.DISK_DriveType_V.Location = new Point(382, 148);
            this.DISK_DriveType_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_DriveType_V.Name = "DISK_DriveType_V";
            this.DISK_DriveType_V.Size = new Size(37, 20);
            this.DISK_DriveType_V.TabIndex = 7;
            this.DISK_DriveType_V.Text = "N/A";
            // 
            // DISK_FileSystem
            // 
            this.DISK_FileSystem.AutoSize = true;
            this.DISK_FileSystem.BackColor = Color.Transparent;
            this.DISK_FileSystem.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_FileSystem.ImeMode = ImeMode.NoControl;
            this.DISK_FileSystem.Location = new Point(10, 13);
            this.DISK_FileSystem.Margin = new Padding(3, 0, 3, 25);
            this.DISK_FileSystem.Name = "DISK_FileSystem";
            this.DISK_FileSystem.Size = new Size(140, 20);
            this.DISK_FileSystem.TabIndex = 0;
            this.DISK_FileSystem.Text = "Disk Dosya Sistemi:";
            // 
            // DISK_FileSystem_V
            // 
            this.DISK_FileSystem_V.AutoSize = true;
            this.DISK_FileSystem_V.BackColor = Color.Transparent;
            this.DISK_FileSystem_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_FileSystem_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_FileSystem_V.ImeMode = ImeMode.NoControl;
            this.DISK_FileSystem_V.Location = new Point(382, 13);
            this.DISK_FileSystem_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_FileSystem_V.Name = "DISK_FileSystem_V";
            this.DISK_FileSystem_V.Size = new Size(37, 20);
            this.DISK_FileSystem_V.TabIndex = 1;
            this.DISK_FileSystem_V.Text = "N/A";
            // 
            // DISK_DriveCompressed_V
            // 
            this.DISK_DriveCompressed_V.AutoSize = true;
            this.DISK_DriveCompressed_V.BackColor = Color.Transparent;
            this.DISK_DriveCompressed_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_DriveCompressed_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_DriveCompressed_V.ImeMode = ImeMode.NoControl;
            this.DISK_DriveCompressed_V.Location = new Point(382, 643);
            this.DISK_DriveCompressed_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_DriveCompressed_V.Name = "DISK_DriveCompressed_V";
            this.DISK_DriveCompressed_V.Size = new Size(37, 20);
            this.DISK_DriveCompressed_V.TabIndex = 29;
            this.DISK_DriveCompressed_V.Text = "N/A";
            // 
            // DISK_PartitionCount
            // 
            this.DISK_PartitionCount.AutoSize = true;
            this.DISK_PartitionCount.BackColor = Color.Transparent;
            this.DISK_PartitionCount.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_PartitionCount.ImeMode = ImeMode.NoControl;
            this.DISK_PartitionCount.Location = new Point(10, 238);
            this.DISK_PartitionCount.Margin = new Padding(3, 0, 3, 25);
            this.DISK_PartitionCount.Name = "DISK_PartitionCount";
            this.DISK_PartitionCount.Size = new Size(132, 20);
            this.DISK_PartitionCount.TabIndex = 10;
            this.DISK_PartitionCount.Text = "Disk Bölüm Sayısı:";
            // 
            // DISK_DriveCompressed
            // 
            this.DISK_DriveCompressed.AutoSize = true;
            this.DISK_DriveCompressed.BackColor = Color.Transparent;
            this.DISK_DriveCompressed.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_DriveCompressed.ImeMode = ImeMode.NoControl;
            this.DISK_DriveCompressed.Location = new Point(10, 643);
            this.DISK_DriveCompressed.Margin = new Padding(3, 0, 3, 25);
            this.DISK_DriveCompressed.Name = "DISK_DriveCompressed";
            this.DISK_DriveCompressed.Size = new Size(173, 20);
            this.DISK_DriveCompressed.TabIndex = 28;
            this.DISK_DriveCompressed.Text = "Disk Sıkıştırma Durumu:";
            // 
            // DISK_PartitionCount_V
            // 
            this.DISK_PartitionCount_V.AutoSize = true;
            this.DISK_PartitionCount_V.BackColor = Color.Transparent;
            this.DISK_PartitionCount_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_PartitionCount_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_PartitionCount_V.ImeMode = ImeMode.NoControl;
            this.DISK_PartitionCount_V.Location = new Point(382, 238);
            this.DISK_PartitionCount_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_PartitionCount_V.Name = "DISK_PartitionCount_V";
            this.DISK_PartitionCount_V.Size = new Size(37, 20);
            this.DISK_PartitionCount_V.TabIndex = 11;
            this.DISK_PartitionCount_V.Text = "N/A";
            // 
            // DISK_InterFace
            // 
            this.DISK_InterFace.AutoSize = true;
            this.DISK_InterFace.BackColor = Color.Transparent;
            this.DISK_InterFace.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_InterFace.ImeMode = ImeMode.NoControl;
            this.DISK_InterFace.Location = new Point(10, 193);
            this.DISK_InterFace.Margin = new Padding(3, 0, 3, 25);
            this.DISK_InterFace.Name = "DISK_InterFace";
            this.DISK_InterFace.Size = new Size(96, 20);
            this.DISK_InterFace.TabIndex = 8;
            this.DISK_InterFace.Text = "Arayüz Türü:";
            // 
            // DISK_InterFace_V
            // 
            this.DISK_InterFace_V.AutoSize = true;
            this.DISK_InterFace_V.BackColor = Color.Transparent;
            this.DISK_InterFace_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_InterFace_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_InterFace_V.ImeMode = ImeMode.NoControl;
            this.DISK_InterFace_V.Location = new Point(382, 193);
            this.DISK_InterFace_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_InterFace_V.Name = "DISK_InterFace_V";
            this.DISK_InterFace_V.Size = new Size(37, 20);
            this.DISK_InterFace_V.TabIndex = 9;
            this.DISK_InterFace_V.Text = "N/A";
            // 
            // DISK_MediaStatus_V
            // 
            this.DISK_MediaStatus_V.AutoSize = true;
            this.DISK_MediaStatus_V.BackColor = Color.Transparent;
            this.DISK_MediaStatus_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_MediaStatus_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_MediaStatus_V.ImeMode = ImeMode.NoControl;
            this.DISK_MediaStatus_V.Location = new Point(382, 328);
            this.DISK_MediaStatus_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_MediaStatus_V.Name = "DISK_MediaStatus_V";
            this.DISK_MediaStatus_V.Size = new Size(37, 20);
            this.DISK_MediaStatus_V.TabIndex = 15;
            this.DISK_MediaStatus_V.Text = "N/A";
            // 
            // DISK_MediaLoaded
            // 
            this.DISK_MediaLoaded.AutoSize = true;
            this.DISK_MediaLoaded.BackColor = Color.Transparent;
            this.DISK_MediaLoaded.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_MediaLoaded.ImeMode = ImeMode.NoControl;
            this.DISK_MediaLoaded.Location = new Point(10, 283);
            this.DISK_MediaLoaded.Margin = new Padding(3, 0, 3, 25);
            this.DISK_MediaLoaded.Name = "DISK_MediaLoaded";
            this.DISK_MediaLoaded.Size = new Size(159, 20);
            this.DISK_MediaLoaded.TabIndex = 12;
            this.DISK_MediaLoaded.Text = "Disk Çalışma Durumu:";
            // 
            // DISK_MediaStatus
            // 
            this.DISK_MediaStatus.AutoSize = true;
            this.DISK_MediaStatus.BackColor = Color.Transparent;
            this.DISK_MediaStatus.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_MediaStatus.ImeMode = ImeMode.NoControl;
            this.DISK_MediaStatus.Location = new Point(10, 328);
            this.DISK_MediaStatus.Margin = new Padding(3, 0, 3, 25);
            this.DISK_MediaStatus.Name = "DISK_MediaStatus";
            this.DISK_MediaStatus.Size = new Size(161, 20);
            this.DISK_MediaStatus.TabIndex = 14;
            this.DISK_MediaStatus.Text = "Benzersiz Disk Kimliği:";
            // 
            // DISK_MediaLoaded_V
            // 
            this.DISK_MediaLoaded_V.AutoSize = true;
            this.DISK_MediaLoaded_V.BackColor = Color.Transparent;
            this.DISK_MediaLoaded_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_MediaLoaded_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_MediaLoaded_V.ImeMode = ImeMode.NoControl;
            this.DISK_MediaLoaded_V.Location = new Point(382, 283);
            this.DISK_MediaLoaded_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_MediaLoaded_V.Name = "DISK_MediaLoaded_V";
            this.DISK_MediaLoaded_V.Size = new Size(37, 20);
            this.DISK_MediaLoaded_V.TabIndex = 13;
            this.DISK_MediaLoaded_V.Text = "N/A";
            // 
            // disk_panel_2
            // 
            this.disk_panel_2.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.disk_panel_2.BackgroundImageLayout = ImageLayout.Zoom;
            this.disk_panel_2.Controls.Add(this.DISK_UsedSpace_V);
            this.disk_panel_2.Controls.Add(this.DISK_UsedSpace);
            this.disk_panel_2.Controls.Add(this.DISK_PBar_Label);
            this.disk_panel_2.Controls.Add(this.DISK_Selector_List);
            this.disk_panel_2.Controls.Add(this.DISK_PBar_BG);
            this.disk_panel_2.Controls.Add(this.DISK_Man_V);
            this.disk_panel_2.Controls.Add(this.DISK_Man);
            this.disk_panel_2.Controls.Add(this.DISK_VolumeName_V);
            this.disk_panel_2.Controls.Add(this.DISK_VolumeName);
            this.disk_panel_2.Controls.Add(this.DISK_FreeSpace_V);
            this.disk_panel_2.Controls.Add(this.DISK_FreeSpace);
            this.disk_panel_2.Controls.Add(this.DISK_VolumeID_V);
            this.disk_panel_2.Controls.Add(this.DISK_VolumeID);
            this.disk_panel_2.Controls.Add(this.DISK_Model_V);
            this.disk_panel_2.Controls.Add(this.DISK_Model);
            this.disk_panel_2.Controls.Add(this.DISK_Size);
            this.disk_panel_2.Controls.Add(this.DISK_Size_V);
            this.disk_panel_2.Controls.Add(this.DISK_Selector);
            this.disk_panel_2.Controls.Add(this.DISK_Firmware);
            this.disk_panel_2.Controls.Add(this.DISK_Firmware_V);
            this.disk_panel_2.Controls.Add(this.DISK_Serial);
            this.disk_panel_2.Controls.Add(this.DISK_VolumeSerial_V);
            this.disk_panel_2.Controls.Add(this.DISK_Serial_V);
            this.disk_panel_2.Controls.Add(this.DISK_VolumeSerial);
            this.disk_panel_2.Dock = DockStyle.Top;
            this.disk_panel_2.Location = new Point(4, 126);
            this.disk_panel_2.Margin = new Padding(2, 1, 2, 1);
            this.disk_panel_2.Name = "disk_panel_2";
            this.disk_panel_2.Padding = new Padding(10);
            this.disk_panel_2.Size = new Size(784, 500);
            this.disk_panel_2.TabIndex = 0;
            // 
            // DISK_UsedSpace_V
            // 
            this.DISK_UsedSpace_V.AutoSize = true;
            this.DISK_UsedSpace_V.BackColor = Color.Transparent;
            this.DISK_UsedSpace_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_UsedSpace_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_UsedSpace_V.ImeMode = ImeMode.NoControl;
            this.DISK_UsedSpace_V.Location = new Point(382, 418);
            this.DISK_UsedSpace_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_UsedSpace_V.Name = "DISK_UsedSpace_V";
            this.DISK_UsedSpace_V.Size = new Size(37, 20);
            this.DISK_UsedSpace_V.TabIndex = 19;
            this.DISK_UsedSpace_V.Text = "N/A";
            // 
            // DISK_UsedSpace
            // 
            this.DISK_UsedSpace.AutoSize = true;
            this.DISK_UsedSpace.BackColor = Color.Transparent;
            this.DISK_UsedSpace.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_UsedSpace.ImeMode = ImeMode.NoControl;
            this.DISK_UsedSpace.Location = new Point(10, 418);
            this.DISK_UsedSpace.Margin = new Padding(3, 0, 3, 25);
            this.DISK_UsedSpace.Name = "DISK_UsedSpace";
            this.DISK_UsedSpace.Size = new Size(149, 20);
            this.DISK_UsedSpace.TabIndex = 18;
            this.DISK_UsedSpace.Text = "Disk Kullanılan Alan:";
            // 
            // DISK_PBar_Label
            // 
            this.DISK_PBar_Label.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.DISK_PBar_Label.BackColor = Color.Transparent;
            this.DISK_PBar_Label.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_PBar_Label.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_PBar_Label.ImeMode = ImeMode.NoControl;
            this.DISK_PBar_Label.Location = new Point(698, 470);
            this.DISK_PBar_Label.Margin = new Padding(3, 0, 3, 25);
            this.DISK_PBar_Label.Name = "DISK_PBar_Label";
            this.DISK_PBar_Label.Size = new Size(78, 20);
            this.DISK_PBar_Label.TabIndex = 22;
            this.DISK_PBar_Label.Text = "N/A";
            this.DISK_PBar_Label.TextAlign = ContentAlignment.BottomRight;
            // 
            // DISK_Selector_List
            // 
            this.DISK_Selector_List.Cursor = Cursors.Hand;
            this.DISK_Selector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.DISK_Selector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.DISK_Selector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Selector_List.FormattingEnabled = true;
            this.DISK_Selector_List.ItemHeight = 27;
            this.DISK_Selector_List.Location = new Point(382, 7);
            this.DISK_Selector_List.Margin = new Padding(3, 3, 3, 25);
            this.DISK_Selector_List.Name = "DISK_Selector_List";
            this.DISK_Selector_List.Size = new Size(345, 33);
            this.DISK_Selector_List.TabIndex = 1;
            this.DISK_Selector_List.SelectedIndexChanged += new EventHandler(this.DISK_Selector_List_SelectedIndexChanged);
            // 
            // DISK_PBar_BG
            // 
            this.DISK_PBar_BG.BackColor = Color.White;
            this.DISK_PBar_BG.BorderColor = Color.DodgerBlue;
            this.DISK_PBar_BG.BorderRadius = 4;
            this.DISK_PBar_BG.BorderSize = 0;
            this.DISK_PBar_BG.Controls.Add(this.DISK_PBar_FE);
            this.DISK_PBar_BG.Dock = DockStyle.Right;
            this.DISK_PBar_BG.Location = new Point(765, 10);
            this.DISK_PBar_BG.Name = "DISK_PBar_BG";
            this.DISK_PBar_BG.Size = new Size(9, 480);
            this.DISK_PBar_BG.TabIndex = 23;
            // 
            // DISK_PBar_FE
            // 
            this.DISK_PBar_FE.BackColor = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(103)))), ((int)(((byte)(192)))));
            this.DISK_PBar_FE.BorderColor = Color.DodgerBlue;
            this.DISK_PBar_FE.BorderRadius = 4;
            this.DISK_PBar_FE.BorderSize = 0;
            this.DISK_PBar_FE.Dock = DockStyle.Bottom;
            this.DISK_PBar_FE.Location = new Point(0, 480);
            this.DISK_PBar_FE.Name = "DISK_PBar_FE";
            this.DISK_PBar_FE.Size = new Size(9, 0);
            this.DISK_PBar_FE.TabIndex = 0;
            // 
            // DISK_Man_V
            // 
            this.DISK_Man_V.AutoSize = true;
            this.DISK_Man_V.BackColor = Color.Transparent;
            this.DISK_Man_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Man_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_Man_V.ImeMode = ImeMode.NoControl;
            this.DISK_Man_V.Location = new Point(382, 103);
            this.DISK_Man_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Man_V.Name = "DISK_Man_V";
            this.DISK_Man_V.Size = new Size(37, 20);
            this.DISK_Man_V.TabIndex = 5;
            this.DISK_Man_V.Text = "N/A";
            // 
            // DISK_Man
            // 
            this.DISK_Man.AutoSize = true;
            this.DISK_Man.BackColor = Color.Transparent;
            this.DISK_Man.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Man.ImeMode = ImeMode.NoControl;
            this.DISK_Man.Location = new Point(10, 103);
            this.DISK_Man.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Man.Name = "DISK_Man";
            this.DISK_Man.Size = new Size(101, 20);
            this.DISK_Man.TabIndex = 4;
            this.DISK_Man.Text = "Disk Üreticisi:";
            // 
            // DISK_VolumeName_V
            // 
            this.DISK_VolumeName_V.AutoSize = true;
            this.DISK_VolumeName_V.BackColor = Color.Transparent;
            this.DISK_VolumeName_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_VolumeName_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_VolumeName_V.ImeMode = ImeMode.NoControl;
            this.DISK_VolumeName_V.Location = new Point(382, 193);
            this.DISK_VolumeName_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_VolumeName_V.Name = "DISK_VolumeName_V";
            this.DISK_VolumeName_V.Size = new Size(37, 20);
            this.DISK_VolumeName_V.TabIndex = 9;
            this.DISK_VolumeName_V.Text = "N/A";
            // 
            // DISK_VolumeName
            // 
            this.DISK_VolumeName.AutoSize = true;
            this.DISK_VolumeName.BackColor = Color.Transparent;
            this.DISK_VolumeName.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_VolumeName.ImeMode = ImeMode.NoControl;
            this.DISK_VolumeName.Location = new Point(10, 193);
            this.DISK_VolumeName.Margin = new Padding(3, 0, 3, 25);
            this.DISK_VolumeName.Name = "DISK_VolumeName";
            this.DISK_VolumeName.Size = new Size(117, 20);
            this.DISK_VolumeName.TabIndex = 8;
            this.DISK_VolumeName.Text = "Disk Bölüm Adı:";
            // 
            // DISK_FreeSpace_V
            // 
            this.DISK_FreeSpace_V.AutoSize = true;
            this.DISK_FreeSpace_V.BackColor = Color.Transparent;
            this.DISK_FreeSpace_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_FreeSpace_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_FreeSpace_V.ImeMode = ImeMode.NoControl;
            this.DISK_FreeSpace_V.Location = new Point(382, 463);
            this.DISK_FreeSpace_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_FreeSpace_V.Name = "DISK_FreeSpace_V";
            this.DISK_FreeSpace_V.Size = new Size(37, 20);
            this.DISK_FreeSpace_V.TabIndex = 21;
            this.DISK_FreeSpace_V.Text = "N/A";
            // 
            // DISK_FreeSpace
            // 
            this.DISK_FreeSpace.AutoSize = true;
            this.DISK_FreeSpace.BackColor = Color.Transparent;
            this.DISK_FreeSpace.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_FreeSpace.ImeMode = ImeMode.NoControl;
            this.DISK_FreeSpace.Location = new Point(10, 463);
            this.DISK_FreeSpace.Margin = new Padding(3, 0, 3, 25);
            this.DISK_FreeSpace.Name = "DISK_FreeSpace";
            this.DISK_FreeSpace.Size = new Size(109, 20);
            this.DISK_FreeSpace.TabIndex = 20;
            this.DISK_FreeSpace.Text = "Disk Boş Alanı:";
            // 
            // DISK_VolumeID_V
            // 
            this.DISK_VolumeID_V.AutoSize = true;
            this.DISK_VolumeID_V.BackColor = Color.Transparent;
            this.DISK_VolumeID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_VolumeID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_VolumeID_V.ImeMode = ImeMode.NoControl;
            this.DISK_VolumeID_V.Location = new Point(382, 148);
            this.DISK_VolumeID_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_VolumeID_V.Name = "DISK_VolumeID_V";
            this.DISK_VolumeID_V.Size = new Size(37, 20);
            this.DISK_VolumeID_V.TabIndex = 7;
            this.DISK_VolumeID_V.Text = "N/A";
            // 
            // DISK_VolumeID
            // 
            this.DISK_VolumeID.AutoSize = true;
            this.DISK_VolumeID.BackColor = Color.Transparent;
            this.DISK_VolumeID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_VolumeID.ImeMode = ImeMode.NoControl;
            this.DISK_VolumeID.Location = new Point(10, 148);
            this.DISK_VolumeID.Margin = new Padding(3, 0, 3, 25);
            this.DISK_VolumeID.Name = "DISK_VolumeID";
            this.DISK_VolumeID.Size = new Size(80, 20);
            this.DISK_VolumeID.TabIndex = 6;
            this.DISK_VolumeID.Text = "Disk Harfi:";
            // 
            // DISK_Model_V
            // 
            this.DISK_Model_V.AutoSize = true;
            this.DISK_Model_V.BackColor = Color.Transparent;
            this.DISK_Model_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Model_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_Model_V.ImeMode = ImeMode.NoControl;
            this.DISK_Model_V.Location = new Point(382, 58);
            this.DISK_Model_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Model_V.Name = "DISK_Model_V";
            this.DISK_Model_V.Size = new Size(37, 20);
            this.DISK_Model_V.TabIndex = 3;
            this.DISK_Model_V.Text = "N/A";
            // 
            // DISK_Model
            // 
            this.DISK_Model.AutoSize = true;
            this.DISK_Model.BackColor = Color.Transparent;
            this.DISK_Model.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Model.ImeMode = ImeMode.NoControl;
            this.DISK_Model.Location = new Point(10, 58);
            this.DISK_Model.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Model.Name = "DISK_Model";
            this.DISK_Model.Size = new Size(94, 20);
            this.DISK_Model.TabIndex = 2;
            this.DISK_Model.Text = "Disk Modeli:";
            // 
            // DISK_Size
            // 
            this.DISK_Size.AutoSize = true;
            this.DISK_Size.BackColor = Color.Transparent;
            this.DISK_Size.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Size.ImeMode = ImeMode.NoControl;
            this.DISK_Size.Location = new Point(10, 373);
            this.DISK_Size.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Size.Name = "DISK_Size";
            this.DISK_Size.Size = new Size(95, 20);
            this.DISK_Size.TabIndex = 16;
            this.DISK_Size.Text = "Disk Boyutu:";
            // 
            // DISK_Size_V
            // 
            this.DISK_Size_V.AutoSize = true;
            this.DISK_Size_V.BackColor = Color.Transparent;
            this.DISK_Size_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Size_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_Size_V.ImeMode = ImeMode.NoControl;
            this.DISK_Size_V.Location = new Point(382, 373);
            this.DISK_Size_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Size_V.Name = "DISK_Size_V";
            this.DISK_Size_V.Size = new Size(37, 20);
            this.DISK_Size_V.TabIndex = 17;
            this.DISK_Size_V.Text = "N/A";
            // 
            // DISK_Selector
            // 
            this.DISK_Selector.AutoSize = true;
            this.DISK_Selector.BackColor = Color.Transparent;
            this.DISK_Selector.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Selector.ImeMode = ImeMode.NoControl;
            this.DISK_Selector.Location = new Point(10, 13);
            this.DISK_Selector.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Selector.Name = "DISK_Selector";
            this.DISK_Selector.Size = new Size(69, 20);
            this.DISK_Selector.TabIndex = 0;
            this.DISK_Selector.Text = "Disk Adı:";
            // 
            // DISK_Firmware
            // 
            this.DISK_Firmware.AutoSize = true;
            this.DISK_Firmware.BackColor = Color.Transparent;
            this.DISK_Firmware.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Firmware.ImeMode = ImeMode.NoControl;
            this.DISK_Firmware.Location = new Point(10, 238);
            this.DISK_Firmware.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Firmware.Name = "DISK_Firmware";
            this.DISK_Firmware.Size = new Size(172, 20);
            this.DISK_Firmware.TabIndex = 10;
            this.DISK_Firmware.Text = "Üretici Yazılımı Sürümü:";
            // 
            // DISK_Firmware_V
            // 
            this.DISK_Firmware_V.AutoSize = true;
            this.DISK_Firmware_V.BackColor = Color.Transparent;
            this.DISK_Firmware_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Firmware_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_Firmware_V.ImeMode = ImeMode.NoControl;
            this.DISK_Firmware_V.Location = new Point(382, 238);
            this.DISK_Firmware_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Firmware_V.Name = "DISK_Firmware_V";
            this.DISK_Firmware_V.Size = new Size(37, 20);
            this.DISK_Firmware_V.TabIndex = 11;
            this.DISK_Firmware_V.Text = "N/A";
            // 
            // DISK_Serial
            // 
            this.DISK_Serial.AutoSize = true;
            this.DISK_Serial.BackColor = Color.Transparent;
            this.DISK_Serial.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Serial.ImeMode = ImeMode.NoControl;
            this.DISK_Serial.Location = new Point(10, 283);
            this.DISK_Serial.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Serial.Name = "DISK_Serial";
            this.DISK_Serial.Size = new Size(109, 20);
            this.DISK_Serial.TabIndex = 12;
            this.DISK_Serial.Text = "Seri Numarası:";
            // 
            // DISK_VolumeSerial_V
            // 
            this.DISK_VolumeSerial_V.AutoSize = true;
            this.DISK_VolumeSerial_V.BackColor = Color.Transparent;
            this.DISK_VolumeSerial_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_VolumeSerial_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_VolumeSerial_V.ImeMode = ImeMode.NoControl;
            this.DISK_VolumeSerial_V.Location = new Point(382, 328);
            this.DISK_VolumeSerial_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_VolumeSerial_V.Name = "DISK_VolumeSerial_V";
            this.DISK_VolumeSerial_V.Size = new Size(37, 20);
            this.DISK_VolumeSerial_V.TabIndex = 15;
            this.DISK_VolumeSerial_V.Text = "N/A";
            // 
            // DISK_Serial_V
            // 
            this.DISK_Serial_V.AutoSize = true;
            this.DISK_Serial_V.BackColor = Color.Transparent;
            this.DISK_Serial_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_Serial_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DISK_Serial_V.ImeMode = ImeMode.NoControl;
            this.DISK_Serial_V.Location = new Point(382, 283);
            this.DISK_Serial_V.Margin = new Padding(3, 0, 3, 25);
            this.DISK_Serial_V.Name = "DISK_Serial_V";
            this.DISK_Serial_V.Size = new Size(37, 20);
            this.DISK_Serial_V.TabIndex = 13;
            this.DISK_Serial_V.Text = "N/A";
            // 
            // DISK_VolumeSerial
            // 
            this.DISK_VolumeSerial.AutoSize = true;
            this.DISK_VolumeSerial.BackColor = Color.Transparent;
            this.DISK_VolumeSerial.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_VolumeSerial.ImeMode = ImeMode.NoControl;
            this.DISK_VolumeSerial.Location = new Point(10, 328);
            this.DISK_VolumeSerial.Margin = new Padding(3, 0, 3, 25);
            this.DISK_VolumeSerial.Name = "DISK_VolumeSerial";
            this.DISK_VolumeSerial.Size = new Size(190, 20);
            this.DISK_VolumeSerial.TabIndex = 14;
            this.DISK_VolumeSerial.Text = "Disk Bölüm Seri Numarası:";
            // 
            // disk_panel_1
            // 
            this.disk_panel_1.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.disk_panel_1.Controls.Add(this.DISK_MainTLP);
            this.disk_panel_1.Controls.Add(this.DISK_TTLP_L1);
            this.disk_panel_1.Dock = DockStyle.Top;
            this.disk_panel_1.Location = new Point(4, 4);
            this.disk_panel_1.Margin = new Padding(2, 1, 2, 1);
            this.disk_panel_1.Name = "disk_panel_1";
            this.disk_panel_1.Padding = new Padding(13, 5, 13, 12);
            this.disk_panel_1.Size = new Size(784, 120);
            this.disk_panel_1.TabIndex = 0;
            // 
            // DISK_MainTLP
            // 
            this.DISK_MainTLP.ColumnCount = 2;
            this.DISK_MainTLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.DISK_MainTLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.DISK_MainTLP.Controls.Add(this.DISK_TTLP_Panel_1, 0, 0);
            this.DISK_MainTLP.Controls.Add(this.DISK_TTLP_Panel_4, 1, 1);
            this.DISK_MainTLP.Controls.Add(this.DISK_TTLP_Panel_2, 1, 0);
            this.DISK_MainTLP.Controls.Add(this.DISK_TTLP_Panel_3, 0, 1);
            this.DISK_MainTLP.Dock = DockStyle.Bottom;
            this.DISK_MainTLP.Location = new Point(13, 46);
            this.DISK_MainTLP.Name = "DISK_MainTLP";
            this.DISK_MainTLP.RowCount = 2;
            this.DISK_MainTLP.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.DISK_MainTLP.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.DISK_MainTLP.Size = new Size(758, 62);
            this.DISK_MainTLP.TabIndex = 4;
            // 
            // DISK_TTLP_Panel_1
            // 
            this.DISK_TTLP_Panel_1.BackColor = Color.Transparent;
            this.DISK_TTLP_Panel_1.BorderColor = Color.DodgerBlue;
            this.DISK_TTLP_Panel_1.BorderRadius = 4;
            this.DISK_TTLP_Panel_1.BorderSize = 0;
            this.DISK_TTLP_Panel_1.Controls.Add(this.DISK_TTLP_P1_L2);
            this.DISK_TTLP_Panel_1.Controls.Add(this.DISK_TTLP_P1_L1);
            this.DISK_TTLP_Panel_1.Controls.Add(this.DISK_TLP_PB_1);
            this.DISK_TTLP_Panel_1.Dock = DockStyle.Fill;
            this.DISK_TTLP_Panel_1.Location = new Point(1, 3);
            this.DISK_TTLP_Panel_1.Margin = new Padding(1, 3, 1, 1);
            this.DISK_TTLP_Panel_1.Name = "DISK_TTLP_Panel_1";
            this.DISK_TTLP_Panel_1.Padding = new Padding(5);
            this.DISK_TTLP_Panel_1.Size = new Size(377, 27);
            this.DISK_TTLP_Panel_1.TabIndex = 0;
            // 
            // DISK_TTLP_P1_L2
            // 
            this.DISK_TTLP_P1_L2.AutoSize = true;
            this.DISK_TTLP_P1_L2.BackColor = Color.Transparent;
            this.DISK_TTLP_P1_L2.Dock = DockStyle.Left;
            this.DISK_TTLP_P1_L2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.DISK_TTLP_P1_L2.ForeColor = Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.DISK_TTLP_P1_L2.ImeMode = ImeMode.NoControl;
            this.DISK_TTLP_P1_L2.Location = new Point(95, 5);
            this.DISK_TTLP_P1_L2.Margin = new Padding(3);
            this.DISK_TTLP_P1_L2.Name = "DISK_TTLP_P1_L2";
            this.DISK_TTLP_P1_L2.Padding = new Padding(1, 0, 0, 0);
            this.DISK_TTLP_P1_L2.Size = new Size(53, 17);
            this.DISK_TTLP_P1_L2.TabIndex = 1;
            this.DISK_TTLP_P1_L2.Text = "X Value";
            this.DISK_TTLP_P1_L2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // DISK_TTLP_P1_L1
            // 
            this.DISK_TTLP_P1_L1.AutoSize = true;
            this.DISK_TTLP_P1_L1.BackColor = Color.Transparent;
            this.DISK_TTLP_P1_L1.Dock = DockStyle.Left;
            this.DISK_TTLP_P1_L1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.DISK_TTLP_P1_L1.ImeMode = ImeMode.NoControl;
            this.DISK_TTLP_P1_L1.Location = new Point(22, 5);
            this.DISK_TTLP_P1_L1.Margin = new Padding(3);
            this.DISK_TTLP_P1_L1.Name = "DISK_TTLP_P1_L1";
            this.DISK_TTLP_P1_L1.Padding = new Padding(2, 0, 0, 0);
            this.DISK_TTLP_P1_L1.Size = new Size(73, 17);
            this.DISK_TTLP_P1_L1.TabIndex = 0;
            this.DISK_TTLP_P1_L1.Text = "SSD Sayısı:";
            this.DISK_TTLP_P1_L1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // DISK_TLP_PB_1
            // 
            this.DISK_TLP_PB_1.BackColor = Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.DISK_TLP_PB_1.BorderColor = Color.DodgerBlue;
            this.DISK_TLP_PB_1.BorderRadius = 5;
            this.DISK_TLP_PB_1.BorderSize = 0;
            this.DISK_TLP_PB_1.Dock = DockStyle.Left;
            this.DISK_TLP_PB_1.Location = new Point(5, 5);
            this.DISK_TLP_PB_1.Name = "DISK_TLP_PB_1";
            this.DISK_TLP_PB_1.Size = new Size(17, 17);
            this.DISK_TLP_PB_1.TabIndex = 2;
            // 
            // DISK_TTLP_Panel_4
            // 
            this.DISK_TTLP_Panel_4.BackColor = Color.Transparent;
            this.DISK_TTLP_Panel_4.BorderColor = Color.DodgerBlue;
            this.DISK_TTLP_Panel_4.BorderRadius = 4;
            this.DISK_TTLP_Panel_4.BorderSize = 0;
            this.DISK_TTLP_Panel_4.Controls.Add(this.DISK_TTLP_P4_L2);
            this.DISK_TTLP_Panel_4.Controls.Add(this.DISK_TTLP_P4_L1);
            this.DISK_TTLP_Panel_4.Controls.Add(this.DISK_TLP_PB_4);
            this.DISK_TTLP_Panel_4.Dock = DockStyle.Fill;
            this.DISK_TTLP_Panel_4.Location = new Point(380, 32);
            this.DISK_TTLP_Panel_4.Margin = new Padding(1, 1, 1, 3);
            this.DISK_TTLP_Panel_4.Name = "DISK_TTLP_Panel_4";
            this.DISK_TTLP_Panel_4.Padding = new Padding(5);
            this.DISK_TTLP_Panel_4.Size = new Size(377, 27);
            this.DISK_TTLP_Panel_4.TabIndex = 3;
            // 
            // DISK_TTLP_P4_L2
            // 
            this.DISK_TTLP_P4_L2.AutoSize = true;
            this.DISK_TTLP_P4_L2.BackColor = Color.Transparent;
            this.DISK_TTLP_P4_L2.Dock = DockStyle.Left;
            this.DISK_TTLP_P4_L2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.DISK_TTLP_P4_L2.ForeColor = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.DISK_TTLP_P4_L2.ImeMode = ImeMode.NoControl;
            this.DISK_TTLP_P4_L2.Location = new Point(79, 5);
            this.DISK_TTLP_P4_L2.Margin = new Padding(3);
            this.DISK_TTLP_P4_L2.Name = "DISK_TTLP_P4_L2";
            this.DISK_TTLP_P4_L2.Padding = new Padding(1, 0, 0, 0);
            this.DISK_TTLP_P4_L2.Size = new Size(53, 17);
            this.DISK_TTLP_P4_L2.TabIndex = 1;
            this.DISK_TTLP_P4_L2.Text = "X Value";
            this.DISK_TTLP_P4_L2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // DISK_TTLP_P4_L1
            // 
            this.DISK_TTLP_P4_L1.AutoSize = true;
            this.DISK_TTLP_P4_L1.BackColor = Color.Transparent;
            this.DISK_TTLP_P4_L1.Dock = DockStyle.Left;
            this.DISK_TTLP_P4_L1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.DISK_TTLP_P4_L1.ImeMode = ImeMode.NoControl;
            this.DISK_TTLP_P4_L1.Location = new Point(22, 5);
            this.DISK_TTLP_P4_L1.Margin = new Padding(3);
            this.DISK_TTLP_P4_L1.Name = "DISK_TTLP_P4_L1";
            this.DISK_TTLP_P4_L1.Padding = new Padding(2, 0, 0, 0);
            this.DISK_TTLP_P4_L1.Size = new Size(57, 17);
            this.DISK_TTLP_P4_L1.TabIndex = 0;
            this.DISK_TTLP_P4_L1.Text = "Toplam:";
            this.DISK_TTLP_P4_L1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // DISK_TLP_PB_4
            // 
            this.DISK_TLP_PB_4.BackColor = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.DISK_TLP_PB_4.BorderColor = Color.DodgerBlue;
            this.DISK_TLP_PB_4.BorderRadius = 5;
            this.DISK_TLP_PB_4.BorderSize = 0;
            this.DISK_TLP_PB_4.Dock = DockStyle.Left;
            this.DISK_TLP_PB_4.Location = new Point(5, 5);
            this.DISK_TLP_PB_4.Name = "DISK_TLP_PB_4";
            this.DISK_TLP_PB_4.Size = new Size(17, 17);
            this.DISK_TLP_PB_4.TabIndex = 5;
            // 
            // DISK_TTLP_Panel_2
            // 
            this.DISK_TTLP_Panel_2.BackColor = Color.Transparent;
            this.DISK_TTLP_Panel_2.BorderColor = Color.DodgerBlue;
            this.DISK_TTLP_Panel_2.BorderRadius = 4;
            this.DISK_TTLP_Panel_2.BorderSize = 0;
            this.DISK_TTLP_Panel_2.Controls.Add(this.DISK_TTLP_P2_L2);
            this.DISK_TTLP_Panel_2.Controls.Add(this.DISK_TTLP_P2_L1);
            this.DISK_TTLP_Panel_2.Controls.Add(this.DISK_TLP_PB_2);
            this.DISK_TTLP_Panel_2.Dock = DockStyle.Fill;
            this.DISK_TTLP_Panel_2.Location = new Point(380, 3);
            this.DISK_TTLP_Panel_2.Margin = new Padding(1, 3, 1, 1);
            this.DISK_TTLP_Panel_2.Name = "DISK_TTLP_Panel_2";
            this.DISK_TTLP_Panel_2.Padding = new Padding(5);
            this.DISK_TTLP_Panel_2.Size = new Size(377, 27);
            this.DISK_TTLP_Panel_2.TabIndex = 1;
            // 
            // DISK_TTLP_P2_L2
            // 
            this.DISK_TTLP_P2_L2.AutoSize = true;
            this.DISK_TTLP_P2_L2.BackColor = Color.Transparent;
            this.DISK_TTLP_P2_L2.Dock = DockStyle.Left;
            this.DISK_TTLP_P2_L2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.DISK_TTLP_P2_L2.ForeColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.DISK_TTLP_P2_L2.ImeMode = ImeMode.NoControl;
            this.DISK_TTLP_P2_L2.Location = new Point(100, 5);
            this.DISK_TTLP_P2_L2.Margin = new Padding(3);
            this.DISK_TTLP_P2_L2.Name = "DISK_TTLP_P2_L2";
            this.DISK_TTLP_P2_L2.Padding = new Padding(1, 0, 0, 0);
            this.DISK_TTLP_P2_L2.Size = new Size(53, 17);
            this.DISK_TTLP_P2_L2.TabIndex = 1;
            this.DISK_TTLP_P2_L2.Text = "X Value";
            this.DISK_TTLP_P2_L2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // DISK_TTLP_P2_L1
            // 
            this.DISK_TTLP_P2_L1.AutoSize = true;
            this.DISK_TTLP_P2_L1.BackColor = Color.Transparent;
            this.DISK_TTLP_P2_L1.Dock = DockStyle.Left;
            this.DISK_TTLP_P2_L1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.DISK_TTLP_P2_L1.ImeMode = ImeMode.NoControl;
            this.DISK_TTLP_P2_L1.Location = new Point(22, 5);
            this.DISK_TTLP_P2_L1.Margin = new Padding(3);
            this.DISK_TTLP_P2_L1.Name = "DISK_TTLP_P2_L1";
            this.DISK_TTLP_P2_L1.Padding = new Padding(2, 0, 0, 0);
            this.DISK_TTLP_P2_L1.Size = new Size(78, 17);
            this.DISK_TTLP_P2_L1.TabIndex = 0;
            this.DISK_TTLP_P2_L1.Text = "HDD Sayısı:";
            this.DISK_TTLP_P2_L1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // DISK_TLP_PB_2
            // 
            this.DISK_TLP_PB_2.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.DISK_TLP_PB_2.BorderColor = Color.DodgerBlue;
            this.DISK_TLP_PB_2.BorderRadius = 5;
            this.DISK_TLP_PB_2.BorderSize = 0;
            this.DISK_TLP_PB_2.Dock = DockStyle.Left;
            this.DISK_TLP_PB_2.Location = new Point(5, 5);
            this.DISK_TLP_PB_2.Name = "DISK_TLP_PB_2";
            this.DISK_TLP_PB_2.Size = new Size(17, 17);
            this.DISK_TLP_PB_2.TabIndex = 3;
            // 
            // DISK_TTLP_Panel_3
            // 
            this.DISK_TTLP_Panel_3.BackColor = Color.Transparent;
            this.DISK_TTLP_Panel_3.BorderColor = Color.DodgerBlue;
            this.DISK_TTLP_Panel_3.BorderRadius = 4;
            this.DISK_TTLP_Panel_3.BorderSize = 0;
            this.DISK_TTLP_Panel_3.Controls.Add(this.DISK_TTLP_P3_L2);
            this.DISK_TTLP_Panel_3.Controls.Add(this.DISK_TTLP_P3_L1);
            this.DISK_TTLP_Panel_3.Controls.Add(this.DISK_TLP_PB_3);
            this.DISK_TTLP_Panel_3.Dock = DockStyle.Fill;
            this.DISK_TTLP_Panel_3.Location = new Point(1, 32);
            this.DISK_TTLP_Panel_3.Margin = new Padding(1, 1, 1, 3);
            this.DISK_TTLP_Panel_3.Name = "DISK_TTLP_Panel_3";
            this.DISK_TTLP_Panel_3.Padding = new Padding(5);
            this.DISK_TTLP_Panel_3.Size = new Size(377, 27);
            this.DISK_TTLP_Panel_3.TabIndex = 2;
            // 
            // DISK_TTLP_P3_L2
            // 
            this.DISK_TTLP_P3_L2.AutoSize = true;
            this.DISK_TTLP_P3_L2.BackColor = Color.Transparent;
            this.DISK_TTLP_P3_L2.Dock = DockStyle.Left;
            this.DISK_TTLP_P3_L2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.DISK_TTLP_P3_L2.ForeColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.DISK_TTLP_P3_L2.ImeMode = ImeMode.NoControl;
            this.DISK_TTLP_P3_L2.Location = new Point(96, 5);
            this.DISK_TTLP_P3_L2.Margin = new Padding(3);
            this.DISK_TTLP_P3_L2.Name = "DISK_TTLP_P3_L2";
            this.DISK_TTLP_P3_L2.Padding = new Padding(1, 0, 0, 0);
            this.DISK_TTLP_P3_L2.Size = new Size(53, 17);
            this.DISK_TTLP_P3_L2.TabIndex = 1;
            this.DISK_TTLP_P3_L2.Text = "X Value";
            this.DISK_TTLP_P3_L2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // DISK_TTLP_P3_L1
            // 
            this.DISK_TTLP_P3_L1.AutoSize = true;
            this.DISK_TTLP_P3_L1.BackColor = Color.Transparent;
            this.DISK_TTLP_P3_L1.Dock = DockStyle.Left;
            this.DISK_TTLP_P3_L1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.DISK_TTLP_P3_L1.ImeMode = ImeMode.NoControl;
            this.DISK_TTLP_P3_L1.Location = new Point(22, 5);
            this.DISK_TTLP_P3_L1.Margin = new Padding(3);
            this.DISK_TTLP_P3_L1.Name = "DISK_TTLP_P3_L1";
            this.DISK_TTLP_P3_L1.Padding = new Padding(2, 0, 0, 0);
            this.DISK_TTLP_P3_L1.Size = new Size(74, 17);
            this.DISK_TTLP_P3_L1.TabIndex = 0;
            this.DISK_TTLP_P3_L1.Text = "USB Sayısı:";
            this.DISK_TTLP_P3_L1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // DISK_TLP_PB_3
            // 
            this.DISK_TLP_PB_3.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.DISK_TLP_PB_3.BorderColor = Color.DodgerBlue;
            this.DISK_TLP_PB_3.BorderRadius = 5;
            this.DISK_TLP_PB_3.BorderSize = 0;
            this.DISK_TLP_PB_3.Dock = DockStyle.Left;
            this.DISK_TLP_PB_3.Location = new Point(5, 5);
            this.DISK_TLP_PB_3.Name = "DISK_TLP_PB_3";
            this.DISK_TLP_PB_3.Size = new Size(17, 17);
            this.DISK_TLP_PB_3.TabIndex = 4;
            // 
            // DISK_TTLP_L1
            // 
            this.DISK_TTLP_L1.AutoSize = true;
            this.DISK_TTLP_L1.BackColor = Color.Transparent;
            this.DISK_TTLP_L1.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.DISK_TTLP_L1.ImeMode = ImeMode.NoControl;
            this.DISK_TTLP_L1.Location = new Point(10, 13);
            this.DISK_TTLP_L1.Margin = new Padding(3, 0, 3, 10);
            this.DISK_TTLP_L1.Name = "DISK_TTLP_L1";
            this.DISK_TTLP_L1.Size = new Size(92, 20);
            this.DISK_TTLP_L1.TabIndex = 0;
            this.DISK_TTLP_L1.Text = "Disk Sayıları";
            // 
            // NETWORK
            // 
            this.NETWORK.AutoScroll = true;
            this.NETWORK.Controls.Add(this.NET_TLP);
            this.NETWORK.Location = new Point(4, 5);
            this.NETWORK.Name = "NETWORK";
            this.NETWORK.Size = new Size(809, 550);
            this.NETWORK.TabIndex = 6;
            this.NETWORK.Text = "NETWORK";
            this.NETWORK.UseVisualStyleBackColor = true;
            // 
            // NET_TLP
            // 
            this.NET_TLP.AutoSize = true;
            this.NET_TLP.ColumnCount = 1;
            this.NET_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.NET_TLP.Controls.Add(this.network_panel_1, 0, 1);
            this.NET_TLP.Controls.Add(this.network_panel_2, 0, 0);
            this.NET_TLP.Controls.Add(this.network_panel_3, 0, 2);
            this.NET_TLP.Dock = DockStyle.Top;
            this.NET_TLP.Location = new Point(0, 0);
            this.NET_TLP.Name = "NET_TLP";
            this.NET_TLP.Padding = new Padding(2, 3, 2, 3);
            this.NET_TLP.RowCount = 3;
            this.NET_TLP.RowStyles.Add(new RowStyle());
            this.NET_TLP.RowStyles.Add(new RowStyle());
            this.NET_TLP.RowStyles.Add(new RowStyle());
            this.NET_TLP.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            this.NET_TLP.Size = new Size(792, 1372);
            this.NET_TLP.TabIndex = 0;
            // 
            // network_panel_1
            // 
            this.network_panel_1.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.network_panel_1.BackgroundImageLayout = ImageLayout.Zoom;
            this.network_panel_1.Controls.Add(this.NET_DHCPLastIpTime_V);
            this.network_panel_1.Controls.Add(this.NET_DHCPLastIpTime);
            this.network_panel_1.Controls.Add(this.NET_DHCPFirstIpTime_V);
            this.network_panel_1.Controls.Add(this.NET_DHCPFirstIpTime);
            this.network_panel_1.Controls.Add(this.NET_DriverDate);
            this.network_panel_1.Controls.Add(this.NET_DNS_v6_2_V);
            this.network_panel_1.Controls.Add(this.NET_DriverDate_V);
            this.network_panel_1.Controls.Add(this.NET_DNS_v6_1);
            this.network_panel_1.Controls.Add(this.NET_DriverVersion);
            this.network_panel_1.Controls.Add(this.NET_DNS_v6_2);
            this.network_panel_1.Controls.Add(this.NET_DriverVersion_V);
            this.network_panel_1.Controls.Add(this.NET_DNS_v6_1_V);
            this.network_panel_1.Controls.Add(this.NET_Selector_List);
            this.network_panel_1.Controls.Add(this.NET_DNS_v4_2_V);
            this.network_panel_1.Controls.Add(this.NET_IPv6Adress_V);
            this.network_panel_1.Controls.Add(this.NET_SubnetMask_V);
            this.network_panel_1.Controls.Add(this.NET_SubnetMask);
            this.network_panel_1.Controls.Add(this.NET_DNS_v4_1);
            this.network_panel_1.Controls.Add(this.NET_DNS_v4_2);
            this.network_panel_1.Controls.Add(this.NET_Physical_V);
            this.network_panel_1.Controls.Add(this.NET_DNS_v4_1_V);
            this.network_panel_1.Controls.Add(this.NET_IPv4Adress);
            this.network_panel_1.Controls.Add(this.NET_IPv6Adress);
            this.network_panel_1.Controls.Add(this.NET_Physical);
            this.network_panel_1.Controls.Add(this.NET_IPv4Adress_V);
            this.network_panel_1.Controls.Add(this.NET_DeviceID_V);
            this.network_panel_1.Controls.Add(this.NET_DeviceID);
            this.network_panel_1.Controls.Add(this.NET_LocalConSpeed_V);
            this.network_panel_1.Controls.Add(this.NET_LocalConSpeed);
            this.network_panel_1.Controls.Add(this.NET_Dhcp_server_V);
            this.network_panel_1.Controls.Add(this.NET_Dhcp_server);
            this.network_panel_1.Controls.Add(this.NET_Dhcp_status_V);
            this.network_panel_1.Controls.Add(this.NET_Dhcp_status);
            this.network_panel_1.Controls.Add(this.NET_ServiceName_V);
            this.network_panel_1.Controls.Add(this.NET_ServiceName);
            this.network_panel_1.Controls.Add(this.NET_ConnectionType_V);
            this.network_panel_1.Controls.Add(this.NET_Selector);
            this.network_panel_1.Controls.Add(this.NET_ConnectionType);
            this.network_panel_1.Controls.Add(this.NET_Guid_V);
            this.network_panel_1.Controls.Add(this.NET_NetMan);
            this.network_panel_1.Controls.Add(this.NET_Guid);
            this.network_panel_1.Controls.Add(this.NET_NetMan_V);
            this.network_panel_1.Controls.Add(this.NET_AdapterType_V);
            this.network_panel_1.Controls.Add(this.NET_AdapterType);
            this.network_panel_1.Controls.Add(this.NET_MacAdress);
            this.network_panel_1.Controls.Add(this.NET_MacAdress_V);
            this.network_panel_1.Dock = DockStyle.Top;
            this.network_panel_1.Location = new Point(4, 236);
            this.network_panel_1.Margin = new Padding(2, 1, 2, 1);
            this.network_panel_1.Name = "network_panel_1";
            this.network_panel_1.Size = new Size(784, 1040);
            this.network_panel_1.TabIndex = 0;
            // 
            // NET_DHCPLastIpTime_V
            // 
            this.NET_DHCPLastIpTime_V.AutoSize = true;
            this.NET_DHCPLastIpTime_V.BackColor = Color.Transparent;
            this.NET_DHCPLastIpTime_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DHCPLastIpTime_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_DHCPLastIpTime_V.ImeMode = ImeMode.NoControl;
            this.NET_DHCPLastIpTime_V.Location = new Point(382, 643);
            this.NET_DHCPLastIpTime_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_DHCPLastIpTime_V.Name = "NET_DHCPLastIpTime_V";
            this.NET_DHCPLastIpTime_V.Size = new Size(37, 20);
            this.NET_DHCPLastIpTime_V.TabIndex = 29;
            this.NET_DHCPLastIpTime_V.Text = "N/A";
            // 
            // NET_DHCPLastIpTime
            // 
            this.NET_DHCPLastIpTime.AutoSize = true;
            this.NET_DHCPLastIpTime.BackColor = Color.Transparent;
            this.NET_DHCPLastIpTime.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DHCPLastIpTime.ImeMode = ImeMode.NoControl;
            this.NET_DHCPLastIpTime.Location = new Point(10, 643);
            this.NET_DHCPLastIpTime.Margin = new Padding(3, 0, 3, 25);
            this.NET_DHCPLastIpTime.Name = "NET_DHCPLastIpTime";
            this.NET_DHCPLastIpTime.Size = new Size(155, 20);
            this.NET_DHCPLastIpTime.TabIndex = 28;
            this.NET_DHCPLastIpTime.Text = "DHCP Son IP Zamanı:";
            // 
            // NET_DHCPFirstIpTime_V
            // 
            this.NET_DHCPFirstIpTime_V.AutoSize = true;
            this.NET_DHCPFirstIpTime_V.BackColor = Color.Transparent;
            this.NET_DHCPFirstIpTime_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DHCPFirstIpTime_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_DHCPFirstIpTime_V.ImeMode = ImeMode.NoControl;
            this.NET_DHCPFirstIpTime_V.Location = new Point(382, 598);
            this.NET_DHCPFirstIpTime_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_DHCPFirstIpTime_V.Name = "NET_DHCPFirstIpTime_V";
            this.NET_DHCPFirstIpTime_V.Size = new Size(37, 20);
            this.NET_DHCPFirstIpTime_V.TabIndex = 27;
            this.NET_DHCPFirstIpTime_V.Text = "N/A";
            // 
            // NET_DHCPFirstIpTime
            // 
            this.NET_DHCPFirstIpTime.AutoSize = true;
            this.NET_DHCPFirstIpTime.BackColor = Color.Transparent;
            this.NET_DHCPFirstIpTime.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DHCPFirstIpTime.ImeMode = ImeMode.NoControl;
            this.NET_DHCPFirstIpTime.Location = new Point(10, 598);
            this.NET_DHCPFirstIpTime.Margin = new Padding(3, 0, 3, 25);
            this.NET_DHCPFirstIpTime.Name = "NET_DHCPFirstIpTime";
            this.NET_DHCPFirstIpTime.Size = new Size(145, 20);
            this.NET_DHCPFirstIpTime.TabIndex = 26;
            this.NET_DHCPFirstIpTime.Text = "DHCP İlk IP Zamanı:";
            // 
            // NET_DriverDate
            // 
            this.NET_DriverDate.AutoSize = true;
            this.NET_DriverDate.BackColor = Color.Transparent;
            this.NET_DriverDate.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DriverDate.ImeMode = ImeMode.NoControl;
            this.NET_DriverDate.Location = new Point(10, 193);
            this.NET_DriverDate.Margin = new Padding(3, 0, 3, 25);
            this.NET_DriverDate.Name = "NET_DriverDate";
            this.NET_DriverDate.Size = new Size(103, 20);
            this.NET_DriverDate.TabIndex = 8;
            this.NET_DriverDate.Text = "Sürücü Tarihi:";
            // 
            // NET_DNS_v6_2_V
            // 
            this.NET_DNS_v6_2_V.AutoSize = true;
            this.NET_DNS_v6_2_V.BackColor = Color.Transparent;
            this.NET_DNS_v6_2_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DNS_v6_2_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_DNS_v6_2_V.ImeMode = ImeMode.NoControl;
            this.NET_DNS_v6_2_V.Location = new Point(382, 1003);
            this.NET_DNS_v6_2_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_DNS_v6_2_V.Name = "NET_DNS_v6_2_V";
            this.NET_DNS_v6_2_V.Size = new Size(37, 20);
            this.NET_DNS_v6_2_V.TabIndex = 45;
            this.NET_DNS_v6_2_V.Text = "N/A";
            // 
            // NET_DriverDate_V
            // 
            this.NET_DriverDate_V.AutoSize = true;
            this.NET_DriverDate_V.BackColor = Color.Transparent;
            this.NET_DriverDate_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DriverDate_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_DriverDate_V.ImeMode = ImeMode.NoControl;
            this.NET_DriverDate_V.Location = new Point(382, 193);
            this.NET_DriverDate_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_DriverDate_V.Name = "NET_DriverDate_V";
            this.NET_DriverDate_V.Size = new Size(37, 20);
            this.NET_DriverDate_V.TabIndex = 9;
            this.NET_DriverDate_V.Text = "N/A";
            // 
            // NET_DNS_v6_1
            // 
            this.NET_DNS_v6_1.AutoSize = true;
            this.NET_DNS_v6_1.BackColor = Color.Transparent;
            this.NET_DNS_v6_1.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DNS_v6_1.ImeMode = ImeMode.NoControl;
            this.NET_DNS_v6_1.Location = new Point(10, 958);
            this.NET_DNS_v6_1.Margin = new Padding(3, 0, 3, 25);
            this.NET_DNS_v6_1.Name = "NET_DNS_v6_1";
            this.NET_DNS_v6_1.Size = new Size(146, 20);
            this.NET_DNS_v6_1.TabIndex = 42;
            this.NET_DNS_v6_1.Text = "Kullanılan v6 DNS 1:";
            // 
            // NET_DriverVersion
            // 
            this.NET_DriverVersion.AutoSize = true;
            this.NET_DriverVersion.BackColor = Color.Transparent;
            this.NET_DriverVersion.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DriverVersion.ImeMode = ImeMode.NoControl;
            this.NET_DriverVersion.Location = new Point(10, 148);
            this.NET_DriverVersion.Margin = new Padding(3, 0, 3, 25);
            this.NET_DriverVersion.Name = "NET_DriverVersion";
            this.NET_DriverVersion.Size = new Size(119, 20);
            this.NET_DriverVersion.TabIndex = 6;
            this.NET_DriverVersion.Text = "Sürücü Sürümü:";
            // 
            // NET_DNS_v6_2
            // 
            this.NET_DNS_v6_2.AutoSize = true;
            this.NET_DNS_v6_2.BackColor = Color.Transparent;
            this.NET_DNS_v6_2.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DNS_v6_2.ImeMode = ImeMode.NoControl;
            this.NET_DNS_v6_2.Location = new Point(10, 1003);
            this.NET_DNS_v6_2.Margin = new Padding(3, 0, 3, 25);
            this.NET_DNS_v6_2.Name = "NET_DNS_v6_2";
            this.NET_DNS_v6_2.Size = new Size(148, 20);
            this.NET_DNS_v6_2.TabIndex = 44;
            this.NET_DNS_v6_2.Text = "Kullanılan v6 DNS 2:";
            // 
            // NET_DriverVersion_V
            // 
            this.NET_DriverVersion_V.AutoSize = true;
            this.NET_DriverVersion_V.BackColor = Color.Transparent;
            this.NET_DriverVersion_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DriverVersion_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_DriverVersion_V.ImeMode = ImeMode.NoControl;
            this.NET_DriverVersion_V.Location = new Point(382, 148);
            this.NET_DriverVersion_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_DriverVersion_V.Name = "NET_DriverVersion_V";
            this.NET_DriverVersion_V.Size = new Size(37, 20);
            this.NET_DriverVersion_V.TabIndex = 7;
            this.NET_DriverVersion_V.Text = "N/A";
            // 
            // NET_DNS_v6_1_V
            // 
            this.NET_DNS_v6_1_V.AutoSize = true;
            this.NET_DNS_v6_1_V.BackColor = Color.Transparent;
            this.NET_DNS_v6_1_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DNS_v6_1_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_DNS_v6_1_V.ImeMode = ImeMode.NoControl;
            this.NET_DNS_v6_1_V.Location = new Point(382, 958);
            this.NET_DNS_v6_1_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_DNS_v6_1_V.Name = "NET_DNS_v6_1_V";
            this.NET_DNS_v6_1_V.Size = new Size(37, 20);
            this.NET_DNS_v6_1_V.TabIndex = 43;
            this.NET_DNS_v6_1_V.Text = "N/A";
            // 
            // NET_Selector_List
            // 
            this.NET_Selector_List.Cursor = Cursors.Hand;
            this.NET_Selector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.NET_Selector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.NET_Selector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_Selector_List.FormattingEnabled = true;
            this.NET_Selector_List.ItemHeight = 27;
            this.NET_Selector_List.Location = new Point(386, 7);
            this.NET_Selector_List.Margin = new Padding(3, 3, 3, 25);
            this.NET_Selector_List.Name = "NET_Selector_List";
            this.NET_Selector_List.Size = new Size(385, 33);
            this.NET_Selector_List.TabIndex = 1;
            this.NET_Selector_List.SelectedIndexChanged += new EventHandler(this.NET_Selector_List_SelectedIndexChanged);
            // 
            // NET_DNS_v4_2_V
            // 
            this.NET_DNS_v4_2_V.AutoSize = true;
            this.NET_DNS_v4_2_V.BackColor = Color.Transparent;
            this.NET_DNS_v4_2_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DNS_v4_2_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_DNS_v4_2_V.ImeMode = ImeMode.NoControl;
            this.NET_DNS_v4_2_V.Location = new Point(382, 913);
            this.NET_DNS_v4_2_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_DNS_v4_2_V.Name = "NET_DNS_v4_2_V";
            this.NET_DNS_v4_2_V.Size = new Size(37, 20);
            this.NET_DNS_v4_2_V.TabIndex = 41;
            this.NET_DNS_v4_2_V.Text = "N/A";
            // 
            // NET_IPv6Adress_V
            // 
            this.NET_IPv6Adress_V.AutoSize = true;
            this.NET_IPv6Adress_V.BackColor = Color.Transparent;
            this.NET_IPv6Adress_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_IPv6Adress_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_IPv6Adress_V.ImeMode = ImeMode.NoControl;
            this.NET_IPv6Adress_V.Location = new Point(382, 778);
            this.NET_IPv6Adress_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_IPv6Adress_V.Name = "NET_IPv6Adress_V";
            this.NET_IPv6Adress_V.Size = new Size(37, 20);
            this.NET_IPv6Adress_V.TabIndex = 35;
            this.NET_IPv6Adress_V.Text = "N/A";
            // 
            // NET_SubnetMask_V
            // 
            this.NET_SubnetMask_V.AutoSize = true;
            this.NET_SubnetMask_V.BackColor = Color.Transparent;
            this.NET_SubnetMask_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_SubnetMask_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_SubnetMask_V.ImeMode = ImeMode.NoControl;
            this.NET_SubnetMask_V.Location = new Point(382, 823);
            this.NET_SubnetMask_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_SubnetMask_V.Name = "NET_SubnetMask_V";
            this.NET_SubnetMask_V.Size = new Size(37, 20);
            this.NET_SubnetMask_V.TabIndex = 37;
            this.NET_SubnetMask_V.Text = "N/A";
            // 
            // NET_SubnetMask
            // 
            this.NET_SubnetMask.AutoSize = true;
            this.NET_SubnetMask.BackColor = Color.Transparent;
            this.NET_SubnetMask.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_SubnetMask.ImeMode = ImeMode.NoControl;
            this.NET_SubnetMask.Location = new Point(10, 823);
            this.NET_SubnetMask.Margin = new Padding(3, 0, 3, 25);
            this.NET_SubnetMask.Name = "NET_SubnetMask";
            this.NET_SubnetMask.Size = new Size(113, 20);
            this.NET_SubnetMask.TabIndex = 36;
            this.NET_SubnetMask.Text = "Alt Ağ Maskesi:";
            // 
            // NET_DNS_v4_1
            // 
            this.NET_DNS_v4_1.AutoSize = true;
            this.NET_DNS_v4_1.BackColor = Color.Transparent;
            this.NET_DNS_v4_1.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DNS_v4_1.ImeMode = ImeMode.NoControl;
            this.NET_DNS_v4_1.Location = new Point(10, 868);
            this.NET_DNS_v4_1.Margin = new Padding(3, 0, 3, 25);
            this.NET_DNS_v4_1.Name = "NET_DNS_v4_1";
            this.NET_DNS_v4_1.Size = new Size(147, 20);
            this.NET_DNS_v4_1.TabIndex = 38;
            this.NET_DNS_v4_1.Text = "Kullanılan v4 DNS 1:";
            // 
            // NET_DNS_v4_2
            // 
            this.NET_DNS_v4_2.AutoSize = true;
            this.NET_DNS_v4_2.BackColor = Color.Transparent;
            this.NET_DNS_v4_2.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DNS_v4_2.ImeMode = ImeMode.NoControl;
            this.NET_DNS_v4_2.Location = new Point(10, 913);
            this.NET_DNS_v4_2.Margin = new Padding(3, 0, 3, 25);
            this.NET_DNS_v4_2.Name = "NET_DNS_v4_2";
            this.NET_DNS_v4_2.Size = new Size(149, 20);
            this.NET_DNS_v4_2.TabIndex = 40;
            this.NET_DNS_v4_2.Text = "Kullanılan v4 DNS 2:";
            // 
            // NET_Physical_V
            // 
            this.NET_Physical_V.AutoSize = true;
            this.NET_Physical_V.BackColor = Color.Transparent;
            this.NET_Physical_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_Physical_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_Physical_V.ImeMode = ImeMode.NoControl;
            this.NET_Physical_V.Location = new Point(382, 328);
            this.NET_Physical_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_Physical_V.Name = "NET_Physical_V";
            this.NET_Physical_V.Size = new Size(37, 20);
            this.NET_Physical_V.TabIndex = 15;
            this.NET_Physical_V.Text = "N/A";
            // 
            // NET_DNS_v4_1_V
            // 
            this.NET_DNS_v4_1_V.AutoSize = true;
            this.NET_DNS_v4_1_V.BackColor = Color.Transparent;
            this.NET_DNS_v4_1_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DNS_v4_1_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_DNS_v4_1_V.ImeMode = ImeMode.NoControl;
            this.NET_DNS_v4_1_V.Location = new Point(382, 868);
            this.NET_DNS_v4_1_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_DNS_v4_1_V.Name = "NET_DNS_v4_1_V";
            this.NET_DNS_v4_1_V.Size = new Size(37, 20);
            this.NET_DNS_v4_1_V.TabIndex = 39;
            this.NET_DNS_v4_1_V.Text = "N/A";
            // 
            // NET_IPv4Adress
            // 
            this.NET_IPv4Adress.AutoSize = true;
            this.NET_IPv4Adress.BackColor = Color.Transparent;
            this.NET_IPv4Adress.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_IPv4Adress.ImeMode = ImeMode.NoControl;
            this.NET_IPv4Adress.Location = new Point(10, 733);
            this.NET_IPv4Adress.Margin = new Padding(3, 0, 3, 25);
            this.NET_IPv4Adress.Name = "NET_IPv4Adress";
            this.NET_IPv4Adress.Size = new Size(143, 20);
            this.NET_IPv4Adress.TabIndex = 32;
            this.NET_IPv4Adress.Text = "Atanan IPv4 Adresi:";
            // 
            // NET_IPv6Adress
            // 
            this.NET_IPv6Adress.AutoSize = true;
            this.NET_IPv6Adress.BackColor = Color.Transparent;
            this.NET_IPv6Adress.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_IPv6Adress.ImeMode = ImeMode.NoControl;
            this.NET_IPv6Adress.Location = new Point(10, 778);
            this.NET_IPv6Adress.Margin = new Padding(3, 0, 3, 25);
            this.NET_IPv6Adress.Name = "NET_IPv6Adress";
            this.NET_IPv6Adress.Size = new Size(142, 20);
            this.NET_IPv6Adress.TabIndex = 34;
            this.NET_IPv6Adress.Text = "Atanan IPv6 Adresi:";
            // 
            // NET_Physical
            // 
            this.NET_Physical.AutoSize = true;
            this.NET_Physical.BackColor = Color.Transparent;
            this.NET_Physical.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_Physical.ImeMode = ImeMode.NoControl;
            this.NET_Physical.Location = new Point(10, 328);
            this.NET_Physical.Margin = new Padding(3, 0, 3, 25);
            this.NET_Physical.Name = "NET_Physical";
            this.NET_Physical.Size = new Size(123, 20);
            this.NET_Physical.TabIndex = 14;
            this.NET_Physical.Text = "Fiziksel Adaptör:";
            // 
            // NET_IPv4Adress_V
            // 
            this.NET_IPv4Adress_V.AutoSize = true;
            this.NET_IPv4Adress_V.BackColor = Color.Transparent;
            this.NET_IPv4Adress_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_IPv4Adress_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_IPv4Adress_V.ImeMode = ImeMode.NoControl;
            this.NET_IPv4Adress_V.Location = new Point(382, 733);
            this.NET_IPv4Adress_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_IPv4Adress_V.Name = "NET_IPv4Adress_V";
            this.NET_IPv4Adress_V.Size = new Size(37, 20);
            this.NET_IPv4Adress_V.TabIndex = 33;
            this.NET_IPv4Adress_V.Text = "N/A";
            // 
            // NET_DeviceID_V
            // 
            this.NET_DeviceID_V.AutoSize = true;
            this.NET_DeviceID_V.BackColor = Color.Transparent;
            this.NET_DeviceID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DeviceID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_DeviceID_V.ImeMode = ImeMode.NoControl;
            this.NET_DeviceID_V.Location = new Point(382, 373);
            this.NET_DeviceID_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_DeviceID_V.Name = "NET_DeviceID_V";
            this.NET_DeviceID_V.Size = new Size(37, 20);
            this.NET_DeviceID_V.TabIndex = 17;
            this.NET_DeviceID_V.Text = "N/A";
            // 
            // NET_DeviceID
            // 
            this.NET_DeviceID.AutoSize = true;
            this.NET_DeviceID.BackColor = Color.Transparent;
            this.NET_DeviceID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_DeviceID.ImeMode = ImeMode.NoControl;
            this.NET_DeviceID.Location = new Point(10, 373);
            this.NET_DeviceID.Margin = new Padding(3, 0, 3, 25);
            this.NET_DeviceID.Name = "NET_DeviceID";
            this.NET_DeviceID.Size = new Size(219, 20);
            this.NET_DeviceID.TabIndex = 16;
            this.NET_DeviceID.Text = "Ağ Adaptörü Donanım Kimliği:";
            // 
            // NET_LocalConSpeed_V
            // 
            this.NET_LocalConSpeed_V.AutoSize = true;
            this.NET_LocalConSpeed_V.BackColor = Color.Transparent;
            this.NET_LocalConSpeed_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_LocalConSpeed_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_LocalConSpeed_V.ImeMode = ImeMode.NoControl;
            this.NET_LocalConSpeed_V.Location = new Point(382, 688);
            this.NET_LocalConSpeed_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_LocalConSpeed_V.Name = "NET_LocalConSpeed_V";
            this.NET_LocalConSpeed_V.Size = new Size(37, 20);
            this.NET_LocalConSpeed_V.TabIndex = 31;
            this.NET_LocalConSpeed_V.Text = "N/A";
            // 
            // NET_LocalConSpeed
            // 
            this.NET_LocalConSpeed.AutoSize = true;
            this.NET_LocalConSpeed.BackColor = Color.Transparent;
            this.NET_LocalConSpeed.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_LocalConSpeed.ImeMode = ImeMode.NoControl;
            this.NET_LocalConSpeed.Location = new Point(10, 688);
            this.NET_LocalConSpeed.Margin = new Padding(3, 0, 3, 25);
            this.NET_LocalConSpeed.Name = "NET_LocalConSpeed";
            this.NET_LocalConSpeed.Size = new Size(147, 20);
            this.NET_LocalConSpeed.TabIndex = 30;
            this.NET_LocalConSpeed.Text = "Bağlantı Hızı (Yerel):";
            // 
            // NET_Dhcp_server_V
            // 
            this.NET_Dhcp_server_V.AutoSize = true;
            this.NET_Dhcp_server_V.BackColor = Color.Transparent;
            this.NET_Dhcp_server_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_Dhcp_server_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_Dhcp_server_V.ImeMode = ImeMode.NoControl;
            this.NET_Dhcp_server_V.Location = new Point(382, 553);
            this.NET_Dhcp_server_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_Dhcp_server_V.Name = "NET_Dhcp_server_V";
            this.NET_Dhcp_server_V.Size = new Size(37, 20);
            this.NET_Dhcp_server_V.TabIndex = 25;
            this.NET_Dhcp_server_V.Text = "N/A";
            // 
            // NET_Dhcp_server
            // 
            this.NET_Dhcp_server.AutoSize = true;
            this.NET_Dhcp_server.BackColor = Color.Transparent;
            this.NET_Dhcp_server.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_Dhcp_server.ImeMode = ImeMode.NoControl;
            this.NET_Dhcp_server.Location = new Point(10, 553);
            this.NET_Dhcp_server.Margin = new Padding(3, 0, 3, 25);
            this.NET_Dhcp_server.Name = "NET_Dhcp_server";
            this.NET_Dhcp_server.Size = new Size(123, 20);
            this.NET_Dhcp_server.TabIndex = 24;
            this.NET_Dhcp_server.Text = "DHCP Sunucusu:";
            // 
            // NET_Dhcp_status_V
            // 
            this.NET_Dhcp_status_V.AutoSize = true;
            this.NET_Dhcp_status_V.BackColor = Color.Transparent;
            this.NET_Dhcp_status_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_Dhcp_status_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_Dhcp_status_V.ImeMode = ImeMode.NoControl;
            this.NET_Dhcp_status_V.Location = new Point(382, 508);
            this.NET_Dhcp_status_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_Dhcp_status_V.Name = "NET_Dhcp_status_V";
            this.NET_Dhcp_status_V.Size = new Size(37, 20);
            this.NET_Dhcp_status_V.TabIndex = 23;
            this.NET_Dhcp_status_V.Text = "N/A";
            // 
            // NET_Dhcp_status
            // 
            this.NET_Dhcp_status.AutoSize = true;
            this.NET_Dhcp_status.BackColor = Color.Transparent;
            this.NET_Dhcp_status.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_Dhcp_status.ImeMode = ImeMode.NoControl;
            this.NET_Dhcp_status.Location = new Point(10, 508);
            this.NET_Dhcp_status.Margin = new Padding(3, 0, 3, 25);
            this.NET_Dhcp_status.Name = "NET_Dhcp_status";
            this.NET_Dhcp_status.Size = new Size(114, 20);
            this.NET_Dhcp_status.TabIndex = 22;
            this.NET_Dhcp_status.Text = "DHCP Durumu:";
            // 
            // NET_ServiceName_V
            // 
            this.NET_ServiceName_V.AutoSize = true;
            this.NET_ServiceName_V.BackColor = Color.Transparent;
            this.NET_ServiceName_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_ServiceName_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_ServiceName_V.ImeMode = ImeMode.NoControl;
            this.NET_ServiceName_V.Location = new Point(382, 238);
            this.NET_ServiceName_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_ServiceName_V.Name = "NET_ServiceName_V";
            this.NET_ServiceName_V.Size = new Size(37, 20);
            this.NET_ServiceName_V.TabIndex = 11;
            this.NET_ServiceName_V.Text = "N/A";
            // 
            // NET_ServiceName
            // 
            this.NET_ServiceName.AutoSize = true;
            this.NET_ServiceName.BackColor = Color.Transparent;
            this.NET_ServiceName.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_ServiceName.ImeMode = ImeMode.NoControl;
            this.NET_ServiceName.Location = new Point(10, 238);
            this.NET_ServiceName.Margin = new Padding(3, 0, 3, 25);
            this.NET_ServiceName.Name = "NET_ServiceName";
            this.NET_ServiceName.Size = new Size(81, 20);
            this.NET_ServiceName.TabIndex = 10;
            this.NET_ServiceName.Text = "Servis Adı:";
            // 
            // NET_ConnectionType_V
            // 
            this.NET_ConnectionType_V.AutoSize = true;
            this.NET_ConnectionType_V.BackColor = Color.Transparent;
            this.NET_ConnectionType_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_ConnectionType_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_ConnectionType_V.ImeMode = ImeMode.NoControl;
            this.NET_ConnectionType_V.Location = new Point(382, 463);
            this.NET_ConnectionType_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_ConnectionType_V.Name = "NET_ConnectionType_V";
            this.NET_ConnectionType_V.Size = new Size(37, 20);
            this.NET_ConnectionType_V.TabIndex = 21;
            this.NET_ConnectionType_V.Text = "N/A";
            // 
            // NET_Selector
            // 
            this.NET_Selector.AutoSize = true;
            this.NET_Selector.BackColor = Color.Transparent;
            this.NET_Selector.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_Selector.ImeMode = ImeMode.NoControl;
            this.NET_Selector.Location = new Point(10, 13);
            this.NET_Selector.Margin = new Padding(3, 0, 3, 25);
            this.NET_Selector.Name = "NET_Selector";
            this.NET_Selector.Size = new Size(99, 20);
            this.NET_Selector.TabIndex = 0;
            this.NET_Selector.Text = "Ağ Sürücüsü:";
            // 
            // NET_ConnectionType
            // 
            this.NET_ConnectionType.AutoSize = true;
            this.NET_ConnectionType.BackColor = Color.Transparent;
            this.NET_ConnectionType.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_ConnectionType.ImeMode = ImeMode.NoControl;
            this.NET_ConnectionType.Location = new Point(10, 463);
            this.NET_ConnectionType.Margin = new Padding(3, 0, 3, 25);
            this.NET_ConnectionType.Name = "NET_ConnectionType";
            this.NET_ConnectionType.Size = new Size(98, 20);
            this.NET_ConnectionType.TabIndex = 20;
            this.NET_ConnectionType.Text = "Bağlantı Tipi:";
            // 
            // NET_Guid_V
            // 
            this.NET_Guid_V.AutoSize = true;
            this.NET_Guid_V.BackColor = Color.Transparent;
            this.NET_Guid_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_Guid_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_Guid_V.ImeMode = ImeMode.NoControl;
            this.NET_Guid_V.Location = new Point(382, 418);
            this.NET_Guid_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_Guid_V.Name = "NET_Guid_V";
            this.NET_Guid_V.Size = new Size(37, 20);
            this.NET_Guid_V.TabIndex = 19;
            this.NET_Guid_V.Text = "N/A";
            // 
            // NET_NetMan
            // 
            this.NET_NetMan.AutoSize = true;
            this.NET_NetMan.BackColor = Color.Transparent;
            this.NET_NetMan.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_NetMan.ImeMode = ImeMode.NoControl;
            this.NET_NetMan.Location = new Point(10, 103);
            this.NET_NetMan.Margin = new Padding(3, 0, 3, 25);
            this.NET_NetMan.Name = "NET_NetMan";
            this.NET_NetMan.Size = new Size(125, 20);
            this.NET_NetMan.TabIndex = 4;
            this.NET_NetMan.Text = "Sürücü Sağlayıcı:";
            // 
            // NET_Guid
            // 
            this.NET_Guid.AutoSize = true;
            this.NET_Guid.BackColor = Color.Transparent;
            this.NET_Guid.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_Guid.ImeMode = ImeMode.NoControl;
            this.NET_Guid.Location = new Point(10, 418);
            this.NET_Guid.Margin = new Padding(3, 0, 3, 25);
            this.NET_Guid.Name = "NET_Guid";
            this.NET_Guid.Size = new Size(49, 20);
            this.NET_Guid.TabIndex = 18;
            this.NET_Guid.Text = "GUID:";
            // 
            // NET_NetMan_V
            // 
            this.NET_NetMan_V.AutoSize = true;
            this.NET_NetMan_V.BackColor = Color.Transparent;
            this.NET_NetMan_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_NetMan_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_NetMan_V.ImeMode = ImeMode.NoControl;
            this.NET_NetMan_V.Location = new Point(382, 103);
            this.NET_NetMan_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_NetMan_V.Name = "NET_NetMan_V";
            this.NET_NetMan_V.Size = new Size(37, 20);
            this.NET_NetMan_V.TabIndex = 5;
            this.NET_NetMan_V.Text = "N/A";
            // 
            // NET_AdapterType_V
            // 
            this.NET_AdapterType_V.AutoSize = true;
            this.NET_AdapterType_V.BackColor = Color.Transparent;
            this.NET_AdapterType_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_AdapterType_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_AdapterType_V.ImeMode = ImeMode.NoControl;
            this.NET_AdapterType_V.Location = new Point(382, 283);
            this.NET_AdapterType_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_AdapterType_V.Name = "NET_AdapterType_V";
            this.NET_AdapterType_V.Size = new Size(37, 20);
            this.NET_AdapterType_V.TabIndex = 13;
            this.NET_AdapterType_V.Text = "N/A";
            // 
            // NET_AdapterType
            // 
            this.NET_AdapterType.AutoSize = true;
            this.NET_AdapterType.BackColor = Color.Transparent;
            this.NET_AdapterType.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_AdapterType.ImeMode = ImeMode.NoControl;
            this.NET_AdapterType.Location = new Point(10, 283);
            this.NET_AdapterType.Margin = new Padding(3, 0, 3, 25);
            this.NET_AdapterType.Name = "NET_AdapterType";
            this.NET_AdapterType.Size = new Size(130, 20);
            this.NET_AdapterType.TabIndex = 12;
            this.NET_AdapterType.Text = "Ağ Adaptörü Tipi:";
            // 
            // NET_MacAdress
            // 
            this.NET_MacAdress.AutoSize = true;
            this.NET_MacAdress.BackColor = Color.Transparent;
            this.NET_MacAdress.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_MacAdress.ImeMode = ImeMode.NoControl;
            this.NET_MacAdress.Location = new Point(10, 58);
            this.NET_MacAdress.Margin = new Padding(3, 0, 3, 25);
            this.NET_MacAdress.Name = "NET_MacAdress";
            this.NET_MacAdress.Size = new Size(93, 20);
            this.NET_MacAdress.TabIndex = 2;
            this.NET_MacAdress.Text = "MAC Adresi:";
            // 
            // NET_MacAdress_V
            // 
            this.NET_MacAdress_V.AutoSize = true;
            this.NET_MacAdress_V.BackColor = Color.Transparent;
            this.NET_MacAdress_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_MacAdress_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_MacAdress_V.ImeMode = ImeMode.NoControl;
            this.NET_MacAdress_V.Location = new Point(382, 58);
            this.NET_MacAdress_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_MacAdress_V.Name = "NET_MacAdress_V";
            this.NET_MacAdress_V.Size = new Size(37, 20);
            this.NET_MacAdress_V.TabIndex = 3;
            this.NET_MacAdress_V.Text = "N/A";
            // 
            // network_panel_2
            // 
            this.network_panel_2.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.network_panel_2.Controls.Add(this.network_gateway_flp);
            this.network_panel_2.Controls.Add(this.NET_LT_LocalIP);
            this.network_panel_2.Controls.Add(this.NET_LT_LocalIP_V);
            this.network_panel_2.Controls.Add(this.NET_LT_GatewayIP_V);
            this.network_panel_2.Controls.Add(this.NET_LT_BandWidth);
            this.network_panel_2.Controls.Add(this.NET_LT_BandWidth_V);
            this.network_panel_2.Controls.Add(this.NET_LT_TLP);
            this.network_panel_2.Controls.Add(this.NET_LT_Device);
            this.network_panel_2.Controls.Add(this.NET_LT_Device_V);
            this.network_panel_2.Dock = DockStyle.Top;
            this.network_panel_2.Location = new Point(4, 4);
            this.network_panel_2.Margin = new Padding(2, 1, 2, 1);
            this.network_panel_2.Name = "network_panel_2";
            this.network_panel_2.Padding = new Padding(13, 5, 13, 12);
            this.network_panel_2.Size = new Size(784, 230);
            this.network_panel_2.TabIndex = 0;
            // 
            // network_gateway_flp
            // 
            this.network_gateway_flp.Controls.Add(this.NET_LT_GatewayIP);
            this.network_gateway_flp.Controls.Add(this.NET_RotateGateway);
            this.network_gateway_flp.Location = new Point(10, 148);
            this.network_gateway_flp.Name = "network_gateway_flp";
            this.network_gateway_flp.Size = new Size(360, 20);
            this.network_gateway_flp.TabIndex = 6;
            // 
            // NET_LT_GatewayIP
            // 
            this.NET_LT_GatewayIP.AutoSize = true;
            this.NET_LT_GatewayIP.BackColor = Color.Transparent;
            this.NET_LT_GatewayIP.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_LT_GatewayIP.ImeMode = ImeMode.NoControl;
            this.NET_LT_GatewayIP.Location = new Point(0, 0);
            this.NET_LT_GatewayIP.Margin = new Padding(0);
            this.NET_LT_GatewayIP.Name = "NET_LT_GatewayIP";
            this.NET_LT_GatewayIP.Size = new Size(142, 20);
            this.NET_LT_GatewayIP.TabIndex = 0;
            this.NET_LT_GatewayIP.Text = "Ağ Geçidi IP Adresi:";
            // 
            // NET_RotateGateway
            // 
            this.NET_RotateGateway.BackColor = Color.Transparent;
            this.NET_RotateGateway.BackgroundImageLayout = ImageLayout.Zoom;
            this.NET_RotateGateway.Cursor = Cursors.Hand;
            this.NET_RotateGateway.ImeMode = ImeMode.NoControl;
            this.NET_RotateGateway.Location = new Point(145, 0);
            this.NET_RotateGateway.Margin = new Padding(3, 0, 3, 0);
            this.NET_RotateGateway.Name = "NET_RotateGateway";
            this.NET_RotateGateway.Size = new Size(20, 20);
            this.NET_RotateGateway.SizeMode = PictureBoxSizeMode.Zoom;
            this.NET_RotateGateway.TabIndex = 77;
            this.NET_RotateGateway.TabStop = false;
            this.NET_RotateGateway.Visible = false;
            this.NET_RotateGateway.Click += new EventHandler(this.NET_RotateGateway_Click);
            // 
            // NET_LT_LocalIP
            // 
            this.NET_LT_LocalIP.AutoSize = true;
            this.NET_LT_LocalIP.BackColor = Color.Transparent;
            this.NET_LT_LocalIP.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_LT_LocalIP.ImeMode = ImeMode.NoControl;
            this.NET_LT_LocalIP.Location = new Point(10, 103);
            this.NET_LT_LocalIP.Margin = new Padding(3, 0, 3, 25);
            this.NET_LT_LocalIP.Name = "NET_LT_LocalIP";
            this.NET_LT_LocalIP.Size = new Size(143, 20);
            this.NET_LT_LocalIP.TabIndex = 4;
            this.NET_LT_LocalIP.Text = "Bilgisayar IP Adresi:";
            // 
            // NET_LT_LocalIP_V
            // 
            this.NET_LT_LocalIP_V.AutoSize = true;
            this.NET_LT_LocalIP_V.BackColor = Color.Transparent;
            this.NET_LT_LocalIP_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_LT_LocalIP_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_LT_LocalIP_V.ImeMode = ImeMode.NoControl;
            this.NET_LT_LocalIP_V.Location = new Point(382, 103);
            this.NET_LT_LocalIP_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_LT_LocalIP_V.Name = "NET_LT_LocalIP_V";
            this.NET_LT_LocalIP_V.Size = new Size(37, 20);
            this.NET_LT_LocalIP_V.TabIndex = 5;
            this.NET_LT_LocalIP_V.Text = "N/A";
            // 
            // NET_LT_GatewayIP_V
            // 
            this.NET_LT_GatewayIP_V.AutoSize = true;
            this.NET_LT_GatewayIP_V.BackColor = Color.Transparent;
            this.NET_LT_GatewayIP_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_LT_GatewayIP_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_LT_GatewayIP_V.ImeMode = ImeMode.NoControl;
            this.NET_LT_GatewayIP_V.Location = new Point(382, 148);
            this.NET_LT_GatewayIP_V.Margin = new Padding(3, 0, 3, 10);
            this.NET_LT_GatewayIP_V.Name = "NET_LT_GatewayIP_V";
            this.NET_LT_GatewayIP_V.Size = new Size(37, 20);
            this.NET_LT_GatewayIP_V.TabIndex = 7;
            this.NET_LT_GatewayIP_V.Text = "N/A";
            // 
            // NET_LT_BandWidth
            // 
            this.NET_LT_BandWidth.AutoSize = true;
            this.NET_LT_BandWidth.BackColor = Color.Transparent;
            this.NET_LT_BandWidth.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_LT_BandWidth.ImeMode = ImeMode.NoControl;
            this.NET_LT_BandWidth.Location = new Point(10, 58);
            this.NET_LT_BandWidth.Margin = new Padding(3, 0, 3, 25);
            this.NET_LT_BandWidth.Name = "NET_LT_BandWidth";
            this.NET_LT_BandWidth.Size = new Size(178, 20);
            this.NET_LT_BandWidth.TabIndex = 2;
            this.NET_LT_BandWidth.Text = "Aktif Aygıt Bant Genişliğ:";
            // 
            // NET_LT_BandWidth_V
            // 
            this.NET_LT_BandWidth_V.AutoSize = true;
            this.NET_LT_BandWidth_V.BackColor = Color.Transparent;
            this.NET_LT_BandWidth_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_LT_BandWidth_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_LT_BandWidth_V.ImeMode = ImeMode.NoControl;
            this.NET_LT_BandWidth_V.Location = new Point(382, 58);
            this.NET_LT_BandWidth_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_LT_BandWidth_V.Name = "NET_LT_BandWidth_V";
            this.NET_LT_BandWidth_V.Size = new Size(37, 20);
            this.NET_LT_BandWidth_V.TabIndex = 3;
            this.NET_LT_BandWidth_V.Text = "N/A";
            // 
            // NET_LT_TLP
            // 
            this.NET_LT_TLP.ColumnCount = 2;
            this.NET_LT_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.NET_LT_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.NET_LT_TLP.Controls.Add(this.NET_LT_P2, 1, 0);
            this.NET_LT_TLP.Controls.Add(this.NET_LT_P1, 0, 0);
            this.NET_LT_TLP.Dock = DockStyle.Bottom;
            this.NET_LT_TLP.Location = new Point(13, 185);
            this.NET_LT_TLP.Margin = new Padding(14, 3, 14, 3);
            this.NET_LT_TLP.Name = "NET_LT_TLP";
            this.NET_LT_TLP.RowCount = 1;
            this.NET_LT_TLP.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.NET_LT_TLP.Size = new Size(758, 33);
            this.NET_LT_TLP.TabIndex = 0;
            // 
            // NET_LT_P2
            // 
            this.NET_LT_P2.BackColor = Color.Transparent;
            this.NET_LT_P2.BorderColor = Color.DodgerBlue;
            this.NET_LT_P2.BorderRadius = 4;
            this.NET_LT_P2.BorderSize = 0;
            this.NET_LT_P2.Controls.Add(this.NET_LT_UL2);
            this.NET_LT_P2.Controls.Add(this.NET_LT_UL1);
            this.NET_LT_P2.Dock = DockStyle.Fill;
            this.NET_LT_P2.Location = new Point(380, 3);
            this.NET_LT_P2.Margin = new Padding(1, 3, 1, 3);
            this.NET_LT_P2.Name = "NET_LT_P2";
            this.NET_LT_P2.Padding = new Padding(5);
            this.NET_LT_P2.Size = new Size(377, 27);
            this.NET_LT_P2.TabIndex = 1;
            // 
            // NET_LT_UL2
            // 
            this.NET_LT_UL2.AutoSize = true;
            this.NET_LT_UL2.BackColor = Color.Transparent;
            this.NET_LT_UL2.Dock = DockStyle.Left;
            this.NET_LT_UL2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.NET_LT_UL2.ForeColor = Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.NET_LT_UL2.ImeMode = ImeMode.NoControl;
            this.NET_LT_UL2.Location = new Point(84, 5);
            this.NET_LT_UL2.Margin = new Padding(3);
            this.NET_LT_UL2.Name = "NET_LT_UL2";
            this.NET_LT_UL2.Padding = new Padding(1, 0, 0, 0);
            this.NET_LT_UL2.Size = new Size(53, 17);
            this.NET_LT_UL2.TabIndex = 1;
            this.NET_LT_UL2.Text = "X Value";
            this.NET_LT_UL2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // NET_LT_UL1
            // 
            this.NET_LT_UL1.AutoSize = true;
            this.NET_LT_UL1.BackColor = Color.Transparent;
            this.NET_LT_UL1.Dock = DockStyle.Left;
            this.NET_LT_UL1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.NET_LT_UL1.ImeMode = ImeMode.NoControl;
            this.NET_LT_UL1.Location = new Point(5, 5);
            this.NET_LT_UL1.Margin = new Padding(3);
            this.NET_LT_UL1.Name = "NET_LT_UL1";
            this.NET_LT_UL1.Size = new Size(79, 17);
            this.NET_LT_UL1.TabIndex = 0;
            this.NET_LT_UL1.Text = "NET Upload";
            this.NET_LT_UL1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // NET_LT_P1
            // 
            this.NET_LT_P1.BackColor = Color.Transparent;
            this.NET_LT_P1.BorderColor = Color.DodgerBlue;
            this.NET_LT_P1.BorderRadius = 4;
            this.NET_LT_P1.BorderSize = 0;
            this.NET_LT_P1.Controls.Add(this.NET_LT_DL2);
            this.NET_LT_P1.Controls.Add(this.NET_LT_DL1);
            this.NET_LT_P1.Dock = DockStyle.Fill;
            this.NET_LT_P1.Location = new Point(1, 3);
            this.NET_LT_P1.Margin = new Padding(1, 3, 1, 3);
            this.NET_LT_P1.Name = "NET_LT_P1";
            this.NET_LT_P1.Padding = new Padding(5);
            this.NET_LT_P1.Size = new Size(377, 27);
            this.NET_LT_P1.TabIndex = 0;
            // 
            // NET_LT_DL2
            // 
            this.NET_LT_DL2.AutoSize = true;
            this.NET_LT_DL2.BackColor = Color.Transparent;
            this.NET_LT_DL2.Dock = DockStyle.Left;
            this.NET_LT_DL2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.NET_LT_DL2.ForeColor = Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.NET_LT_DL2.ImeMode = ImeMode.NoControl;
            this.NET_LT_DL2.Location = new Point(102, 5);
            this.NET_LT_DL2.Margin = new Padding(3);
            this.NET_LT_DL2.Name = "NET_LT_DL2";
            this.NET_LT_DL2.Padding = new Padding(1, 0, 0, 0);
            this.NET_LT_DL2.Size = new Size(53, 17);
            this.NET_LT_DL2.TabIndex = 1;
            this.NET_LT_DL2.Text = "X Value";
            this.NET_LT_DL2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // NET_LT_DL1
            // 
            this.NET_LT_DL1.AutoSize = true;
            this.NET_LT_DL1.BackColor = Color.Transparent;
            this.NET_LT_DL1.Dock = DockStyle.Left;
            this.NET_LT_DL1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.NET_LT_DL1.ImeMode = ImeMode.NoControl;
            this.NET_LT_DL1.Location = new Point(5, 5);
            this.NET_LT_DL1.Margin = new Padding(3);
            this.NET_LT_DL1.Name = "NET_LT_DL1";
            this.NET_LT_DL1.Size = new Size(97, 17);
            this.NET_LT_DL1.TabIndex = 0;
            this.NET_LT_DL1.Text = "NET Download";
            this.NET_LT_DL1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // NET_LT_Device
            // 
            this.NET_LT_Device.AutoSize = true;
            this.NET_LT_Device.BackColor = Color.Transparent;
            this.NET_LT_Device.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_LT_Device.ImeMode = ImeMode.NoControl;
            this.NET_LT_Device.Location = new Point(10, 13);
            this.NET_LT_Device.Margin = new Padding(3, 0, 3, 25);
            this.NET_LT_Device.Name = "NET_LT_Device";
            this.NET_LT_Device.Size = new Size(85, 20);
            this.NET_LT_Device.TabIndex = 0;
            this.NET_LT_Device.Text = "Aktif Aygıt:";
            // 
            // NET_LT_Device_V
            // 
            this.NET_LT_Device_V.AutoSize = true;
            this.NET_LT_Device_V.BackColor = Color.Transparent;
            this.NET_LT_Device_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_LT_Device_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_LT_Device_V.ImeMode = ImeMode.NoControl;
            this.NET_LT_Device_V.Location = new Point(382, 13);
            this.NET_LT_Device_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_LT_Device_V.Name = "NET_LT_Device_V";
            this.NET_LT_Device_V.Size = new Size(37, 20);
            this.NET_LT_Device_V.TabIndex = 1;
            this.NET_LT_Device_V.Text = "N/A";
            // 
            // network_panel_3
            // 
            this.network_panel_3.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.network_panel_3.Controls.Add(this.NET_P_ISP_V);
            this.network_panel_3.Controls.Add(this.NET_P_IP_Adress);
            this.network_panel_3.Controls.Add(this.NET_P_ISP);
            this.network_panel_3.Controls.Add(this.NET_P_IP_Adress_V);
            this.network_panel_3.Controls.Add(this.NET_ScrollTop);
            this.network_panel_3.Dock = DockStyle.Top;
            this.network_panel_3.Location = new Point(4, 1278);
            this.network_panel_3.Margin = new Padding(2, 1, 2, 1);
            this.network_panel_3.Name = "network_panel_3";
            this.network_panel_3.Size = new Size(784, 90);
            this.network_panel_3.TabIndex = 1;
            // 
            // NET_P_ISP_V
            // 
            this.NET_P_ISP_V.AutoSize = true;
            this.NET_P_ISP_V.BackColor = Color.Transparent;
            this.NET_P_ISP_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_P_ISP_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_P_ISP_V.ImeMode = ImeMode.NoControl;
            this.NET_P_ISP_V.Location = new Point(382, 58);
            this.NET_P_ISP_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_P_ISP_V.Name = "NET_P_ISP_V";
            this.NET_P_ISP_V.Size = new Size(37, 20);
            this.NET_P_ISP_V.TabIndex = 3;
            this.NET_P_ISP_V.Text = "N/A";
            // 
            // NET_P_IP_Adress
            // 
            this.NET_P_IP_Adress.AutoSize = true;
            this.NET_P_IP_Adress.BackColor = Color.Transparent;
            this.NET_P_IP_Adress.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_P_IP_Adress.ImeMode = ImeMode.NoControl;
            this.NET_P_IP_Adress.Location = new Point(10, 13);
            this.NET_P_IP_Adress.Margin = new Padding(3, 0, 3, 25);
            this.NET_P_IP_Adress.Name = "NET_P_IP_Adress";
            this.NET_P_IP_Adress.Size = new Size(98, 20);
            this.NET_P_IP_Adress.TabIndex = 0;
            this.NET_P_IP_Adress.Text = "Dış IP Adresi:";
            // 
            // NET_P_ISP
            // 
            this.NET_P_ISP.AutoSize = true;
            this.NET_P_ISP.BackColor = Color.Transparent;
            this.NET_P_ISP.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_P_ISP.ImeMode = ImeMode.NoControl;
            this.NET_P_ISP.Location = new Point(10, 58);
            this.NET_P_ISP.Margin = new Padding(3, 0, 3, 25);
            this.NET_P_ISP.Name = "NET_P_ISP";
            this.NET_P_ISP.Size = new Size(78, 20);
            this.NET_P_ISP.TabIndex = 2;
            this.NET_P_ISP.Text = "ISP Bilgisi:";
            // 
            // NET_P_IP_Adress_V
            // 
            this.NET_P_IP_Adress_V.AutoSize = true;
            this.NET_P_IP_Adress_V.BackColor = Color.Transparent;
            this.NET_P_IP_Adress_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NET_P_IP_Adress_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_P_IP_Adress_V.ImeMode = ImeMode.NoControl;
            this.NET_P_IP_Adress_V.Location = new Point(382, 13);
            this.NET_P_IP_Adress_V.Margin = new Padding(3, 0, 3, 25);
            this.NET_P_IP_Adress_V.Name = "NET_P_IP_Adress_V";
            this.NET_P_IP_Adress_V.Size = new Size(37, 20);
            this.NET_P_IP_Adress_V.TabIndex = 1;
            this.NET_P_IP_Adress_V.Text = "N/A";
            // 
            // NET_ScrollTop
            // 
            this.NET_ScrollTop.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.NET_ScrollTop.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_ScrollTop.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NET_ScrollTop.BorderColor = Color.DodgerBlue;
            this.NET_ScrollTop.BorderRadius = 10;
            this.NET_ScrollTop.BorderSize = 0;
            this.NET_ScrollTop.Cursor = Cursors.Hand;
            this.NET_ScrollTop.FlatAppearance.BorderSize = 0;
            this.NET_ScrollTop.FlatStyle = FlatStyle.Flat;
            this.NET_ScrollTop.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.NET_ScrollTop.ForeColor = Color.White;
            this.NET_ScrollTop.ImageAlign = ContentAlignment.MiddleLeft;
            this.NET_ScrollTop.Location = new Point(754, 43);
            this.NET_ScrollTop.Name = "NET_ScrollTop";
            this.NET_ScrollTop.Padding = new Padding(5, 0, 5, 0);
            this.NET_ScrollTop.Size = new Size(34, 34);
            this.NET_ScrollTop.TabIndex = 4;
            this.NET_ScrollTop.TextColor = Color.White;
            this.NET_ScrollTop.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.NET_ScrollTop.UseVisualStyleBackColor = false;
            // 
            // USB
            // 
            this.USB.AutoScroll = true;
            this.USB.Controls.Add(this.USB_TLP);
            this.USB.Location = new Point(4, 5);
            this.USB.Name = "USB";
            this.USB.Size = new Size(809, 550);
            this.USB.TabIndex = 13;
            this.USB.Text = "USB";
            this.USB.UseVisualStyleBackColor = true;
            // 
            // USB_TLP
            // 
            this.USB_TLP.AutoSize = true;
            this.USB_TLP.ColumnCount = 1;
            this.USB_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.USB_TLP.Controls.Add(this.usb_panel_2, 0, 1);
            this.USB_TLP.Controls.Add(this.usb_panel_1, 0, 0);
            this.USB_TLP.Dock = DockStyle.Top;
            this.USB_TLP.Location = new Point(0, 0);
            this.USB_TLP.Name = "USB_TLP";
            this.USB_TLP.Padding = new Padding(2, 3, 2, 3);
            this.USB_TLP.RowCount = 2;
            this.USB_TLP.RowStyles.Add(new RowStyle());
            this.USB_TLP.RowStyles.Add(new RowStyle());
            this.USB_TLP.Size = new Size(792, 697);
            this.USB_TLP.TabIndex = 0;
            // 
            // usb_panel_2
            // 
            this.usb_panel_2.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.usb_panel_2.Controls.Add(this.USB_DeviceGUID);
            this.usb_panel_2.Controls.Add(this.USB_DeviceGUID_V);
            this.usb_panel_2.Controls.Add(this.USB_HardwareID);
            this.usb_panel_2.Controls.Add(this.USB_HardwareID_V);
            this.usb_panel_2.Controls.Add(this.USB_DeviceID);
            this.usb_panel_2.Controls.Add(this.USB_DeviceID_V);
            this.usb_panel_2.Controls.Add(this.USB_InfFile);
            this.usb_panel_2.Controls.Add(this.USB_InfFile_V);
            this.usb_panel_2.Controls.Add(this.USB_DeviceSelector_List);
            this.usb_panel_2.Controls.Add(this.USB_DriverDate);
            this.usb_panel_2.Controls.Add(this.USB_DriverDate_V);
            this.usb_panel_2.Controls.Add(this.USB_DriverVersion);
            this.usb_panel_2.Controls.Add(this.USB_DriverVersion_V);
            this.usb_panel_2.Controls.Add(this.USB_DeviceMan);
            this.usb_panel_2.Controls.Add(this.USB_DeviceMan_V);
            this.usb_panel_2.Controls.Add(this.USB_DeviceName);
            this.usb_panel_2.Controls.Add(this.USB_DeviceName_V);
            this.usb_panel_2.Controls.Add(this.USB_DeviceSelector);
            this.usb_panel_2.Dock = DockStyle.Top;
            this.usb_panel_2.Location = new Point(4, 283);
            this.usb_panel_2.Margin = new Padding(2, 1, 2, 1);
            this.usb_panel_2.Name = "usb_panel_2";
            this.usb_panel_2.Size = new Size(784, 410);
            this.usb_panel_2.TabIndex = 1;
            // 
            // USB_DeviceGUID
            // 
            this.USB_DeviceGUID.AutoSize = true;
            this.USB_DeviceGUID.BackColor = Color.Transparent;
            this.USB_DeviceGUID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_DeviceGUID.ImeMode = ImeMode.NoControl;
            this.USB_DeviceGUID.Location = new Point(10, 373);
            this.USB_DeviceGUID.Margin = new Padding(3, 0, 3, 25);
            this.USB_DeviceGUID.Name = "USB_DeviceGUID";
            this.USB_DeviceGUID.Size = new Size(159, 20);
            this.USB_DeviceGUID.TabIndex = 16;
            this.USB_DeviceGUID.Text = "USB Donanım Kimliği:";
            // 
            // USB_DeviceGUID_V
            // 
            this.USB_DeviceGUID_V.AutoSize = true;
            this.USB_DeviceGUID_V.BackColor = Color.Transparent;
            this.USB_DeviceGUID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_DeviceGUID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.USB_DeviceGUID_V.ImeMode = ImeMode.NoControl;
            this.USB_DeviceGUID_V.Location = new Point(382, 373);
            this.USB_DeviceGUID_V.Margin = new Padding(3, 0, 3, 25);
            this.USB_DeviceGUID_V.Name = "USB_DeviceGUID_V";
            this.USB_DeviceGUID_V.Size = new Size(37, 20);
            this.USB_DeviceGUID_V.TabIndex = 17;
            this.USB_DeviceGUID_V.Text = "N/A";
            // 
            // USB_HardwareID
            // 
            this.USB_HardwareID.AutoSize = true;
            this.USB_HardwareID.BackColor = Color.Transparent;
            this.USB_HardwareID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_HardwareID.ImeMode = ImeMode.NoControl;
            this.USB_HardwareID.Location = new Point(10, 328);
            this.USB_HardwareID.Margin = new Padding(3, 0, 3, 25);
            this.USB_HardwareID.Name = "USB_HardwareID";
            this.USB_HardwareID.Size = new Size(159, 20);
            this.USB_HardwareID.TabIndex = 14;
            this.USB_HardwareID.Text = "USB Donanım Kimliği:";
            // 
            // USB_HardwareID_V
            // 
            this.USB_HardwareID_V.AutoSize = true;
            this.USB_HardwareID_V.BackColor = Color.Transparent;
            this.USB_HardwareID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_HardwareID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.USB_HardwareID_V.ImeMode = ImeMode.NoControl;
            this.USB_HardwareID_V.Location = new Point(382, 328);
            this.USB_HardwareID_V.Margin = new Padding(3, 0, 3, 25);
            this.USB_HardwareID_V.Name = "USB_HardwareID_V";
            this.USB_HardwareID_V.Size = new Size(37, 20);
            this.USB_HardwareID_V.TabIndex = 15;
            this.USB_HardwareID_V.Text = "N/A";
            // 
            // USB_DeviceID
            // 
            this.USB_DeviceID.AutoSize = true;
            this.USB_DeviceID.BackColor = Color.Transparent;
            this.USB_DeviceID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_DeviceID.ImeMode = ImeMode.NoControl;
            this.USB_DeviceID.Location = new Point(10, 283);
            this.USB_DeviceID.Margin = new Padding(3, 0, 3, 25);
            this.USB_DeviceID.Name = "USB_DeviceID";
            this.USB_DeviceID.Size = new Size(132, 20);
            this.USB_DeviceID.TabIndex = 12;
            this.USB_DeviceID.Text = "USB Aygıt Kimliği:";
            // 
            // USB_DeviceID_V
            // 
            this.USB_DeviceID_V.AutoSize = true;
            this.USB_DeviceID_V.BackColor = Color.Transparent;
            this.USB_DeviceID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_DeviceID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.USB_DeviceID_V.ImeMode = ImeMode.NoControl;
            this.USB_DeviceID_V.Location = new Point(382, 283);
            this.USB_DeviceID_V.Margin = new Padding(3, 0, 3, 25);
            this.USB_DeviceID_V.Name = "USB_DeviceID_V";
            this.USB_DeviceID_V.Size = new Size(37, 20);
            this.USB_DeviceID_V.TabIndex = 13;
            this.USB_DeviceID_V.Text = "N/A";
            // 
            // USB_InfFile
            // 
            this.USB_InfFile.AutoSize = true;
            this.USB_InfFile.BackColor = Color.Transparent;
            this.USB_InfFile.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_InfFile.ImeMode = ImeMode.NoControl;
            this.USB_InfFile.Location = new Point(10, 238);
            this.USB_InfFile.Margin = new Padding(3, 0, 3, 25);
            this.USB_InfFile.Name = "USB_InfFile";
            this.USB_InfFile.Size = new Size(169, 20);
            this.USB_InfFile.TabIndex = 10;
            this.USB_InfFile.Text = "USB Aygıtı INF Dosyası:";
            // 
            // USB_InfFile_V
            // 
            this.USB_InfFile_V.AutoSize = true;
            this.USB_InfFile_V.BackColor = Color.Transparent;
            this.USB_InfFile_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_InfFile_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.USB_InfFile_V.ImeMode = ImeMode.NoControl;
            this.USB_InfFile_V.Location = new Point(382, 238);
            this.USB_InfFile_V.Margin = new Padding(3, 0, 3, 25);
            this.USB_InfFile_V.Name = "USB_InfFile_V";
            this.USB_InfFile_V.Size = new Size(37, 20);
            this.USB_InfFile_V.TabIndex = 11;
            this.USB_InfFile_V.Text = "N/A";
            // 
            // USB_DeviceSelector_List
            // 
            this.USB_DeviceSelector_List.Cursor = Cursors.Hand;
            this.USB_DeviceSelector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.USB_DeviceSelector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.USB_DeviceSelector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_DeviceSelector_List.FormattingEnabled = true;
            this.USB_DeviceSelector_List.ItemHeight = 27;
            this.USB_DeviceSelector_List.Location = new Point(386, 7);
            this.USB_DeviceSelector_List.Margin = new Padding(3, 3, 3, 25);
            this.USB_DeviceSelector_List.Name = "USB_DeviceSelector_List";
            this.USB_DeviceSelector_List.Size = new Size(300, 33);
            this.USB_DeviceSelector_List.TabIndex = 1;
            this.USB_DeviceSelector_List.SelectedIndexChanged += new EventHandler(this.USB_DeviceSelector_List_SelectedIndexChanged);
            // 
            // USB_DriverDate
            // 
            this.USB_DriverDate.AutoSize = true;
            this.USB_DriverDate.BackColor = Color.Transparent;
            this.USB_DriverDate.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_DriverDate.ImeMode = ImeMode.NoControl;
            this.USB_DriverDate.Location = new Point(10, 193);
            this.USB_DriverDate.Margin = new Padding(3, 0, 3, 25);
            this.USB_DriverDate.Name = "USB_DriverDate";
            this.USB_DriverDate.Size = new Size(135, 20);
            this.USB_DriverDate.TabIndex = 8;
            this.USB_DriverDate.Text = "USB Sürücü Tarihi:";
            // 
            // USB_DriverDate_V
            // 
            this.USB_DriverDate_V.AutoSize = true;
            this.USB_DriverDate_V.BackColor = Color.Transparent;
            this.USB_DriverDate_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_DriverDate_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.USB_DriverDate_V.ImeMode = ImeMode.NoControl;
            this.USB_DriverDate_V.Location = new Point(382, 193);
            this.USB_DriverDate_V.Margin = new Padding(3, 0, 3, 25);
            this.USB_DriverDate_V.Name = "USB_DriverDate_V";
            this.USB_DriverDate_V.Size = new Size(37, 20);
            this.USB_DriverDate_V.TabIndex = 9;
            this.USB_DriverDate_V.Text = "N/A";
            // 
            // USB_DriverVersion
            // 
            this.USB_DriverVersion.AutoSize = true;
            this.USB_DriverVersion.BackColor = Color.Transparent;
            this.USB_DriverVersion.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_DriverVersion.ImeMode = ImeMode.NoControl;
            this.USB_DriverVersion.Location = new Point(10, 148);
            this.USB_DriverVersion.Margin = new Padding(3, 0, 3, 25);
            this.USB_DriverVersion.Name = "USB_DriverVersion";
            this.USB_DriverVersion.Size = new Size(151, 20);
            this.USB_DriverVersion.TabIndex = 6;
            this.USB_DriverVersion.Text = "USB Sürücü Sürümü:";
            // 
            // USB_DriverVersion_V
            // 
            this.USB_DriverVersion_V.AutoSize = true;
            this.USB_DriverVersion_V.BackColor = Color.Transparent;
            this.USB_DriverVersion_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_DriverVersion_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.USB_DriverVersion_V.ImeMode = ImeMode.NoControl;
            this.USB_DriverVersion_V.Location = new Point(382, 148);
            this.USB_DriverVersion_V.Margin = new Padding(3, 0, 3, 25);
            this.USB_DriverVersion_V.Name = "USB_DriverVersion_V";
            this.USB_DriverVersion_V.Size = new Size(37, 20);
            this.USB_DriverVersion_V.TabIndex = 7;
            this.USB_DriverVersion_V.Text = "N/A";
            // 
            // USB_DeviceMan
            // 
            this.USB_DeviceMan.AutoSize = true;
            this.USB_DeviceMan.BackColor = Color.Transparent;
            this.USB_DeviceMan.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_DeviceMan.ImeMode = ImeMode.NoControl;
            this.USB_DeviceMan.Location = new Point(10, 103);
            this.USB_DeviceMan.Margin = new Padding(3, 0, 3, 25);
            this.USB_DeviceMan.Name = "USB_DeviceMan";
            this.USB_DeviceMan.Size = new Size(151, 20);
            this.USB_DeviceMan.TabIndex = 4;
            this.USB_DeviceMan.Text = "USB Aygıtı Yayımcısı:";
            // 
            // USB_DeviceMan_V
            // 
            this.USB_DeviceMan_V.AutoSize = true;
            this.USB_DeviceMan_V.BackColor = Color.Transparent;
            this.USB_DeviceMan_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_DeviceMan_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.USB_DeviceMan_V.ImeMode = ImeMode.NoControl;
            this.USB_DeviceMan_V.Location = new Point(382, 103);
            this.USB_DeviceMan_V.Margin = new Padding(3, 0, 3, 25);
            this.USB_DeviceMan_V.Name = "USB_DeviceMan_V";
            this.USB_DeviceMan_V.Size = new Size(37, 20);
            this.USB_DeviceMan_V.TabIndex = 5;
            this.USB_DeviceMan_V.Text = "N/A";
            // 
            // USB_DeviceName
            // 
            this.USB_DeviceName.AutoSize = true;
            this.USB_DeviceName.BackColor = Color.Transparent;
            this.USB_DeviceName.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_DeviceName.ImeMode = ImeMode.NoControl;
            this.USB_DeviceName.Location = new Point(10, 58);
            this.USB_DeviceName.Margin = new Padding(3, 0, 3, 25);
            this.USB_DeviceName.Name = "USB_DeviceName";
            this.USB_DeviceName.Size = new Size(112, 20);
            this.USB_DeviceName.TabIndex = 2;
            this.USB_DeviceName.Text = "USB Aygıtı Adı:";
            // 
            // USB_DeviceName_V
            // 
            this.USB_DeviceName_V.AutoSize = true;
            this.USB_DeviceName_V.BackColor = Color.Transparent;
            this.USB_DeviceName_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_DeviceName_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.USB_DeviceName_V.ImeMode = ImeMode.NoControl;
            this.USB_DeviceName_V.Location = new Point(382, 58);
            this.USB_DeviceName_V.Margin = new Padding(3, 0, 3, 25);
            this.USB_DeviceName_V.Name = "USB_DeviceName_V";
            this.USB_DeviceName_V.Size = new Size(37, 20);
            this.USB_DeviceName_V.TabIndex = 3;
            this.USB_DeviceName_V.Text = "N/A";
            // 
            // USB_DeviceSelector
            // 
            this.USB_DeviceSelector.AutoSize = true;
            this.USB_DeviceSelector.BackColor = Color.Transparent;
            this.USB_DeviceSelector.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_DeviceSelector.ImeMode = ImeMode.NoControl;
            this.USB_DeviceSelector.Location = new Point(10, 13);
            this.USB_DeviceSelector.Margin = new Padding(3, 0, 3, 25);
            this.USB_DeviceSelector.Name = "USB_DeviceSelector";
            this.USB_DeviceSelector.Size = new Size(85, 20);
            this.USB_DeviceSelector.TabIndex = 0;
            this.USB_DeviceSelector.Text = "USB Aygıtı:";
            // 
            // usb_panel_1
            // 
            this.usb_panel_1.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.usb_panel_1.Controls.Add(this.USB_Selector_List);
            this.usb_panel_1.Controls.Add(this.USB_ConMan);
            this.usb_panel_1.Controls.Add(this.USB_ConMan_V);
            this.usb_panel_1.Controls.Add(this.USB_ConDeviceStatus);
            this.usb_panel_1.Controls.Add(this.USB_ConDeviceStatus_V);
            this.usb_panel_1.Controls.Add(this.USB_ConPNPDeviceID);
            this.usb_panel_1.Controls.Add(this.USB_ConPNPDeviceID_V);
            this.usb_panel_1.Controls.Add(this.USB_ConDeviceID);
            this.usb_panel_1.Controls.Add(this.USB_ConDeviceID_V);
            this.usb_panel_1.Controls.Add(this.USB_ConName);
            this.usb_panel_1.Controls.Add(this.USB_ConName_V);
            this.usb_panel_1.Controls.Add(this.USB_Selector);
            this.usb_panel_1.Dock = DockStyle.Top;
            this.usb_panel_1.Location = new Point(4, 4);
            this.usb_panel_1.Margin = new Padding(2, 1, 2, 1);
            this.usb_panel_1.Name = "usb_panel_1";
            this.usb_panel_1.Size = new Size(784, 277);
            this.usb_panel_1.TabIndex = 0;
            // 
            // USB_Selector_List
            // 
            this.USB_Selector_List.Cursor = Cursors.Hand;
            this.USB_Selector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.USB_Selector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.USB_Selector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_Selector_List.FormattingEnabled = true;
            this.USB_Selector_List.ItemHeight = 27;
            this.USB_Selector_List.Location = new Point(386, 7);
            this.USB_Selector_List.Margin = new Padding(3, 3, 3, 25);
            this.USB_Selector_List.Name = "USB_Selector_List";
            this.USB_Selector_List.Size = new Size(400, 33);
            this.USB_Selector_List.TabIndex = 1;
            this.USB_Selector_List.SelectedIndexChanged += new EventHandler(this.USB_Selector_List_SelectedIndexChanged);
            // 
            // USB_ConMan
            // 
            this.USB_ConMan.AutoSize = true;
            this.USB_ConMan.BackColor = Color.Transparent;
            this.USB_ConMan.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_ConMan.ImeMode = ImeMode.NoControl;
            this.USB_ConMan.Location = new Point(10, 103);
            this.USB_ConMan.Margin = new Padding(3, 0, 3, 25);
            this.USB_ConMan.Name = "USB_ConMan";
            this.USB_ConMan.Size = new Size(146, 20);
            this.USB_ConMan.TabIndex = 4;
            this.USB_ConMan.Text = "USB Aygıtı Durumu:";
            // 
            // USB_ConMan_V
            // 
            this.USB_ConMan_V.AutoSize = true;
            this.USB_ConMan_V.BackColor = Color.Transparent;
            this.USB_ConMan_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_ConMan_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.USB_ConMan_V.ImeMode = ImeMode.NoControl;
            this.USB_ConMan_V.Location = new Point(382, 103);
            this.USB_ConMan_V.Margin = new Padding(3, 0, 3, 25);
            this.USB_ConMan_V.Name = "USB_ConMan_V";
            this.USB_ConMan_V.Size = new Size(37, 20);
            this.USB_ConMan_V.TabIndex = 5;
            this.USB_ConMan_V.Text = "N/A";
            // 
            // USB_ConDeviceStatus
            // 
            this.USB_ConDeviceStatus.AutoSize = true;
            this.USB_ConDeviceStatus.BackColor = Color.Transparent;
            this.USB_ConDeviceStatus.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_ConDeviceStatus.ImeMode = ImeMode.NoControl;
            this.USB_ConDeviceStatus.Location = new Point(10, 238);
            this.USB_ConDeviceStatus.Margin = new Padding(3, 0, 3, 25);
            this.USB_ConDeviceStatus.Name = "USB_ConDeviceStatus";
            this.USB_ConDeviceStatus.Size = new Size(146, 20);
            this.USB_ConDeviceStatus.TabIndex = 10;
            this.USB_ConDeviceStatus.Text = "USB Aygıtı Durumu:";
            // 
            // USB_ConDeviceStatus_V
            // 
            this.USB_ConDeviceStatus_V.AutoSize = true;
            this.USB_ConDeviceStatus_V.BackColor = Color.Transparent;
            this.USB_ConDeviceStatus_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_ConDeviceStatus_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.USB_ConDeviceStatus_V.ImeMode = ImeMode.NoControl;
            this.USB_ConDeviceStatus_V.Location = new Point(382, 238);
            this.USB_ConDeviceStatus_V.Margin = new Padding(3, 0, 3, 25);
            this.USB_ConDeviceStatus_V.Name = "USB_ConDeviceStatus_V";
            this.USB_ConDeviceStatus_V.Size = new Size(37, 20);
            this.USB_ConDeviceStatus_V.TabIndex = 11;
            this.USB_ConDeviceStatus_V.Text = "N/A";
            // 
            // USB_ConPNPDeviceID
            // 
            this.USB_ConPNPDeviceID.AutoSize = true;
            this.USB_ConPNPDeviceID.BackColor = Color.Transparent;
            this.USB_ConPNPDeviceID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_ConPNPDeviceID.ImeMode = ImeMode.NoControl;
            this.USB_ConPNPDeviceID.Location = new Point(10, 193);
            this.USB_ConPNPDeviceID.Margin = new Padding(3, 0, 3, 25);
            this.USB_ConPNPDeviceID.Name = "USB_ConPNPDeviceID";
            this.USB_ConPNPDeviceID.Size = new Size(237, 20);
            this.USB_ConPNPDeviceID.TabIndex = 8;
            this.USB_ConPNPDeviceID.Text = "USB Aygıtı PNP Donanım Kimliği:";
            // 
            // USB_ConPNPDeviceID_V
            // 
            this.USB_ConPNPDeviceID_V.AutoSize = true;
            this.USB_ConPNPDeviceID_V.BackColor = Color.Transparent;
            this.USB_ConPNPDeviceID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_ConPNPDeviceID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.USB_ConPNPDeviceID_V.ImeMode = ImeMode.NoControl;
            this.USB_ConPNPDeviceID_V.Location = new Point(382, 193);
            this.USB_ConPNPDeviceID_V.Margin = new Padding(3, 0, 3, 25);
            this.USB_ConPNPDeviceID_V.Name = "USB_ConPNPDeviceID_V";
            this.USB_ConPNPDeviceID_V.Size = new Size(37, 20);
            this.USB_ConPNPDeviceID_V.TabIndex = 9;
            this.USB_ConPNPDeviceID_V.Text = "N/A";
            // 
            // USB_ConDeviceID
            // 
            this.USB_ConDeviceID.AutoSize = true;
            this.USB_ConDeviceID.BackColor = Color.Transparent;
            this.USB_ConDeviceID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_ConDeviceID.ImeMode = ImeMode.NoControl;
            this.USB_ConDeviceID.Location = new Point(10, 148);
            this.USB_ConDeviceID.Margin = new Padding(3, 0, 3, 25);
            this.USB_ConDeviceID.Name = "USB_ConDeviceID";
            this.USB_ConDeviceID.Size = new Size(203, 20);
            this.USB_ConDeviceID.TabIndex = 6;
            this.USB_ConDeviceID.Text = "USB Aygıtı Donanım Kimliği:";
            // 
            // USB_ConDeviceID_V
            // 
            this.USB_ConDeviceID_V.AutoSize = true;
            this.USB_ConDeviceID_V.BackColor = Color.Transparent;
            this.USB_ConDeviceID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_ConDeviceID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.USB_ConDeviceID_V.ImeMode = ImeMode.NoControl;
            this.USB_ConDeviceID_V.Location = new Point(382, 148);
            this.USB_ConDeviceID_V.Margin = new Padding(3, 0, 3, 25);
            this.USB_ConDeviceID_V.Name = "USB_ConDeviceID_V";
            this.USB_ConDeviceID_V.Size = new Size(37, 20);
            this.USB_ConDeviceID_V.TabIndex = 7;
            this.USB_ConDeviceID_V.Text = "N/A";
            // 
            // USB_ConName
            // 
            this.USB_ConName.AutoSize = true;
            this.USB_ConName.BackColor = Color.Transparent;
            this.USB_ConName.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_ConName.ImeMode = ImeMode.NoControl;
            this.USB_ConName.Location = new Point(10, 58);
            this.USB_ConName.Margin = new Padding(3, 0, 3, 25);
            this.USB_ConName.Name = "USB_ConName";
            this.USB_ConName.Size = new Size(112, 20);
            this.USB_ConName.TabIndex = 2;
            this.USB_ConName.Text = "USB Aygıtı Adı:";
            // 
            // USB_ConName_V
            // 
            this.USB_ConName_V.AutoSize = true;
            this.USB_ConName_V.BackColor = Color.Transparent;
            this.USB_ConName_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_ConName_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.USB_ConName_V.ImeMode = ImeMode.NoControl;
            this.USB_ConName_V.Location = new Point(382, 58);
            this.USB_ConName_V.Margin = new Padding(3, 0, 3, 25);
            this.USB_ConName_V.Name = "USB_ConName_V";
            this.USB_ConName_V.Size = new Size(37, 20);
            this.USB_ConName_V.TabIndex = 3;
            this.USB_ConName_V.Text = "N/A";
            // 
            // USB_Selector
            // 
            this.USB_Selector.AutoSize = true;
            this.USB_Selector.BackColor = Color.Transparent;
            this.USB_Selector.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.USB_Selector.ImeMode = ImeMode.NoControl;
            this.USB_Selector.Location = new Point(10, 13);
            this.USB_Selector.Margin = new Padding(3, 0, 3, 25);
            this.USB_Selector.Name = "USB_Selector";
            this.USB_Selector.Size = new Size(85, 20);
            this.USB_Selector.TabIndex = 0;
            this.USB_Selector.Text = "USB Aygıtı:";
            // 
            // SOUND
            // 
            this.SOUND.Controls.Add(this.SOUND_TLP);
            this.SOUND.Location = new Point(4, 5);
            this.SOUND.Name = "SOUND";
            this.SOUND.Size = new Size(809, 550);
            this.SOUND.TabIndex = 14;
            this.SOUND.Text = "SOUND";
            this.SOUND.UseVisualStyleBackColor = true;
            // 
            // SOUND_TLP
            // 
            this.SOUND_TLP.AutoSize = true;
            this.SOUND_TLP.ColumnCount = 1;
            this.SOUND_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.SOUND_TLP.Controls.Add(this.sound_panel_1, 0, 0);
            this.SOUND_TLP.Dock = DockStyle.Top;
            this.SOUND_TLP.Location = new Point(0, 0);
            this.SOUND_TLP.Name = "SOUND_TLP";
            this.SOUND_TLP.Padding = new Padding(2, 3, 2, 3);
            this.SOUND_TLP.RowCount = 1;
            this.SOUND_TLP.RowStyles.Add(new RowStyle());
            this.SOUND_TLP.Size = new Size(809, 378);
            this.SOUND_TLP.TabIndex = 1;
            // 
            // sound_panel_1
            // 
            this.sound_panel_1.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.sound_panel_1.Controls.Add(this.SOUND_DriverDate);
            this.sound_panel_1.Controls.Add(this.SOUND_DriverDate_V);
            this.sound_panel_1.Controls.Add(this.SOUND_DriverVersion);
            this.sound_panel_1.Controls.Add(this.SOUND_DriverVersion_V);
            this.sound_panel_1.Controls.Add(this.SOUND_Selector_List);
            this.sound_panel_1.Controls.Add(this.SOUND_DeviceManufacturer);
            this.sound_panel_1.Controls.Add(this.SOUND_DeviceManufacturer_V);
            this.sound_panel_1.Controls.Add(this.SOUND_DeviceStatus);
            this.sound_panel_1.Controls.Add(this.SOUND_DeviceStatus_V);
            this.sound_panel_1.Controls.Add(this.SOUND_PNPDeviceID);
            this.sound_panel_1.Controls.Add(this.SOUND_PNPDeviceID_V);
            this.sound_panel_1.Controls.Add(this.SOUND_DeviceID);
            this.sound_panel_1.Controls.Add(this.SOUND_DeviceID_V);
            this.sound_panel_1.Controls.Add(this.SOUND_DeviceName);
            this.sound_panel_1.Controls.Add(this.SOUND_DeviceName_V);
            this.sound_panel_1.Controls.Add(this.SOUND_Selector);
            this.sound_panel_1.Dock = DockStyle.Top;
            this.sound_panel_1.Location = new Point(4, 4);
            this.sound_panel_1.Margin = new Padding(2, 1, 2, 1);
            this.sound_panel_1.Name = "sound_panel_1";
            this.sound_panel_1.Size = new Size(801, 370);
            this.sound_panel_1.TabIndex = 0;
            // 
            // SOUND_DriverDate
            // 
            this.SOUND_DriverDate.AutoSize = true;
            this.SOUND_DriverDate.BackColor = Color.Transparent;
            this.SOUND_DriverDate.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_DriverDate.ImeMode = ImeMode.NoControl;
            this.SOUND_DriverDate.Location = new Point(10, 193);
            this.SOUND_DriverDate.Margin = new Padding(3, 0, 3, 25);
            this.SOUND_DriverDate.Name = "SOUND_DriverDate";
            this.SOUND_DriverDate.Size = new Size(145, 20);
            this.SOUND_DriverDate.TabIndex = 8;
            this.SOUND_DriverDate.Text = "Ses Aygıtı Yayımcısı:";
            // 
            // SOUND_DriverDate_V
            // 
            this.SOUND_DriverDate_V.AutoSize = true;
            this.SOUND_DriverDate_V.BackColor = Color.Transparent;
            this.SOUND_DriverDate_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_DriverDate_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SOUND_DriverDate_V.ImeMode = ImeMode.NoControl;
            this.SOUND_DriverDate_V.Location = new Point(382, 193);
            this.SOUND_DriverDate_V.Margin = new Padding(3, 0, 3, 25);
            this.SOUND_DriverDate_V.Name = "SOUND_DriverDate_V";
            this.SOUND_DriverDate_V.Size = new Size(37, 20);
            this.SOUND_DriverDate_V.TabIndex = 9;
            this.SOUND_DriverDate_V.Text = "N/A";
            // 
            // SOUND_DriverVersion
            // 
            this.SOUND_DriverVersion.AutoSize = true;
            this.SOUND_DriverVersion.BackColor = Color.Transparent;
            this.SOUND_DriverVersion.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_DriverVersion.ImeMode = ImeMode.NoControl;
            this.SOUND_DriverVersion.Location = new Point(10, 148);
            this.SOUND_DriverVersion.Margin = new Padding(3, 0, 3, 25);
            this.SOUND_DriverVersion.Name = "SOUND_DriverVersion";
            this.SOUND_DriverVersion.Size = new Size(145, 20);
            this.SOUND_DriverVersion.TabIndex = 6;
            this.SOUND_DriverVersion.Text = "Ses Aygıtı Yayımcısı:";
            // 
            // SOUND_DriverVersion_V
            // 
            this.SOUND_DriverVersion_V.AutoSize = true;
            this.SOUND_DriverVersion_V.BackColor = Color.Transparent;
            this.SOUND_DriverVersion_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_DriverVersion_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SOUND_DriverVersion_V.ImeMode = ImeMode.NoControl;
            this.SOUND_DriverVersion_V.Location = new Point(382, 148);
            this.SOUND_DriverVersion_V.Margin = new Padding(3, 0, 3, 25);
            this.SOUND_DriverVersion_V.Name = "SOUND_DriverVersion_V";
            this.SOUND_DriverVersion_V.Size = new Size(37, 20);
            this.SOUND_DriverVersion_V.TabIndex = 7;
            this.SOUND_DriverVersion_V.Text = "N/A";
            // 
            // SOUND_Selector_List
            // 
            this.SOUND_Selector_List.Cursor = Cursors.Hand;
            this.SOUND_Selector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.SOUND_Selector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.SOUND_Selector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_Selector_List.FormattingEnabled = true;
            this.SOUND_Selector_List.ItemHeight = 27;
            this.SOUND_Selector_List.Location = new Point(386, 7);
            this.SOUND_Selector_List.Margin = new Padding(3, 3, 3, 25);
            this.SOUND_Selector_List.Name = "SOUND_Selector_List";
            this.SOUND_Selector_List.Size = new Size(375, 33);
            this.SOUND_Selector_List.TabIndex = 1;
            this.SOUND_Selector_List.SelectedIndexChanged += new EventHandler(this.SOUND_Selector_List_SelectedIndexChanged);
            // 
            // SOUND_DeviceManufacturer
            // 
            this.SOUND_DeviceManufacturer.AutoSize = true;
            this.SOUND_DeviceManufacturer.BackColor = Color.Transparent;
            this.SOUND_DeviceManufacturer.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_DeviceManufacturer.ImeMode = ImeMode.NoControl;
            this.SOUND_DeviceManufacturer.Location = new Point(10, 103);
            this.SOUND_DeviceManufacturer.Margin = new Padding(3, 0, 3, 25);
            this.SOUND_DeviceManufacturer.Name = "SOUND_DeviceManufacturer";
            this.SOUND_DeviceManufacturer.Size = new Size(145, 20);
            this.SOUND_DeviceManufacturer.TabIndex = 4;
            this.SOUND_DeviceManufacturer.Text = "Ses Aygıtı Yayımcısı:";
            // 
            // SOUND_DeviceManufacturer_V
            // 
            this.SOUND_DeviceManufacturer_V.AutoSize = true;
            this.SOUND_DeviceManufacturer_V.BackColor = Color.Transparent;
            this.SOUND_DeviceManufacturer_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_DeviceManufacturer_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SOUND_DeviceManufacturer_V.ImeMode = ImeMode.NoControl;
            this.SOUND_DeviceManufacturer_V.Location = new Point(382, 103);
            this.SOUND_DeviceManufacturer_V.Margin = new Padding(3, 0, 3, 25);
            this.SOUND_DeviceManufacturer_V.Name = "SOUND_DeviceManufacturer_V";
            this.SOUND_DeviceManufacturer_V.Size = new Size(37, 20);
            this.SOUND_DeviceManufacturer_V.TabIndex = 5;
            this.SOUND_DeviceManufacturer_V.Text = "N/A";
            // 
            // SOUND_DeviceStatus
            // 
            this.SOUND_DeviceStatus.AutoSize = true;
            this.SOUND_DeviceStatus.BackColor = Color.Transparent;
            this.SOUND_DeviceStatus.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_DeviceStatus.ImeMode = ImeMode.NoControl;
            this.SOUND_DeviceStatus.Location = new Point(10, 328);
            this.SOUND_DeviceStatus.Margin = new Padding(3, 0, 3, 25);
            this.SOUND_DeviceStatus.Name = "SOUND_DeviceStatus";
            this.SOUND_DeviceStatus.Size = new Size(140, 20);
            this.SOUND_DeviceStatus.TabIndex = 14;
            this.SOUND_DeviceStatus.Text = "Ses Aygıtı Durumu:";
            // 
            // SOUND_DeviceStatus_V
            // 
            this.SOUND_DeviceStatus_V.AutoSize = true;
            this.SOUND_DeviceStatus_V.BackColor = Color.Transparent;
            this.SOUND_DeviceStatus_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_DeviceStatus_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SOUND_DeviceStatus_V.ImeMode = ImeMode.NoControl;
            this.SOUND_DeviceStatus_V.Location = new Point(382, 328);
            this.SOUND_DeviceStatus_V.Margin = new Padding(3, 0, 3, 25);
            this.SOUND_DeviceStatus_V.Name = "SOUND_DeviceStatus_V";
            this.SOUND_DeviceStatus_V.Size = new Size(37, 20);
            this.SOUND_DeviceStatus_V.TabIndex = 15;
            this.SOUND_DeviceStatus_V.Text = "N/A";
            // 
            // SOUND_PNPDeviceID
            // 
            this.SOUND_PNPDeviceID.AutoSize = true;
            this.SOUND_PNPDeviceID.BackColor = Color.Transparent;
            this.SOUND_PNPDeviceID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_PNPDeviceID.ImeMode = ImeMode.NoControl;
            this.SOUND_PNPDeviceID.Location = new Point(10, 283);
            this.SOUND_PNPDeviceID.Margin = new Padding(3, 0, 3, 25);
            this.SOUND_PNPDeviceID.Name = "SOUND_PNPDeviceID";
            this.SOUND_PNPDeviceID.Size = new Size(231, 20);
            this.SOUND_PNPDeviceID.TabIndex = 12;
            this.SOUND_PNPDeviceID.Text = "Ses Aygıtı PNP Donanım Kimliği:";
            // 
            // SOUND_PNPDeviceID_V
            // 
            this.SOUND_PNPDeviceID_V.AutoSize = true;
            this.SOUND_PNPDeviceID_V.BackColor = Color.Transparent;
            this.SOUND_PNPDeviceID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_PNPDeviceID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SOUND_PNPDeviceID_V.ImeMode = ImeMode.NoControl;
            this.SOUND_PNPDeviceID_V.Location = new Point(382, 283);
            this.SOUND_PNPDeviceID_V.Margin = new Padding(3, 0, 3, 25);
            this.SOUND_PNPDeviceID_V.Name = "SOUND_PNPDeviceID_V";
            this.SOUND_PNPDeviceID_V.Size = new Size(37, 20);
            this.SOUND_PNPDeviceID_V.TabIndex = 13;
            this.SOUND_PNPDeviceID_V.Text = "N/A";
            // 
            // SOUND_DeviceID
            // 
            this.SOUND_DeviceID.AutoSize = true;
            this.SOUND_DeviceID.BackColor = Color.Transparent;
            this.SOUND_DeviceID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_DeviceID.ImeMode = ImeMode.NoControl;
            this.SOUND_DeviceID.Location = new Point(10, 238);
            this.SOUND_DeviceID.Margin = new Padding(3, 0, 3, 25);
            this.SOUND_DeviceID.Name = "SOUND_DeviceID";
            this.SOUND_DeviceID.Size = new Size(197, 20);
            this.SOUND_DeviceID.TabIndex = 10;
            this.SOUND_DeviceID.Text = "Ses Aygıtı Donanım Kimliği:";
            // 
            // SOUND_DeviceID_V
            // 
            this.SOUND_DeviceID_V.AutoSize = true;
            this.SOUND_DeviceID_V.BackColor = Color.Transparent;
            this.SOUND_DeviceID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_DeviceID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SOUND_DeviceID_V.ImeMode = ImeMode.NoControl;
            this.SOUND_DeviceID_V.Location = new Point(382, 238);
            this.SOUND_DeviceID_V.Margin = new Padding(3, 0, 3, 25);
            this.SOUND_DeviceID_V.Name = "SOUND_DeviceID_V";
            this.SOUND_DeviceID_V.Size = new Size(37, 20);
            this.SOUND_DeviceID_V.TabIndex = 11;
            this.SOUND_DeviceID_V.Text = "N/A";
            // 
            // SOUND_DeviceName
            // 
            this.SOUND_DeviceName.AutoSize = true;
            this.SOUND_DeviceName.BackColor = Color.Transparent;
            this.SOUND_DeviceName.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_DeviceName.ImeMode = ImeMode.NoControl;
            this.SOUND_DeviceName.Location = new Point(10, 58);
            this.SOUND_DeviceName.Margin = new Padding(3, 0, 3, 25);
            this.SOUND_DeviceName.Name = "SOUND_DeviceName";
            this.SOUND_DeviceName.Size = new Size(106, 20);
            this.SOUND_DeviceName.TabIndex = 2;
            this.SOUND_DeviceName.Text = "Ses Aygıtı Adı:";
            // 
            // SOUND_DeviceName_V
            // 
            this.SOUND_DeviceName_V.AutoSize = true;
            this.SOUND_DeviceName_V.BackColor = Color.Transparent;
            this.SOUND_DeviceName_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_DeviceName_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SOUND_DeviceName_V.ImeMode = ImeMode.NoControl;
            this.SOUND_DeviceName_V.Location = new Point(382, 58);
            this.SOUND_DeviceName_V.Margin = new Padding(3, 0, 3, 25);
            this.SOUND_DeviceName_V.Name = "SOUND_DeviceName_V";
            this.SOUND_DeviceName_V.Size = new Size(37, 20);
            this.SOUND_DeviceName_V.TabIndex = 3;
            this.SOUND_DeviceName_V.Text = "N/A";
            // 
            // SOUND_Selector
            // 
            this.SOUND_Selector.AutoSize = true;
            this.SOUND_Selector.BackColor = Color.Transparent;
            this.SOUND_Selector.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SOUND_Selector.ImeMode = ImeMode.NoControl;
            this.SOUND_Selector.Location = new Point(10, 13);
            this.SOUND_Selector.Margin = new Padding(3, 0, 3, 25);
            this.SOUND_Selector.Name = "SOUND_Selector";
            this.SOUND_Selector.Size = new Size(79, 20);
            this.SOUND_Selector.TabIndex = 0;
            this.SOUND_Selector.Text = "Ses Aygıtı:";
            // 
            // BATTERY
            // 
            this.BATTERY.AutoScroll = true;
            this.BATTERY.Controls.Add(this.BATTERY_TLP);
            this.BATTERY.Location = new Point(4, 5);
            this.BATTERY.Name = "BATTERY";
            this.BATTERY.Size = new Size(809, 550);
            this.BATTERY.TabIndex = 7;
            this.BATTERY.Text = "BATTERY";
            this.BATTERY.UseVisualStyleBackColor = true;
            // 
            // BATTERY_TLP
            // 
            this.BATTERY_TLP.AutoSize = true;
            this.BATTERY_TLP.ColumnCount = 1;
            this.BATTERY_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.BATTERY_TLP.Controls.Add(this.battery_panel_1, 0, 0);
            this.BATTERY_TLP.Controls.Add(this.battery_panel_2, 0, 1);
            this.BATTERY_TLP.Dock = DockStyle.Top;
            this.BATTERY_TLP.Location = new Point(0, 0);
            this.BATTERY_TLP.Name = "BATTERY_TLP";
            this.BATTERY_TLP.Padding = new Padding(2, 3, 2, 3);
            this.BATTERY_TLP.RowCount = 2;
            this.BATTERY_TLP.RowStyles.Add(new RowStyle());
            this.BATTERY_TLP.RowStyles.Add(new RowStyle());
            this.BATTERY_TLP.Size = new Size(792, 622);
            this.BATTERY_TLP.TabIndex = 0;
            // 
            // battery_panel_1
            // 
            this.battery_panel_1.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.battery_panel_1.BackgroundImageLayout = ImageLayout.Zoom;
            this.battery_panel_1.Controls.Add(this.BATTERY_ProgressLabel);
            this.battery_panel_1.Controls.Add(this.BATTERY_PBG_Panel);
            this.battery_panel_1.Controls.Add(this.BATTERY_Chemistry_V);
            this.battery_panel_1.Controls.Add(this.BATTERY_Chemistry);
            this.battery_panel_1.Controls.Add(this.BATTERY_Status);
            this.battery_panel_1.Controls.Add(this.BATTERY_Status_V);
            this.battery_panel_1.Controls.Add(this.BATTERY_Serial_V);
            this.battery_panel_1.Controls.Add(this.BATTERY_Serial);
            this.battery_panel_1.Controls.Add(this.BATTERY_Model);
            this.battery_panel_1.Controls.Add(this.BATTERY_Model_V);
            this.battery_panel_1.Controls.Add(this.BATTERY_DesignCapacity);
            this.battery_panel_1.Controls.Add(this.BATTERY_DesignCapacity_V);
            this.battery_panel_1.Controls.Add(this.BATTERY_FullChargeCapacity);
            this.battery_panel_1.Controls.Add(this.BATTERY_FullChargeCapacity_V);
            this.battery_panel_1.Dock = DockStyle.Top;
            this.battery_panel_1.Location = new Point(4, 4);
            this.battery_panel_1.Margin = new Padding(2, 1, 2, 1);
            this.battery_panel_1.Name = "battery_panel_1";
            this.battery_panel_1.Padding = new Padding(10);
            this.battery_panel_1.Size = new Size(784, 277);
            this.battery_panel_1.TabIndex = 0;
            // 
            // BATTERY_ProgressLabel
            // 
            this.BATTERY_ProgressLabel.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.BATTERY_ProgressLabel.BackColor = Color.Transparent;
            this.BATTERY_ProgressLabel.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_ProgressLabel.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_ProgressLabel.ImeMode = ImeMode.NoControl;
            this.BATTERY_ProgressLabel.Location = new Point(681, 247);
            this.BATTERY_ProgressLabel.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_ProgressLabel.Name = "BATTERY_ProgressLabel";
            this.BATTERY_ProgressLabel.Size = new Size(78, 20);
            this.BATTERY_ProgressLabel.TabIndex = 12;
            this.BATTERY_ProgressLabel.Text = "N/A";
            this.BATTERY_ProgressLabel.TextAlign = ContentAlignment.BottomRight;
            // 
            // BATTERY_PBG_Panel
            // 
            this.BATTERY_PBG_Panel.BackColor = Color.White;
            this.BATTERY_PBG_Panel.BorderColor = Color.DodgerBlue;
            this.BATTERY_PBG_Panel.BorderRadius = 4;
            this.BATTERY_PBG_Panel.BorderSize = 0;
            this.BATTERY_PBG_Panel.Controls.Add(this.BATTERY_PFE_Panel);
            this.BATTERY_PBG_Panel.Dock = DockStyle.Right;
            this.BATTERY_PBG_Panel.Location = new Point(765, 10);
            this.BATTERY_PBG_Panel.Name = "BATTERY_PBG_Panel";
            this.BATTERY_PBG_Panel.Size = new Size(9, 257);
            this.BATTERY_PBG_Panel.TabIndex = 13;
            // 
            // BATTERY_PFE_Panel
            // 
            this.BATTERY_PFE_Panel.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_PFE_Panel.BorderColor = Color.DodgerBlue;
            this.BATTERY_PFE_Panel.BorderRadius = 4;
            this.BATTERY_PFE_Panel.BorderSize = 0;
            this.BATTERY_PFE_Panel.Dock = DockStyle.Bottom;
            this.BATTERY_PFE_Panel.Location = new Point(0, 257);
            this.BATTERY_PFE_Panel.Name = "BATTERY_PFE_Panel";
            this.BATTERY_PFE_Panel.Size = new Size(9, 0);
            this.BATTERY_PFE_Panel.TabIndex = 0;
            // 
            // BATTERY_Chemistry_V
            // 
            this.BATTERY_Chemistry_V.AutoSize = true;
            this.BATTERY_Chemistry_V.BackColor = Color.Transparent;
            this.BATTERY_Chemistry_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_Chemistry_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_Chemistry_V.ImeMode = ImeMode.NoControl;
            this.BATTERY_Chemistry_V.Location = new Point(382, 148);
            this.BATTERY_Chemistry_V.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_Chemistry_V.Name = "BATTERY_Chemistry_V";
            this.BATTERY_Chemistry_V.Size = new Size(37, 20);
            this.BATTERY_Chemistry_V.TabIndex = 7;
            this.BATTERY_Chemistry_V.Text = "N/A";
            // 
            // BATTERY_Chemistry
            // 
            this.BATTERY_Chemistry.AutoSize = true;
            this.BATTERY_Chemistry.BackColor = Color.Transparent;
            this.BATTERY_Chemistry.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_Chemistry.ImeMode = ImeMode.NoControl;
            this.BATTERY_Chemistry.Location = new Point(10, 148);
            this.BATTERY_Chemistry.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_Chemistry.Name = "BATTERY_Chemistry";
            this.BATTERY_Chemistry.Size = new Size(73, 20);
            this.BATTERY_Chemistry.TabIndex = 6;
            this.BATTERY_Chemistry.Text = "Pil Yapısı:";
            // 
            // BATTERY_Status
            // 
            this.BATTERY_Status.AutoSize = true;
            this.BATTERY_Status.BackColor = Color.Transparent;
            this.BATTERY_Status.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_Status.ImeMode = ImeMode.NoControl;
            this.BATTERY_Status.Location = new Point(10, 13);
            this.BATTERY_Status.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_Status.Name = "BATTERY_Status";
            this.BATTERY_Status.Size = new Size(91, 20);
            this.BATTERY_Status.TabIndex = 0;
            this.BATTERY_Status.Text = "Pil Durumu:";
            // 
            // BATTERY_Status_V
            // 
            this.BATTERY_Status_V.AutoSize = true;
            this.BATTERY_Status_V.BackColor = Color.Transparent;
            this.BATTERY_Status_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_Status_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_Status_V.ImeMode = ImeMode.NoControl;
            this.BATTERY_Status_V.Location = new Point(382, 13);
            this.BATTERY_Status_V.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_Status_V.Name = "BATTERY_Status_V";
            this.BATTERY_Status_V.Size = new Size(37, 20);
            this.BATTERY_Status_V.TabIndex = 1;
            this.BATTERY_Status_V.Text = "N/A";
            // 
            // BATTERY_Serial_V
            // 
            this.BATTERY_Serial_V.AutoSize = true;
            this.BATTERY_Serial_V.BackColor = Color.Transparent;
            this.BATTERY_Serial_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_Serial_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_Serial_V.ImeMode = ImeMode.NoControl;
            this.BATTERY_Serial_V.Location = new Point(382, 103);
            this.BATTERY_Serial_V.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_Serial_V.Name = "BATTERY_Serial_V";
            this.BATTERY_Serial_V.Size = new Size(37, 20);
            this.BATTERY_Serial_V.TabIndex = 5;
            this.BATTERY_Serial_V.Text = "N/A";
            // 
            // BATTERY_Serial
            // 
            this.BATTERY_Serial.AutoSize = true;
            this.BATTERY_Serial.BackColor = Color.Transparent;
            this.BATTERY_Serial.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_Serial.ImeMode = ImeMode.NoControl;
            this.BATTERY_Serial.Location = new Point(10, 103);
            this.BATTERY_Serial.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_Serial.Name = "BATTERY_Serial";
            this.BATTERY_Serial.Size = new Size(130, 20);
            this.BATTERY_Serial.TabIndex = 4;
            this.BATTERY_Serial.Text = "Pil Seri Numarası:";
            // 
            // BATTERY_Model
            // 
            this.BATTERY_Model.AutoSize = true;
            this.BATTERY_Model.BackColor = Color.Transparent;
            this.BATTERY_Model.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_Model.ImeMode = ImeMode.NoControl;
            this.BATTERY_Model.Location = new Point(10, 58);
            this.BATTERY_Model.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_Model.Name = "BATTERY_Model";
            this.BATTERY_Model.Size = new Size(82, 20);
            this.BATTERY_Model.TabIndex = 2;
            this.BATTERY_Model.Text = "Pil Modeli:";
            // 
            // BATTERY_Model_V
            // 
            this.BATTERY_Model_V.AutoSize = true;
            this.BATTERY_Model_V.BackColor = Color.Transparent;
            this.BATTERY_Model_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_Model_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_Model_V.ImeMode = ImeMode.NoControl;
            this.BATTERY_Model_V.Location = new Point(382, 58);
            this.BATTERY_Model_V.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_Model_V.Name = "BATTERY_Model_V";
            this.BATTERY_Model_V.Size = new Size(37, 20);
            this.BATTERY_Model_V.TabIndex = 3;
            this.BATTERY_Model_V.Text = "N/A";
            // 
            // BATTERY_DesignCapacity
            // 
            this.BATTERY_DesignCapacity.AutoSize = true;
            this.BATTERY_DesignCapacity.BackColor = Color.Transparent;
            this.BATTERY_DesignCapacity.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_DesignCapacity.ImeMode = ImeMode.NoControl;
            this.BATTERY_DesignCapacity.Location = new Point(10, 193);
            this.BATTERY_DesignCapacity.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_DesignCapacity.Name = "BATTERY_DesignCapacity";
            this.BATTERY_DesignCapacity.Size = new Size(157, 20);
            this.BATTERY_DesignCapacity.TabIndex = 8;
            this.BATTERY_DesignCapacity.Text = "Pil Tasarım Kapasitesi:";
            // 
            // BATTERY_DesignCapacity_V
            // 
            this.BATTERY_DesignCapacity_V.AutoSize = true;
            this.BATTERY_DesignCapacity_V.BackColor = Color.Transparent;
            this.BATTERY_DesignCapacity_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_DesignCapacity_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_DesignCapacity_V.ImeMode = ImeMode.NoControl;
            this.BATTERY_DesignCapacity_V.Location = new Point(382, 193);
            this.BATTERY_DesignCapacity_V.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_DesignCapacity_V.Name = "BATTERY_DesignCapacity_V";
            this.BATTERY_DesignCapacity_V.Size = new Size(37, 20);
            this.BATTERY_DesignCapacity_V.TabIndex = 9;
            this.BATTERY_DesignCapacity_V.Text = "N/A";
            // 
            // BATTERY_FullChargeCapacity
            // 
            this.BATTERY_FullChargeCapacity.AutoSize = true;
            this.BATTERY_FullChargeCapacity.BackColor = Color.Transparent;
            this.BATTERY_FullChargeCapacity.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_FullChargeCapacity.ImeMode = ImeMode.NoControl;
            this.BATTERY_FullChargeCapacity.Location = new Point(10, 238);
            this.BATTERY_FullChargeCapacity.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_FullChargeCapacity.Name = "BATTERY_FullChargeCapacity";
            this.BATTERY_FullChargeCapacity.Size = new Size(163, 20);
            this.BATTERY_FullChargeCapacity.TabIndex = 10;
            this.BATTERY_FullChargeCapacity.Text = "Pil Tam Şarj Kapasitesi:";
            // 
            // BATTERY_FullChargeCapacity_V
            // 
            this.BATTERY_FullChargeCapacity_V.AutoSize = true;
            this.BATTERY_FullChargeCapacity_V.BackColor = Color.Transparent;
            this.BATTERY_FullChargeCapacity_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_FullChargeCapacity_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_FullChargeCapacity_V.ImeMode = ImeMode.NoControl;
            this.BATTERY_FullChargeCapacity_V.Location = new Point(382, 238);
            this.BATTERY_FullChargeCapacity_V.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_FullChargeCapacity_V.Name = "BATTERY_FullChargeCapacity_V";
            this.BATTERY_FullChargeCapacity_V.Size = new Size(37, 20);
            this.BATTERY_FullChargeCapacity_V.TabIndex = 11;
            this.BATTERY_FullChargeCapacity_V.Text = "N/A";
            // 
            // battery_panel_2
            // 
            this.battery_panel_2.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.battery_panel_2.Controls.Add(this.BATTERY_DeChargeCurrent);
            this.battery_panel_2.Controls.Add(this.BATTERY_DeChargeCurrent_V);
            this.battery_panel_2.Controls.Add(this.BATTERY_DeChargePower);
            this.battery_panel_2.Controls.Add(this.BATTERY_DeChargePower_V);
            this.battery_panel_2.Controls.Add(this.BATTERY_ChargeCurrent);
            this.battery_panel_2.Controls.Add(this.BATTERY_ChargeCurrent_V);
            this.battery_panel_2.Controls.Add(this.BATTERY_ChargePower);
            this.battery_panel_2.Controls.Add(this.BATTERY_ChargePower_V);
            this.battery_panel_2.Controls.Add(this.BATTERY_Voltage);
            this.battery_panel_2.Controls.Add(this.BATTERY_Voltage_V);
            this.battery_panel_2.Controls.Add(this.BATTERY_RemainingChargeCapacity);
            this.battery_panel_2.Controls.Add(this.BATTERY_RemainingChargeCapacity_V);
            this.battery_panel_2.Controls.Add(this.BATTERY_ReportBtn);
            this.battery_panel_2.Dock = DockStyle.Top;
            this.battery_panel_2.Location = new Point(4, 283);
            this.battery_panel_2.Margin = new Padding(2, 1, 2, 1);
            this.battery_panel_2.Name = "battery_panel_2";
            this.battery_panel_2.Padding = new Padding(10);
            this.battery_panel_2.Size = new Size(784, 335);
            this.battery_panel_2.TabIndex = 1;
            // 
            // BATTERY_DeChargeCurrent
            // 
            this.BATTERY_DeChargeCurrent.AutoSize = true;
            this.BATTERY_DeChargeCurrent.BackColor = Color.Transparent;
            this.BATTERY_DeChargeCurrent.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_DeChargeCurrent.ImeMode = ImeMode.NoControl;
            this.BATTERY_DeChargeCurrent.Location = new Point(10, 238);
            this.BATTERY_DeChargeCurrent.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_DeChargeCurrent.Name = "BATTERY_DeChargeCurrent";
            this.BATTERY_DeChargeCurrent.Size = new Size(120, 20);
            this.BATTERY_DeChargeCurrent.TabIndex = 10;
            this.BATTERY_DeChargeCurrent.Text = "Pil Deşarj Akımı:";
            // 
            // BATTERY_DeChargeCurrent_V
            // 
            this.BATTERY_DeChargeCurrent_V.AutoSize = true;
            this.BATTERY_DeChargeCurrent_V.BackColor = Color.Transparent;
            this.BATTERY_DeChargeCurrent_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_DeChargeCurrent_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_DeChargeCurrent_V.ImeMode = ImeMode.NoControl;
            this.BATTERY_DeChargeCurrent_V.Location = new Point(382, 238);
            this.BATTERY_DeChargeCurrent_V.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_DeChargeCurrent_V.Name = "BATTERY_DeChargeCurrent_V";
            this.BATTERY_DeChargeCurrent_V.Size = new Size(37, 20);
            this.BATTERY_DeChargeCurrent_V.TabIndex = 11;
            this.BATTERY_DeChargeCurrent_V.Text = "N/A";
            // 
            // BATTERY_DeChargePower
            // 
            this.BATTERY_DeChargePower.AutoSize = true;
            this.BATTERY_DeChargePower.BackColor = Color.Transparent;
            this.BATTERY_DeChargePower.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_DeChargePower.ImeMode = ImeMode.NoControl;
            this.BATTERY_DeChargePower.Location = new Point(10, 193);
            this.BATTERY_DeChargePower.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_DeChargePower.Name = "BATTERY_DeChargePower";
            this.BATTERY_DeChargePower.Size = new Size(116, 20);
            this.BATTERY_DeChargePower.TabIndex = 8;
            this.BATTERY_DeChargePower.Text = "Pil Deşarj Gücü:";
            // 
            // BATTERY_DeChargePower_V
            // 
            this.BATTERY_DeChargePower_V.AutoSize = true;
            this.BATTERY_DeChargePower_V.BackColor = Color.Transparent;
            this.BATTERY_DeChargePower_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_DeChargePower_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_DeChargePower_V.ImeMode = ImeMode.NoControl;
            this.BATTERY_DeChargePower_V.Location = new Point(382, 193);
            this.BATTERY_DeChargePower_V.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_DeChargePower_V.Name = "BATTERY_DeChargePower_V";
            this.BATTERY_DeChargePower_V.Size = new Size(37, 20);
            this.BATTERY_DeChargePower_V.TabIndex = 9;
            this.BATTERY_DeChargePower_V.Text = "N/A";
            // 
            // BATTERY_ChargeCurrent
            // 
            this.BATTERY_ChargeCurrent.AutoSize = true;
            this.BATTERY_ChargeCurrent.BackColor = Color.Transparent;
            this.BATTERY_ChargeCurrent.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_ChargeCurrent.ImeMode = ImeMode.NoControl;
            this.BATTERY_ChargeCurrent.Location = new Point(10, 148);
            this.BATTERY_ChargeCurrent.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_ChargeCurrent.Name = "BATTERY_ChargeCurrent";
            this.BATTERY_ChargeCurrent.Size = new Size(103, 20);
            this.BATTERY_ChargeCurrent.TabIndex = 6;
            this.BATTERY_ChargeCurrent.Text = "Pil Şarj Akımı:";
            // 
            // BATTERY_ChargeCurrent_V
            // 
            this.BATTERY_ChargeCurrent_V.AutoSize = true;
            this.BATTERY_ChargeCurrent_V.BackColor = Color.Transparent;
            this.BATTERY_ChargeCurrent_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_ChargeCurrent_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_ChargeCurrent_V.ImeMode = ImeMode.NoControl;
            this.BATTERY_ChargeCurrent_V.Location = new Point(382, 148);
            this.BATTERY_ChargeCurrent_V.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_ChargeCurrent_V.Name = "BATTERY_ChargeCurrent_V";
            this.BATTERY_ChargeCurrent_V.Size = new Size(37, 20);
            this.BATTERY_ChargeCurrent_V.TabIndex = 7;
            this.BATTERY_ChargeCurrent_V.Text = "N/A";
            // 
            // BATTERY_ChargePower
            // 
            this.BATTERY_ChargePower.AutoSize = true;
            this.BATTERY_ChargePower.BackColor = Color.Transparent;
            this.BATTERY_ChargePower.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_ChargePower.ImeMode = ImeMode.NoControl;
            this.BATTERY_ChargePower.Location = new Point(10, 103);
            this.BATTERY_ChargePower.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_ChargePower.Name = "BATTERY_ChargePower";
            this.BATTERY_ChargePower.Size = new Size(99, 20);
            this.BATTERY_ChargePower.TabIndex = 4;
            this.BATTERY_ChargePower.Text = "Pil Şarj Gücü:";
            // 
            // BATTERY_ChargePower_V
            // 
            this.BATTERY_ChargePower_V.AutoSize = true;
            this.BATTERY_ChargePower_V.BackColor = Color.Transparent;
            this.BATTERY_ChargePower_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_ChargePower_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_ChargePower_V.ImeMode = ImeMode.NoControl;
            this.BATTERY_ChargePower_V.Location = new Point(382, 103);
            this.BATTERY_ChargePower_V.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_ChargePower_V.Name = "BATTERY_ChargePower_V";
            this.BATTERY_ChargePower_V.Size = new Size(37, 20);
            this.BATTERY_ChargePower_V.TabIndex = 5;
            this.BATTERY_ChargePower_V.Text = "N/A";
            // 
            // BATTERY_Voltage
            // 
            this.BATTERY_Voltage.AutoSize = true;
            this.BATTERY_Voltage.BackColor = Color.Transparent;
            this.BATTERY_Voltage.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_Voltage.ImeMode = ImeMode.NoControl;
            this.BATTERY_Voltage.Location = new Point(10, 58);
            this.BATTERY_Voltage.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_Voltage.Name = "BATTERY_Voltage";
            this.BATTERY_Voltage.Size = new Size(77, 20);
            this.BATTERY_Voltage.TabIndex = 2;
            this.BATTERY_Voltage.Text = "Pil Voltajı:";
            // 
            // BATTERY_Voltage_V
            // 
            this.BATTERY_Voltage_V.AutoSize = true;
            this.BATTERY_Voltage_V.BackColor = Color.Transparent;
            this.BATTERY_Voltage_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_Voltage_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_Voltage_V.ImeMode = ImeMode.NoControl;
            this.BATTERY_Voltage_V.Location = new Point(382, 58);
            this.BATTERY_Voltage_V.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_Voltage_V.Name = "BATTERY_Voltage_V";
            this.BATTERY_Voltage_V.Size = new Size(37, 20);
            this.BATTERY_Voltage_V.TabIndex = 3;
            this.BATTERY_Voltage_V.Text = "N/A";
            // 
            // BATTERY_RemainingChargeCapacity
            // 
            this.BATTERY_RemainingChargeCapacity.AutoSize = true;
            this.BATTERY_RemainingChargeCapacity.BackColor = Color.Transparent;
            this.BATTERY_RemainingChargeCapacity.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_RemainingChargeCapacity.ImeMode = ImeMode.NoControl;
            this.BATTERY_RemainingChargeCapacity.Location = new Point(10, 13);
            this.BATTERY_RemainingChargeCapacity.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_RemainingChargeCapacity.Name = "BATTERY_RemainingChargeCapacity";
            this.BATTERY_RemainingChargeCapacity.Size = new Size(173, 20);
            this.BATTERY_RemainingChargeCapacity.TabIndex = 0;
            this.BATTERY_RemainingChargeCapacity.Text = "Pil Kalan Güç Kapasitesi:";
            // 
            // BATTERY_RemainingChargeCapacity_V
            // 
            this.BATTERY_RemainingChargeCapacity_V.AutoSize = true;
            this.BATTERY_RemainingChargeCapacity_V.BackColor = Color.Transparent;
            this.BATTERY_RemainingChargeCapacity_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BATTERY_RemainingChargeCapacity_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_RemainingChargeCapacity_V.ImeMode = ImeMode.NoControl;
            this.BATTERY_RemainingChargeCapacity_V.Location = new Point(382, 13);
            this.BATTERY_RemainingChargeCapacity_V.Margin = new Padding(3, 0, 3, 25);
            this.BATTERY_RemainingChargeCapacity_V.Name = "BATTERY_RemainingChargeCapacity_V";
            this.BATTERY_RemainingChargeCapacity_V.Size = new Size(37, 20);
            this.BATTERY_RemainingChargeCapacity_V.TabIndex = 1;
            this.BATTERY_RemainingChargeCapacity_V.Text = "N/A";
            // 
            // BATTERY_ReportBtn
            // 
            this.BATTERY_ReportBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_ReportBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BATTERY_ReportBtn.BorderColor = Color.DodgerBlue;
            this.BATTERY_ReportBtn.BorderRadius = 10;
            this.BATTERY_ReportBtn.BorderSize = 0;
            this.BATTERY_ReportBtn.Cursor = Cursors.Hand;
            this.BATTERY_ReportBtn.FlatAppearance.BorderSize = 0;
            this.BATTERY_ReportBtn.FlatStyle = FlatStyle.Flat;
            this.BATTERY_ReportBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BATTERY_ReportBtn.ForeColor = Color.White;
            this.BATTERY_ReportBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.BATTERY_ReportBtn.Location = new Point(14, 286);
            this.BATTERY_ReportBtn.Name = "BATTERY_ReportBtn";
            this.BATTERY_ReportBtn.Padding = new Padding(10, 0, 10, 0);
            this.BATTERY_ReportBtn.Size = new Size(196, 36);
            this.BATTERY_ReportBtn.TabIndex = 12;
            this.BATTERY_ReportBtn.Text = "Battery Report";
            this.BATTERY_ReportBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.BATTERY_ReportBtn.TextColor = Color.White;
            this.BATTERY_ReportBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BATTERY_ReportBtn.UseVisualStyleBackColor = false;
            this.BATTERY_ReportBtn.Click += new EventHandler(this.BATTERY_ReportBtn_Click);
            // 
            // DRIVERS
            // 
            this.DRIVERS.Controls.Add(this.OSD_TLP);
            this.DRIVERS.Location = new Point(4, 5);
            this.DRIVERS.Name = "DRIVERS";
            this.DRIVERS.Size = new Size(809, 550);
            this.DRIVERS.TabIndex = 8;
            this.DRIVERS.Text = "DRIVERS";
            this.DRIVERS.UseVisualStyleBackColor = true;
            // 
            // OSD_TLP
            // 
            this.OSD_TLP.ColumnCount = 1;
            this.OSD_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.OSD_TLP.Controls.Add(this.osd_panel_1, 0, 0);
            this.OSD_TLP.Dock = DockStyle.Fill;
            this.OSD_TLP.Location = new Point(0, 0);
            this.OSD_TLP.Name = "OSD_TLP";
            this.OSD_TLP.Padding = new Padding(2, 3, 2, 3);
            this.OSD_TLP.RowCount = 1;
            this.OSD_TLP.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.OSD_TLP.Size = new Size(809, 550);
            this.OSD_TLP.TabIndex = 0;
            // 
            // osd_panel_1
            // 
            this.osd_panel_1.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.osd_panel_1.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.osd_panel_1.BackgroundImageLayout = ImageLayout.Zoom;
            this.osd_panel_1.Controls.Add(this.OSD_TextBoxClearBtn);
            this.osd_panel_1.Controls.Add(this.OSD_SortMode);
            this.osd_panel_1.Controls.Add(this.OSD_TYSS);
            this.osd_panel_1.Controls.Add(this.OSD_SearchDriverLabel);
            this.osd_panel_1.Controls.Add(this.OSD_DataMainTable);
            this.osd_panel_1.Controls.Add(this.OSD_TextBox);
            this.osd_panel_1.Controls.Add(this.OSD_TYSS_V);
            this.osd_panel_1.Location = new Point(4, 4);
            this.osd_panel_1.Margin = new Padding(2, 1, 2, 1);
            this.osd_panel_1.Name = "osd_panel_1";
            this.osd_panel_1.Size = new Size(801, 542);
            this.osd_panel_1.TabIndex = 0;
            // 
            // OSD_TextBoxClearBtn
            // 
            this.OSD_TextBoxClearBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OSD_TextBoxClearBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OSD_TextBoxClearBtn.BorderColor = Color.DodgerBlue;
            this.OSD_TextBoxClearBtn.BorderRadius = 3;
            this.OSD_TextBoxClearBtn.BorderSize = 0;
            this.OSD_TextBoxClearBtn.Cursor = Cursors.Hand;
            this.OSD_TextBoxClearBtn.Enabled = false;
            this.OSD_TextBoxClearBtn.FlatAppearance.BorderSize = 0;
            this.OSD_TextBoxClearBtn.FlatStyle = FlatStyle.Flat;
            this.OSD_TextBoxClearBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.OSD_TextBoxClearBtn.ForeColor = Color.White;
            this.OSD_TextBoxClearBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.OSD_TextBoxClearBtn.Location = new Point(265, 31);
            this.OSD_TextBoxClearBtn.Name = "OSD_TextBoxClearBtn";
            this.OSD_TextBoxClearBtn.Padding = new Padding(10, 0, 10, 0);
            this.OSD_TextBoxClearBtn.Size = new Size(27, 27);
            this.OSD_TextBoxClearBtn.TabIndex = 2;
            this.OSD_TextBoxClearBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.OSD_TextBoxClearBtn.TextColor = Color.White;
            this.OSD_TextBoxClearBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.OSD_TextBoxClearBtn.UseVisualStyleBackColor = false;
            this.OSD_TextBoxClearBtn.Click += new EventHandler(this.OSD_TextBoxClearBtn_Click);
            // 
            // OSD_SortMode
            // 
            this.OSD_SortMode.AutoSize = true;
            this.OSD_SortMode.BorderRadius = 2F;
            this.OSD_SortMode.BorderThickness = 1F;
            this.OSD_SortMode.CheckedColor = Color.DodgerBlue;
            this.OSD_SortMode.CheckMarkColor = Color.White;
            this.OSD_SortMode.Cursor = Cursors.Hand;
            this.OSD_SortMode.DrawUncheckedFill = false;
            this.OSD_SortMode.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.OSD_SortMode.Location = new Point(9, 62);
            this.OSD_SortMode.Margin = new Padding(0, 3, 3, 3);
            this.OSD_SortMode.MaxBorderRadius = 8F;
            this.OSD_SortMode.MaxBorderThickness = 4F;
            this.OSD_SortMode.Name = "OSD_SortMode";
            this.OSD_SortMode.Size = new Size(113, 21);
            this.OSD_SortMode.TabIndex = 3;
            this.OSD_SortMode.Text = "Tersten sırala";
            this.OSD_SortMode.UncheckedBackColor = Color.Transparent;
            this.OSD_SortMode.UncheckedBorderColor = Color.Gray;
            this.OSD_SortMode.UseVisualStyleBackColor = true;
            this.OSD_SortMode.CheckedChanged += new EventHandler(this.OSD_SortMode_CheckedChanged);
            // 
            // OSD_TYSS
            // 
            this.OSD_TYSS.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.OSD_TYSS.BackColor = Color.Transparent;
            this.OSD_TYSS.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.OSD_TYSS.ImeMode = ImeMode.NoControl;
            this.OSD_TYSS.Location = new Point(488, 21);
            this.OSD_TYSS.Name = "OSD_TYSS";
            this.OSD_TYSS.Size = new Size(300, 25);
            this.OSD_TYSS.TabIndex = 4;
            this.OSD_TYSS.Text = "Yüklü Sürücü";
            this.OSD_TYSS.TextAlign = ContentAlignment.MiddleRight;
            // 
            // OSD_SearchDriverLabel
            // 
            this.OSD_SearchDriverLabel.AutoSize = true;
            this.OSD_SearchDriverLabel.BackColor = Color.Transparent;
            this.OSD_SearchDriverLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.OSD_SearchDriverLabel.ImeMode = ImeMode.NoControl;
            this.OSD_SearchDriverLabel.Location = new Point(9, 10);
            this.OSD_SearchDriverLabel.Name = "OSD_SearchDriverLabel";
            this.OSD_SearchDriverLabel.Size = new Size(81, 19);
            this.OSD_SearchDriverLabel.TabIndex = 0;
            this.OSD_SearchDriverLabel.Text = "Sürücü Ara:";
            // 
            // OSD_DataMainTable
            // 
            this.OSD_DataMainTable.AllowUserToAddRows = false;
            this.OSD_DataMainTable.AllowUserToDeleteRows = false;
            this.OSD_DataMainTable.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.OSD_DataMainTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.OSD_DataMainTable.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.OSD_DataMainTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.OSD_DataMainTable.BackgroundColor = Color.White;
            this.OSD_DataMainTable.BorderStyle = BorderStyle.None;
            this.OSD_DataMainTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            this.OSD_DataMainTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.OSD_DataMainTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.OSD_DataMainTable.Cursor = Cursors.Hand;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            this.OSD_DataMainTable.DefaultCellStyle = dataGridViewCellStyle3;
            this.OSD_DataMainTable.EnableHeadersVisualStyles = false;
            this.OSD_DataMainTable.GridColor = Color.Gray;
            this.OSD_DataMainTable.Location = new Point(12, 89);
            this.OSD_DataMainTable.MultiSelect = false;
            this.OSD_DataMainTable.Name = "OSD_DataMainTable";
            this.OSD_DataMainTable.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            this.OSD_DataMainTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.OSD_DataMainTable.RowHeadersVisible = false;
            this.OSD_DataMainTable.ScrollBars = ScrollBars.Vertical;
            this.OSD_DataMainTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.OSD_DataMainTable.Size = new Size(777, 443);
            this.OSD_DataMainTable.TabIndex = 6;
            this.OSD_DataMainTable.CellDoubleClick += new DataGridViewCellEventHandler(this.OSD_DataMainTable_CellDoubleClick);
            this.OSD_DataMainTable.ColumnHeaderMouseClick += new DataGridViewCellMouseEventHandler(this.OSD_DataMainTable_ColumnHeaderMouseClick);
            this.OSD_DataMainTable.RowPrePaint += new DataGridViewRowPrePaintEventHandler(this.OSD_DataMainTable_RowPrePaint);
            // 
            // OSD_TextBox
            // 
            this.OSD_TextBox.BackColor = Color.WhiteSmoke;
            this.OSD_TextBox.BorderStyle = BorderStyle.FixedSingle;
            this.OSD_TextBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.OSD_TextBox.ForeColor = Color.Black;
            this.OSD_TextBox.Location = new Point(12, 32);
            this.OSD_TextBox.Margin = new Padding(3, 3, 0, 3);
            this.OSD_TextBox.MaxLength = 256;
            this.OSD_TextBox.Name = "OSD_TextBox";
            this.OSD_TextBox.Size = new Size(250, 25);
            this.OSD_TextBox.TabIndex = 1;
            this.OSD_TextBox.TextChanged += new EventHandler(this.OSD_TextBox_TextChanged);
            // 
            // OSD_TYSS_V
            // 
            this.OSD_TYSS_V.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.OSD_TYSS_V.BackColor = Color.Transparent;
            this.OSD_TYSS_V.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.OSD_TYSS_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.OSD_TYSS_V.ImeMode = ImeMode.NoControl;
            this.OSD_TYSS_V.Location = new Point(538, 44);
            this.OSD_TYSS_V.Name = "OSD_TYSS_V";
            this.OSD_TYSS_V.Size = new Size(250, 18);
            this.OSD_TYSS_V.TabIndex = 5;
            this.OSD_TYSS_V.Text = "N/A";
            this.OSD_TYSS_V.TextAlign = ContentAlignment.MiddleRight;
            // 
            // SERVICES
            // 
            this.SERVICES.Controls.Add(this.SERVICE_TLP);
            this.SERVICES.Location = new Point(4, 5);
            this.SERVICES.Name = "SERVICES";
            this.SERVICES.Size = new Size(809, 550);
            this.SERVICES.TabIndex = 12;
            this.SERVICES.Text = "SERVICES";
            this.SERVICES.UseVisualStyleBackColor = true;
            // 
            // SERVICE_TLP
            // 
            this.SERVICE_TLP.ColumnCount = 1;
            this.SERVICE_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.SERVICE_TLP.Controls.Add(this.service_panel_1, 0, 0);
            this.SERVICE_TLP.Dock = DockStyle.Fill;
            this.SERVICE_TLP.Location = new Point(0, 0);
            this.SERVICE_TLP.Name = "SERVICE_TLP";
            this.SERVICE_TLP.Padding = new Padding(2, 3, 2, 3);
            this.SERVICE_TLP.RowCount = 1;
            this.SERVICE_TLP.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.SERVICE_TLP.Size = new Size(809, 550);
            this.SERVICE_TLP.TabIndex = 0;
            // 
            // service_panel_1
            // 
            this.service_panel_1.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.service_panel_1.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.service_panel_1.BackgroundImageLayout = ImageLayout.Zoom;
            this.service_panel_1.Controls.Add(this.SERVICE_TextBoxClearBtn);
            this.service_panel_1.Controls.Add(this.SERVICE_SortMode);
            this.service_panel_1.Controls.Add(this.SERVICE_TYS);
            this.service_panel_1.Controls.Add(this.SERVICE_SearchLabel);
            this.service_panel_1.Controls.Add(this.SERVICE_DataMainTable);
            this.service_panel_1.Controls.Add(this.SERVICE_TextBox);
            this.service_panel_1.Controls.Add(this.SERVICE_TYS_V);
            this.service_panel_1.Location = new Point(4, 4);
            this.service_panel_1.Margin = new Padding(2, 1, 2, 1);
            this.service_panel_1.Name = "service_panel_1";
            this.service_panel_1.Size = new Size(801, 542);
            this.service_panel_1.TabIndex = 0;
            // 
            // SERVICE_TextBoxClearBtn
            // 
            this.SERVICE_TextBoxClearBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SERVICE_TextBoxClearBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SERVICE_TextBoxClearBtn.BorderColor = Color.DodgerBlue;
            this.SERVICE_TextBoxClearBtn.BorderRadius = 3;
            this.SERVICE_TextBoxClearBtn.BorderSize = 0;
            this.SERVICE_TextBoxClearBtn.Cursor = Cursors.Hand;
            this.SERVICE_TextBoxClearBtn.Enabled = false;
            this.SERVICE_TextBoxClearBtn.FlatAppearance.BorderSize = 0;
            this.SERVICE_TextBoxClearBtn.FlatStyle = FlatStyle.Flat;
            this.SERVICE_TextBoxClearBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.SERVICE_TextBoxClearBtn.ForeColor = Color.White;
            this.SERVICE_TextBoxClearBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.SERVICE_TextBoxClearBtn.Location = new Point(265, 31);
            this.SERVICE_TextBoxClearBtn.Name = "SERVICE_TextBoxClearBtn";
            this.SERVICE_TextBoxClearBtn.Padding = new Padding(10, 0, 10, 0);
            this.SERVICE_TextBoxClearBtn.Size = new Size(27, 27);
            this.SERVICE_TextBoxClearBtn.TabIndex = 2;
            this.SERVICE_TextBoxClearBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.SERVICE_TextBoxClearBtn.TextColor = Color.White;
            this.SERVICE_TextBoxClearBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.SERVICE_TextBoxClearBtn.UseVisualStyleBackColor = false;
            this.SERVICE_TextBoxClearBtn.Click += new EventHandler(this.SERVICE_TextBoxClearBtn_Click);
            // 
            // SERVICE_SortMode
            // 
            this.SERVICE_SortMode.AutoSize = true;
            this.SERVICE_SortMode.BorderRadius = 2F;
            this.SERVICE_SortMode.BorderThickness = 1F;
            this.SERVICE_SortMode.CheckedColor = Color.DodgerBlue;
            this.SERVICE_SortMode.CheckMarkColor = Color.White;
            this.SERVICE_SortMode.Cursor = Cursors.Hand;
            this.SERVICE_SortMode.DrawUncheckedFill = false;
            this.SERVICE_SortMode.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.SERVICE_SortMode.Location = new Point(9, 62);
            this.SERVICE_SortMode.Margin = new Padding(0, 3, 3, 3);
            this.SERVICE_SortMode.MaxBorderRadius = 8F;
            this.SERVICE_SortMode.MaxBorderThickness = 4F;
            this.SERVICE_SortMode.Name = "SERVICE_SortMode";
            this.SERVICE_SortMode.Size = new Size(113, 21);
            this.SERVICE_SortMode.TabIndex = 3;
            this.SERVICE_SortMode.Text = "Tersten sırala";
            this.SERVICE_SortMode.UncheckedBackColor = Color.Transparent;
            this.SERVICE_SortMode.UncheckedBorderColor = Color.Gray;
            this.SERVICE_SortMode.UseVisualStyleBackColor = true;
            this.SERVICE_SortMode.CheckedChanged += new EventHandler(this.SERVICES_SortMode_CheckedChanged);
            // 
            // SERVICE_TYS
            // 
            this.SERVICE_TYS.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.SERVICE_TYS.BackColor = Color.Transparent;
            this.SERVICE_TYS.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.SERVICE_TYS.ImeMode = ImeMode.NoControl;
            this.SERVICE_TYS.Location = new Point(488, 21);
            this.SERVICE_TYS.Name = "SERVICE_TYS";
            this.SERVICE_TYS.Size = new Size(300, 25);
            this.SERVICE_TYS.TabIndex = 4;
            this.SERVICE_TYS.Text = "Yüklü Hizmetler";
            this.SERVICE_TYS.TextAlign = ContentAlignment.MiddleRight;
            // 
            // SERVICE_SearchLabel
            // 
            this.SERVICE_SearchLabel.AutoSize = true;
            this.SERVICE_SearchLabel.BackColor = Color.Transparent;
            this.SERVICE_SearchLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.SERVICE_SearchLabel.ImeMode = ImeMode.NoControl;
            this.SERVICE_SearchLabel.Location = new Point(9, 10);
            this.SERVICE_SearchLabel.Name = "SERVICE_SearchLabel";
            this.SERVICE_SearchLabel.Size = new Size(82, 19);
            this.SERVICE_SearchLabel.TabIndex = 0;
            this.SERVICE_SearchLabel.Text = "Hizmet Ara:";
            // 
            // SERVICE_DataMainTable
            // 
            this.SERVICE_DataMainTable.AllowUserToAddRows = false;
            this.SERVICE_DataMainTable.AllowUserToDeleteRows = false;
            this.SERVICE_DataMainTable.AllowUserToResizeRows = false;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.SERVICE_DataMainTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            this.SERVICE_DataMainTable.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.SERVICE_DataMainTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.SERVICE_DataMainTable.BackgroundColor = Color.White;
            this.SERVICE_DataMainTable.BorderStyle = BorderStyle.None;
            this.SERVICE_DataMainTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle6.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            this.SERVICE_DataMainTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.SERVICE_DataMainTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.SERVICE_DataMainTable.Cursor = Cursors.Hand;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.White;
            dataGridViewCellStyle7.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle7.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle7.SelectionForeColor = Color.White;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            this.SERVICE_DataMainTable.DefaultCellStyle = dataGridViewCellStyle7;
            this.SERVICE_DataMainTable.EnableHeadersVisualStyles = false;
            this.SERVICE_DataMainTable.GridColor = Color.Gray;
            this.SERVICE_DataMainTable.Location = new Point(12, 89);
            this.SERVICE_DataMainTable.MultiSelect = false;
            this.SERVICE_DataMainTable.Name = "SERVICE_DataMainTable";
            this.SERVICE_DataMainTable.ReadOnly = true;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.Control;
            dataGridViewCellStyle8.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle8.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            this.SERVICE_DataMainTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.SERVICE_DataMainTable.RowHeadersVisible = false;
            this.SERVICE_DataMainTable.ScrollBars = ScrollBars.Vertical;
            this.SERVICE_DataMainTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.SERVICE_DataMainTable.Size = new Size(777, 443);
            this.SERVICE_DataMainTable.TabIndex = 6;
            this.SERVICE_DataMainTable.CellDoubleClick += new DataGridViewCellEventHandler(this.SERVICE_DataMainTable_CellDoubleClick);
            this.SERVICE_DataMainTable.ColumnHeaderMouseClick += new DataGridViewCellMouseEventHandler(this.SERVICE_DataMainTable_ColumnHeaderMouseClick);
            this.SERVICE_DataMainTable.RowPrePaint += new DataGridViewRowPrePaintEventHandler(this.SERVICE_DataMainTable_RowPrePaint);
            // 
            // SERVICE_TextBox
            // 
            this.SERVICE_TextBox.BackColor = Color.WhiteSmoke;
            this.SERVICE_TextBox.BorderStyle = BorderStyle.FixedSingle;
            this.SERVICE_TextBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.SERVICE_TextBox.ForeColor = Color.Black;
            this.SERVICE_TextBox.Location = new Point(12, 32);
            this.SERVICE_TextBox.Margin = new Padding(3, 3, 0, 3);
            this.SERVICE_TextBox.MaxLength = 256;
            this.SERVICE_TextBox.Name = "SERVICE_TextBox";
            this.SERVICE_TextBox.Size = new Size(250, 25);
            this.SERVICE_TextBox.TabIndex = 1;
            this.SERVICE_TextBox.TextChanged += new EventHandler(this.Services_SearchTextBox_TextChanged);
            // 
            // SERVICE_TYS_V
            // 
            this.SERVICE_TYS_V.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.SERVICE_TYS_V.BackColor = Color.Transparent;
            this.SERVICE_TYS_V.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.SERVICE_TYS_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SERVICE_TYS_V.ImeMode = ImeMode.NoControl;
            this.SERVICE_TYS_V.Location = new Point(538, 44);
            this.SERVICE_TYS_V.Name = "SERVICE_TYS_V";
            this.SERVICE_TYS_V.Size = new Size(250, 18);
            this.SERVICE_TYS_V.TabIndex = 5;
            this.SERVICE_TYS_V.Text = "N/A";
            this.SERVICE_TYS_V.TextAlign = ContentAlignment.MiddleRight;
            // 
            // INSTAPPS
            // 
            this.INSTAPPS.Controls.Add(this.INSTAPPS_TLP);
            this.INSTAPPS.Location = new Point(4, 5);
            this.INSTAPPS.Name = "INSTAPPS";
            this.INSTAPPS.Size = new Size(809, 550);
            this.INSTAPPS.TabIndex = 16;
            this.INSTAPPS.Text = "INSTAPPS";
            this.INSTAPPS.UseVisualStyleBackColor = true;
            // 
            // INSTAPPS_TLP
            // 
            this.INSTAPPS_TLP.ColumnCount = 1;
            this.INSTAPPS_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.INSTAPPS_TLP.Controls.Add(this.instapps_panel_1, 0, 0);
            this.INSTAPPS_TLP.Dock = DockStyle.Fill;
            this.INSTAPPS_TLP.Location = new Point(0, 0);
            this.INSTAPPS_TLP.Name = "INSTAPPS_TLP";
            this.INSTAPPS_TLP.Padding = new Padding(2, 3, 2, 3);
            this.INSTAPPS_TLP.RowCount = 1;
            this.INSTAPPS_TLP.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.INSTAPPS_TLP.Size = new Size(809, 550);
            this.INSTAPPS_TLP.TabIndex = 0;
            // 
            // instapps_panel_1
            // 
            this.instapps_panel_1.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.instapps_panel_1.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.instapps_panel_1.BackgroundImageLayout = ImageLayout.Zoom;
            this.instapps_panel_1.Controls.Add(this.INSTAPPS_TextBoxClearBtn);
            this.instapps_panel_1.Controls.Add(this.INSTAPPS_SortMode);
            this.instapps_panel_1.Controls.Add(this.INSTAPPS_TYUS);
            this.instapps_panel_1.Controls.Add(this.INSTAPPS_SearchAppsLabel);
            this.instapps_panel_1.Controls.Add(this.INSTAPPS_DataMainTable);
            this.instapps_panel_1.Controls.Add(this.INSTAPPS_TextBox);
            this.instapps_panel_1.Controls.Add(this.INSTAPPS_TYUS_V);
            this.instapps_panel_1.Location = new Point(4, 4);
            this.instapps_panel_1.Margin = new Padding(2, 1, 2, 1);
            this.instapps_panel_1.Name = "instapps_panel_1";
            this.instapps_panel_1.Size = new Size(801, 542);
            this.instapps_panel_1.TabIndex = 0;
            // 
            // INSTAPPS_TextBoxClearBtn
            // 
            this.INSTAPPS_TextBoxClearBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.INSTAPPS_TextBoxClearBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.INSTAPPS_TextBoxClearBtn.BorderColor = Color.DodgerBlue;
            this.INSTAPPS_TextBoxClearBtn.BorderRadius = 3;
            this.INSTAPPS_TextBoxClearBtn.BorderSize = 0;
            this.INSTAPPS_TextBoxClearBtn.Cursor = Cursors.Hand;
            this.INSTAPPS_TextBoxClearBtn.Enabled = false;
            this.INSTAPPS_TextBoxClearBtn.FlatAppearance.BorderSize = 0;
            this.INSTAPPS_TextBoxClearBtn.FlatStyle = FlatStyle.Flat;
            this.INSTAPPS_TextBoxClearBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.INSTAPPS_TextBoxClearBtn.ForeColor = Color.White;
            this.INSTAPPS_TextBoxClearBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.INSTAPPS_TextBoxClearBtn.Location = new Point(265, 31);
            this.INSTAPPS_TextBoxClearBtn.Name = "INSTAPPS_TextBoxClearBtn";
            this.INSTAPPS_TextBoxClearBtn.Padding = new Padding(10, 0, 10, 0);
            this.INSTAPPS_TextBoxClearBtn.Size = new Size(27, 27);
            this.INSTAPPS_TextBoxClearBtn.TabIndex = 2;
            this.INSTAPPS_TextBoxClearBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.INSTAPPS_TextBoxClearBtn.TextColor = Color.White;
            this.INSTAPPS_TextBoxClearBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.INSTAPPS_TextBoxClearBtn.UseVisualStyleBackColor = false;
            this.INSTAPPS_TextBoxClearBtn.Click += new EventHandler(this.INSTAPPS_TextBoxClearBtn_Click);
            // 
            // INSTAPPS_SortMode
            // 
            this.INSTAPPS_SortMode.AutoSize = true;
            this.INSTAPPS_SortMode.BorderRadius = 2F;
            this.INSTAPPS_SortMode.BorderThickness = 1F;
            this.INSTAPPS_SortMode.CheckedColor = Color.DodgerBlue;
            this.INSTAPPS_SortMode.CheckMarkColor = Color.White;
            this.INSTAPPS_SortMode.Cursor = Cursors.Hand;
            this.INSTAPPS_SortMode.DrawUncheckedFill = false;
            this.INSTAPPS_SortMode.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.INSTAPPS_SortMode.Location = new Point(9, 62);
            this.INSTAPPS_SortMode.Margin = new Padding(0, 3, 3, 3);
            this.INSTAPPS_SortMode.MaxBorderRadius = 8F;
            this.INSTAPPS_SortMode.MaxBorderThickness = 4F;
            this.INSTAPPS_SortMode.Name = "INSTAPPS_SortMode";
            this.INSTAPPS_SortMode.Size = new Size(113, 21);
            this.INSTAPPS_SortMode.TabIndex = 3;
            this.INSTAPPS_SortMode.Text = "Tersten sırala";
            this.INSTAPPS_SortMode.UncheckedBackColor = Color.Transparent;
            this.INSTAPPS_SortMode.UncheckedBorderColor = Color.Gray;
            this.INSTAPPS_SortMode.UseVisualStyleBackColor = true;
            this.INSTAPPS_SortMode.CheckedChanged += new EventHandler(this.INSTAPPS_SortMode_CheckedChanged);
            // 
            // INSTAPPS_TYUS
            // 
            this.INSTAPPS_TYUS.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.INSTAPPS_TYUS.BackColor = Color.Transparent;
            this.INSTAPPS_TYUS.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.INSTAPPS_TYUS.ImeMode = ImeMode.NoControl;
            this.INSTAPPS_TYUS.Location = new Point(488, 21);
            this.INSTAPPS_TYUS.Name = "INSTAPPS_TYUS";
            this.INSTAPPS_TYUS.Size = new Size(300, 25);
            this.INSTAPPS_TYUS.TabIndex = 4;
            this.INSTAPPS_TYUS.Text = "Yüklü Uygulamalar";
            this.INSTAPPS_TYUS.TextAlign = ContentAlignment.MiddleRight;
            // 
            // INSTAPPS_SearchAppsLabel
            // 
            this.INSTAPPS_SearchAppsLabel.AutoSize = true;
            this.INSTAPPS_SearchAppsLabel.BackColor = Color.Transparent;
            this.INSTAPPS_SearchAppsLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.INSTAPPS_SearchAppsLabel.ImeMode = ImeMode.NoControl;
            this.INSTAPPS_SearchAppsLabel.Location = new Point(9, 10);
            this.INSTAPPS_SearchAppsLabel.Name = "INSTAPPS_SearchAppsLabel";
            this.INSTAPPS_SearchAppsLabel.Size = new Size(100, 19);
            this.INSTAPPS_SearchAppsLabel.TabIndex = 0;
            this.INSTAPPS_SearchAppsLabel.Text = "Uygulama Ara:";
            // 
            // INSTAPPS_DataMainTable
            // 
            this.INSTAPPS_DataMainTable.AllowUserToAddRows = false;
            this.INSTAPPS_DataMainTable.AllowUserToDeleteRows = false;
            this.INSTAPPS_DataMainTable.AllowUserToResizeRows = false;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.INSTAPPS_DataMainTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            this.INSTAPPS_DataMainTable.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.INSTAPPS_DataMainTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.INSTAPPS_DataMainTable.BackgroundColor = Color.White;
            this.INSTAPPS_DataMainTable.BorderStyle = BorderStyle.None;
            this.INSTAPPS_DataMainTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle10.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle10.ForeColor = Color.White;
            dataGridViewCellStyle10.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle10.SelectionForeColor = Color.White;
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            this.INSTAPPS_DataMainTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.INSTAPPS_DataMainTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.INSTAPPS_DataMainTable.Cursor = Cursors.Hand;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = Color.White;
            dataGridViewCellStyle11.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle11.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle11.SelectionForeColor = Color.White;
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.False;
            this.INSTAPPS_DataMainTable.DefaultCellStyle = dataGridViewCellStyle11;
            this.INSTAPPS_DataMainTable.EnableHeadersVisualStyles = false;
            this.INSTAPPS_DataMainTable.GridColor = Color.Gray;
            this.INSTAPPS_DataMainTable.Location = new Point(12, 89);
            this.INSTAPPS_DataMainTable.MultiSelect = false;
            this.INSTAPPS_DataMainTable.Name = "INSTAPPS_DataMainTable";
            this.INSTAPPS_DataMainTable.ReadOnly = true;
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = SystemColors.Control;
            dataGridViewCellStyle12.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle12.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle12.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.True;
            this.INSTAPPS_DataMainTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.INSTAPPS_DataMainTable.RowHeadersVisible = false;
            this.INSTAPPS_DataMainTable.ScrollBars = ScrollBars.Vertical;
            this.INSTAPPS_DataMainTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.INSTAPPS_DataMainTable.Size = new Size(777, 443);
            this.INSTAPPS_DataMainTable.TabIndex = 6;
            this.INSTAPPS_DataMainTable.CellDoubleClick += new DataGridViewCellEventHandler(this.INSTAPPS_DataMainTable_CellDoubleClick);
            this.INSTAPPS_DataMainTable.CellPainting += new DataGridViewCellPaintingEventHandler(this.INSTAPPS_DataMainTable_CellPainting);
            this.INSTAPPS_DataMainTable.ColumnHeaderMouseClick += new DataGridViewCellMouseEventHandler(this.INSTAPPS_DataMainTable_ColumnHeaderMouseClick);
            this.INSTAPPS_DataMainTable.RowPrePaint += new DataGridViewRowPrePaintEventHandler(this.INSTAPPS_DataMainTable_RowPrePaint);
            // 
            // INSTAPPS_TextBox
            // 
            this.INSTAPPS_TextBox.BackColor = Color.WhiteSmoke;
            this.INSTAPPS_TextBox.BorderStyle = BorderStyle.FixedSingle;
            this.INSTAPPS_TextBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.INSTAPPS_TextBox.ForeColor = Color.Black;
            this.INSTAPPS_TextBox.Location = new Point(12, 32);
            this.INSTAPPS_TextBox.Margin = new Padding(3, 3, 0, 3);
            this.INSTAPPS_TextBox.MaxLength = 256;
            this.INSTAPPS_TextBox.Name = "INSTAPPS_TextBox";
            this.INSTAPPS_TextBox.Size = new Size(250, 25);
            this.INSTAPPS_TextBox.TabIndex = 1;
            this.INSTAPPS_TextBox.TextChanged += new EventHandler(this.INSTAPPS_TextBox_TextChanged);
            // 
            // INSTAPPS_TYUS_V
            // 
            this.INSTAPPS_TYUS_V.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.INSTAPPS_TYUS_V.BackColor = Color.Transparent;
            this.INSTAPPS_TYUS_V.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.INSTAPPS_TYUS_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.INSTAPPS_TYUS_V.ImeMode = ImeMode.NoControl;
            this.INSTAPPS_TYUS_V.Location = new Point(538, 44);
            this.INSTAPPS_TYUS_V.Name = "INSTAPPS_TYUS_V";
            this.INSTAPPS_TYUS_V.Size = new Size(250, 18);
            this.INSTAPPS_TYUS_V.TabIndex = 5;
            this.INSTAPPS_TYUS_V.Text = "N/A";
            this.INSTAPPS_TYUS_V.TextAlign = ContentAlignment.MiddleRight;
            // 
            // EXPORT
            // 
            this.EXPORT.Controls.Add(this.EXPORT_TLP);
            this.EXPORT.Location = new Point(4, 5);
            this.EXPORT.Name = "EXPORT";
            this.EXPORT.Size = new Size(809, 550);
            this.EXPORT.TabIndex = 15;
            this.EXPORT.Text = "EXPORT";
            this.EXPORT.UseVisualStyleBackColor = true;
            // 
            // EXPORT_TLP
            // 
            this.EXPORT_TLP.AutoSize = true;
            this.EXPORT_TLP.ColumnCount = 1;
            this.EXPORT_TLP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.EXPORT_TLP.Controls.Add(this.print_panel_1, 0, 0);
            this.EXPORT_TLP.Controls.Add(this.print_panel_2, 0, 1);
            this.EXPORT_TLP.Dock = DockStyle.Top;
            this.EXPORT_TLP.Location = new Point(0, 0);
            this.EXPORT_TLP.Name = "EXPORT_TLP";
            this.EXPORT_TLP.Padding = new Padding(2, 3, 2, 3);
            this.EXPORT_TLP.RowCount = 2;
            this.EXPORT_TLP.RowStyles.Add(new RowStyle());
            this.EXPORT_TLP.RowStyles.Add(new RowStyle());
            this.EXPORT_TLP.Size = new Size(809, 491);
            this.EXPORT_TLP.TabIndex = 0;
            // 
            // print_panel_1
            // 
            this.print_panel_1.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.print_panel_1.Controls.Add(this.EXPORT_ModeSelector_List);
            this.print_panel_1.Controls.Add(this.Export_ModeTitle);
            this.print_panel_1.Controls.Add(this.EXPORT_CB_FLP);
            this.print_panel_1.Controls.Add(this.EXPORT_StartEngineBtn);
            this.print_panel_1.Controls.Add(this.EXPORT_Selector_List);
            this.print_panel_1.Controls.Add(this.EXPORT_ProgressBGPanel);
            this.print_panel_1.Controls.Add(this.EXPORT_Selector);
            this.print_panel_1.Controls.Add(this.EXPORT_ProgessLabel);
            this.print_panel_1.Dock = DockStyle.Top;
            this.print_panel_1.Location = new Point(4, 4);
            this.print_panel_1.Margin = new Padding(2, 1, 2, 1);
            this.print_panel_1.Name = "print_panel_1";
            this.print_panel_1.Padding = new Padding(12);
            this.print_panel_1.Size = new Size(801, 230);
            this.print_panel_1.TabIndex = 0;
            // 
            // EXPORT_ModeSelector_List
            // 
            this.EXPORT_ModeSelector_List.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.EXPORT_ModeSelector_List.Cursor = Cursors.Hand;
            this.EXPORT_ModeSelector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.EXPORT_ModeSelector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.EXPORT_ModeSelector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.EXPORT_ModeSelector_List.FormattingEnabled = true;
            this.EXPORT_ModeSelector_List.ItemHeight = 27;
            this.EXPORT_ModeSelector_List.Location = new Point(489, 42);
            this.EXPORT_ModeSelector_List.Margin = new Padding(3, 3, 3, 15);
            this.EXPORT_ModeSelector_List.Name = "EXPORT_ModeSelector_List";
            this.EXPORT_ModeSelector_List.Size = new Size(300, 33);
            this.EXPORT_ModeSelector_List.TabIndex = 3;
            this.EXPORT_ModeSelector_List.SelectedIndexChanged += new EventHandler(this.EXPORT_ModeSelector_List_SelectedIndexChanged);
            // 
            // Export_ModeTitle
            // 
            this.Export_ModeTitle.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.Export_ModeTitle.BackColor = Color.Transparent;
            this.Export_ModeTitle.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.Export_ModeTitle.ImeMode = ImeMode.NoControl;
            this.Export_ModeTitle.Location = new Point(354, 12);
            this.Export_ModeTitle.Margin = new Padding(3, 0, 3, 7);
            this.Export_ModeTitle.Name = "Export_ModeTitle";
            this.Export_ModeTitle.Size = new Size(435, 20);
            this.Export_ModeTitle.TabIndex = 1;
            this.Export_ModeTitle.Text = "Yazdırılacak Bölümleri Seçiniz:";
            this.Export_ModeTitle.TextAlign = ContentAlignment.MiddleRight;
            // 
            // EXPORT_CB_FLP
            // 
            this.EXPORT_CB_FLP.Anchor = ((AnchorStyles)(((AnchorStyles.Bottom | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.EXPORT_CB_FLP.BackColor = Color.White;
            this.EXPORT_CB_FLP.BorderRadius = 7;
            this.EXPORT_CB_FLP.Controls.Add(this.EXPORT_CB_OS);
            this.EXPORT_CB_FLP.Controls.Add(this.EXPORT_CB_MB);
            this.EXPORT_CB_FLP.Controls.Add(this.EXPORT_CB_CPU);
            this.EXPORT_CB_FLP.Controls.Add(this.EXPORT_CB_RAM);
            this.EXPORT_CB_FLP.Controls.Add(this.EXPORT_CB_GPU);
            this.EXPORT_CB_FLP.Controls.Add(this.EXPORT_CB_STORAGE);
            this.EXPORT_CB_FLP.Controls.Add(this.EXPORT_CB_NETWORK);
            this.EXPORT_CB_FLP.Controls.Add(this.EXPORT_CB_USB);
            this.EXPORT_CB_FLP.Controls.Add(this.EXPORT_CB_SOUND);
            this.EXPORT_CB_FLP.Controls.Add(this.EXPORT_CB_BATTERY);
            this.EXPORT_CB_FLP.Controls.Add(this.EXPORT_CB_DRIVERS);
            this.EXPORT_CB_FLP.Controls.Add(this.EXPORT_CB_SERVICES);
            this.EXPORT_CB_FLP.Controls.Add(this.EXPORT_CB_APPS);
            this.EXPORT_CB_FLP.Location = new Point(364, 88);
            this.EXPORT_CB_FLP.Margin = new Padding(3, 3, 3, 0);
            this.EXPORT_CB_FLP.Name = "EXPORT_CB_FLP";
            this.EXPORT_CB_FLP.Padding = new Padding(5);
            this.EXPORT_CB_FLP.Size = new Size(425, 130);
            this.EXPORT_CB_FLP.TabIndex = 4;
            // 
            // EXPORT_CB_OS
            // 
            this.EXPORT_CB_OS.AutoSize = true;
            this.EXPORT_CB_OS.BorderRadius = 2F;
            this.EXPORT_CB_OS.BorderThickness = 1F;
            this.EXPORT_CB_OS.Checked = true;
            this.EXPORT_CB_OS.CheckedColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_CB_OS.CheckMarkColor = Color.White;
            this.EXPORT_CB_OS.CheckState = CheckState.Checked;
            this.EXPORT_CB_OS.Cursor = Cursors.Hand;
            this.EXPORT_CB_OS.DrawUncheckedFill = false;
            this.EXPORT_CB_OS.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.EXPORT_CB_OS.Location = new Point(9, 9);
            this.EXPORT_CB_OS.Margin = new Padding(4);
            this.EXPORT_CB_OS.MaxBorderRadius = 8F;
            this.EXPORT_CB_OS.MaxBorderThickness = 4F;
            this.EXPORT_CB_OS.Name = "EXPORT_CB_OS";
            this.EXPORT_CB_OS.Size = new Size(51, 21);
            this.EXPORT_CB_OS.TabIndex = 0;
            this.EXPORT_CB_OS.Text = "OS";
            this.EXPORT_CB_OS.UncheckedBackColor = Color.Transparent;
            this.EXPORT_CB_OS.UncheckedBorderColor = Color.Gray;
            this.EXPORT_CB_OS.UseVisualStyleBackColor = true;
            // 
            // EXPORT_CB_MB
            // 
            this.EXPORT_CB_MB.AutoSize = true;
            this.EXPORT_CB_MB.BorderRadius = 2F;
            this.EXPORT_CB_MB.BorderThickness = 1F;
            this.EXPORT_CB_MB.Checked = true;
            this.EXPORT_CB_MB.CheckedColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_CB_MB.CheckMarkColor = Color.White;
            this.EXPORT_CB_MB.CheckState = CheckState.Checked;
            this.EXPORT_CB_MB.Cursor = Cursors.Hand;
            this.EXPORT_CB_MB.DrawUncheckedFill = false;
            this.EXPORT_CB_MB.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.EXPORT_CB_MB.Location = new Point(68, 9);
            this.EXPORT_CB_MB.Margin = new Padding(4);
            this.EXPORT_CB_MB.MaxBorderRadius = 8F;
            this.EXPORT_CB_MB.MaxBorderThickness = 4F;
            this.EXPORT_CB_MB.Name = "EXPORT_CB_MB";
            this.EXPORT_CB_MB.Size = new Size(54, 21);
            this.EXPORT_CB_MB.TabIndex = 1;
            this.EXPORT_CB_MB.Text = "MB";
            this.EXPORT_CB_MB.UncheckedBackColor = Color.Transparent;
            this.EXPORT_CB_MB.UncheckedBorderColor = Color.Gray;
            this.EXPORT_CB_MB.UseVisualStyleBackColor = true;
            // 
            // EXPORT_CB_CPU
            // 
            this.EXPORT_CB_CPU.AutoSize = true;
            this.EXPORT_CB_CPU.BorderRadius = 2F;
            this.EXPORT_CB_CPU.BorderThickness = 1F;
            this.EXPORT_CB_CPU.Checked = true;
            this.EXPORT_CB_CPU.CheckedColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_CB_CPU.CheckMarkColor = Color.White;
            this.EXPORT_CB_CPU.CheckState = CheckState.Checked;
            this.EXPORT_CB_CPU.Cursor = Cursors.Hand;
            this.EXPORT_CB_CPU.DrawUncheckedFill = false;
            this.EXPORT_CB_CPU.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.EXPORT_CB_CPU.Location = new Point(130, 9);
            this.EXPORT_CB_CPU.Margin = new Padding(4);
            this.EXPORT_CB_CPU.MaxBorderRadius = 8F;
            this.EXPORT_CB_CPU.MaxBorderThickness = 4F;
            this.EXPORT_CB_CPU.Name = "EXPORT_CB_CPU";
            this.EXPORT_CB_CPU.Size = new Size(58, 21);
            this.EXPORT_CB_CPU.TabIndex = 2;
            this.EXPORT_CB_CPU.Text = "Cpu";
            this.EXPORT_CB_CPU.UncheckedBackColor = Color.Transparent;
            this.EXPORT_CB_CPU.UncheckedBorderColor = Color.Gray;
            this.EXPORT_CB_CPU.UseVisualStyleBackColor = true;
            // 
            // EXPORT_CB_RAM
            // 
            this.EXPORT_CB_RAM.AutoSize = true;
            this.EXPORT_CB_RAM.BorderRadius = 2F;
            this.EXPORT_CB_RAM.BorderThickness = 1F;
            this.EXPORT_CB_RAM.Checked = true;
            this.EXPORT_CB_RAM.CheckedColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_CB_RAM.CheckMarkColor = Color.White;
            this.EXPORT_CB_RAM.CheckState = CheckState.Checked;
            this.EXPORT_CB_RAM.Cursor = Cursors.Hand;
            this.EXPORT_CB_RAM.DrawUncheckedFill = false;
            this.EXPORT_CB_RAM.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.EXPORT_CB_RAM.Location = new Point(196, 9);
            this.EXPORT_CB_RAM.Margin = new Padding(4);
            this.EXPORT_CB_RAM.MaxBorderRadius = 8F;
            this.EXPORT_CB_RAM.MaxBorderThickness = 4F;
            this.EXPORT_CB_RAM.Name = "EXPORT_CB_RAM";
            this.EXPORT_CB_RAM.Size = new Size(61, 21);
            this.EXPORT_CB_RAM.TabIndex = 3;
            this.EXPORT_CB_RAM.Text = "Ram";
            this.EXPORT_CB_RAM.UncheckedBackColor = Color.Transparent;
            this.EXPORT_CB_RAM.UncheckedBorderColor = Color.Gray;
            this.EXPORT_CB_RAM.UseVisualStyleBackColor = true;
            // 
            // EXPORT_CB_GPU
            // 
            this.EXPORT_CB_GPU.AutoSize = true;
            this.EXPORT_CB_GPU.BorderRadius = 2F;
            this.EXPORT_CB_GPU.BorderThickness = 1F;
            this.EXPORT_CB_GPU.Checked = true;
            this.EXPORT_CB_GPU.CheckedColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_CB_GPU.CheckMarkColor = Color.White;
            this.EXPORT_CB_GPU.CheckState = CheckState.Checked;
            this.EXPORT_CB_GPU.Cursor = Cursors.Hand;
            this.EXPORT_CB_GPU.DrawUncheckedFill = false;
            this.EXPORT_CB_GPU.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.EXPORT_CB_GPU.Location = new Point(265, 9);
            this.EXPORT_CB_GPU.Margin = new Padding(4);
            this.EXPORT_CB_GPU.MaxBorderRadius = 8F;
            this.EXPORT_CB_GPU.MaxBorderThickness = 4F;
            this.EXPORT_CB_GPU.Name = "EXPORT_CB_GPU";
            this.EXPORT_CB_GPU.Size = new Size(60, 21);
            this.EXPORT_CB_GPU.TabIndex = 4;
            this.EXPORT_CB_GPU.Text = "GPU";
            this.EXPORT_CB_GPU.UncheckedBackColor = Color.Transparent;
            this.EXPORT_CB_GPU.UncheckedBorderColor = Color.Gray;
            this.EXPORT_CB_GPU.UseVisualStyleBackColor = true;
            // 
            // EXPORT_CB_STORAGE
            // 
            this.EXPORT_CB_STORAGE.AutoSize = true;
            this.EXPORT_CB_STORAGE.BorderRadius = 2F;
            this.EXPORT_CB_STORAGE.BorderThickness = 1F;
            this.EXPORT_CB_STORAGE.Checked = true;
            this.EXPORT_CB_STORAGE.CheckedColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_CB_STORAGE.CheckMarkColor = Color.White;
            this.EXPORT_CB_STORAGE.CheckState = CheckState.Checked;
            this.EXPORT_CB_STORAGE.Cursor = Cursors.Hand;
            this.EXPORT_CB_STORAGE.DrawUncheckedFill = false;
            this.EXPORT_CB_STORAGE.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.EXPORT_CB_STORAGE.Location = new Point(333, 9);
            this.EXPORT_CB_STORAGE.Margin = new Padding(4);
            this.EXPORT_CB_STORAGE.MaxBorderRadius = 8F;
            this.EXPORT_CB_STORAGE.MaxBorderThickness = 4F;
            this.EXPORT_CB_STORAGE.Name = "EXPORT_CB_STORAGE";
            this.EXPORT_CB_STORAGE.Size = new Size(81, 21);
            this.EXPORT_CB_STORAGE.TabIndex = 5;
            this.EXPORT_CB_STORAGE.Text = "Storage";
            this.EXPORT_CB_STORAGE.UncheckedBackColor = Color.Transparent;
            this.EXPORT_CB_STORAGE.UncheckedBorderColor = Color.Gray;
            this.EXPORT_CB_STORAGE.UseVisualStyleBackColor = true;
            // 
            // EXPORT_CB_NETWORK
            // 
            this.EXPORT_CB_NETWORK.AutoSize = true;
            this.EXPORT_CB_NETWORK.BorderRadius = 2F;
            this.EXPORT_CB_NETWORK.BorderThickness = 1F;
            this.EXPORT_CB_NETWORK.Checked = true;
            this.EXPORT_CB_NETWORK.CheckedColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_CB_NETWORK.CheckMarkColor = Color.White;
            this.EXPORT_CB_NETWORK.CheckState = CheckState.Checked;
            this.EXPORT_CB_NETWORK.Cursor = Cursors.Hand;
            this.EXPORT_CB_NETWORK.DrawUncheckedFill = false;
            this.EXPORT_CB_NETWORK.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.EXPORT_CB_NETWORK.Location = new Point(9, 38);
            this.EXPORT_CB_NETWORK.Margin = new Padding(4);
            this.EXPORT_CB_NETWORK.MaxBorderRadius = 8F;
            this.EXPORT_CB_NETWORK.MaxBorderThickness = 4F;
            this.EXPORT_CB_NETWORK.Name = "EXPORT_CB_NETWORK";
            this.EXPORT_CB_NETWORK.Size = new Size(86, 21);
            this.EXPORT_CB_NETWORK.TabIndex = 6;
            this.EXPORT_CB_NETWORK.Text = "Network";
            this.EXPORT_CB_NETWORK.UncheckedBackColor = Color.Transparent;
            this.EXPORT_CB_NETWORK.UncheckedBorderColor = Color.Gray;
            this.EXPORT_CB_NETWORK.UseVisualStyleBackColor = true;
            // 
            // EXPORT_CB_USB
            // 
            this.EXPORT_CB_USB.AutoSize = true;
            this.EXPORT_CB_USB.BorderRadius = 2F;
            this.EXPORT_CB_USB.BorderThickness = 1F;
            this.EXPORT_CB_USB.Checked = true;
            this.EXPORT_CB_USB.CheckedColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_CB_USB.CheckMarkColor = Color.White;
            this.EXPORT_CB_USB.CheckState = CheckState.Checked;
            this.EXPORT_CB_USB.Cursor = Cursors.Hand;
            this.EXPORT_CB_USB.DrawUncheckedFill = false;
            this.EXPORT_CB_USB.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.EXPORT_CB_USB.Location = new Point(103, 38);
            this.EXPORT_CB_USB.Margin = new Padding(4);
            this.EXPORT_CB_USB.MaxBorderRadius = 8F;
            this.EXPORT_CB_USB.MaxBorderThickness = 4F;
            this.EXPORT_CB_USB.Name = "EXPORT_CB_USB";
            this.EXPORT_CB_USB.Size = new Size(58, 21);
            this.EXPORT_CB_USB.TabIndex = 7;
            this.EXPORT_CB_USB.Text = "USB";
            this.EXPORT_CB_USB.UncheckedBackColor = Color.Transparent;
            this.EXPORT_CB_USB.UncheckedBorderColor = Color.Gray;
            this.EXPORT_CB_USB.UseVisualStyleBackColor = true;
            // 
            // EXPORT_CB_SOUND
            // 
            this.EXPORT_CB_SOUND.AutoSize = true;
            this.EXPORT_CB_SOUND.BorderRadius = 2F;
            this.EXPORT_CB_SOUND.BorderThickness = 1F;
            this.EXPORT_CB_SOUND.Checked = true;
            this.EXPORT_CB_SOUND.CheckedColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_CB_SOUND.CheckMarkColor = Color.White;
            this.EXPORT_CB_SOUND.CheckState = CheckState.Checked;
            this.EXPORT_CB_SOUND.Cursor = Cursors.Hand;
            this.EXPORT_CB_SOUND.DrawUncheckedFill = false;
            this.EXPORT_CB_SOUND.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.EXPORT_CB_SOUND.Location = new Point(169, 38);
            this.EXPORT_CB_SOUND.Margin = new Padding(4);
            this.EXPORT_CB_SOUND.MaxBorderRadius = 8F;
            this.EXPORT_CB_SOUND.MaxBorderThickness = 4F;
            this.EXPORT_CB_SOUND.Name = "EXPORT_CB_SOUND";
            this.EXPORT_CB_SOUND.Size = new Size(73, 21);
            this.EXPORT_CB_SOUND.TabIndex = 8;
            this.EXPORT_CB_SOUND.Text = "Sound";
            this.EXPORT_CB_SOUND.UncheckedBackColor = Color.Transparent;
            this.EXPORT_CB_SOUND.UncheckedBorderColor = Color.Gray;
            this.EXPORT_CB_SOUND.UseVisualStyleBackColor = true;
            // 
            // EXPORT_CB_BATTERY
            // 
            this.EXPORT_CB_BATTERY.AutoSize = true;
            this.EXPORT_CB_BATTERY.BorderRadius = 2F;
            this.EXPORT_CB_BATTERY.BorderThickness = 1F;
            this.EXPORT_CB_BATTERY.Checked = true;
            this.EXPORT_CB_BATTERY.CheckedColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_CB_BATTERY.CheckMarkColor = Color.White;
            this.EXPORT_CB_BATTERY.CheckState = CheckState.Checked;
            this.EXPORT_CB_BATTERY.Cursor = Cursors.Hand;
            this.EXPORT_CB_BATTERY.DrawUncheckedFill = false;
            this.EXPORT_CB_BATTERY.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.EXPORT_CB_BATTERY.Location = new Point(250, 38);
            this.EXPORT_CB_BATTERY.Margin = new Padding(4);
            this.EXPORT_CB_BATTERY.MaxBorderRadius = 8F;
            this.EXPORT_CB_BATTERY.MaxBorderThickness = 4F;
            this.EXPORT_CB_BATTERY.Name = "EXPORT_CB_BATTERY";
            this.EXPORT_CB_BATTERY.Size = new Size(79, 21);
            this.EXPORT_CB_BATTERY.TabIndex = 9;
            this.EXPORT_CB_BATTERY.Text = "Battery";
            this.EXPORT_CB_BATTERY.UncheckedBackColor = Color.Transparent;
            this.EXPORT_CB_BATTERY.UncheckedBorderColor = Color.Gray;
            this.EXPORT_CB_BATTERY.UseVisualStyleBackColor = true;
            // 
            // EXPORT_CB_DRIVERS
            // 
            this.EXPORT_CB_DRIVERS.AutoSize = true;
            this.EXPORT_CB_DRIVERS.BorderRadius = 2F;
            this.EXPORT_CB_DRIVERS.BorderThickness = 1F;
            this.EXPORT_CB_DRIVERS.Checked = true;
            this.EXPORT_CB_DRIVERS.CheckedColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_CB_DRIVERS.CheckMarkColor = Color.White;
            this.EXPORT_CB_DRIVERS.CheckState = CheckState.Checked;
            this.EXPORT_CB_DRIVERS.Cursor = Cursors.Hand;
            this.EXPORT_CB_DRIVERS.DrawUncheckedFill = false;
            this.EXPORT_CB_DRIVERS.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.EXPORT_CB_DRIVERS.Location = new Point(337, 38);
            this.EXPORT_CB_DRIVERS.Margin = new Padding(4);
            this.EXPORT_CB_DRIVERS.MaxBorderRadius = 8F;
            this.EXPORT_CB_DRIVERS.MaxBorderThickness = 4F;
            this.EXPORT_CB_DRIVERS.Name = "EXPORT_CB_DRIVERS";
            this.EXPORT_CB_DRIVERS.Size = new Size(76, 21);
            this.EXPORT_CB_DRIVERS.TabIndex = 10;
            this.EXPORT_CB_DRIVERS.Text = "Drivers";
            this.EXPORT_CB_DRIVERS.UncheckedBackColor = Color.Transparent;
            this.EXPORT_CB_DRIVERS.UncheckedBorderColor = Color.Gray;
            this.EXPORT_CB_DRIVERS.UseVisualStyleBackColor = true;
            // 
            // EXPORT_CB_SERVICES
            // 
            this.EXPORT_CB_SERVICES.AutoSize = true;
            this.EXPORT_CB_SERVICES.BorderRadius = 2F;
            this.EXPORT_CB_SERVICES.BorderThickness = 1F;
            this.EXPORT_CB_SERVICES.Checked = true;
            this.EXPORT_CB_SERVICES.CheckedColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_CB_SERVICES.CheckMarkColor = Color.White;
            this.EXPORT_CB_SERVICES.CheckState = CheckState.Checked;
            this.EXPORT_CB_SERVICES.Cursor = Cursors.Hand;
            this.EXPORT_CB_SERVICES.DrawUncheckedFill = false;
            this.EXPORT_CB_SERVICES.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.EXPORT_CB_SERVICES.Location = new Point(9, 67);
            this.EXPORT_CB_SERVICES.Margin = new Padding(4);
            this.EXPORT_CB_SERVICES.MaxBorderRadius = 8F;
            this.EXPORT_CB_SERVICES.MaxBorderThickness = 4F;
            this.EXPORT_CB_SERVICES.Name = "EXPORT_CB_SERVICES";
            this.EXPORT_CB_SERVICES.Size = new Size(83, 21);
            this.EXPORT_CB_SERVICES.TabIndex = 11;
            this.EXPORT_CB_SERVICES.Text = "Services";
            this.EXPORT_CB_SERVICES.UncheckedBackColor = Color.Transparent;
            this.EXPORT_CB_SERVICES.UncheckedBorderColor = Color.Gray;
            this.EXPORT_CB_SERVICES.UseVisualStyleBackColor = true;
            // 
            // EXPORT_CB_APPS
            // 
            this.EXPORT_CB_APPS.AutoSize = true;
            this.EXPORT_CB_APPS.BorderRadius = 2F;
            this.EXPORT_CB_APPS.BorderThickness = 1F;
            this.EXPORT_CB_APPS.Checked = true;
            this.EXPORT_CB_APPS.CheckedColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_CB_APPS.CheckMarkColor = Color.White;
            this.EXPORT_CB_APPS.CheckState = CheckState.Checked;
            this.EXPORT_CB_APPS.Cursor = Cursors.Hand;
            this.EXPORT_CB_APPS.DrawUncheckedFill = false;
            this.EXPORT_CB_APPS.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.EXPORT_CB_APPS.Location = new Point(100, 67);
            this.EXPORT_CB_APPS.Margin = new Padding(4);
            this.EXPORT_CB_APPS.MaxBorderRadius = 8F;
            this.EXPORT_CB_APPS.MaxBorderThickness = 4F;
            this.EXPORT_CB_APPS.Name = "EXPORT_CB_APPS";
            this.EXPORT_CB_APPS.Size = new Size(65, 21);
            this.EXPORT_CB_APPS.TabIndex = 12;
            this.EXPORT_CB_APPS.Text = "Apps";
            this.EXPORT_CB_APPS.UncheckedBackColor = Color.Transparent;
            this.EXPORT_CB_APPS.UncheckedBorderColor = Color.Gray;
            this.EXPORT_CB_APPS.UseVisualStyleBackColor = true;
            // 
            // EXPORT_StartEngineBtn
            // 
            this.EXPORT_StartEngineBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_StartEngineBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_StartEngineBtn.BorderColor = Color.DodgerBlue;
            this.EXPORT_StartEngineBtn.BorderRadius = 10;
            this.EXPORT_StartEngineBtn.BorderSize = 0;
            this.EXPORT_StartEngineBtn.Cursor = Cursors.Hand;
            this.EXPORT_StartEngineBtn.FlatAppearance.BorderSize = 0;
            this.EXPORT_StartEngineBtn.FlatStyle = FlatStyle.Flat;
            this.EXPORT_StartEngineBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.EXPORT_StartEngineBtn.ForeColor = Color.White;
            this.EXPORT_StartEngineBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.EXPORT_StartEngineBtn.Location = new Point(10, 88);
            this.EXPORT_StartEngineBtn.Margin = new Padding(3, 3, 3, 10);
            this.EXPORT_StartEngineBtn.Name = "EXPORT_StartEngineBtn";
            this.EXPORT_StartEngineBtn.Padding = new Padding(10, 0, 10, 0);
            this.EXPORT_StartEngineBtn.Size = new Size(300, 36);
            this.EXPORT_StartEngineBtn.TabIndex = 5;
            this.EXPORT_StartEngineBtn.Text = "Print Engine Button";
            this.EXPORT_StartEngineBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.EXPORT_StartEngineBtn.TextColor = Color.White;
            this.EXPORT_StartEngineBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.EXPORT_StartEngineBtn.UseVisualStyleBackColor = false;
            this.EXPORT_StartEngineBtn.Click += new EventHandler(this.EXPORT_StartEngineBtn_Click);
            // 
            // EXPORT_Selector_List
            // 
            this.EXPORT_Selector_List.Cursor = Cursors.Hand;
            this.EXPORT_Selector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.EXPORT_Selector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.EXPORT_Selector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.EXPORT_Selector_List.FormattingEnabled = true;
            this.EXPORT_Selector_List.ItemHeight = 27;
            this.EXPORT_Selector_List.Location = new Point(10, 42);
            this.EXPORT_Selector_List.Margin = new Padding(3, 3, 45, 15);
            this.EXPORT_Selector_List.Name = "EXPORT_Selector_List";
            this.EXPORT_Selector_List.Size = new Size(300, 33);
            this.EXPORT_Selector_List.TabIndex = 2;
            // 
            // EXPORT_ProgressBGPanel
            // 
            this.EXPORT_ProgressBGPanel.BackColor = Color.White;
            this.EXPORT_ProgressBGPanel.BorderColor = Color.DodgerBlue;
            this.EXPORT_ProgressBGPanel.BorderRadius = 4;
            this.EXPORT_ProgressBGPanel.BorderSize = 0;
            this.EXPORT_ProgressBGPanel.Controls.Add(this.EXPORT_ProgressFEPanel);
            this.EXPORT_ProgressBGPanel.Location = new Point(10, 137);
            this.EXPORT_ProgressBGPanel.Margin = new Padding(3, 3, 3, 10);
            this.EXPORT_ProgressBGPanel.Name = "EXPORT_ProgressBGPanel";
            this.EXPORT_ProgressBGPanel.Size = new Size(300, 9);
            this.EXPORT_ProgressBGPanel.TabIndex = 6;
            this.EXPORT_ProgressBGPanel.Visible = false;
            // 
            // EXPORT_ProgressFEPanel
            // 
            this.EXPORT_ProgressFEPanel.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_ProgressFEPanel.BorderColor = Color.DodgerBlue;
            this.EXPORT_ProgressFEPanel.BorderRadius = 4;
            this.EXPORT_ProgressFEPanel.BorderSize = 0;
            this.EXPORT_ProgressFEPanel.Dock = DockStyle.Left;
            this.EXPORT_ProgressFEPanel.Location = new Point(0, 0);
            this.EXPORT_ProgressFEPanel.Name = "EXPORT_ProgressFEPanel";
            this.EXPORT_ProgressFEPanel.Size = new Size(0, 9);
            this.EXPORT_ProgressFEPanel.TabIndex = 0;
            // 
            // EXPORT_Selector
            // 
            this.EXPORT_Selector.AutoSize = true;
            this.EXPORT_Selector.BackColor = Color.Transparent;
            this.EXPORT_Selector.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.EXPORT_Selector.ImeMode = ImeMode.NoControl;
            this.EXPORT_Selector.Location = new Point(6, 12);
            this.EXPORT_Selector.Margin = new Padding(3, 0, 3, 7);
            this.EXPORT_Selector.Name = "EXPORT_Selector";
            this.EXPORT_Selector.Size = new Size(156, 20);
            this.EXPORT_Selector.TabIndex = 0;
            this.EXPORT_Selector.Text = "Yazdırma Tipi Seçiniz:";
            // 
            // EXPORT_ProgessLabel
            // 
            this.EXPORT_ProgessLabel.BackColor = Color.Transparent;
            this.EXPORT_ProgessLabel.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.EXPORT_ProgessLabel.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_ProgessLabel.ImeMode = ImeMode.NoControl;
            this.EXPORT_ProgessLabel.Location = new Point(10, 159);
            this.EXPORT_ProgessLabel.Margin = new Padding(3, 3, 3, 0);
            this.EXPORT_ProgessLabel.Name = "EXPORT_ProgessLabel";
            this.EXPORT_ProgessLabel.Size = new Size(300, 49);
            this.EXPORT_ProgessLabel.TabIndex = 7;
            this.EXPORT_ProgessLabel.Text = "N/A";
            this.EXPORT_ProgessLabel.Visible = false;
            // 
            // print_panel_2
            // 
            this.print_panel_2.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.print_panel_2.Controls.Add(this.EXPORT_Donate);
            this.print_panel_2.Controls.Add(this.EXPORT_DonateLabel);
            this.print_panel_2.Dock = DockStyle.Top;
            this.print_panel_2.Location = new Point(4, 236);
            this.print_panel_2.Margin = new Padding(2, 1, 2, 1);
            this.print_panel_2.Name = "print_panel_2";
            this.print_panel_2.Padding = new Padding(10, 12, 10, 12);
            this.print_panel_2.Size = new Size(801, 251);
            this.print_panel_2.TabIndex = 1;
            // 
            // EXPORT_Donate
            // 
            this.EXPORT_Donate.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.EXPORT_Donate.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_Donate.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.EXPORT_Donate.BorderColor = Color.DodgerBlue;
            this.EXPORT_Donate.BorderRadius = 10;
            this.EXPORT_Donate.BorderSize = 0;
            this.EXPORT_Donate.Cursor = Cursors.Hand;
            this.EXPORT_Donate.FlatAppearance.BorderSize = 0;
            this.EXPORT_Donate.FlatStyle = FlatStyle.Flat;
            this.EXPORT_Donate.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.EXPORT_Donate.ForeColor = Color.White;
            this.EXPORT_Donate.ImageAlign = ContentAlignment.MiddleLeft;
            this.EXPORT_Donate.Location = new Point(10, 200);
            this.EXPORT_Donate.Margin = new Padding(3, 10, 3, 3);
            this.EXPORT_Donate.Name = "EXPORT_Donate";
            this.EXPORT_Donate.Padding = new Padding(10, 0, 10, 0);
            this.EXPORT_Donate.Size = new Size(300, 36);
            this.EXPORT_Donate.TabIndex = 1;
            this.EXPORT_Donate.Text = "Export Donate";
            this.EXPORT_Donate.TextAlign = ContentAlignment.MiddleLeft;
            this.EXPORT_Donate.TextColor = Color.White;
            this.EXPORT_Donate.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.EXPORT_Donate.UseVisualStyleBackColor = false;
            this.EXPORT_Donate.Click += new EventHandler(this.EXPORT_Donate_Click);
            // 
            // EXPORT_DonateLabel
            // 
            this.EXPORT_DonateLabel.BackColor = Color.White;
            this.EXPORT_DonateLabel.BorderRadius = 7;
            this.EXPORT_DonateLabel.Dock = DockStyle.Top;
            this.EXPORT_DonateLabel.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.EXPORT_DonateLabel.ImeMode = ImeMode.NoControl;
            this.EXPORT_DonateLabel.Location = new Point(10, 12);
            this.EXPORT_DonateLabel.Margin = new Padding(3, 3, 3, 15);
            this.EXPORT_DonateLabel.Name = "EXPORT_DonateLabel";
            this.EXPORT_DonateLabel.Padding = new Padding(12);
            this.EXPORT_DonateLabel.Size = new Size(781, 161);
            this.EXPORT_DonateLabel.TabIndex = 0;
            this.EXPORT_DonateLabel.Text = "N/A Support Text";
            this.EXPORT_DonateLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Header_InPanel
            // 
            this.Header_InPanel.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.Header_InPanel.Controls.Add(this.HeaderImage);
            this.Header_InPanel.Controls.Add(this.HeaderMenu);
            this.Header_InPanel.Controls.Add(this.HeaderText);
            this.Header_InPanel.Dock = DockStyle.Fill;
            this.Header_InPanel.Location = new Point(4, 0);
            this.Header_InPanel.Margin = new Padding(0);
            this.Header_InPanel.Name = "Header_InPanel";
            this.Header_InPanel.Padding = new Padding(5, 0, 5, 0);
            this.Header_InPanel.Size = new Size(813, 42);
            this.Header_InPanel.TabIndex = 0;
            // 
            // HeaderImage
            // 
            this.HeaderImage.BackColor = Color.Transparent;
            this.HeaderImage.BackgroundImageLayout = ImageLayout.Zoom;
            this.HeaderImage.Location = new Point(10, 9);
            this.HeaderImage.Name = "HeaderImage";
            this.HeaderImage.Size = new Size(25, 25);
            this.HeaderImage.SizeMode = PictureBoxSizeMode.CenterImage;
            this.HeaderImage.TabIndex = 4;
            this.HeaderImage.TabStop = false;
            // 
            // HeaderText
            // 
            this.HeaderText.AutoSize = true;
            this.HeaderText.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            this.HeaderText.Location = new Point(39, 11);
            this.HeaderText.Margin = new Padding(2, 0, 0, 0);
            this.HeaderText.Name = "HeaderText";
            this.HeaderText.Size = new Size(207, 21);
            this.HeaderText.TabIndex = 0;
            this.HeaderText.Text = "İŞLETİM SİSTEMİ BİLGİLERİ";
            // 
            // MainToolTip
            // 
            this.MainToolTip.BackColor = Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.MainToolTip.ForeColor = Color.White;
            this.MainToolTip.OwnerDraw = true;
            this.MainToolTip.Draw += new DrawToolTipEventHandler(this.MainToolTip_Draw);
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackColor = Color.Transparent;
            this.HeaderPanel.ColumnCount = 1;
            this.HeaderPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.HeaderPanel.Controls.Add(this.Header_InPanel, 0, 0);
            this.HeaderPanel.Dock = DockStyle.Top;
            this.HeaderPanel.Location = new Point(191, 0);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Padding = new Padding(4, 0, 0, 0);
            this.HeaderPanel.RowCount = 1;
            this.HeaderPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.HeaderPanel.Size = new Size(817, 42);
            this.HeaderPanel.TabIndex = 1;
            // 
            // ukrainianToolStripMenuItem
            // 
            this.ukrainianToolStripMenuItem.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.ukrainianToolStripMenuItem.Name = "ukrainianToolStripMenuItem";
            this.ukrainianToolStripMenuItem.Size = new Size(180, 22);
            this.ukrainianToolStripMenuItem.Text = "Ukrainian";
            // 
            // GlowMain
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.WhiteSmoke;
            this.ClientSize = new Size(1008, 601);
            this.Controls.Add(this.MainContent);
            this.Controls.Add(this.HeaderPanel);
            this.Controls.Add(this.MenuGapPanel);
            this.Controls.Add(this.LeftMenuPanel);
            this.DoubleBuffered = true;
            this.Icon = Resources.GlowLogo;
            this.MainMenuStrip = this.HeaderMenu;
            this.MinimumSize = new Size(1024, 640);
            this.Name = "GlowMain";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Glow";
            this.FormClosing += new FormClosingEventHandler(this.Glow_FormClosing);
            this.Load += new EventHandler(this.Glow_Load);
            this.LeftMenuPanel.ResumeLayout(false);
            this.HeaderMenu.ResumeLayout(false);
            this.HeaderMenu.PerformLayout();
            this.MainContent.ResumeLayout(false);
            this.OS.ResumeLayout(false);
            this.OS.PerformLayout();
            this.OS_TLP.ResumeLayout(false);
            this.os_panel_1.ResumeLayout(false);
            this.os_panel_1.PerformLayout();
            this.os_panel_5.ResumeLayout(false);
            this.os_panel_5.PerformLayout();
            this.os_panel_2.ResumeLayout(false);
            this.os_panel_2.PerformLayout();
            this.os_panel_4.ResumeLayout(false);
            this.os_panel_4.PerformLayout();
            this.os_panel_3.ResumeLayout(false);
            this.os_panel_3.PerformLayout();
            this.os_panel_6.ResumeLayout(false);
            this.os_panel_6.PerformLayout();
            this.os_minidump_panel_1.ResumeLayout(false);
            this.os_minidump_panel_1.PerformLayout();
            ((ISupportInitialize)(this.OS_MinidumpOpen)).EndInit();
            ((ISupportInitialize)(this.OS_BSoDZIP)).EndInit();
            this.os_wallpaper_panel_1.ResumeLayout(false);
            this.os_wallpaper_panel_1.PerformLayout();
            ((ISupportInitialize)(this.OS_WallpaperPreview)).EndInit();
            ((ISupportInitialize)(this.OS_WallpaperOpen)).EndInit();
            this.MB.ResumeLayout(false);
            this.MB.PerformLayout();
            this.MB_TLP.ResumeLayout(false);
            this.mb_panel_1.ResumeLayout(false);
            this.mb_panel_1.PerformLayout();
            this.mb_panel_3.ResumeLayout(false);
            this.mb_panel_3.PerformLayout();
            this.mb_panel_2.ResumeLayout(false);
            this.mb_panel_2.PerformLayout();
            this.CPU.ResumeLayout(false);
            this.CPU.PerformLayout();
            this.CPU_TLP.ResumeLayout(false);
            this.cpu_panel_1.ResumeLayout(false);
            this.cpu_panel_1.PerformLayout();
            this.cpu_panel_2.ResumeLayout(false);
            this.cpu_panel_2.PerformLayout();
            this.RAM.ResumeLayout(false);
            this.RAM.PerformLayout();
            this.RAM_TLP.ResumeLayout(false);
            this.ram_panel_1.ResumeLayout(false);
            this.ram_panel_1.PerformLayout();
            this.RAM_ProgressBGPanel.ResumeLayout(false);
            this.ram_panel_2.ResumeLayout(false);
            this.ram_panel_2.PerformLayout();
            this.GPU.ResumeLayout(false);
            this.GPU.PerformLayout();
            this.GPU_TLP.ResumeLayout(false);
            this.gpu_panel_1.ResumeLayout(false);
            this.gpu_panel_1.PerformLayout();
            this.gpu_panel_2.ResumeLayout(false);
            this.gpu_panel_2.PerformLayout();
            this.DISK.ResumeLayout(false);
            this.DISK.PerformLayout();
            this.DISK_TLP.ResumeLayout(false);
            this.disk_panel_3.ResumeLayout(false);
            this.disk_panel_3.PerformLayout();
            this.disk_panel_2.ResumeLayout(false);
            this.disk_panel_2.PerformLayout();
            this.DISK_PBar_BG.ResumeLayout(false);
            this.disk_panel_1.ResumeLayout(false);
            this.disk_panel_1.PerformLayout();
            this.DISK_MainTLP.ResumeLayout(false);
            this.DISK_TTLP_Panel_1.ResumeLayout(false);
            this.DISK_TTLP_Panel_1.PerformLayout();
            this.DISK_TTLP_Panel_4.ResumeLayout(false);
            this.DISK_TTLP_Panel_4.PerformLayout();
            this.DISK_TTLP_Panel_2.ResumeLayout(false);
            this.DISK_TTLP_Panel_2.PerformLayout();
            this.DISK_TTLP_Panel_3.ResumeLayout(false);
            this.DISK_TTLP_Panel_3.PerformLayout();
            this.NETWORK.ResumeLayout(false);
            this.NETWORK.PerformLayout();
            this.NET_TLP.ResumeLayout(false);
            this.network_panel_1.ResumeLayout(false);
            this.network_panel_1.PerformLayout();
            this.network_panel_2.ResumeLayout(false);
            this.network_panel_2.PerformLayout();
            this.network_gateway_flp.ResumeLayout(false);
            this.network_gateway_flp.PerformLayout();
            ((ISupportInitialize)(this.NET_RotateGateway)).EndInit();
            this.NET_LT_TLP.ResumeLayout(false);
            this.NET_LT_P2.ResumeLayout(false);
            this.NET_LT_P2.PerformLayout();
            this.NET_LT_P1.ResumeLayout(false);
            this.NET_LT_P1.PerformLayout();
            this.network_panel_3.ResumeLayout(false);
            this.network_panel_3.PerformLayout();
            this.USB.ResumeLayout(false);
            this.USB.PerformLayout();
            this.USB_TLP.ResumeLayout(false);
            this.usb_panel_2.ResumeLayout(false);
            this.usb_panel_2.PerformLayout();
            this.usb_panel_1.ResumeLayout(false);
            this.usb_panel_1.PerformLayout();
            this.SOUND.ResumeLayout(false);
            this.SOUND.PerformLayout();
            this.SOUND_TLP.ResumeLayout(false);
            this.sound_panel_1.ResumeLayout(false);
            this.sound_panel_1.PerformLayout();
            this.BATTERY.ResumeLayout(false);
            this.BATTERY.PerformLayout();
            this.BATTERY_TLP.ResumeLayout(false);
            this.battery_panel_1.ResumeLayout(false);
            this.battery_panel_1.PerformLayout();
            this.BATTERY_PBG_Panel.ResumeLayout(false);
            this.battery_panel_2.ResumeLayout(false);
            this.battery_panel_2.PerformLayout();
            this.DRIVERS.ResumeLayout(false);
            this.OSD_TLP.ResumeLayout(false);
            this.osd_panel_1.ResumeLayout(false);
            this.osd_panel_1.PerformLayout();
            ((ISupportInitialize)(this.OSD_DataMainTable)).EndInit();
            this.SERVICES.ResumeLayout(false);
            this.SERVICE_TLP.ResumeLayout(false);
            this.service_panel_1.ResumeLayout(false);
            this.service_panel_1.PerformLayout();
            ((ISupportInitialize)(this.SERVICE_DataMainTable)).EndInit();
            this.INSTAPPS.ResumeLayout(false);
            this.INSTAPPS_TLP.ResumeLayout(false);
            this.instapps_panel_1.ResumeLayout(false);
            this.instapps_panel_1.PerformLayout();
            ((ISupportInitialize)(this.INSTAPPS_DataMainTable)).EndInit();
            this.EXPORT.ResumeLayout(false);
            this.EXPORT.PerformLayout();
            this.EXPORT_TLP.ResumeLayout(false);
            this.print_panel_1.ResumeLayout(false);
            this.print_panel_1.PerformLayout();
            this.EXPORT_CB_FLP.ResumeLayout(false);
            this.EXPORT_CB_FLP.PerformLayout();
            this.EXPORT_ProgressBGPanel.ResumeLayout(false);
            this.print_panel_2.ResumeLayout(false);
            this.Header_InPanel.ResumeLayout(false);
            this.Header_InPanel.PerformLayout();
            ((ISupportInitialize)(this.HeaderImage)).EndInit();
            this.HeaderPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel LeftMenuPanel;
        private Panel MenuGapPanel;
        private MenuStrip HeaderMenu;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem languageToolStripMenuItem;
        private ToolStripMenuItem turkishToolStripMenuItem;
        private ToolStripMenuItem englishToolStripMenuItem;
        private ToolStripMenuItem themeToolStripMenuItem;
        private ToolStripMenuItem lightThemeToolStripMenuItem;
        private ToolStripMenuItem darkThemeToolStripMenuItem;
        private TSCustomTabControl MainContent;
        private TabPage OS;
        private TabPage MB;
        private TabPage CPU;
        private TabPage RAM;
        private TabPage GPU;
        private TabPage DISK;
        private TabPage NETWORK;
        private TabPage BATTERY;
        private TabPage DRIVERS;
        private Panel os_panel_1;
        internal Label OS_SystemUser;
        internal Label OS_Name;
        internal Label OS_Name_V;
        internal Label OS_SystemUser_V;
        internal Label OS_SystemArchitectural;
        internal Label OS_SystemArchitectural_V;
        internal Label OS_ComputerName_V;
        internal Label OS_Manufacturer;
        internal Label OS_Manufacturer_V;
        internal Label OS_SystemVersion;
        internal Label OS_SystemVersion_V;
        internal Label OS_Country;
        internal Label OS_Country_V;
        internal Label OS_Serial;
        internal Label OS_Serial_V;
        internal Label OS_SavedUser;
        internal Label OS_SavedUser_V;
        internal Label OS_PortableOS_V;
        internal Label OS_PortableOS;
        internal Label OS_SystemTime_V;
        internal Label OS_SystemTime;
        internal Label OS_Install;
        internal Label OS_Install_V;
        private Button OS_RotateBtn;
        private Button OSD_RotateBtn;
        private Button BATTERY_RotateBtn;
        private Button NET_RotateBtn;
        private Button DISK_RotateBtn;
        private Button GPU_RotateBtn;
        private Button RAM_RotateBtn;
        private Button CPU_RotateBtn;
        private Button MB_RotateBtn;
        internal Panel mb_panel_1;
        internal Label MB_MotherBoardName;
        internal Label MB_MotherBoardName_V;
        internal Label MB_Chipset;
        internal Label MB_MotherBoardMan;
        internal Label MB_BiosDate;
        internal Label MB_Chipset_V;
        internal Label MB_BiosDate_V;
        internal Label MB_MotherBoardMan_V;
        internal Label MB_BiosVersion;
        internal Label MB_BiosVersion_V;
        internal Label MB_MotherBoardSerial;
        internal Label MB_MotherBoardSerial_V;
        internal Label MB_BiosManufacturer;
        internal Label MB_BiosManufacturer_V;
        internal Panel mb_panel_2;
        internal Label MB_SmBiosVersion;
        internal Label MB_SmBiosVersion_V;
        internal Label CPU_SerialName_V;
        internal Label CPU_SerialName;
        internal Label CPU_Virtualization_V;
        internal Label CPU_Virtualization;
        internal Label CPU_CoreCount;
        internal Label CPU_CoreCount_V;
        internal Label CPU_Family_V;
        internal Label CPU_LogicalCore;
        internal Label CPU_LogicalCore_V;
        internal Label CPU_Family;
        internal Label CPU_SocketDefinition;
        internal Label CPU_SocketDefinition_V;
        internal Panel cpu_panel_1;
        internal Label CPU_Name;
        internal Label CPU_Manufacturer;
        internal Label CPU_Manufacturer_V;
        internal Label CPU_Architectural;
        internal Label CPU_Architectural_V;
        internal Label CPU_Speed;
        internal Label CPU_CurrentSpeed;
        internal Label CPU_CurrentSpeed_V;
        internal Label CPU_Speed_V;
        internal Label CPU_L2;
        internal Label CPU_L2_V;
        internal Label CPU_L3_V;
        internal Label CPU_L3;
        internal Panel ram_panel_2;
        internal Label RAM_Volt;
        internal Label RAM_Volt_V;
        internal Label RAM_Serial;
        internal Label RAM_BankLabel;
        internal Label RAM_PartNumber;
        internal Label RAM_BellekType;
        internal Label RAM_FormFactor_V;
        internal Label RAM_FormFactor;
        internal Panel ram_panel_1;
        internal Label RAM_TotalRAM;
        internal Label RAM_TotalRAM_V;
        internal Label RAM_Manufacturer;
        internal Label RAM_SlotStatus;
        internal Label RAM_SlotStatus_V;
        internal Label RAM_Frequency;
        internal Label RAM_Frequency_V;
        internal Label RAM_Type;
        internal Label RAM_Type_V;
        internal Label RAM_UsageRAMCount_V;
        internal Label RAM_EmptyRamCount_V;
        internal Label RAM_UsageRAMCount;
        internal Label RAM_EmptyRamCount;
        internal Panel gpu_panel_2;
        internal Label GPU_DacType;
        internal Label GPU_DacType_V;
        internal Label GPU_DriverDate;
        internal Label GPU_DriverDate_V;
        internal Panel gpu_panel_1;
        internal Label GPU_Selector;
        internal Label GPU_Version;
        internal Label GPU_Version_V;
        internal Label GPU_Manufacturer;
        internal Label GPU_Manufacturer_V;
        internal Panel disk_panel_2;
        internal Label DISK_Size;
        internal Label DISK_Size_V;
        internal Label DISK_Selector;
        internal Label DISK_Firmware;
        internal Label DISK_Firmware_V;
        internal Label DISK_InterFace_V;
        internal Label DISK_Serial;
        internal Label DISK_InterFace;
        internal Label DISK_Serial_V;
        internal Label DISK_PartitionCount;
        internal Label DISK_PartitionCount_V;
        internal Panel battery_panel_1;
        internal Label BATTERY_Status;
        internal Label BATTERY_Status_V;
        internal Label BATTERY_Serial_V;
        internal Label BATTERY_Serial;
        internal Label BATTERY_Model;
        internal Label BATTERY_Model_V;
        internal Panel osd_panel_1;
        internal TextBox OSD_TextBox;
        internal Label OSD_TYSS_V;
        internal Label OSD_TYSS;
        private PictureBox HeaderImage;
        private Label HeaderText;
        internal Label RAM_EmptyVirtualRam;
        internal Label RAM_EmptyVirtualRam_V;
        internal Label RAM_TotalVirtualRam;
        internal Label RAM_TotalVirtualRam_V;
        internal Label GPU_GraphicDriversName;
        internal Label GPU_GraphicDriversName_V;
        internal Label GPU_InfFileName;
        internal Label GPU_InfFileName_V;
        internal Label BATTERY_DesignCapacity_V;
        internal Label BATTERY_DesignCapacity;
        internal Label RAM_Selector;
        internal Label RAM_Amount;
        internal Label RAM_Amount_V;
        internal Label RAM_BankLabel_V;
        internal Label RAM_PartNumber_V;
        internal Label RAM_BellekType_V;
        internal Label RAM_Manufacturer_V;
        internal Label RAM_Serial_V;
        private DataGridView OSD_DataMainTable;
        private ToolTip MainToolTip;
        internal Label GPU_MonitorPrimary;
        internal Label GPU_MonitorPrimary_V;
        internal Label GPU_MonitorSelector;
        internal Label GPU_MonitorBounds_V;
        internal Label GPU_MonitorWorking;
        internal Label GPU_MonitorWorking_V;
        internal Label GPU_MonitorBounds;
        internal Label OS_LastBootTime_V;
        internal Label OS_LastBootTime;
        internal Label RAM_DataWidth_V;
        internal Label RAM_DataWidth;
        internal Label CPU_L1;
        internal Label CPU_L1_V;
        internal Label GPU_MonitorVirtualRes;
        internal Label GPU_MonitorVirtualRes_V;
        internal Label GPU_MonitorResLabel;
        internal Label GPU_MonitorResLabel_V;
        private Button SERVICES_RotateBtn;
        private TabPage SERVICES;
        internal Panel service_panel_1;
        internal TextBox SERVICE_TextBox;
        internal Label SERVICE_TYS_V;
        internal Label SERVICE_TYS;
        private DataGridView SERVICE_DataMainTable;
        internal Label OS_SystemWorkTime_V;
        internal Label OS_SystemWorkTime;
        internal Label DISK_Model_V;
        internal Label DISK_Model;
        internal Label DISK_MediaLoaded_V;
        internal Label DISK_MediaLoaded;
        internal Label DISK_VolumeSerial_V;
        internal Label DISK_VolumeSerial;
        internal Label DISK_MediaStatus_V;
        internal Label DISK_MediaStatus;
        internal Label DISK_VolumeName_V;
        internal Label DISK_VolumeName;
        internal Label DISK_FreeSpace_V;
        internal Label DISK_FreeSpace;
        internal Label DISK_VolumeID_V;
        internal Label DISK_VolumeID;
        internal Label DISK_DriveCompressed_V;
        internal Label DISK_DriveCompressed;
        private Panel disk_panel_3;
        internal Label BATTERY_Chemistry_V;
        internal Label BATTERY_Chemistry;
        internal Label DISK_FileSystem;
        internal Label DISK_FileSystem_V;
        internal Label DISK_DriveType;
        internal Label DISK_DriveType_V;
        internal PictureBox OS_WallpaperOpen;
        internal Label OS_Wallpaper;
        internal Label OS_Wallpaper_V;
        internal Label GPU_ScreenRefreshRate;
        internal Label GPU_ScreenRefreshRate_V;
        internal Label GPU_Status;
        internal Label GPU_Status_V;
        internal Label GPU_INFSectionFile;
        internal Label GPU_INFSectionFile_V;
        internal Label OSD_SearchDriverLabel;
        internal Label SERVICE_SearchLabel;
        internal Label MB_SecureBoot;
        internal Label MB_SecureBoot_V;
        internal Label MB_BiosMode;
        internal Label MB_BiosMode_V;
        private Panel mb_panel_3;
        internal Label MB_SystemSKU;
        internal Label MB_SystemSKU_V;
        internal Label MB_SystemFamily;
        internal Label MB_SystemFamily_V;
        internal Label MB_TPMStatus;
        internal Label MB_TPMStatus_V;
        private TSCustomCheckBox OSD_SortMode;
        private TSCustomCheckBox SERVICE_SortMode;
        private TabPage USB;
        private TabPage SOUND;
        private Button SOUND_RotateBtn;
        private Button USB_RotateBtn;
        private Panel usb_panel_2;
        private Panel sound_panel_1;
        internal Label USB_DeviceSelector;
        internal Label USB_DeviceName;
        internal Label USB_DeviceName_V;
        internal Label USB_DeviceMan;
        internal Label USB_DeviceMan_V;
        internal Label USB_DriverVersion;
        internal Label USB_DriverVersion_V;
        internal Label USB_DriverDate;
        internal Label USB_DriverDate_V;
        internal Label SOUND_DeviceStatus;
        internal Label SOUND_DeviceStatus_V;
        internal Label SOUND_PNPDeviceID;
        internal Label SOUND_PNPDeviceID_V;
        internal Label SOUND_DeviceID;
        internal Label SOUND_DeviceID_V;
        internal Label SOUND_DeviceName;
        internal Label SOUND_DeviceName_V;
        internal Label SOUND_Selector;
        internal Label SOUND_DeviceManufacturer;
        internal Label SOUND_DeviceManufacturer_V;
        private Panel os_panel_4;
        internal Panel os_panel_3;
        private Panel os_panel_2;
        internal Label GPU_DeviceID;
        internal Label GPU_DeviceID_V;
        internal Label OS_DeviceID;
        internal Label OS_DeviceID_V;
        private Panel os_panel_5;
        internal Label OS_TimeZone;
        internal Label OS_TimeZone_V;
        private ToolStripMenuItem startupToolStripMenuItem;
        private ToolStripMenuItem windowedToolStripMenuItem;
        private ToolStripMenuItem fullScreenToolStripMenuItem;
        internal Label OS_AVProgram;
        internal Label OS_AVProgram_V;
        internal Label OS_AntiSpywareProgram;
        internal Label OS_AntiSpywareProgram_V;
        internal Label OS_FirewallProgram;
        internal Label OS_FirewallProgram_V;
        internal Label RAM_UsageVirtualRam;
        internal Label RAM_UsageVirtualRam_V;
        internal Label DISK_FormattingType;
        internal Label DISK_FormattingType_V;
        internal Label DISK_Type;
        internal Label DISK_Type_V;
        internal Label DISK_Man_V;
        internal Label DISK_Man;
        internal Label DISK_Bootable_V;
        internal Label DISK_Bootable;
        internal Label DISK_Boot_V;
        internal Label DISK_Boot;
        internal Label DISK_Health_V;
        internal Label DISK_Health;
        private ToolStripMenuItem stealthModeToolStripMenuItem;
        private ToolStripMenuItem stealthModeOnToolStripMenuItem;
        private ToolStripMenuItem stealthModeOffToolStripMenuItem;
        private TableLayoutPanel OSD_TLP;
        private TableLayoutPanel SERVICE_TLP;
        private TableLayoutPanel BATTERY_TLP;
        private TableLayoutPanel SOUND_TLP;
        private TableLayoutPanel USB_TLP;
        private TableLayoutPanel NET_TLP;
        private TableLayoutPanel DISK_TLP;
        private TableLayoutPanel GPU_TLP;
        private TableLayoutPanel RAM_TLP;
        private TableLayoutPanel CPU_TLP;
        private TableLayoutPanel MB_TLP;
        private TableLayoutPanel OS_TLP;
        internal Label MB_TPMMan;
        internal Label MB_TPMMan_V;
        internal Label MB_TPMManVersion;
        internal Label MB_TPMManVersion_V;
        internal Label MB_TPMManID;
        internal Label MB_TPMManID_V;
        internal Label MB_TPMPPIVersion;
        internal Label MB_TPMPPIVersion_V;
        internal Label MB_TPMManPublisher;
        internal Label MB_TPMManPublisher_V;
        internal Label MB_TPMManFullVersion;
        internal Label MB_TPMManFullVersion_V;
        internal Label CPU_Process;
        internal Label CPU_Process_V;
        internal Label OS_SystemLastShutDown_V;
        internal Label OS_SystemLastShutDown;
        internal PictureBox OS_MinidumpOpen;
        internal Label OS_Minidump;
        internal Label OS_Minidump_V;
        private Panel os_panel_6;
        internal Label OS_BSODDate;
        internal Label OS_BSODDate_V;
        internal Label MB_LastBIOSTime;
        internal Label MB_LastBIOSTime_V;
        private Panel usb_panel_1;
        internal Label USB_Selector;
        internal Label USB_ConName;
        internal Label USB_ConName_V;
        internal Label USB_ConDeviceID;
        internal Label USB_ConDeviceID_V;
        internal Label USB_ConPNPDeviceID;
        internal Label USB_ConPNPDeviceID_V;
        internal Label USB_ConDeviceStatus;
        internal Label USB_ConDeviceStatus_V;
        internal Label USB_ConMan;
        internal Label USB_ConMan_V;
        private Panel disk_panel_1;
        internal Label DISK_TTLP_L1;
        private TSCustomPanel DISK_TTLP_Panel_4;
        private TSCustomPanel DISK_TTLP_Panel_3;
        private TSCustomPanel DISK_TTLP_Panel_2;
        private TSCustomPanel DISK_TTLP_Panel_1;
        internal Label DISK_TTLP_P1_L1;
        internal Label DISK_TTLP_P1_L2;
        internal Label DISK_TTLP_P4_L2;
        internal Label DISK_TTLP_P4_L1;
        internal Label DISK_TTLP_P3_L2;
        internal Label DISK_TTLP_P3_L1;
        internal Label DISK_TTLP_P2_L2;
        internal Label DISK_TTLP_P2_L1;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem checkForUpdatesToolStripMenuItem;
        internal PictureBox OS_BSoDZIP;
        private ToolStripMenuItem koreanToolStripMenuItem;
        private ToolStripMenuItem frenchToolStripMenuItem;
        private ToolStripMenuItem germanToolStripMenuItem;
        private ToolStripMenuItem spanishToolStripMenuItem;
        private ToolStripMenuItem russianToolStripMenuItem;
        private Panel network_panel_2;
        internal Label NET_LT_Device;
        internal Label NET_LT_Device_V;
        private TableLayoutPanel NET_LT_TLP;
        private TSCustomPanel NET_LT_P2;
        private TSCustomPanel NET_LT_P1;
        internal Panel network_panel_1;
        internal Label NET_Physical_V;
        internal Label NET_Physical;
        internal Label NET_DeviceID_V;
        internal Label NET_DeviceID;
        internal Label NET_LocalConSpeed_V;
        internal Label NET_LocalConSpeed;
        internal Label NET_Dhcp_server_V;
        internal Label NET_Dhcp_server;
        internal Label NET_Dhcp_status_V;
        internal Label NET_Dhcp_status;
        internal Label NET_ServiceName_V;
        internal Label NET_ServiceName;
        internal Label NET_ConnectionType_V;
        internal Label NET_Selector;
        internal Label NET_ConnectionType;
        internal Label NET_Guid_V;
        internal Label NET_NetMan;
        internal Label NET_Guid;
        internal Label NET_NetMan_V;
        internal Label NET_AdapterType_V;
        internal Label NET_AdapterType;
        internal Label NET_MacAdress;
        internal Label NET_MacAdress_V;
        internal Label NET_IPv6Adress_V;
        internal Label NET_IPv4Adress;
        internal Label NET_IPv6Adress;
        internal Label NET_IPv4Adress_V;
        internal Label NET_SubnetMask;
        internal Label NET_SubnetMask_V;
        private Panel network_panel_3;
        internal Label NET_DNS_v4_2_V;
        internal Label NET_DNS_v4_1;
        internal Label NET_DNS_v4_2;
        internal Label NET_DNS_v4_1_V;
        internal Label CPU_Usage;
        internal Label CPU_Usage_V;
        private Button PRINT_RotateBtn;
        private TabPage EXPORT;
        private TSCustomPanel BATTERY_PBG_Panel;
        private TSCustomPanel BATTERY_PFE_Panel;
        internal Label BATTERY_ProgressLabel;
        internal Label GPU_CurrentColor;
        internal Label GPU_CurrentColor_V;
        internal Label GPU_ScreenBit;
        internal Label GPU_ScreenBit_V;
        internal Label OS_NETFrameworkVersion;
        internal Label OS_NETFrameworkVersion_V;
        private TSCustomPanel RAM_ProgressBGPanel;
        private TSCustomPanel RAM_ProgressFEPanel;
        internal Label RAM_ProgressLabel;
        private TableLayoutPanel EXPORT_TLP;
        private Panel print_panel_1;
        private TSCustomPanel EXPORT_ProgressBGPanel;
        private TSCustomPanel EXPORT_ProgressFEPanel;
        internal Label EXPORT_Selector;
        internal Label EXPORT_ProgessLabel;
        internal Label NET_LT_DL2;
        internal Label NET_LT_DL1;
        internal Label NET_LT_UL2;
        internal Label NET_LT_UL1;
        private Panel Header_InPanel;
        private ToolStripMenuItem portugueseToolStripMenuItem;
        private ToolStripMenuItem chineseToolStripMenuItem;
        private TableLayoutPanel HeaderPanel;
        internal Label OS_WinKey_V;
        internal Label OS_WinKey;
        internal Label MB_SystemModelFamily;
        internal Label MB_SystemModelFamily_V;
        internal Label MB_SystemModelMan;
        internal Label MB_SystemModelMan_V;
        internal Label MB_SystemModel_V;
        internal Label MB_SystemModel;
        internal Label OS_WinActiveChannel;
        internal Label OS_WinActiveChannel_V;
        internal Label DISK_BitLockerStatus_V;
        internal Label DISK_BitLockerStatus;
        internal Label DISK_BitLockerEncryptMehod_V;
        internal Label DISK_BitLockerEncryptMehod;
        internal Label DISK_BitLockerConversionStatus_V;
        internal Label DISK_BitLockerConversionStatus;
        private ToolStripMenuItem italianToolStripMenuItem;
        internal Label OS_FastBoot;
        internal Label OS_FastBoot_V;
        internal Label OS_WinDefCoreIsolation;
        internal Label OS_WinDefCoreIsolation_V;
        internal Label NET_LT_BandWidth;
        internal Label NET_LT_BandWidth_V;
        private TSCustomPanel DISK_PBar_BG;
        private TSCustomPanel DISK_PBar_FE;
        private ToolStripMenuItem donateToolStripMenuItem;
        private Button INSTALLED_RotateBtn;
        private TabPage INSTAPPS;
        private TableLayoutPanel INSTAPPS_TLP;
        internal Panel instapps_panel_1;
        private TSCustomCheckBox INSTAPPS_SortMode;
        internal Label INSTAPPS_TYUS;
        internal Label INSTAPPS_SearchAppsLabel;
        private DataGridView INSTAPPS_DataMainTable;
        internal TextBox INSTAPPS_TextBox;
        internal Label INSTAPPS_TYUS_V;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem sFCandDISMAutoTool;
        private ToolStripMenuItem cacheCleaningTool;
        private ToolStripMenuItem benchCPUTool;
        private ToolStripMenuItem benchRAMTool;
        private ToolStripMenuItem benchDiskTool;
        private ToolStripMenuItem dnsTestTool;
        private ToolStripMenuItem networkFixTool;
        private ToolStripMenuItem showWiFiPasswordTool;
        private ToolStripMenuItem portScannerTool;
        private ToolStripMenuItem monitorTestTool;
        private ToolStripMenuItem monitorDeadPixelTestTool;
        private ToolStripMenuItem monitorDynamicRangeTestTool;
        private ToolStripMenuItem arabicToolStripMenuItem;
        private ToolStripMenuItem hindiToolStripMenuItem;
        private ToolStripMenuItem japaneseToolStripMenuItem;
        private ToolStripMenuItem bluetoothFinderToolToolStripMenuItem;
        internal Label GPU_VRAM_V;
        internal Label GPU_VRAM;
        private TSCustomComboBox RAM_Selector_List;
        private TSCustomComboBox GPU_Selector_List;
        private TSCustomComboBox GPU_MonitorSelector_List;
        private TSCustomComboBox DISK_Selector_List;
        private TSCustomComboBox NET_Selector_List;
        private TSCustomComboBox USB_DeviceSelector_List;
        private TSCustomComboBox USB_Selector_List;
        private TSCustomComboBox SOUND_Selector_List;
        private TSCustomComboBox EXPORT_Selector_List;
        private TSCustomButton BATTERY_ReportBtn;
        private TSCustomButton MB_BIOSUpdateBtn;
        private TSCustomButton EXPORT_StartEngineBtn;
        private TSCustomButton OSD_TextBoxClearBtn;
        private TSCustomButton SERVICE_TextBoxClearBtn;
        private TSCustomButton INSTAPPS_TextBoxClearBtn;
        internal PictureBox OS_WallpaperPreview;
        private FlowLayoutPanel os_wallpaper_panel_1;
        private FlowLayoutPanel os_minidump_panel_1;
        internal Label OS_MSOfficeVersion;
        internal Label OS_MSOfficeVersion_V;
        private Panel print_panel_2;
        private TSCustomButton EXPORT_Donate;
        internal TSCustomLabel EXPORT_DonateLabel;
        private ToolStripMenuItem systemThemeToolStripMenuItem;
        private ToolStripMenuItem monitorStuckPixelFixerTool;
        internal Label OS_PrimaryOS_V;
        internal Label OS_PrimaryOS;
        internal Label MB_DeviceSerialNumber;
        internal Label MB_DeviceSerialNumber_V;
        internal Label GPU_MonitorSerialNumberID;
        internal Label GPU_MonitorSerialNumberID_V;
        internal Label GPU_MonitorProductCodeID;
        internal Label GPU_MonitorProductCodeID_V;
        internal Label GPU_MonitorManName;
        internal Label GPU_MonitorManName_V;
        internal Label GPU_MonitorUserFriendlyName;
        internal Label GPU_MonitorUserFriendlyName_V;
        internal Label GPU_MonitorManfDate;
        internal Label GPU_MonitorManfDate_V;
        internal Label GPU_MonitorManfDateWeek;
        internal Label GPU_MonitorManfDateWeek_V;
        internal Label GPU_MonitorConType;
        internal Label GPU_MonitorConType_V;
        internal Label GPU_MonitorHID;
        internal Label GPU_MonitorHID_V;
        internal Label OS_ComputerName;
        private Panel battery_panel_2;
        internal Label BATTERY_ChargePower;
        internal Label BATTERY_ChargePower_V;
        internal Label BATTERY_Voltage;
        internal Label BATTERY_Voltage_V;
        internal Label BATTERY_RemainingChargeCapacity;
        internal Label BATTERY_RemainingChargeCapacity_V;
        internal Label BATTERY_FullChargeCapacity;
        internal Label BATTERY_FullChargeCapacity_V;
        internal Label BATTERY_ChargeCurrent;
        internal Label BATTERY_ChargeCurrent_V;
        internal Label BATTERY_DeChargeCurrent;
        internal Label BATTERY_DeChargeCurrent_V;
        internal Label BATTERY_DeChargePower;
        internal Label BATTERY_DeChargePower_V;
        internal Label DISK_PBar_Label;
        internal Label NET_DriverDate;
        internal Label NET_DriverDate_V;
        internal Label NET_DriverVersion;
        internal Label NET_DriverVersion_V;
        internal Label SOUND_DriverDate;
        internal Label SOUND_DriverDate_V;
        internal Label SOUND_DriverVersion;
        internal Label SOUND_DriverVersion_V;
        internal Label USB_DeviceID;
        internal Label USB_DeviceID_V;
        internal Label USB_InfFile;
        internal Label USB_InfFile_V;
        internal Label USB_HardwareID;
        internal Label USB_HardwareID_V;
        internal Label USB_DeviceGUID;
        internal Label USB_DeviceGUID_V;
        private ToolStripMenuItem polishToolStripMenuItem;
        internal Label NET_DHCPLastIpTime_V;
        internal Label NET_DHCPLastIpTime;
        internal Label NET_DHCPFirstIpTime_V;
        internal Label NET_DHCPFirstIpTime;
        private ToolStripMenuItem systemIdAnalysisTool;
        internal Label CPU_Threads;
        internal Label CPU_Threads_V;
        internal Label CPU_Handles;
        internal Label CPU_Handles_V;
        internal Label CPU_Features;
        internal Label OS_ActivePowerScreenTimeOutB_V;
        internal Label OS_ActivePowerScreenTimeOutB;
        internal Label OS_ActivePowerScreenTimeOutP_V;
        internal Label OS_ActivePowerScreenTimeOutP;
        internal Label OS_ActivePowerGUID_V;
        internal Label OS_ActivePowerGUID;
        internal Label OS_ActivePower_V;
        internal Label OS_ActivePower;
        internal Label OS_ActivePowerSleepTimeB_V;
        internal Label OS_ActivePowerSleepTimeB;
        internal Label OS_ActivePowerSleepTimeP_V;
        internal Label OS_ActivePowerSleepTimeP;
        private ToolStripMenuItem dutchToolStripMenuItem;
        internal Label NET_LT_LocalIP;
        internal Label NET_LT_LocalIP_V;
        internal Label NET_LT_GatewayIP;
        internal Label NET_LT_GatewayIP_V;
        private FlowLayoutPanel network_gateway_flp;
        internal PictureBox NET_RotateGateway;
        internal Label OS_ExperienceVersion;
        internal Label OS_ExperienceVersion_V;
        internal Label GPU_DirectXAll_V;
        internal Label GPU_DirectXMax_V;
        internal Label GPU_DirectXMax;
        internal Label GPU_DirectXAll;
        private TSCustomPanel DISK_TLP_PB_1;
        private TSCustomPanel DISK_TLP_PB_2;
        private TSCustomPanel DISK_TLP_PB_3;
        private TSCustomPanel DISK_TLP_PB_4;
        private TSCustomComboBox CPU_Selector_List;
        internal Label CPU_Slot;
        internal Label CPU_Slot_V;
        private Panel cpu_panel_2;
        internal Label CPU_AllCPUHead;
        internal Label CPU_ActiveCoreCount;
        internal Label CPU_ActiveCoreCount_V;
        private ToolStripMenuItem debugModeToolStripMenuItem;
        private ToolStripMenuItem debugOnToolStripMenuItem;
        private ToolStripMenuItem debugOffToolStripMenuItem;
        private ToolStripMenuItem debugFolderToolStripMenuItem;
        private ToolStripMenuItem debugDeleteToolStripMenuItem;
        private ToolStripMenuItem debugZIPToolStripMenuItem;
        internal Label OS_WinLicenseURL;
        internal Label OS_WinLicenseVerifiURL;
        internal Label OS_WinLicenseURL_V;
        internal Label OS_WinLicenseVerifiURL_V;
        private TSCustomButton OS_RecoveryModeBtn;
        private TSCustomButton MB_BIOSOpenBtn;
        internal Label OS_WinLicenseTime;
        internal Label OS_WinLicenseTime_V;
        private TSCustomFLP EXPORT_CB_FLP;
        private TSCustomCheckBox EXPORT_CB_OS;
        private TSCustomCheckBox EXPORT_CB_MB;
        private TSCustomCheckBox EXPORT_CB_CPU;
        private TSCustomCheckBox EXPORT_CB_RAM;
        private TSCustomCheckBox EXPORT_CB_GPU;
        private TSCustomCheckBox EXPORT_CB_STORAGE;
        private TSCustomCheckBox EXPORT_CB_NETWORK;
        private TSCustomCheckBox EXPORT_CB_USB;
        private TSCustomCheckBox EXPORT_CB_SOUND;
        private TSCustomCheckBox EXPORT_CB_BATTERY;
        private TSCustomCheckBox EXPORT_CB_DRIVERS;
        private TSCustomCheckBox EXPORT_CB_SERVICES;
        private TSCustomCheckBox EXPORT_CB_APPS;
        internal Label Export_ModeTitle;
        private TSCustomComboBox EXPORT_ModeSelector_List;
        internal Label DISK_UsedSpace_V;
        internal Label DISK_UsedSpace;
        internal Label NET_DNS_v6_2_V;
        internal Label NET_DNS_v6_1;
        internal Label NET_DNS_v6_2;
        internal Label NET_DNS_v6_1_V;
        private TSCustomButton OS_ScrollTop;
        private TSCustomButton MB_ScrollTop;
        private TSCustomButton CPU_ScrollTop;
        private TSCustomButton RAM_ScrollTop;
        private TSCustomButton GPU_ScrollTop;
        private TSCustomButton DISK_ScrollTop;
        private TSCustomButton NET_ScrollTop;
        internal Label MB_TPMPPIAltVersion;
        internal Label MB_TPMPPIAltVersion_V;
        internal Label NET_P_ISP_V;
        internal Label NET_P_IP_Adress;
        internal Label NET_P_ISP;
        internal Label NET_P_IP_Adress_V;
        private TableLayoutPanel DISK_MainTLP;
        private ToolStripMenuItem hsAuditorTool;
        private ToolStripMenuItem chineseTaiwanToolStripMenuItem;
        internal Label OS_WinMachineID;
        internal Label OS_WinMachineID_V;
        internal Label CPU_Features_V;
        private ToolStripMenuItem slovenianToolStripMenuItem;
        private ToolStripMenuItem ukrainianToolStripMenuItem;
    }
}


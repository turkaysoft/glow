using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Glow.Properties;
namespace Glow.glow_tools
{
    partial class GlowBluetoothFinderTool
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.BackPanel = new Panel();
            this.BTSelector = new TSCustomComboBox();
            this.InPanel7 = new TSCustomPanel();
            this.BT_HardwareID = new Label();
            this.BT_HardwareID_V = new Label();
            this.InPanel6 = new TSCustomPanel();
            this.BT_Publisher = new Label();
            this.BT_Publisher_V = new Label();
            this.InPanel5 = new TSCustomPanel();
            this.BT_DriverDate = new Label();
            this.BT_DriverDate_V = new Label();
            this.InPanel4 = new TSCustomPanel();
            this.BT_DriverVersion = new Label();
            this.BT_DriverVersion_V = new Label();
            this.InPanel3 = new TSCustomPanel();
            this.BT_LMPVersion = new Label();
            this.BT_LMPVersion_V = new Label();
            this.InPanel2 = new TSCustomPanel();
            this.BT_Version = new Label();
            this.BT_Version_V = new Label();
            this.InPanel1 = new TSCustomPanel();
            this.BT_Adapter = new Label();
            this.BT_Adapter_V = new Label();
            this.BTCopyInfoBtn = new TSCustomButton();
            this.BackPanel.SuspendLayout();
            this.InPanel7.SuspendLayout();
            this.InPanel6.SuspendLayout();
            this.InPanel5.SuspendLayout();
            this.InPanel4.SuspendLayout();
            this.InPanel3.SuspendLayout();
            this.InPanel2.SuspendLayout();
            this.InPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // BackPanel
            // 
            this.BackPanel.Controls.Add(this.BTSelector);
            this.BackPanel.Controls.Add(this.InPanel7);
            this.BackPanel.Controls.Add(this.InPanel6);
            this.BackPanel.Controls.Add(this.InPanel5);
            this.BackPanel.Controls.Add(this.InPanel4);
            this.BackPanel.Controls.Add(this.InPanel3);
            this.BackPanel.Controls.Add(this.InPanel2);
            this.BackPanel.Controls.Add(this.InPanel1);
            this.BackPanel.Controls.Add(this.BTCopyInfoBtn);
            this.BackPanel.Dock = DockStyle.Fill;
            this.BackPanel.Location = new Point(0, 0);
            this.BackPanel.Name = "BackPanel";
            this.BackPanel.Padding = new Padding(10);
            this.BackPanel.Size = new Size(784, 538);
            this.BackPanel.TabIndex = 0;
            // 
            // BTSelector
            // 
            this.BTSelector.Cursor = Cursors.Hand;
            this.BTSelector.Dock = DockStyle.Top;
            this.BTSelector.DrawMode = DrawMode.OwnerDrawFixed;
            this.BTSelector.DropDownStyle = ComboBoxStyle.DropDownList;
            this.BTSelector.Enabled = false;
            this.BTSelector.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BTSelector.FormattingEnabled = true;
            this.BTSelector.ItemHeight = 27;
            this.BTSelector.Location = new Point(10, 10);
            this.BTSelector.Margin = new Padding(3, 3, 10, 25);
            this.BTSelector.Name = "BTSelector";
            this.BTSelector.Size = new Size(764, 33);
            this.BTSelector.TabIndex = 0;
            this.BTSelector.SelectedIndexChanged += new EventHandler(this.BTSelector_SelectedIndexChanged);
            // 
            // InPanel7
            // 
            this.InPanel7.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.InPanel7.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.InPanel7.BorderColor = Color.DodgerBlue;
            this.InPanel7.BorderRadius = 5;
            this.InPanel7.BorderSize = 0;
            this.InPanel7.Controls.Add(this.BT_HardwareID);
            this.InPanel7.Controls.Add(this.BT_HardwareID_V);
            this.InPanel7.Location = new Point(10, 414);
            this.InPanel7.Margin = new Padding(3, 3, 3, 25);
            this.InPanel7.Name = "InPanel7";
            this.InPanel7.Padding = new Padding(5);
            this.InPanel7.Size = new Size(764, 50);
            this.InPanel7.TabIndex = 7;
            // 
            // BT_HardwareID
            // 
            this.BT_HardwareID.BackColor = Color.Transparent;
            this.BT_HardwareID.Dock = DockStyle.Left;
            this.BT_HardwareID.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BT_HardwareID.ImeMode = ImeMode.NoControl;
            this.BT_HardwareID.Location = new Point(5, 5);
            this.BT_HardwareID.Margin = new Padding(3, 0, 3, 25);
            this.BT_HardwareID.Name = "BT_HardwareID";
            this.BT_HardwareID.Padding = new Padding(5, 0, 0, 0);
            this.BT_HardwareID.Size = new Size(306, 40);
            this.BT_HardwareID.TabIndex = 0;
            this.BT_HardwareID.Text = "Bluetooth Donanım Kimliği:";
            this.BT_HardwareID.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // BT_HardwareID_V
            // 
            this.BT_HardwareID_V.BackColor = Color.Transparent;
            this.BT_HardwareID_V.Dock = DockStyle.Right;
            this.BT_HardwareID_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BT_HardwareID_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BT_HardwareID_V.ImeMode = ImeMode.NoControl;
            this.BT_HardwareID_V.Location = new Point(373, 5);
            this.BT_HardwareID_V.Margin = new Padding(3, 0, 3, 25);
            this.BT_HardwareID_V.Name = "BT_HardwareID_V";
            this.BT_HardwareID_V.Size = new Size(386, 40);
            this.BT_HardwareID_V.TabIndex = 1;
            this.BT_HardwareID_V.Text = "N/A";
            this.BT_HardwareID_V.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // InPanel6
            // 
            this.InPanel6.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.InPanel6.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.InPanel6.BorderColor = Color.DodgerBlue;
            this.InPanel6.BorderRadius = 5;
            this.InPanel6.BorderSize = 0;
            this.InPanel6.Controls.Add(this.BT_Publisher);
            this.InPanel6.Controls.Add(this.BT_Publisher_V);
            this.InPanel6.Location = new Point(10, 356);
            this.InPanel6.Margin = new Padding(3, 3, 3, 5);
            this.InPanel6.Name = "InPanel6";
            this.InPanel6.Padding = new Padding(5);
            this.InPanel6.Size = new Size(764, 50);
            this.InPanel6.TabIndex = 6;
            // 
            // BT_Publisher
            // 
            this.BT_Publisher.BackColor = Color.Transparent;
            this.BT_Publisher.Dock = DockStyle.Left;
            this.BT_Publisher.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BT_Publisher.ImeMode = ImeMode.NoControl;
            this.BT_Publisher.Location = new Point(5, 5);
            this.BT_Publisher.Margin = new Padding(3, 0, 3, 25);
            this.BT_Publisher.Name = "BT_Publisher";
            this.BT_Publisher.Padding = new Padding(5, 0, 0, 0);
            this.BT_Publisher.Size = new Size(306, 40);
            this.BT_Publisher.TabIndex = 0;
            this.BT_Publisher.Text = "Bluetooth Yayıncısı:";
            this.BT_Publisher.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // BT_Publisher_V
            // 
            this.BT_Publisher_V.BackColor = Color.Transparent;
            this.BT_Publisher_V.Dock = DockStyle.Right;
            this.BT_Publisher_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BT_Publisher_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BT_Publisher_V.ImeMode = ImeMode.NoControl;
            this.BT_Publisher_V.Location = new Point(373, 5);
            this.BT_Publisher_V.Margin = new Padding(3, 0, 3, 25);
            this.BT_Publisher_V.Name = "BT_Publisher_V";
            this.BT_Publisher_V.Size = new Size(386, 40);
            this.BT_Publisher_V.TabIndex = 1;
            this.BT_Publisher_V.Text = "N/A";
            this.BT_Publisher_V.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // InPanel5
            // 
            this.InPanel5.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.InPanel5.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.InPanel5.BorderColor = Color.DodgerBlue;
            this.InPanel5.BorderRadius = 5;
            this.InPanel5.BorderSize = 0;
            this.InPanel5.Controls.Add(this.BT_DriverDate);
            this.InPanel5.Controls.Add(this.BT_DriverDate_V);
            this.InPanel5.Location = new Point(10, 298);
            this.InPanel5.Margin = new Padding(3, 3, 3, 5);
            this.InPanel5.Name = "InPanel5";
            this.InPanel5.Padding = new Padding(5);
            this.InPanel5.Size = new Size(764, 50);
            this.InPanel5.TabIndex = 5;
            // 
            // BT_DriverDate
            // 
            this.BT_DriverDate.BackColor = Color.Transparent;
            this.BT_DriverDate.Dock = DockStyle.Left;
            this.BT_DriverDate.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BT_DriverDate.ImeMode = ImeMode.NoControl;
            this.BT_DriverDate.Location = new Point(5, 5);
            this.BT_DriverDate.Margin = new Padding(3, 0, 3, 25);
            this.BT_DriverDate.Name = "BT_DriverDate";
            this.BT_DriverDate.Padding = new Padding(5, 0, 0, 0);
            this.BT_DriverDate.Size = new Size(306, 40);
            this.BT_DriverDate.TabIndex = 0;
            this.BT_DriverDate.Text = "Bluetooth Sürücü Tarihi:";
            this.BT_DriverDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // BT_DriverDate_V
            // 
            this.BT_DriverDate_V.BackColor = Color.Transparent;
            this.BT_DriverDate_V.Dock = DockStyle.Right;
            this.BT_DriverDate_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BT_DriverDate_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BT_DriverDate_V.ImeMode = ImeMode.NoControl;
            this.BT_DriverDate_V.Location = new Point(373, 5);
            this.BT_DriverDate_V.Margin = new Padding(3, 0, 3, 25);
            this.BT_DriverDate_V.Name = "BT_DriverDate_V";
            this.BT_DriverDate_V.Size = new Size(386, 40);
            this.BT_DriverDate_V.TabIndex = 1;
            this.BT_DriverDate_V.Text = "N/A";
            this.BT_DriverDate_V.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // InPanel4
            // 
            this.InPanel4.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.InPanel4.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.InPanel4.BorderColor = Color.DodgerBlue;
            this.InPanel4.BorderRadius = 5;
            this.InPanel4.BorderSize = 0;
            this.InPanel4.Controls.Add(this.BT_DriverVersion);
            this.InPanel4.Controls.Add(this.BT_DriverVersion_V);
            this.InPanel4.Location = new Point(10, 240);
            this.InPanel4.Margin = new Padding(3, 3, 3, 5);
            this.InPanel4.Name = "InPanel4";
            this.InPanel4.Padding = new Padding(5);
            this.InPanel4.Size = new Size(764, 50);
            this.InPanel4.TabIndex = 4;
            // 
            // BT_DriverVersion
            // 
            this.BT_DriverVersion.BackColor = Color.Transparent;
            this.BT_DriverVersion.Dock = DockStyle.Left;
            this.BT_DriverVersion.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BT_DriverVersion.ImeMode = ImeMode.NoControl;
            this.BT_DriverVersion.Location = new Point(5, 5);
            this.BT_DriverVersion.Margin = new Padding(3, 0, 3, 25);
            this.BT_DriverVersion.Name = "BT_DriverVersion";
            this.BT_DriverVersion.Padding = new Padding(5, 0, 0, 0);
            this.BT_DriverVersion.Size = new Size(306, 40);
            this.BT_DriverVersion.TabIndex = 0;
            this.BT_DriverVersion.Text = "Bluetooth Sürücü Sürümü:";
            this.BT_DriverVersion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // BT_DriverVersion_V
            // 
            this.BT_DriverVersion_V.BackColor = Color.Transparent;
            this.BT_DriverVersion_V.Dock = DockStyle.Right;
            this.BT_DriverVersion_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BT_DriverVersion_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BT_DriverVersion_V.ImeMode = ImeMode.NoControl;
            this.BT_DriverVersion_V.Location = new Point(373, 5);
            this.BT_DriverVersion_V.Margin = new Padding(3, 0, 3, 25);
            this.BT_DriverVersion_V.Name = "BT_DriverVersion_V";
            this.BT_DriverVersion_V.Size = new Size(386, 40);
            this.BT_DriverVersion_V.TabIndex = 1;
            this.BT_DriverVersion_V.Text = "N/A";
            this.BT_DriverVersion_V.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // InPanel3
            // 
            this.InPanel3.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.InPanel3.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.InPanel3.BorderColor = Color.DodgerBlue;
            this.InPanel3.BorderRadius = 5;
            this.InPanel3.BorderSize = 0;
            this.InPanel3.Controls.Add(this.BT_LMPVersion);
            this.InPanel3.Controls.Add(this.BT_LMPVersion_V);
            this.InPanel3.Location = new Point(10, 182);
            this.InPanel3.Margin = new Padding(3, 3, 3, 5);
            this.InPanel3.Name = "InPanel3";
            this.InPanel3.Padding = new Padding(5);
            this.InPanel3.Size = new Size(764, 50);
            this.InPanel3.TabIndex = 3;
            // 
            // BT_LMPVersion
            // 
            this.BT_LMPVersion.BackColor = Color.Transparent;
            this.BT_LMPVersion.Dock = DockStyle.Left;
            this.BT_LMPVersion.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BT_LMPVersion.ImeMode = ImeMode.NoControl;
            this.BT_LMPVersion.Location = new Point(5, 5);
            this.BT_LMPVersion.Margin = new Padding(3, 0, 3, 25);
            this.BT_LMPVersion.Name = "BT_LMPVersion";
            this.BT_LMPVersion.Padding = new Padding(5, 0, 0, 0);
            this.BT_LMPVersion.Size = new Size(306, 40);
            this.BT_LMPVersion.TabIndex = 0;
            this.BT_LMPVersion.Text = "Bluetooth LMP Sürümü:";
            this.BT_LMPVersion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // BT_LMPVersion_V
            // 
            this.BT_LMPVersion_V.BackColor = Color.Transparent;
            this.BT_LMPVersion_V.Dock = DockStyle.Right;
            this.BT_LMPVersion_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BT_LMPVersion_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BT_LMPVersion_V.ImeMode = ImeMode.NoControl;
            this.BT_LMPVersion_V.Location = new Point(373, 5);
            this.BT_LMPVersion_V.Margin = new Padding(3, 0, 3, 25);
            this.BT_LMPVersion_V.Name = "BT_LMPVersion_V";
            this.BT_LMPVersion_V.Size = new Size(386, 40);
            this.BT_LMPVersion_V.TabIndex = 1;
            this.BT_LMPVersion_V.Text = "N/A";
            this.BT_LMPVersion_V.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // InPanel2
            // 
            this.InPanel2.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.InPanel2.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.InPanel2.BorderColor = Color.DodgerBlue;
            this.InPanel2.BorderRadius = 5;
            this.InPanel2.BorderSize = 0;
            this.InPanel2.Controls.Add(this.BT_Version);
            this.InPanel2.Controls.Add(this.BT_Version_V);
            this.InPanel2.Location = new Point(10, 124);
            this.InPanel2.Margin = new Padding(3, 3, 3, 5);
            this.InPanel2.Name = "InPanel2";
            this.InPanel2.Padding = new Padding(5);
            this.InPanel2.Size = new Size(764, 50);
            this.InPanel2.TabIndex = 2;
            // 
            // BT_Version
            // 
            this.BT_Version.BackColor = Color.Transparent;
            this.BT_Version.Dock = DockStyle.Left;
            this.BT_Version.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BT_Version.ImeMode = ImeMode.NoControl;
            this.BT_Version.Location = new Point(5, 5);
            this.BT_Version.Margin = new Padding(3, 0, 3, 25);
            this.BT_Version.Name = "BT_Version";
            this.BT_Version.Padding = new Padding(5, 0, 0, 0);
            this.BT_Version.Size = new Size(306, 40);
            this.BT_Version.TabIndex = 0;
            this.BT_Version.Text = "Bluetooth Sürümü:";
            this.BT_Version.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // BT_Version_V
            // 
            this.BT_Version_V.BackColor = Color.Transparent;
            this.BT_Version_V.Dock = DockStyle.Right;
            this.BT_Version_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BT_Version_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BT_Version_V.ImeMode = ImeMode.NoControl;
            this.BT_Version_V.Location = new Point(373, 5);
            this.BT_Version_V.Margin = new Padding(3, 0, 3, 25);
            this.BT_Version_V.Name = "BT_Version_V";
            this.BT_Version_V.Size = new Size(386, 40);
            this.BT_Version_V.TabIndex = 1;
            this.BT_Version_V.Text = "N/A";
            this.BT_Version_V.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // InPanel1
            // 
            this.InPanel1.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.InPanel1.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.InPanel1.BorderColor = Color.DodgerBlue;
            this.InPanel1.BorderRadius = 5;
            this.InPanel1.BorderSize = 0;
            this.InPanel1.Controls.Add(this.BT_Adapter);
            this.InPanel1.Controls.Add(this.BT_Adapter_V);
            this.InPanel1.Location = new Point(10, 66);
            this.InPanel1.Margin = new Padding(3, 3, 3, 5);
            this.InPanel1.Name = "InPanel1";
            this.InPanel1.Padding = new Padding(5);
            this.InPanel1.Size = new Size(764, 50);
            this.InPanel1.TabIndex = 1;
            // 
            // BT_Adapter
            // 
            this.BT_Adapter.BackColor = Color.Transparent;
            this.BT_Adapter.Dock = DockStyle.Left;
            this.BT_Adapter.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BT_Adapter.ImeMode = ImeMode.NoControl;
            this.BT_Adapter.Location = new Point(5, 5);
            this.BT_Adapter.Margin = new Padding(3, 0, 3, 25);
            this.BT_Adapter.Name = "BT_Adapter";
            this.BT_Adapter.Padding = new Padding(5, 0, 0, 0);
            this.BT_Adapter.Size = new Size(306, 40);
            this.BT_Adapter.TabIndex = 0;
            this.BT_Adapter.Text = "Adaptör Adı:";
            this.BT_Adapter.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // BT_Adapter_V
            // 
            this.BT_Adapter_V.BackColor = Color.Transparent;
            this.BT_Adapter_V.Dock = DockStyle.Right;
            this.BT_Adapter_V.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.BT_Adapter_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BT_Adapter_V.ImeMode = ImeMode.NoControl;
            this.BT_Adapter_V.Location = new Point(373, 5);
            this.BT_Adapter_V.Margin = new Padding(3, 0, 3, 25);
            this.BT_Adapter_V.Name = "BT_Adapter_V";
            this.BT_Adapter_V.Size = new Size(386, 40);
            this.BT_Adapter_V.TabIndex = 1;
            this.BT_Adapter_V.Text = "N/A";
            this.BT_Adapter_V.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // BTCopyInfoBtn
            // 
            this.BTCopyInfoBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BTCopyInfoBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BTCopyInfoBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.BTCopyInfoBtn.BorderColor = Color.DodgerBlue;
            this.BTCopyInfoBtn.BorderRadius = 10;
            this.BTCopyInfoBtn.BorderSize = 0;
            this.BTCopyInfoBtn.Cursor = Cursors.Hand;
            this.BTCopyInfoBtn.Dock = DockStyle.Bottom;
            this.BTCopyInfoBtn.Enabled = false;
            this.BTCopyInfoBtn.FlatAppearance.BorderSize = 0;
            this.BTCopyInfoBtn.FlatStyle = FlatStyle.Flat;
            this.BTCopyInfoBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.BTCopyInfoBtn.ForeColor = Color.WhiteSmoke;
            this.BTCopyInfoBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.BTCopyInfoBtn.Location = new Point(10, 492);
            this.BTCopyInfoBtn.Name = "BTCopyInfoBtn";
            this.BTCopyInfoBtn.Padding = new Padding(5, 0, 5, 0);
            this.BTCopyInfoBtn.Size = new Size(764, 36);
            this.BTCopyInfoBtn.TabIndex = 8;
            this.BTCopyInfoBtn.Text = "Copy BT Info";
            this.BTCopyInfoBtn.TextColor = Color.WhiteSmoke;
            this.BTCopyInfoBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BTCopyInfoBtn.UseVisualStyleBackColor = false;
            this.BTCopyInfoBtn.Click += new EventHandler(this.BTCopyInfoBtn_Click);
            // 
            // GlowBluetoothFinderTool
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(784, 538);
            this.Controls.Add(this.BackPanel);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.GlowLogo;
            this.MaximizeBox = false;
            this.Name = "GlowBluetoothFinderTool";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "GlowBluetoothFinderTool";
            this.FormClosing += new FormClosingEventHandler(this.GlowBluetoothFinderTool_FormClosing);
            this.Load += new EventHandler(this.GlowBluetoothFinderTool_Load);
            this.BackPanel.ResumeLayout(false);
            this.InPanel7.ResumeLayout(false);
            this.InPanel6.ResumeLayout(false);
            this.InPanel5.ResumeLayout(false);
            this.InPanel4.ResumeLayout(false);
            this.InPanel3.ResumeLayout(false);
            this.InPanel2.ResumeLayout(false);
            this.InPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel BackPanel;
        internal Label BT_Adapter;
        internal Label BT_Adapter_V;
        private TSCustomButton BTCopyInfoBtn;
        private TSCustomPanel InPanel1;
        private TSCustomPanel InPanel3;
        internal Label BT_LMPVersion;
        internal Label BT_LMPVersion_V;
        private TSCustomPanel InPanel2;
        internal Label BT_Version;
        internal Label BT_Version_V;
        private TSCustomPanel InPanel4;
        internal Label BT_DriverVersion;
        internal Label BT_DriverVersion_V;
        private TSCustomPanel InPanel6;
        internal Label BT_Publisher;
        internal Label BT_Publisher_V;
        private TSCustomPanel InPanel5;
        internal Label BT_DriverDate;
        internal Label BT_DriverDate_V;
        private TSCustomPanel InPanel7;
        internal Label BT_HardwareID;
        internal Label BT_HardwareID_V;
        private TSCustomComboBox BTSelector;
    }
}
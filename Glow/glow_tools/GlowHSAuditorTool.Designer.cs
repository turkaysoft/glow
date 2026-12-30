using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Glow.Properties;
namespace Glow.glow_tools
{
    partial class GlowHSAuditorTool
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
            this.components = new Container();
            this.MainToolTip = new ToolTip(this.components);
            this.Panel_IOMMU = new TSCustomPanel();
            this.PB_IOMMU = new PictureBox();
            this.Panel_IOMMU_Status = new TSCustomPanel();
            this.Label_IOMMU = new Label();
            this.Label_IOMMU_V = new Label();
            this.Panel_HVCI = new TSCustomPanel();
            this.PB_HVCI = new PictureBox();
            this.Panel_HVCI_Status = new TSCustomPanel();
            this.Label_HVCI = new Label();
            this.Label_HVCI_V = new Label();
            this.Panel_VBS = new TSCustomPanel();
            this.PB_VBS = new PictureBox();
            this.Panel_VBS_Status = new TSCustomPanel();
            this.Label_VBS = new Label();
            this.Label_VBS_V = new Label();
            this.Panel_TPM = new TSCustomPanel();
            this.PB_TPM = new PictureBox();
            this.Panel_TPM_Status = new TSCustomPanel();
            this.Label_TPM = new Label();
            this.Label_TPM_V = new Label();
            this.Panel_UEFISecureBoot = new TSCustomPanel();
            this.PB_UEFISecureBoot = new PictureBox();
            this.Panel_UEFISecureBoot_Status = new TSCustomPanel();
            this.Label_UEFISecureBoot = new Label();
            this.Label_UEFISecureBoot_V = new Label();
            this.Button_Check = new TSCustomButton();
            this.Panel_OS = new TSCustomPanel();
            this.PB_OS = new PictureBox();
            this.Panel_OS_Status = new TSCustomPanel();
            this.Label_OS = new Label();
            this.Label_OS_V = new Label();
            this.Button_Export = new TSCustomButton();
            this.Panel_IOMMU.SuspendLayout();
            ((ISupportInitialize)(this.PB_IOMMU)).BeginInit();
            this.Panel_HVCI.SuspendLayout();
            ((ISupportInitialize)(this.PB_HVCI)).BeginInit();
            this.Panel_VBS.SuspendLayout();
            ((ISupportInitialize)(this.PB_VBS)).BeginInit();
            this.Panel_TPM.SuspendLayout();
            ((ISupportInitialize)(this.PB_TPM)).BeginInit();
            this.Panel_UEFISecureBoot.SuspendLayout();
            ((ISupportInitialize)(this.PB_UEFISecureBoot)).BeginInit();
            this.Panel_OS.SuspendLayout();
            ((ISupportInitialize)(this.PB_OS)).BeginInit();
            this.SuspendLayout();
            // 
            // MainToolTip
            // 
            this.MainToolTip.BackColor = Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.MainToolTip.ForeColor = Color.White;
            this.MainToolTip.OwnerDraw = true;
            this.MainToolTip.Draw += new DrawToolTipEventHandler(this.MainToolTip_Draw);
            // 
            // Panel_IOMMU
            // 
            this.Panel_IOMMU.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.Panel_IOMMU.BackColor = Color.White;
            this.Panel_IOMMU.BorderColor = Color.DodgerBlue;
            this.Panel_IOMMU.BorderRadius = 10;
            this.Panel_IOMMU.BorderSize = 0;
            this.Panel_IOMMU.Controls.Add(this.PB_IOMMU);
            this.Panel_IOMMU.Controls.Add(this.Panel_IOMMU_Status);
            this.Panel_IOMMU.Controls.Add(this.Label_IOMMU);
            this.Panel_IOMMU.Controls.Add(this.Label_IOMMU_V);
            this.Panel_IOMMU.Cursor = Cursors.Hand;
            this.Panel_IOMMU.Location = new Point(10, 360);
            this.Panel_IOMMU.Margin = new Padding(0, 0, 0, 10);
            this.Panel_IOMMU.Name = "Panel_IOMMU";
            this.Panel_IOMMU.Padding = new Padding(0, 10, 10, 10);
            this.Panel_IOMMU.Size = new Size(539, 60);
            this.Panel_IOMMU.TabIndex = 5;
            this.Panel_IOMMU.DoubleClick += new EventHandler(this.Panel_IOMMU_DoubleClick);
            // 
            // PB_IOMMU
            // 
            this.PB_IOMMU.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.PB_IOMMU.BackgroundImageLayout = ImageLayout.Zoom;
            this.PB_IOMMU.Location = new Point(504, 19);
            this.PB_IOMMU.Name = "PB_IOMMU";
            this.PB_IOMMU.Size = new Size(22, 22);
            this.PB_IOMMU.TabIndex = 1;
            this.PB_IOMMU.TabStop = false;
            // 
            // Panel_IOMMU_Status
            // 
            this.Panel_IOMMU_Status.BackColor = Color.Green;
            this.Panel_IOMMU_Status.BorderColor = Color.DodgerBlue;
            this.Panel_IOMMU_Status.BorderRadius = 3;
            this.Panel_IOMMU_Status.BorderSize = 0;
            this.Panel_IOMMU_Status.Dock = DockStyle.Left;
            this.Panel_IOMMU_Status.Location = new Point(0, 10);
            this.Panel_IOMMU_Status.Margin = new Padding(3, 3, 7, 3);
            this.Panel_IOMMU_Status.Name = "Panel_IOMMU_Status";
            this.Panel_IOMMU_Status.Size = new Size(6, 40);
            this.Panel_IOMMU_Status.TabIndex = 0;
            // 
            // Label_IOMMU
            // 
            this.Label_IOMMU.AutoSize = true;
            this.Label_IOMMU.BackColor = Color.Transparent;
            this.Label_IOMMU.Cursor = Cursors.Default;
            this.Label_IOMMU.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Label_IOMMU.ImeMode = ImeMode.NoControl;
            this.Label_IOMMU.Location = new Point(16, 10);
            this.Label_IOMMU.Margin = new Padding(3, 5, 3, 0);
            this.Label_IOMMU.Name = "Label_IOMMU";
            this.Label_IOMMU.Size = new Size(60, 19);
            this.Label_IOMMU.TabIndex = 1;
            this.Label_IOMMU.Text = "IOMMU";
            // 
            // Label_IOMMU_V
            // 
            this.Label_IOMMU_V.AutoSize = true;
            this.Label_IOMMU_V.BackColor = Color.Transparent;
            this.Label_IOMMU_V.Cursor = Cursors.Default;
            this.Label_IOMMU_V.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Label_IOMMU_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Label_IOMMU_V.ImeMode = ImeMode.NoControl;
            this.Label_IOMMU_V.Location = new Point(16, 31);
            this.Label_IOMMU_V.Margin = new Padding(3, 0, 3, 5);
            this.Label_IOMMU_V.Name = "Label_IOMMU_V";
            this.Label_IOMMU_V.Size = new Size(35, 19);
            this.Label_IOMMU_V.TabIndex = 2;
            this.Label_IOMMU_V.Text = "N/A";
            this.Label_IOMMU_V.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Panel_HVCI
            // 
            this.Panel_HVCI.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.Panel_HVCI.BackColor = Color.White;
            this.Panel_HVCI.BorderColor = Color.DodgerBlue;
            this.Panel_HVCI.BorderRadius = 10;
            this.Panel_HVCI.BorderSize = 0;
            this.Panel_HVCI.Controls.Add(this.PB_HVCI);
            this.Panel_HVCI.Controls.Add(this.Panel_HVCI_Status);
            this.Panel_HVCI.Controls.Add(this.Label_HVCI);
            this.Panel_HVCI.Controls.Add(this.Label_HVCI_V);
            this.Panel_HVCI.Cursor = Cursors.Hand;
            this.Panel_HVCI.Location = new Point(10, 290);
            this.Panel_HVCI.Margin = new Padding(0, 0, 0, 10);
            this.Panel_HVCI.Name = "Panel_HVCI";
            this.Panel_HVCI.Padding = new Padding(0, 10, 10, 10);
            this.Panel_HVCI.Size = new Size(539, 60);
            this.Panel_HVCI.TabIndex = 4;
            this.Panel_HVCI.DoubleClick += new EventHandler(this.Panel_HVCI_DoubleClick);
            // 
            // PB_HVCI
            // 
            this.PB_HVCI.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.PB_HVCI.BackgroundImageLayout = ImageLayout.Zoom;
            this.PB_HVCI.Location = new Point(504, 19);
            this.PB_HVCI.Name = "PB_HVCI";
            this.PB_HVCI.Size = new Size(22, 22);
            this.PB_HVCI.TabIndex = 1;
            this.PB_HVCI.TabStop = false;
            // 
            // Panel_HVCI_Status
            // 
            this.Panel_HVCI_Status.BackColor = Color.Green;
            this.Panel_HVCI_Status.BorderColor = Color.DodgerBlue;
            this.Panel_HVCI_Status.BorderRadius = 3;
            this.Panel_HVCI_Status.BorderSize = 0;
            this.Panel_HVCI_Status.Dock = DockStyle.Left;
            this.Panel_HVCI_Status.Location = new Point(0, 10);
            this.Panel_HVCI_Status.Margin = new Padding(3, 3, 7, 3);
            this.Panel_HVCI_Status.Name = "Panel_HVCI_Status";
            this.Panel_HVCI_Status.Size = new Size(6, 40);
            this.Panel_HVCI_Status.TabIndex = 0;
            // 
            // Label_HVCI
            // 
            this.Label_HVCI.AutoSize = true;
            this.Label_HVCI.BackColor = Color.Transparent;
            this.Label_HVCI.Cursor = Cursors.Default;
            this.Label_HVCI.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Label_HVCI.ImeMode = ImeMode.NoControl;
            this.Label_HVCI.Location = new Point(16, 10);
            this.Label_HVCI.Margin = new Padding(3, 5, 3, 0);
            this.Label_HVCI.Name = "Label_HVCI";
            this.Label_HVCI.Size = new Size(41, 19);
            this.Label_HVCI.TabIndex = 1;
            this.Label_HVCI.Text = "HVCI";
            // 
            // Label_HVCI_V
            // 
            this.Label_HVCI_V.AutoSize = true;
            this.Label_HVCI_V.BackColor = Color.Transparent;
            this.Label_HVCI_V.Cursor = Cursors.Default;
            this.Label_HVCI_V.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Label_HVCI_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Label_HVCI_V.ImeMode = ImeMode.NoControl;
            this.Label_HVCI_V.Location = new Point(16, 31);
            this.Label_HVCI_V.Margin = new Padding(3, 0, 3, 5);
            this.Label_HVCI_V.Name = "Label_HVCI_V";
            this.Label_HVCI_V.Size = new Size(35, 19);
            this.Label_HVCI_V.TabIndex = 2;
            this.Label_HVCI_V.Text = "N/A";
            this.Label_HVCI_V.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Panel_VBS
            // 
            this.Panel_VBS.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.Panel_VBS.BackColor = Color.White;
            this.Panel_VBS.BorderColor = Color.DodgerBlue;
            this.Panel_VBS.BorderRadius = 10;
            this.Panel_VBS.BorderSize = 0;
            this.Panel_VBS.Controls.Add(this.PB_VBS);
            this.Panel_VBS.Controls.Add(this.Panel_VBS_Status);
            this.Panel_VBS.Controls.Add(this.Label_VBS);
            this.Panel_VBS.Controls.Add(this.Label_VBS_V);
            this.Panel_VBS.Cursor = Cursors.Hand;
            this.Panel_VBS.Location = new Point(10, 220);
            this.Panel_VBS.Margin = new Padding(0, 0, 0, 10);
            this.Panel_VBS.Name = "Panel_VBS";
            this.Panel_VBS.Padding = new Padding(0, 10, 10, 10);
            this.Panel_VBS.Size = new Size(539, 60);
            this.Panel_VBS.TabIndex = 3;
            this.Panel_VBS.DoubleClick += new EventHandler(this.Panel_VBS_DoubleClick);
            // 
            // PB_VBS
            // 
            this.PB_VBS.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.PB_VBS.BackgroundImageLayout = ImageLayout.Zoom;
            this.PB_VBS.Location = new Point(504, 19);
            this.PB_VBS.Name = "PB_VBS";
            this.PB_VBS.Size = new Size(22, 22);
            this.PB_VBS.TabIndex = 1;
            this.PB_VBS.TabStop = false;
            // 
            // Panel_VBS_Status
            // 
            this.Panel_VBS_Status.BackColor = Color.Green;
            this.Panel_VBS_Status.BorderColor = Color.DodgerBlue;
            this.Panel_VBS_Status.BorderRadius = 3;
            this.Panel_VBS_Status.BorderSize = 0;
            this.Panel_VBS_Status.Dock = DockStyle.Left;
            this.Panel_VBS_Status.Location = new Point(0, 10);
            this.Panel_VBS_Status.Margin = new Padding(3, 3, 7, 3);
            this.Panel_VBS_Status.Name = "Panel_VBS_Status";
            this.Panel_VBS_Status.Size = new Size(6, 40);
            this.Panel_VBS_Status.TabIndex = 0;
            // 
            // Label_VBS
            // 
            this.Label_VBS.AutoSize = true;
            this.Label_VBS.BackColor = Color.Transparent;
            this.Label_VBS.Cursor = Cursors.Default;
            this.Label_VBS.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Label_VBS.ImeMode = ImeMode.NoControl;
            this.Label_VBS.Location = new Point(16, 10);
            this.Label_VBS.Margin = new Padding(3, 5, 3, 0);
            this.Label_VBS.Name = "Label_VBS";
            this.Label_VBS.Size = new Size(34, 19);
            this.Label_VBS.TabIndex = 1;
            this.Label_VBS.Text = "VBS";
            // 
            // Label_VBS_V
            // 
            this.Label_VBS_V.AutoSize = true;
            this.Label_VBS_V.BackColor = Color.Transparent;
            this.Label_VBS_V.Cursor = Cursors.Default;
            this.Label_VBS_V.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Label_VBS_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Label_VBS_V.ImeMode = ImeMode.NoControl;
            this.Label_VBS_V.Location = new Point(16, 31);
            this.Label_VBS_V.Margin = new Padding(3, 0, 3, 5);
            this.Label_VBS_V.Name = "Label_VBS_V";
            this.Label_VBS_V.Size = new Size(35, 19);
            this.Label_VBS_V.TabIndex = 2;
            this.Label_VBS_V.Text = "N/A";
            this.Label_VBS_V.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Panel_TPM
            // 
            this.Panel_TPM.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.Panel_TPM.BackColor = Color.White;
            this.Panel_TPM.BorderColor = Color.DodgerBlue;
            this.Panel_TPM.BorderRadius = 10;
            this.Panel_TPM.BorderSize = 0;
            this.Panel_TPM.Controls.Add(this.PB_TPM);
            this.Panel_TPM.Controls.Add(this.Panel_TPM_Status);
            this.Panel_TPM.Controls.Add(this.Label_TPM);
            this.Panel_TPM.Controls.Add(this.Label_TPM_V);
            this.Panel_TPM.Cursor = Cursors.Hand;
            this.Panel_TPM.Location = new Point(10, 150);
            this.Panel_TPM.Margin = new Padding(0, 0, 0, 10);
            this.Panel_TPM.Name = "Panel_TPM";
            this.Panel_TPM.Padding = new Padding(0, 10, 10, 10);
            this.Panel_TPM.Size = new Size(539, 60);
            this.Panel_TPM.TabIndex = 2;
            this.Panel_TPM.DoubleClick += new EventHandler(this.Panel_TPM_DoubleClick);
            // 
            // PB_TPM
            // 
            this.PB_TPM.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.PB_TPM.BackgroundImageLayout = ImageLayout.Zoom;
            this.PB_TPM.Location = new Point(504, 19);
            this.PB_TPM.Name = "PB_TPM";
            this.PB_TPM.Size = new Size(22, 22);
            this.PB_TPM.TabIndex = 1;
            this.PB_TPM.TabStop = false;
            // 
            // Panel_TPM_Status
            // 
            this.Panel_TPM_Status.BackColor = Color.Green;
            this.Panel_TPM_Status.BorderColor = Color.DodgerBlue;
            this.Panel_TPM_Status.BorderRadius = 3;
            this.Panel_TPM_Status.BorderSize = 0;
            this.Panel_TPM_Status.Dock = DockStyle.Left;
            this.Panel_TPM_Status.Location = new Point(0, 10);
            this.Panel_TPM_Status.Margin = new Padding(3, 3, 7, 3);
            this.Panel_TPM_Status.Name = "Panel_TPM_Status";
            this.Panel_TPM_Status.Size = new Size(6, 40);
            this.Panel_TPM_Status.TabIndex = 0;
            // 
            // Label_TPM
            // 
            this.Label_TPM.AutoSize = true;
            this.Label_TPM.BackColor = Color.Transparent;
            this.Label_TPM.Cursor = Cursors.Default;
            this.Label_TPM.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Label_TPM.ImeMode = ImeMode.NoControl;
            this.Label_TPM.Location = new Point(16, 10);
            this.Label_TPM.Margin = new Padding(3, 5, 3, 0);
            this.Label_TPM.Name = "Label_TPM";
            this.Label_TPM.Size = new Size(38, 19);
            this.Label_TPM.TabIndex = 1;
            this.Label_TPM.Text = "TPM";
            // 
            // Label_TPM_V
            // 
            this.Label_TPM_V.AutoSize = true;
            this.Label_TPM_V.BackColor = Color.Transparent;
            this.Label_TPM_V.Cursor = Cursors.Default;
            this.Label_TPM_V.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Label_TPM_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Label_TPM_V.ImeMode = ImeMode.NoControl;
            this.Label_TPM_V.Location = new Point(16, 31);
            this.Label_TPM_V.Margin = new Padding(3, 0, 3, 5);
            this.Label_TPM_V.Name = "Label_TPM_V";
            this.Label_TPM_V.Size = new Size(35, 19);
            this.Label_TPM_V.TabIndex = 2;
            this.Label_TPM_V.Text = "N/A";
            this.Label_TPM_V.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Panel_UEFISecureBoot
            // 
            this.Panel_UEFISecureBoot.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.Panel_UEFISecureBoot.BackColor = Color.White;
            this.Panel_UEFISecureBoot.BorderColor = Color.DodgerBlue;
            this.Panel_UEFISecureBoot.BorderRadius = 10;
            this.Panel_UEFISecureBoot.BorderSize = 0;
            this.Panel_UEFISecureBoot.Controls.Add(this.PB_UEFISecureBoot);
            this.Panel_UEFISecureBoot.Controls.Add(this.Panel_UEFISecureBoot_Status);
            this.Panel_UEFISecureBoot.Controls.Add(this.Label_UEFISecureBoot);
            this.Panel_UEFISecureBoot.Controls.Add(this.Label_UEFISecureBoot_V);
            this.Panel_UEFISecureBoot.Cursor = Cursors.Hand;
            this.Panel_UEFISecureBoot.Location = new Point(10, 80);
            this.Panel_UEFISecureBoot.Margin = new Padding(0, 0, 0, 10);
            this.Panel_UEFISecureBoot.Name = "Panel_UEFISecureBoot";
            this.Panel_UEFISecureBoot.Padding = new Padding(0, 10, 10, 10);
            this.Panel_UEFISecureBoot.Size = new Size(539, 60);
            this.Panel_UEFISecureBoot.TabIndex = 1;
            this.Panel_UEFISecureBoot.DoubleClick += new EventHandler(this.Panel_UEFISecureBoot_DoubleClick);
            // 
            // PB_UEFISecureBoot
            // 
            this.PB_UEFISecureBoot.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.PB_UEFISecureBoot.BackgroundImageLayout = ImageLayout.Zoom;
            this.PB_UEFISecureBoot.Location = new Point(504, 19);
            this.PB_UEFISecureBoot.Name = "PB_UEFISecureBoot";
            this.PB_UEFISecureBoot.Size = new Size(22, 22);
            this.PB_UEFISecureBoot.TabIndex = 1;
            this.PB_UEFISecureBoot.TabStop = false;
            // 
            // Panel_UEFISecureBoot_Status
            // 
            this.Panel_UEFISecureBoot_Status.BackColor = Color.Green;
            this.Panel_UEFISecureBoot_Status.BorderColor = Color.DodgerBlue;
            this.Panel_UEFISecureBoot_Status.BorderRadius = 3;
            this.Panel_UEFISecureBoot_Status.BorderSize = 0;
            this.Panel_UEFISecureBoot_Status.Dock = DockStyle.Left;
            this.Panel_UEFISecureBoot_Status.Location = new Point(0, 10);
            this.Panel_UEFISecureBoot_Status.Margin = new Padding(3, 3, 7, 3);
            this.Panel_UEFISecureBoot_Status.Name = "Panel_UEFISecureBoot_Status";
            this.Panel_UEFISecureBoot_Status.Size = new Size(6, 40);
            this.Panel_UEFISecureBoot_Status.TabIndex = 0;
            // 
            // Label_UEFISecureBoot
            // 
            this.Label_UEFISecureBoot.AutoSize = true;
            this.Label_UEFISecureBoot.BackColor = Color.Transparent;
            this.Label_UEFISecureBoot.Cursor = Cursors.Default;
            this.Label_UEFISecureBoot.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Label_UEFISecureBoot.ImeMode = ImeMode.NoControl;
            this.Label_UEFISecureBoot.Location = new Point(16, 10);
            this.Label_UEFISecureBoot.Margin = new Padding(3, 5, 3, 0);
            this.Label_UEFISecureBoot.Name = "Label_UEFISecureBoot";
            this.Label_UEFISecureBoot.Size = new Size(116, 19);
            this.Label_UEFISecureBoot.TabIndex = 1;
            this.Label_UEFISecureBoot.Text = "UEFI Secure Boot";
            // 
            // Label_UEFISecureBoot_V
            // 
            this.Label_UEFISecureBoot_V.AutoSize = true;
            this.Label_UEFISecureBoot_V.BackColor = Color.Transparent;
            this.Label_UEFISecureBoot_V.Cursor = Cursors.Default;
            this.Label_UEFISecureBoot_V.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Label_UEFISecureBoot_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Label_UEFISecureBoot_V.ImeMode = ImeMode.NoControl;
            this.Label_UEFISecureBoot_V.Location = new Point(16, 31);
            this.Label_UEFISecureBoot_V.Margin = new Padding(3, 0, 3, 5);
            this.Label_UEFISecureBoot_V.Name = "Label_UEFISecureBoot_V";
            this.Label_UEFISecureBoot_V.Size = new Size(35, 19);
            this.Label_UEFISecureBoot_V.TabIndex = 2;
            this.Label_UEFISecureBoot_V.Text = "N/A";
            this.Label_UEFISecureBoot_V.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Button_Check
            // 
            this.Button_Check.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Button_Check.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Button_Check.BorderColor = Color.DodgerBlue;
            this.Button_Check.BorderRadius = 10;
            this.Button_Check.BorderSize = 0;
            this.Button_Check.Cursor = Cursors.Hand;
            this.Button_Check.FlatAppearance.BorderSize = 0;
            this.Button_Check.FlatStyle = FlatStyle.Flat;
            this.Button_Check.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.Button_Check.ForeColor = Color.White;
            this.Button_Check.ImageAlign = ContentAlignment.MiddleLeft;
            this.Button_Check.Location = new Point(10, 430);
            this.Button_Check.Margin = new Padding(0, 0, 0, 10);
            this.Button_Check.Name = "Button_Check";
            this.Button_Check.Padding = new Padding(5, 0, 5, 0);
            this.Button_Check.Size = new Size(539, 37);
            this.Button_Check.TabIndex = 6;
            this.Button_Check.Text = "Check";
            this.Button_Check.TextAlign = ContentAlignment.MiddleLeft;
            this.Button_Check.TextColor = Color.White;
            this.Button_Check.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.Button_Check.UseVisualStyleBackColor = false;
            this.Button_Check.Click += new EventHandler(this.Button_Check_Click);
            // 
            // Panel_OS
            // 
            this.Panel_OS.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.Panel_OS.BackColor = Color.White;
            this.Panel_OS.BorderColor = Color.DodgerBlue;
            this.Panel_OS.BorderRadius = 10;
            this.Panel_OS.BorderSize = 0;
            this.Panel_OS.Controls.Add(this.PB_OS);
            this.Panel_OS.Controls.Add(this.Panel_OS_Status);
            this.Panel_OS.Controls.Add(this.Label_OS);
            this.Panel_OS.Controls.Add(this.Label_OS_V);
            this.Panel_OS.Cursor = Cursors.Hand;
            this.Panel_OS.Location = new Point(10, 10);
            this.Panel_OS.Margin = new Padding(0, 0, 0, 10);
            this.Panel_OS.Name = "Panel_OS";
            this.Panel_OS.Padding = new Padding(0, 10, 10, 10);
            this.Panel_OS.Size = new Size(539, 60);
            this.Panel_OS.TabIndex = 0;
            this.Panel_OS.DoubleClick += new EventHandler(this.Panel_OS_DoubleClick);
            // 
            // PB_OS
            // 
            this.PB_OS.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.PB_OS.BackgroundImageLayout = ImageLayout.Zoom;
            this.PB_OS.Location = new Point(504, 19);
            this.PB_OS.Name = "PB_OS";
            this.PB_OS.Size = new Size(22, 22);
            this.PB_OS.TabIndex = 1;
            this.PB_OS.TabStop = false;
            // 
            // Panel_OS_Status
            // 
            this.Panel_OS_Status.BackColor = Color.Green;
            this.Panel_OS_Status.BorderColor = Color.DodgerBlue;
            this.Panel_OS_Status.BorderRadius = 3;
            this.Panel_OS_Status.BorderSize = 0;
            this.Panel_OS_Status.Dock = DockStyle.Left;
            this.Panel_OS_Status.Location = new Point(0, 10);
            this.Panel_OS_Status.Margin = new Padding(3, 3, 7, 3);
            this.Panel_OS_Status.Name = "Panel_OS_Status";
            this.Panel_OS_Status.Size = new Size(6, 40);
            this.Panel_OS_Status.TabIndex = 0;
            // 
            // Label_OS
            // 
            this.Label_OS.AutoSize = true;
            this.Label_OS.BackColor = Color.Transparent;
            this.Label_OS.Cursor = Cursors.Default;
            this.Label_OS.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Label_OS.ImeMode = ImeMode.NoControl;
            this.Label_OS.Location = new Point(16, 10);
            this.Label_OS.Margin = new Padding(3, 5, 3, 0);
            this.Label_OS.Name = "Label_OS";
            this.Label_OS.Size = new Size(121, 19);
            this.Label_OS.TabIndex = 1;
            this.Label_OS.Text = "Operating System";
            // 
            // Label_OS_V
            // 
            this.Label_OS_V.AutoSize = true;
            this.Label_OS_V.BackColor = Color.Transparent;
            this.Label_OS_V.Cursor = Cursors.Default;
            this.Label_OS_V.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Label_OS_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Label_OS_V.ImeMode = ImeMode.NoControl;
            this.Label_OS_V.Location = new Point(16, 31);
            this.Label_OS_V.Margin = new Padding(3, 0, 3, 5);
            this.Label_OS_V.Name = "Label_OS_V";
            this.Label_OS_V.Size = new Size(35, 19);
            this.Label_OS_V.TabIndex = 2;
            this.Label_OS_V.Text = "N/A";
            this.Label_OS_V.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Button_Export
            // 
            this.Button_Export.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Button_Export.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Button_Export.BorderColor = Color.DodgerBlue;
            this.Button_Export.BorderRadius = 10;
            this.Button_Export.BorderSize = 0;
            this.Button_Export.Cursor = Cursors.Hand;
            this.Button_Export.Dock = DockStyle.Bottom;
            this.Button_Export.FlatAppearance.BorderSize = 0;
            this.Button_Export.FlatStyle = FlatStyle.Flat;
            this.Button_Export.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.Button_Export.ForeColor = Color.White;
            this.Button_Export.ImageAlign = ContentAlignment.MiddleLeft;
            this.Button_Export.Location = new Point(10, 477);
            this.Button_Export.Margin = new Padding(0, 0, 0, 10);
            this.Button_Export.Name = "Button_Export";
            this.Button_Export.Padding = new Padding(5, 0, 5, 0);
            this.Button_Export.Size = new Size(539, 37);
            this.Button_Export.TabIndex = 7;
            this.Button_Export.Text = "Export";
            this.Button_Export.TextAlign = ContentAlignment.MiddleLeft;
            this.Button_Export.TextColor = Color.White;
            this.Button_Export.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.Button_Export.UseVisualStyleBackColor = false;
            this.Button_Export.Click += new EventHandler(this.Button_Export_Click);
            // 
            // GlowHSAuditorTool
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(559, 524);
            this.Controls.Add(this.Button_Export);
            this.Controls.Add(this.Panel_IOMMU);
            this.Controls.Add(this.Panel_HVCI);
            this.Controls.Add(this.Panel_VBS);
            this.Controls.Add(this.Panel_TPM);
            this.Controls.Add(this.Panel_UEFISecureBoot);
            this.Controls.Add(this.Button_Check);
            this.Controls.Add(this.Panel_OS);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.GlowLogo;
            this.MaximizeBox = false;
            this.Name = "GlowHSAuditorTool";
            this.Padding = new Padding(10);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "GlowHSAuditorTool";
            this.Load += new EventHandler(this.GlowHSAuditorTool_Load);
            this.Panel_IOMMU.ResumeLayout(false);
            this.Panel_IOMMU.PerformLayout();
            ((ISupportInitialize)(this.PB_IOMMU)).EndInit();
            this.Panel_HVCI.ResumeLayout(false);
            this.Panel_HVCI.PerformLayout();
            ((ISupportInitialize)(this.PB_HVCI)).EndInit();
            this.Panel_VBS.ResumeLayout(false);
            this.Panel_VBS.PerformLayout();
            ((ISupportInitialize)(this.PB_VBS)).EndInit();
            this.Panel_TPM.ResumeLayout(false);
            this.Panel_TPM.PerformLayout();
            ((ISupportInitialize)(this.PB_TPM)).EndInit();
            this.Panel_UEFISecureBoot.ResumeLayout(false);
            this.Panel_UEFISecureBoot.PerformLayout();
            ((ISupportInitialize)(this.PB_UEFISecureBoot)).EndInit();
            this.Panel_OS.ResumeLayout(false);
            this.Panel_OS.PerformLayout();
            ((ISupportInitialize)(this.PB_OS)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private TSCustomPanel Panel_OS;
        internal Label Label_OS;
        internal Label Label_OS_V;
        private TSCustomPanel Panel_OS_Status;
        private PictureBox PB_OS;
        private TSCustomButton Button_Check;
        private TSCustomPanel Panel_UEFISecureBoot;
        private PictureBox PB_UEFISecureBoot;
        private TSCustomPanel Panel_UEFISecureBoot_Status;
        internal Label Label_UEFISecureBoot;
        internal Label Label_UEFISecureBoot_V;
        private TSCustomPanel Panel_TPM;
        private PictureBox PB_TPM;
        private TSCustomPanel Panel_TPM_Status;
        internal Label Label_TPM;
        internal Label Label_TPM_V;
        private TSCustomPanel Panel_VBS;
        private PictureBox PB_VBS;
        private TSCustomPanel Panel_VBS_Status;
        internal Label Label_VBS;
        internal Label Label_VBS_V;
        private TSCustomPanel Panel_HVCI;
        private PictureBox PB_HVCI;
        private TSCustomPanel Panel_HVCI_Status;
        internal Label Label_HVCI;
        internal Label Label_HVCI_V;
        private TSCustomPanel Panel_IOMMU;
        private PictureBox PB_IOMMU;
        private TSCustomPanel Panel_IOMMU_Status;
        internal Label Label_IOMMU;
        internal Label Label_IOMMU_V;
        private ToolTip MainToolTip;
        private TSCustomButton Button_Export;
    }
}
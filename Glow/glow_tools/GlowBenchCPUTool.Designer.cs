using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Glow.Properties;
namespace Glow.glow_tools
{
    partial class GlowBenchCPUTool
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
            this.Bench_BG_Panel = new Panel();
            this.BtnPanel = new Panel();
            this.Bench_Start = new TSCustomButton();
            this.Bench_Stop = new TSCustomButton();
            this.Bench_TLP_R_P2 = new Panel();
            this.Bench_Label_RMulti = new Label();
            this.Bench_Label_RMultiResult = new Label();
            this.Bench_TLP_T_P2 = new Panel();
            this.Bench_ModeSelector_List = new TSCustomComboBox();
            this.Bench_ModeSelector = new Label();
            this.Bench_TLP_R_P1 = new Panel();
            this.Bench_Label_RSingle = new Label();
            this.Bench_Label_RSingleResult = new Label();
            this.Bench_TLP_T_P3 = new Panel();
            this.Bench_TimeSelector_List = new TSCustomComboBox();
            this.Bench_TimeCustom = new TextBox();
            this.Bench_TimeSelector = new Label();
            this.Bench_TLP_T_P1 = new Panel();
            this.Bench_CPUName = new Label();
            this.Bench_CPUCores = new Label();
            this.Bench_BG_Panel.SuspendLayout();
            this.BtnPanel.SuspendLayout();
            this.Bench_TLP_R_P2.SuspendLayout();
            this.Bench_TLP_T_P2.SuspendLayout();
            this.Bench_TLP_R_P1.SuspendLayout();
            this.Bench_TLP_T_P3.SuspendLayout();
            this.Bench_TLP_T_P1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Bench_BG_Panel
            // 
            this.Bench_BG_Panel.Controls.Add(this.BtnPanel);
            this.Bench_BG_Panel.Controls.Add(this.Bench_TLP_R_P2);
            this.Bench_BG_Panel.Controls.Add(this.Bench_TLP_T_P2);
            this.Bench_BG_Panel.Controls.Add(this.Bench_TLP_R_P1);
            this.Bench_BG_Panel.Controls.Add(this.Bench_TLP_T_P3);
            this.Bench_BG_Panel.Controls.Add(this.Bench_TLP_T_P1);
            this.Bench_BG_Panel.Dock = DockStyle.Fill;
            this.Bench_BG_Panel.Location = new Point(0, 0);
            this.Bench_BG_Panel.Name = "Bench_BG_Panel";
            this.Bench_BG_Panel.Padding = new Padding(10);
            this.Bench_BG_Panel.Size = new Size(734, 311);
            this.Bench_BG_Panel.TabIndex = 0;
            // 
            // BtnPanel
            // 
            this.BtnPanel.AutoSize = true;
            this.BtnPanel.Controls.Add(this.Bench_Start);
            this.BtnPanel.Controls.Add(this.Bench_Stop);
            this.BtnPanel.Location = new Point(10, 263);
            this.BtnPanel.Margin = new Padding(0);
            this.BtnPanel.Name = "BtnPanel";
            this.BtnPanel.Size = new Size(714, 36);
            this.BtnPanel.TabIndex = 5;
            // 
            // Bench_Start
            // 
            this.Bench_Start.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Bench_Start.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Bench_Start.BackgroundImageLayout = ImageLayout.Zoom;
            this.Bench_Start.BorderColor = Color.DodgerBlue;
            this.Bench_Start.BorderRadius = 10;
            this.Bench_Start.BorderSize = 0;
            this.Bench_Start.Cursor = Cursors.Hand;
            this.Bench_Start.FlatAppearance.BorderSize = 0;
            this.Bench_Start.FlatStyle = FlatStyle.Flat;
            this.Bench_Start.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.Bench_Start.ForeColor = Color.WhiteSmoke;
            this.Bench_Start.ImageAlign = ContentAlignment.MiddleLeft;
            this.Bench_Start.Location = new Point(0, 0);
            this.Bench_Start.Margin = new Padding(0, 0, 2, 0);
            this.Bench_Start.Name = "Bench_Start";
            this.Bench_Start.Size = new Size(355, 36);
            this.Bench_Start.TabIndex = 0;
            this.Bench_Start.Text = "Başlat";
            this.Bench_Start.TextAlign = ContentAlignment.MiddleLeft;
            this.Bench_Start.TextColor = Color.WhiteSmoke;
            this.Bench_Start.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.Bench_Start.UseVisualStyleBackColor = false;
            this.Bench_Start.Click += new EventHandler(this.Bench_Start_Click);
            // 
            // Bench_Stop
            // 
            this.Bench_Stop.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.Bench_Stop.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Bench_Stop.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Bench_Stop.BackgroundImageLayout = ImageLayout.Zoom;
            this.Bench_Stop.BorderColor = Color.DodgerBlue;
            this.Bench_Stop.BorderRadius = 10;
            this.Bench_Stop.BorderSize = 0;
            this.Bench_Stop.Cursor = Cursors.Hand;
            this.Bench_Stop.Enabled = false;
            this.Bench_Stop.FlatAppearance.BorderSize = 0;
            this.Bench_Stop.FlatStyle = FlatStyle.Flat;
            this.Bench_Stop.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.Bench_Stop.ForeColor = Color.WhiteSmoke;
            this.Bench_Stop.ImageAlign = ContentAlignment.MiddleLeft;
            this.Bench_Stop.Location = new Point(359, 0);
            this.Bench_Stop.Margin = new Padding(2, 0, 0, 0);
            this.Bench_Stop.Name = "Bench_Stop";
            this.Bench_Stop.Size = new Size(355, 36);
            this.Bench_Stop.TabIndex = 1;
            this.Bench_Stop.Text = "Durdur";
            this.Bench_Stop.TextAlign = ContentAlignment.MiddleLeft;
            this.Bench_Stop.TextColor = Color.WhiteSmoke;
            this.Bench_Stop.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.Bench_Stop.UseVisualStyleBackColor = false;
            this.Bench_Stop.Click += new EventHandler(this.Bench_Stop_Click);
            // 
            // Bench_TLP_R_P2
            // 
            this.Bench_TLP_R_P2.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.Bench_TLP_R_P2.BackColor = Color.Transparent;
            this.Bench_TLP_R_P2.Controls.Add(this.Bench_Label_RMulti);
            this.Bench_TLP_R_P2.Controls.Add(this.Bench_Label_RMultiResult);
            this.Bench_TLP_R_P2.Location = new Point(369, 176);
            this.Bench_TLP_R_P2.Margin = new Padding(2, 0, 0, 10);
            this.Bench_TLP_R_P2.Name = "Bench_TLP_R_P2";
            this.Bench_TLP_R_P2.Padding = new Padding(5, 10, 5, 10);
            this.Bench_TLP_R_P2.Size = new Size(355, 77);
            this.Bench_TLP_R_P2.TabIndex = 4;
            // 
            // Bench_Label_RMulti
            // 
            this.Bench_Label_RMulti.AutoSize = true;
            this.Bench_Label_RMulti.BackColor = Color.Transparent;
            this.Bench_Label_RMulti.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_Label_RMulti.ImeMode = ImeMode.NoControl;
            this.Bench_Label_RMulti.Location = new Point(8, 10);
            this.Bench_Label_RMulti.Margin = new Padding(5, 0, 5, 10);
            this.Bench_Label_RMulti.Name = "Bench_Label_RMulti";
            this.Bench_Label_RMulti.Size = new Size(182, 19);
            this.Bench_Label_RMulti.TabIndex = 0;
            this.Bench_Label_RMulti.Text = "Çoklu Çekirdek Performansı";
            // 
            // Bench_Label_RMultiResult
            // 
            this.Bench_Label_RMultiResult.AutoSize = true;
            this.Bench_Label_RMultiResult.BackColor = Color.Transparent;
            this.Bench_Label_RMultiResult.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_Label_RMultiResult.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Bench_Label_RMultiResult.ImeMode = ImeMode.NoControl;
            this.Bench_Label_RMultiResult.Location = new Point(8, 39);
            this.Bench_Label_RMultiResult.Margin = new Padding(5, 0, 5, 0);
            this.Bench_Label_RMultiResult.Name = "Bench_Label_RMultiResult";
            this.Bench_Label_RMultiResult.Size = new Size(142, 19);
            this.Bench_Label_RMultiResult.TabIndex = 1;
            this.Bench_Label_RMultiResult.Text = "Başlatma bekleniyor...";
            // 
            // Bench_TLP_T_P2
            // 
            this.Bench_TLP_T_P2.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.Bench_TLP_T_P2.BackColor = Color.Transparent;
            this.Bench_TLP_T_P2.Controls.Add(this.Bench_ModeSelector_List);
            this.Bench_TLP_T_P2.Controls.Add(this.Bench_ModeSelector);
            this.Bench_TLP_T_P2.Location = new Point(369, 89);
            this.Bench_TLP_T_P2.Margin = new Padding(2, 0, 0, 4);
            this.Bench_TLP_T_P2.Name = "Bench_TLP_T_P2";
            this.Bench_TLP_T_P2.Padding = new Padding(5, 10, 5, 10);
            this.Bench_TLP_T_P2.Size = new Size(355, 83);
            this.Bench_TLP_T_P2.TabIndex = 2;
            // 
            // Bench_ModeSelector_List
            // 
            this.Bench_ModeSelector_List.Cursor = Cursors.Hand;
            this.Bench_ModeSelector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.Bench_ModeSelector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Bench_ModeSelector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.Bench_ModeSelector_List.FormattingEnabled = true;
            this.Bench_ModeSelector_List.ItemHeight = 27;
            this.Bench_ModeSelector_List.Location = new Point(14, 39);
            this.Bench_ModeSelector_List.Margin = new Padding(5, 0, 5, 0);
            this.Bench_ModeSelector_List.Name = "Bench_ModeSelector_List";
            this.Bench_ModeSelector_List.Size = new Size(214, 33);
            this.Bench_ModeSelector_List.TabIndex = 1;
            // 
            // Bench_ModeSelector
            // 
            this.Bench_ModeSelector.AutoSize = true;
            this.Bench_ModeSelector.BackColor = Color.Transparent;
            this.Bench_ModeSelector.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_ModeSelector.ImeMode = ImeMode.NoControl;
            this.Bench_ModeSelector.Location = new Point(10, 10);
            this.Bench_ModeSelector.Margin = new Padding(5, 0, 5, 10);
            this.Bench_ModeSelector.Name = "Bench_ModeSelector";
            this.Bench_ModeSelector.Size = new Size(98, 19);
            this.Bench_ModeSelector.TabIndex = 0;
            this.Bench_ModeSelector.Text = "Modu Seçiniz:";
            // 
            // Bench_TLP_R_P1
            // 
            this.Bench_TLP_R_P1.BackColor = Color.Transparent;
            this.Bench_TLP_R_P1.Controls.Add(this.Bench_Label_RSingle);
            this.Bench_TLP_R_P1.Controls.Add(this.Bench_Label_RSingleResult);
            this.Bench_TLP_R_P1.Location = new Point(10, 176);
            this.Bench_TLP_R_P1.Margin = new Padding(0, 0, 2, 10);
            this.Bench_TLP_R_P1.Name = "Bench_TLP_R_P1";
            this.Bench_TLP_R_P1.Padding = new Padding(5, 10, 5, 10);
            this.Bench_TLP_R_P1.Size = new Size(355, 77);
            this.Bench_TLP_R_P1.TabIndex = 3;
            // 
            // Bench_Label_RSingle
            // 
            this.Bench_Label_RSingle.AutoSize = true;
            this.Bench_Label_RSingle.BackColor = Color.Transparent;
            this.Bench_Label_RSingle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_Label_RSingle.ImeMode = ImeMode.NoControl;
            this.Bench_Label_RSingle.Location = new Point(10, 10);
            this.Bench_Label_RSingle.Margin = new Padding(5, 0, 5, 10);
            this.Bench_Label_RSingle.Name = "Bench_Label_RSingle";
            this.Bench_Label_RSingle.Size = new Size(175, 19);
            this.Bench_Label_RSingle.TabIndex = 0;
            this.Bench_Label_RSingle.Text = "Tekli Çekirdek Performansı";
            // 
            // Bench_Label_RSingleResult
            // 
            this.Bench_Label_RSingleResult.AutoSize = true;
            this.Bench_Label_RSingleResult.BackColor = Color.Transparent;
            this.Bench_Label_RSingleResult.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_Label_RSingleResult.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Bench_Label_RSingleResult.ImeMode = ImeMode.NoControl;
            this.Bench_Label_RSingleResult.Location = new Point(10, 39);
            this.Bench_Label_RSingleResult.Margin = new Padding(5, 0, 5, 0);
            this.Bench_Label_RSingleResult.Name = "Bench_Label_RSingleResult";
            this.Bench_Label_RSingleResult.Size = new Size(142, 19);
            this.Bench_Label_RSingleResult.TabIndex = 1;
            this.Bench_Label_RSingleResult.Text = "Başlatma bekleniyor...";
            // 
            // Bench_TLP_T_P3
            // 
            this.Bench_TLP_T_P3.BackColor = Color.Transparent;
            this.Bench_TLP_T_P3.Controls.Add(this.Bench_TimeSelector_List);
            this.Bench_TLP_T_P3.Controls.Add(this.Bench_TimeCustom);
            this.Bench_TLP_T_P3.Controls.Add(this.Bench_TimeSelector);
            this.Bench_TLP_T_P3.Location = new Point(10, 89);
            this.Bench_TLP_T_P3.Margin = new Padding(0, 0, 2, 4);
            this.Bench_TLP_T_P3.Name = "Bench_TLP_T_P3";
            this.Bench_TLP_T_P3.Padding = new Padding(5, 10, 5, 10);
            this.Bench_TLP_T_P3.Size = new Size(355, 83);
            this.Bench_TLP_T_P3.TabIndex = 1;
            // 
            // Bench_TimeSelector_List
            // 
            this.Bench_TimeSelector_List.Cursor = Cursors.Hand;
            this.Bench_TimeSelector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.Bench_TimeSelector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Bench_TimeSelector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.Bench_TimeSelector_List.FormattingEnabled = true;
            this.Bench_TimeSelector_List.ItemHeight = 27;
            this.Bench_TimeSelector_List.Location = new Point(14, 39);
            this.Bench_TimeSelector_List.Margin = new Padding(5, 0, 5, 0);
            this.Bench_TimeSelector_List.Name = "Bench_TimeSelector_List";
            this.Bench_TimeSelector_List.Size = new Size(214, 33);
            this.Bench_TimeSelector_List.TabIndex = 1;
            this.Bench_TimeSelector_List.SelectedIndexChanged += new EventHandler(this.Bench_TimeSelector_List_SelectedIndexChanged);
            // 
            // Bench_TimeCustom
            // 
            this.Bench_TimeCustom.BackColor = Color.WhiteSmoke;
            this.Bench_TimeCustom.BorderStyle = BorderStyle.FixedSingle;
            this.Bench_TimeCustom.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.Bench_TimeCustom.ForeColor = Color.Black;
            this.Bench_TimeCustom.Location = new Point(236, 42);
            this.Bench_TimeCustom.Margin = new Padding(3, 3, 0, 3);
            this.Bench_TimeCustom.MaxLength = 5;
            this.Bench_TimeCustom.Name = "Bench_TimeCustom";
            this.Bench_TimeCustom.Size = new Size(60, 27);
            this.Bench_TimeCustom.TabIndex = 2;
            this.Bench_TimeCustom.KeyPress += new KeyPressEventHandler(this.Bench_TimeCustom_TextBox_KeyPress);
            // 
            // Bench_TimeSelector
            // 
            this.Bench_TimeSelector.AutoSize = true;
            this.Bench_TimeSelector.BackColor = Color.Transparent;
            this.Bench_TimeSelector.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_TimeSelector.ImeMode = ImeMode.NoControl;
            this.Bench_TimeSelector.Location = new Point(10, 10);
            this.Bench_TimeSelector.Margin = new Padding(5, 0, 5, 10);
            this.Bench_TimeSelector.Name = "Bench_TimeSelector";
            this.Bench_TimeSelector.Size = new Size(100, 19);
            this.Bench_TimeSelector.TabIndex = 0;
            this.Bench_TimeSelector.Text = "Süreyi Seçiniz:";
            // 
            // Bench_TLP_T_P1
            // 
            this.Bench_TLP_T_P1.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.Bench_TLP_T_P1.Controls.Add(this.Bench_CPUName);
            this.Bench_TLP_T_P1.Controls.Add(this.Bench_CPUCores);
            this.Bench_TLP_T_P1.Location = new Point(10, 10);
            this.Bench_TLP_T_P1.Margin = new Padding(0, 0, 0, 4);
            this.Bench_TLP_T_P1.Name = "Bench_TLP_T_P1";
            this.Bench_TLP_T_P1.Padding = new Padding(5, 10, 5, 10);
            this.Bench_TLP_T_P1.Size = new Size(714, 75);
            this.Bench_TLP_T_P1.TabIndex = 0;
            // 
            // Bench_CPUName
            // 
            this.Bench_CPUName.AutoSize = true;
            this.Bench_CPUName.BackColor = Color.Transparent;
            this.Bench_CPUName.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_CPUName.ImeMode = ImeMode.NoControl;
            this.Bench_CPUName.Location = new Point(10, 10);
            this.Bench_CPUName.Margin = new Padding(5, 0, 5, 10);
            this.Bench_CPUName.Name = "Bench_CPUName";
            this.Bench_CPUName.Size = new Size(77, 19);
            this.Bench_CPUName.TabIndex = 0;
            this.Bench_CPUName.Text = "CPU Name";
            // 
            // Bench_CPUCores
            // 
            this.Bench_CPUCores.AutoSize = true;
            this.Bench_CPUCores.BackColor = Color.Transparent;
            this.Bench_CPUCores.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_CPUCores.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Bench_CPUCores.ImeMode = ImeMode.NoControl;
            this.Bench_CPUCores.Location = new Point(10, 39);
            this.Bench_CPUCores.Margin = new Padding(5, 0, 5, 0);
            this.Bench_CPUCores.Name = "Bench_CPUCores";
            this.Bench_CPUCores.Size = new Size(86, 19);
            this.Bench_CPUCores.TabIndex = 1;
            this.Bench_CPUCores.Text = "CPU Feature";
            // 
            // GlowBenchCPUTool
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.WhiteSmoke;
            this.ClientSize = new Size(734, 311);
            this.Controls.Add(this.Bench_BG_Panel);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.GlowLogo;
            this.MaximizeBox = false;
            this.Name = "GlowBenchCPUTool";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "GlowCPUBench";
            this.FormClosing += new FormClosingEventHandler(this.GlowBenchCPU_FormClosing);
            this.Load += new EventHandler(this.GlowBenchCPUTool_Load);
            this.Bench_BG_Panel.ResumeLayout(false);
            this.Bench_BG_Panel.PerformLayout();
            this.BtnPanel.ResumeLayout(false);
            this.Bench_TLP_R_P2.ResumeLayout(false);
            this.Bench_TLP_R_P2.PerformLayout();
            this.Bench_TLP_T_P2.ResumeLayout(false);
            this.Bench_TLP_T_P2.PerformLayout();
            this.Bench_TLP_R_P1.ResumeLayout(false);
            this.Bench_TLP_R_P1.PerformLayout();
            this.Bench_TLP_T_P3.ResumeLayout(false);
            this.Bench_TLP_T_P3.PerformLayout();
            this.Bench_TLP_T_P1.ResumeLayout(false);
            this.Bench_TLP_T_P1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private TSCustomButton Bench_Start;
        private TSCustomButton Bench_Stop;
        private Panel Bench_BG_Panel;
        private Panel Bench_TLP_R_P2;
        internal Label Bench_Label_RMulti;
        internal Label Bench_Label_RMultiResult;
        private Panel Bench_TLP_R_P1;
        internal Label Bench_Label_RSingle;
        internal Label Bench_Label_RSingleResult;
        private Panel Bench_TLP_T_P3;
        internal TextBox Bench_TimeCustom;
        internal Label Bench_TimeSelector;
        private Panel Bench_TLP_T_P2;
        internal Label Bench_ModeSelector;
        private Panel Bench_TLP_T_P1;
        internal Label Bench_CPUName;
        internal Label Bench_CPUCores;
        private TSCustomComboBox Bench_TimeSelector_List;
        private TSCustomComboBox Bench_ModeSelector_List;
        private Panel BtnPanel;
    }
}
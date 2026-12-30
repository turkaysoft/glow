using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Glow.Properties;
namespace Glow.glow_tools
{
    partial class GlowBenchDiskTool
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
            this.Bench_P1 = new Panel();
            this.Bench_DiskSelector_List = new TSCustomComboBox();
            this.Bench_DiskSelector = new Label();
            this.Bench_P5 = new Panel();
            this.Bench_BufferSelector_List = new TSCustomComboBox();
            this.Bench_BufferSelector = new Label();
            this.Bench_P2 = new Panel();
            this.Bench_SizeSelector_List = new TSCustomComboBox();
            this.Bench_SizeCustom = new TextBox();
            this.Bench_SizeSelector = new Label();
            this.Bench_P7 = new Panel();
            this.Bench_R_Max_ReadSpeed = new Label();
            this.Bench_R_Max_ReadSpeed_V = new Label();
            this.Bench_P6 = new Panel();
            this.Bench_L_Max_WriteSpeed = new Label();
            this.Bench_L_Max_WriteSpeed_V = new Label();
            this.Bench_P4 = new Panel();
            this.Bench_R_ReadSpeed = new Label();
            this.Bench_R_ReadSpeed_V = new Label();
            this.Bench_P3 = new Panel();
            this.Bench_L_WriteSpeed = new Label();
            this.Bench_L_WriteSpeed_V = new Label();
            this.BackPanel = new Panel();
            this.BtnPanel = new Panel();
            this.Bench_Start = new TSCustomButton();
            this.Bench_Stop = new TSCustomButton();
            this.Bench_P1.SuspendLayout();
            this.Bench_P5.SuspendLayout();
            this.Bench_P2.SuspendLayout();
            this.Bench_P7.SuspendLayout();
            this.Bench_P6.SuspendLayout();
            this.Bench_P4.SuspendLayout();
            this.Bench_P3.SuspendLayout();
            this.BackPanel.SuspendLayout();
            this.BtnPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // Bench_P1
            // 
            this.Bench_P1.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.Bench_P1.BackColor = Color.WhiteSmoke;
            this.Bench_P1.Controls.Add(this.Bench_DiskSelector_List);
            this.Bench_P1.Controls.Add(this.Bench_DiskSelector);
            this.Bench_P1.Location = new Point(10, 10);
            this.Bench_P1.Margin = new Padding(0, 0, 0, 4);
            this.Bench_P1.Name = "Bench_P1";
            this.Bench_P1.Padding = new Padding(5, 10, 5, 10);
            this.Bench_P1.Size = new Size(764, 85);
            this.Bench_P1.TabIndex = 0;
            // 
            // Bench_DiskSelector_List
            // 
            this.Bench_DiskSelector_List.Cursor = Cursors.Hand;
            this.Bench_DiskSelector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.Bench_DiskSelector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Bench_DiskSelector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.Bench_DiskSelector_List.FormattingEnabled = true;
            this.Bench_DiskSelector_List.ItemHeight = 27;
            this.Bench_DiskSelector_List.Location = new Point(14, 39);
            this.Bench_DiskSelector_List.Margin = new Padding(5, 0, 5, 0);
            this.Bench_DiskSelector_List.Name = "Bench_DiskSelector_List";
            this.Bench_DiskSelector_List.Size = new Size(320, 33);
            this.Bench_DiskSelector_List.TabIndex = 1;
            this.Bench_DiskSelector_List.SelectedIndexChanged += new EventHandler(this.Bench_DiskSelector_List_SelectedIndexChanged);
            // 
            // Bench_DiskSelector
            // 
            this.Bench_DiskSelector.AutoSize = true;
            this.Bench_DiskSelector.BackColor = Color.Transparent;
            this.Bench_DiskSelector.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_DiskSelector.ImeMode = ImeMode.NoControl;
            this.Bench_DiskSelector.Location = new Point(10, 10);
            this.Bench_DiskSelector.Margin = new Padding(5, 0, 5, 10);
            this.Bench_DiskSelector.Name = "Bench_DiskSelector";
            this.Bench_DiskSelector.Size = new Size(98, 19);
            this.Bench_DiskSelector.TabIndex = 0;
            this.Bench_DiskSelector.Text = "Modu Seçiniz:";
            // 
            // Bench_P5
            // 
            this.Bench_P5.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.Bench_P5.BackColor = Color.WhiteSmoke;
            this.Bench_P5.Controls.Add(this.Bench_BufferSelector_List);
            this.Bench_P5.Controls.Add(this.Bench_BufferSelector);
            this.Bench_P5.Location = new Point(394, 99);
            this.Bench_P5.Margin = new Padding(2, 0, 0, 4);
            this.Bench_P5.Name = "Bench_P5";
            this.Bench_P5.Padding = new Padding(5, 10, 5, 10);
            this.Bench_P5.Size = new Size(380, 83);
            this.Bench_P5.TabIndex = 2;
            // 
            // Bench_BufferSelector_List
            // 
            this.Bench_BufferSelector_List.Cursor = Cursors.Hand;
            this.Bench_BufferSelector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.Bench_BufferSelector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Bench_BufferSelector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.Bench_BufferSelector_List.FormattingEnabled = true;
            this.Bench_BufferSelector_List.ItemHeight = 27;
            this.Bench_BufferSelector_List.Location = new Point(12, 39);
            this.Bench_BufferSelector_List.Margin = new Padding(5, 0, 5, 0);
            this.Bench_BufferSelector_List.Name = "Bench_BufferSelector_List";
            this.Bench_BufferSelector_List.Size = new Size(242, 33);
            this.Bench_BufferSelector_List.TabIndex = 1;
            // 
            // Bench_BufferSelector
            // 
            this.Bench_BufferSelector.AutoSize = true;
            this.Bench_BufferSelector.BackColor = Color.Transparent;
            this.Bench_BufferSelector.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_BufferSelector.ImeMode = ImeMode.NoControl;
            this.Bench_BufferSelector.Location = new Point(10, 10);
            this.Bench_BufferSelector.Margin = new Padding(5, 0, 5, 10);
            this.Bench_BufferSelector.Name = "Bench_BufferSelector";
            this.Bench_BufferSelector.Size = new Size(98, 19);
            this.Bench_BufferSelector.TabIndex = 0;
            this.Bench_BufferSelector.Text = "Modu Seçiniz:";
            // 
            // Bench_P2
            // 
            this.Bench_P2.BackColor = Color.WhiteSmoke;
            this.Bench_P2.Controls.Add(this.Bench_SizeSelector_List);
            this.Bench_P2.Controls.Add(this.Bench_SizeCustom);
            this.Bench_P2.Controls.Add(this.Bench_SizeSelector);
            this.Bench_P2.Location = new Point(10, 99);
            this.Bench_P2.Margin = new Padding(0, 0, 2, 4);
            this.Bench_P2.Name = "Bench_P2";
            this.Bench_P2.Padding = new Padding(5, 10, 5, 10);
            this.Bench_P2.Size = new Size(380, 83);
            this.Bench_P2.TabIndex = 1;
            // 
            // Bench_SizeSelector_List
            // 
            this.Bench_SizeSelector_List.Cursor = Cursors.Hand;
            this.Bench_SizeSelector_List.DrawMode = DrawMode.OwnerDrawFixed;
            this.Bench_SizeSelector_List.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Bench_SizeSelector_List.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.Bench_SizeSelector_List.FormattingEnabled = true;
            this.Bench_SizeSelector_List.ItemHeight = 27;
            this.Bench_SizeSelector_List.Location = new Point(14, 39);
            this.Bench_SizeSelector_List.Margin = new Padding(5, 0, 5, 0);
            this.Bench_SizeSelector_List.Name = "Bench_SizeSelector_List";
            this.Bench_SizeSelector_List.Size = new Size(242, 33);
            this.Bench_SizeSelector_List.TabIndex = 1;
            this.Bench_SizeSelector_List.SelectedIndexChanged += new EventHandler(this.Bench_SizeSelector_List_SelectedIndexChanged);
            // 
            // Bench_SizeCustom
            // 
            this.Bench_SizeCustom.BackColor = Color.WhiteSmoke;
            this.Bench_SizeCustom.BorderStyle = BorderStyle.FixedSingle;
            this.Bench_SizeCustom.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.Bench_SizeCustom.ForeColor = Color.Black;
            this.Bench_SizeCustom.Location = new Point(264, 42);
            this.Bench_SizeCustom.Margin = new Padding(3, 3, 0, 3);
            this.Bench_SizeCustom.MaxLength = 3;
            this.Bench_SizeCustom.Name = "Bench_SizeCustom";
            this.Bench_SizeCustom.Size = new Size(60, 27);
            this.Bench_SizeCustom.TabIndex = 2;
            this.Bench_SizeCustom.Visible = false;
            this.Bench_SizeCustom.KeyPress += new KeyPressEventHandler(this.Bench_SizeCustom_KeyPress);
            // 
            // Bench_SizeSelector
            // 
            this.Bench_SizeSelector.AutoSize = true;
            this.Bench_SizeSelector.BackColor = Color.Transparent;
            this.Bench_SizeSelector.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_SizeSelector.ImeMode = ImeMode.NoControl;
            this.Bench_SizeSelector.Location = new Point(10, 10);
            this.Bench_SizeSelector.Margin = new Padding(5, 0, 5, 10);
            this.Bench_SizeSelector.Name = "Bench_SizeSelector";
            this.Bench_SizeSelector.Size = new Size(98, 19);
            this.Bench_SizeSelector.TabIndex = 0;
            this.Bench_SizeSelector.Text = "Modu Seçiniz:";
            // 
            // Bench_P7
            // 
            this.Bench_P7.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.Bench_P7.BackColor = Color.WhiteSmoke;
            this.Bench_P7.Controls.Add(this.Bench_R_Max_ReadSpeed);
            this.Bench_P7.Controls.Add(this.Bench_R_Max_ReadSpeed_V);
            this.Bench_P7.Location = new Point(394, 273);
            this.Bench_P7.Margin = new Padding(2, 0, 0, 10);
            this.Bench_P7.Name = "Bench_P7";
            this.Bench_P7.Padding = new Padding(5, 10, 5, 10);
            this.Bench_P7.Size = new Size(380, 83);
            this.Bench_P7.TabIndex = 6;
            // 
            // Bench_R_Max_ReadSpeed
            // 
            this.Bench_R_Max_ReadSpeed.AutoSize = true;
            this.Bench_R_Max_ReadSpeed.BackColor = Color.Transparent;
            this.Bench_R_Max_ReadSpeed.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_R_Max_ReadSpeed.ImeMode = ImeMode.NoControl;
            this.Bench_R_Max_ReadSpeed.Location = new Point(10, 10);
            this.Bench_R_Max_ReadSpeed.Margin = new Padding(5, 0, 5, 10);
            this.Bench_R_Max_ReadSpeed.Name = "Bench_R_Max_ReadSpeed";
            this.Bench_R_Max_ReadSpeed.Size = new Size(182, 19);
            this.Bench_R_Max_ReadSpeed.TabIndex = 0;
            this.Bench_R_Max_ReadSpeed.Text = "Çoklu Çekirdek Performansı";
            // 
            // Bench_R_Max_ReadSpeed_V
            // 
            this.Bench_R_Max_ReadSpeed_V.AutoSize = true;
            this.Bench_R_Max_ReadSpeed_V.BackColor = Color.Transparent;
            this.Bench_R_Max_ReadSpeed_V.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_R_Max_ReadSpeed_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Bench_R_Max_ReadSpeed_V.ImeMode = ImeMode.NoControl;
            this.Bench_R_Max_ReadSpeed_V.Location = new Point(10, 39);
            this.Bench_R_Max_ReadSpeed_V.Margin = new Padding(5, 0, 5, 0);
            this.Bench_R_Max_ReadSpeed_V.Name = "Bench_R_Max_ReadSpeed_V";
            this.Bench_R_Max_ReadSpeed_V.Size = new Size(142, 19);
            this.Bench_R_Max_ReadSpeed_V.TabIndex = 1;
            this.Bench_R_Max_ReadSpeed_V.Text = "Başlatma bekleniyor...";
            // 
            // Bench_P6
            // 
            this.Bench_P6.BackColor = Color.WhiteSmoke;
            this.Bench_P6.Controls.Add(this.Bench_L_Max_WriteSpeed);
            this.Bench_P6.Controls.Add(this.Bench_L_Max_WriteSpeed_V);
            this.Bench_P6.Location = new Point(10, 273);
            this.Bench_P6.Margin = new Padding(0, 0, 2, 10);
            this.Bench_P6.Name = "Bench_P6";
            this.Bench_P6.Padding = new Padding(5, 10, 5, 10);
            this.Bench_P6.Size = new Size(380, 83);
            this.Bench_P6.TabIndex = 5;
            // 
            // Bench_L_Max_WriteSpeed
            // 
            this.Bench_L_Max_WriteSpeed.AutoSize = true;
            this.Bench_L_Max_WriteSpeed.BackColor = Color.Transparent;
            this.Bench_L_Max_WriteSpeed.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_L_Max_WriteSpeed.ImeMode = ImeMode.NoControl;
            this.Bench_L_Max_WriteSpeed.Location = new Point(10, 10);
            this.Bench_L_Max_WriteSpeed.Margin = new Padding(5, 0, 5, 10);
            this.Bench_L_Max_WriteSpeed.Name = "Bench_L_Max_WriteSpeed";
            this.Bench_L_Max_WriteSpeed.Size = new Size(182, 19);
            this.Bench_L_Max_WriteSpeed.TabIndex = 0;
            this.Bench_L_Max_WriteSpeed.Text = "Çoklu Çekirdek Performansı";
            // 
            // Bench_L_Max_WriteSpeed_V
            // 
            this.Bench_L_Max_WriteSpeed_V.AutoSize = true;
            this.Bench_L_Max_WriteSpeed_V.BackColor = Color.Transparent;
            this.Bench_L_Max_WriteSpeed_V.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_L_Max_WriteSpeed_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Bench_L_Max_WriteSpeed_V.ImeMode = ImeMode.NoControl;
            this.Bench_L_Max_WriteSpeed_V.Location = new Point(10, 39);
            this.Bench_L_Max_WriteSpeed_V.Margin = new Padding(5, 0, 5, 0);
            this.Bench_L_Max_WriteSpeed_V.Name = "Bench_L_Max_WriteSpeed_V";
            this.Bench_L_Max_WriteSpeed_V.Size = new Size(142, 19);
            this.Bench_L_Max_WriteSpeed_V.TabIndex = 1;
            this.Bench_L_Max_WriteSpeed_V.Text = "Başlatma bekleniyor...";
            // 
            // Bench_P4
            // 
            this.Bench_P4.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.Bench_P4.BackColor = Color.WhiteSmoke;
            this.Bench_P4.Controls.Add(this.Bench_R_ReadSpeed);
            this.Bench_P4.Controls.Add(this.Bench_R_ReadSpeed_V);
            this.Bench_P4.Location = new Point(394, 186);
            this.Bench_P4.Margin = new Padding(2, 0, 0, 4);
            this.Bench_P4.Name = "Bench_P4";
            this.Bench_P4.Padding = new Padding(5, 10, 5, 10);
            this.Bench_P4.Size = new Size(380, 83);
            this.Bench_P4.TabIndex = 4;
            // 
            // Bench_R_ReadSpeed
            // 
            this.Bench_R_ReadSpeed.AutoSize = true;
            this.Bench_R_ReadSpeed.BackColor = Color.Transparent;
            this.Bench_R_ReadSpeed.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_R_ReadSpeed.ImeMode = ImeMode.NoControl;
            this.Bench_R_ReadSpeed.Location = new Point(10, 10);
            this.Bench_R_ReadSpeed.Margin = new Padding(5, 0, 5, 10);
            this.Bench_R_ReadSpeed.Name = "Bench_R_ReadSpeed";
            this.Bench_R_ReadSpeed.Size = new Size(182, 19);
            this.Bench_R_ReadSpeed.TabIndex = 0;
            this.Bench_R_ReadSpeed.Text = "Çoklu Çekirdek Performansı";
            // 
            // Bench_R_ReadSpeed_V
            // 
            this.Bench_R_ReadSpeed_V.AutoSize = true;
            this.Bench_R_ReadSpeed_V.BackColor = Color.Transparent;
            this.Bench_R_ReadSpeed_V.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_R_ReadSpeed_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Bench_R_ReadSpeed_V.ImeMode = ImeMode.NoControl;
            this.Bench_R_ReadSpeed_V.Location = new Point(10, 39);
            this.Bench_R_ReadSpeed_V.Margin = new Padding(5, 0, 5, 0);
            this.Bench_R_ReadSpeed_V.Name = "Bench_R_ReadSpeed_V";
            this.Bench_R_ReadSpeed_V.Size = new Size(142, 19);
            this.Bench_R_ReadSpeed_V.TabIndex = 1;
            this.Bench_R_ReadSpeed_V.Text = "Başlatma bekleniyor...";
            // 
            // Bench_P3
            // 
            this.Bench_P3.BackColor = Color.WhiteSmoke;
            this.Bench_P3.Controls.Add(this.Bench_L_WriteSpeed);
            this.Bench_P3.Controls.Add(this.Bench_L_WriteSpeed_V);
            this.Bench_P3.Location = new Point(10, 186);
            this.Bench_P3.Margin = new Padding(0, 0, 2, 4);
            this.Bench_P3.Name = "Bench_P3";
            this.Bench_P3.Padding = new Padding(5, 10, 5, 10);
            this.Bench_P3.Size = new Size(380, 83);
            this.Bench_P3.TabIndex = 3;
            // 
            // Bench_L_WriteSpeed
            // 
            this.Bench_L_WriteSpeed.AutoSize = true;
            this.Bench_L_WriteSpeed.BackColor = Color.Transparent;
            this.Bench_L_WriteSpeed.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_L_WriteSpeed.ImeMode = ImeMode.NoControl;
            this.Bench_L_WriteSpeed.Location = new Point(10, 10);
            this.Bench_L_WriteSpeed.Margin = new Padding(5, 0, 5, 10);
            this.Bench_L_WriteSpeed.Name = "Bench_L_WriteSpeed";
            this.Bench_L_WriteSpeed.Size = new Size(182, 19);
            this.Bench_L_WriteSpeed.TabIndex = 0;
            this.Bench_L_WriteSpeed.Text = "Çoklu Çekirdek Performansı";
            // 
            // Bench_L_WriteSpeed_V
            // 
            this.Bench_L_WriteSpeed_V.AutoSize = true;
            this.Bench_L_WriteSpeed_V.BackColor = Color.Transparent;
            this.Bench_L_WriteSpeed_V.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Bench_L_WriteSpeed_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Bench_L_WriteSpeed_V.ImeMode = ImeMode.NoControl;
            this.Bench_L_WriteSpeed_V.Location = new Point(10, 39);
            this.Bench_L_WriteSpeed_V.Margin = new Padding(5, 0, 5, 0);
            this.Bench_L_WriteSpeed_V.Name = "Bench_L_WriteSpeed_V";
            this.Bench_L_WriteSpeed_V.Size = new Size(142, 19);
            this.Bench_L_WriteSpeed_V.TabIndex = 1;
            this.Bench_L_WriteSpeed_V.Text = "Başlatma bekleniyor...";
            // 
            // BackPanel
            // 
            this.BackPanel.Controls.Add(this.BtnPanel);
            this.BackPanel.Controls.Add(this.Bench_P1);
            this.BackPanel.Controls.Add(this.Bench_P2);
            this.BackPanel.Controls.Add(this.Bench_P7);
            this.BackPanel.Controls.Add(this.Bench_P5);
            this.BackPanel.Controls.Add(this.Bench_P3);
            this.BackPanel.Controls.Add(this.Bench_P6);
            this.BackPanel.Controls.Add(this.Bench_P4);
            this.BackPanel.Dock = DockStyle.Fill;
            this.BackPanel.Location = new Point(0, 0);
            this.BackPanel.Name = "BackPanel";
            this.BackPanel.Padding = new Padding(10);
            this.BackPanel.Size = new Size(784, 413);
            this.BackPanel.TabIndex = 0;
            // 
            // BtnPanel
            // 
            this.BtnPanel.Controls.Add(this.Bench_Start);
            this.BtnPanel.Controls.Add(this.Bench_Stop);
            this.BtnPanel.Location = new Point(10, 366);
            this.BtnPanel.Margin = new Padding(0);
            this.BtnPanel.Name = "BtnPanel";
            this.BtnPanel.Size = new Size(764, 36);
            this.BtnPanel.TabIndex = 7;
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
            this.Bench_Start.Size = new Size(380, 36);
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
            this.Bench_Stop.Location = new Point(384, 0);
            this.Bench_Stop.Margin = new Padding(2, 0, 0, 0);
            this.Bench_Stop.Name = "Bench_Stop";
            this.Bench_Stop.Size = new Size(380, 36);
            this.Bench_Stop.TabIndex = 1;
            this.Bench_Stop.Text = "Durdur";
            this.Bench_Stop.TextAlign = ContentAlignment.MiddleLeft;
            this.Bench_Stop.TextColor = Color.WhiteSmoke;
            this.Bench_Stop.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.Bench_Stop.UseVisualStyleBackColor = false;
            this.Bench_Stop.Click += new EventHandler(this.Bench_Stop_Click);
            // 
            // GlowBenchDiskTool
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(784, 413);
            this.Controls.Add(this.BackPanel);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.GlowLogo;
            this.MaximizeBox = false;
            this.Name = "GlowBenchDiskTool";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "GlowBenchDisk";
            this.FormClosing += new FormClosingEventHandler(this.GlowBenchDisk_FormClosing);
            this.Load += new EventHandler(this.GlowBenchDiskTool_Load);
            this.Bench_P1.ResumeLayout(false);
            this.Bench_P1.PerformLayout();
            this.Bench_P5.ResumeLayout(false);
            this.Bench_P5.PerformLayout();
            this.Bench_P2.ResumeLayout(false);
            this.Bench_P2.PerformLayout();
            this.Bench_P7.ResumeLayout(false);
            this.Bench_P7.PerformLayout();
            this.Bench_P6.ResumeLayout(false);
            this.Bench_P6.PerformLayout();
            this.Bench_P4.ResumeLayout(false);
            this.Bench_P4.PerformLayout();
            this.Bench_P3.ResumeLayout(false);
            this.Bench_P3.PerformLayout();
            this.BackPanel.ResumeLayout(false);
            this.BtnPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private TSCustomButton Bench_Stop;
        private TSCustomButton Bench_Start;
        private Panel Bench_P1;
        internal Label Bench_DiskSelector;
        internal Label Bench_SizeSelector;
        internal TextBox Bench_SizeCustom;
        private Panel Bench_P5;
        private Panel Bench_P2;
        internal Label Bench_BufferSelector;
        private Panel Bench_P7;
        private Panel Bench_P6;
        private Panel Bench_P4;
        private Panel Bench_P3;
        internal Label Bench_R_Max_ReadSpeed;
        internal Label Bench_R_Max_ReadSpeed_V;
        internal Label Bench_L_Max_WriteSpeed;
        internal Label Bench_L_Max_WriteSpeed_V;
        internal Label Bench_R_ReadSpeed;
        internal Label Bench_R_ReadSpeed_V;
        internal Label Bench_L_WriteSpeed;
        internal Label Bench_L_WriteSpeed_V;
        private TSCustomComboBox Bench_DiskSelector_List;
        private TSCustomComboBox Bench_SizeSelector_List;
        private TSCustomComboBox Bench_BufferSelector_List;
        private Panel BackPanel;
        private Panel BtnPanel;
    }
}
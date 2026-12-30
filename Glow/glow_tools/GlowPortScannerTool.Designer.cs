using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using Glow.Properties;
using System;
namespace Glow.glow_tools
{
    partial class GlowPortScannerTool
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
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            this.PST_DataTable = new DataGridView();
            this.PST_BottomPanel = new TableLayoutPanel();
            this.PST_OpenPortsBtn = new TSCustomButton();
            this.PST_RemotePortBtn = new TSCustomButton();
            this.PST_ExportBtn = new TSCustomButton();
            this.PST_AutoRefreshBtn = new TSCustomButton();
            this.PST_FilterPanel = new FlowLayoutPanel();
            this.PST_SortMode = new TSCustomCheckBox();
            this.PST_OpenOnly = new TSCustomCheckBox();
            this.PST_TotalCount = new Label();
            this.PST_SearchLabel = new Label();
            this.PST_TextBox = new TextBox();
            this.PST_TotalCount_V = new Label();
            this.PST_RemoteHostLabel = new Label();
            this.PST_RemoteHostTextBox = new TextBox();
            this.PST_RemotePortsLabel = new Label();
            this.PST_RemotePortsTextBox = new TextBox();
            this.PST_RemoteTimeoutLabel = new Label();
            this.PST_RemoteTimeoutTextBox = new TextBox();
            this.PST_RemotePanel = new FlowLayoutPanel();
            this.PST_IpInfoBtn = new TSCustomButton();
            this.PST_ToolTip = new ToolTip(this.components);
            this.PST_TextBoxClearBtn = new TSCustomButton();
            ((ISupportInitialize)(this.PST_DataTable)).BeginInit();
            this.PST_BottomPanel.SuspendLayout();
            this.PST_FilterPanel.SuspendLayout();
            this.PST_RemotePanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // PST_DataTable
            // 
            this.PST_DataTable.AllowUserToAddRows = false;
            this.PST_DataTable.AllowUserToDeleteRows = false;
            this.PST_DataTable.AllowUserToResizeRows = false;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.PST_DataTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            this.PST_DataTable.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.PST_DataTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.PST_DataTable.BackgroundColor = Color.White;
            this.PST_DataTable.BorderStyle = BorderStyle.None;
            this.PST_DataTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle10.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle10.ForeColor = Color.White;
            dataGridViewCellStyle10.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle10.SelectionForeColor = Color.White;
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            this.PST_DataTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.PST_DataTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.PST_DataTable.Cursor = Cursors.Hand;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = Color.White;
            dataGridViewCellStyle11.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle11.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle11.SelectionForeColor = Color.White;
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.False;
            this.PST_DataTable.DefaultCellStyle = dataGridViewCellStyle11;
            this.PST_DataTable.EnableHeadersVisualStyles = false;
            this.PST_DataTable.GridColor = Color.Gray;
            this.PST_DataTable.Location = new Point(13, 128);
            this.PST_DataTable.MultiSelect = false;
            this.PST_DataTable.Name = "PST_DataTable";
            this.PST_DataTable.ReadOnly = true;
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = SystemColors.Control;
            dataGridViewCellStyle12.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle12.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle12.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.True;
            this.PST_DataTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.PST_DataTable.RowHeadersVisible = false;
            this.PST_DataTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.PST_DataTable.Size = new Size(982, 373);
            this.PST_DataTable.TabIndex = 4;
            // 
            // PST_BottomPanel
            // 
            this.PST_BottomPanel.Anchor = ((AnchorStyles)(((AnchorStyles.Bottom | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.PST_BottomPanel.ColumnCount = 2;
            this.PST_BottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.PST_BottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.PST_BottomPanel.Controls.Add(this.PST_OpenPortsBtn, 0, 0);
            this.PST_BottomPanel.Controls.Add(this.PST_RemotePortBtn, 1, 0);
            this.PST_BottomPanel.Controls.Add(this.PST_ExportBtn, 0, 1);
            this.PST_BottomPanel.Controls.Add(this.PST_AutoRefreshBtn, 1, 1);
            this.PST_BottomPanel.Location = new Point(13, 511);
            this.PST_BottomPanel.Name = "PST_BottomPanel";
            this.PST_BottomPanel.RowCount = 2;
            this.PST_BottomPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.PST_BottomPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.PST_BottomPanel.Size = new Size(982, 80);
            this.PST_BottomPanel.TabIndex = 5;
            // 
            // PST_OpenPortsBtn
            // 
            this.PST_OpenPortsBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.PST_OpenPortsBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.PST_OpenPortsBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.PST_OpenPortsBtn.BorderColor = Color.DodgerBlue;
            this.PST_OpenPortsBtn.BorderRadius = 10;
            this.PST_OpenPortsBtn.BorderSize = 0;
            this.PST_OpenPortsBtn.Cursor = Cursors.Hand;
            this.PST_OpenPortsBtn.Dock = DockStyle.Fill;
            this.PST_OpenPortsBtn.FlatAppearance.BorderSize = 0;
            this.PST_OpenPortsBtn.FlatStyle = FlatStyle.Flat;
            this.PST_OpenPortsBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.PST_OpenPortsBtn.ForeColor = Color.WhiteSmoke;
            this.PST_OpenPortsBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.PST_OpenPortsBtn.Location = new Point(0, 2);
            this.PST_OpenPortsBtn.Margin = new Padding(0, 2, 5, 2);
            this.PST_OpenPortsBtn.Name = "PST_OpenPortsBtn";
            this.PST_OpenPortsBtn.Size = new Size(486, 36);
            this.PST_OpenPortsBtn.TabIndex = 0;
            this.PST_OpenPortsBtn.Text = "Yerel Port Tarama";
            this.PST_OpenPortsBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.PST_OpenPortsBtn.TextColor = Color.WhiteSmoke;
            this.PST_OpenPortsBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.PST_OpenPortsBtn.UseVisualStyleBackColor = false;
            // 
            // PST_RemotePortBtn
            // 
            this.PST_RemotePortBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.PST_RemotePortBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.PST_RemotePortBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.PST_RemotePortBtn.BorderColor = Color.DodgerBlue;
            this.PST_RemotePortBtn.BorderRadius = 10;
            this.PST_RemotePortBtn.BorderSize = 0;
            this.PST_RemotePortBtn.Cursor = Cursors.Hand;
            this.PST_RemotePortBtn.Dock = DockStyle.Fill;
            this.PST_RemotePortBtn.FlatAppearance.BorderSize = 0;
            this.PST_RemotePortBtn.FlatStyle = FlatStyle.Flat;
            this.PST_RemotePortBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.PST_RemotePortBtn.ForeColor = Color.WhiteSmoke;
            this.PST_RemotePortBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.PST_RemotePortBtn.Location = new Point(496, 2);
            this.PST_RemotePortBtn.Margin = new Padding(5, 2, 0, 2);
            this.PST_RemotePortBtn.Name = "PST_RemotePortBtn";
            this.PST_RemotePortBtn.Size = new Size(486, 36);
            this.PST_RemotePortBtn.TabIndex = 1;
            this.PST_RemotePortBtn.Text = "Uzak Port Tarama";
            this.PST_RemotePortBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.PST_RemotePortBtn.TextColor = Color.WhiteSmoke;
            this.PST_RemotePortBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.PST_RemotePortBtn.UseVisualStyleBackColor = false;
            // 
            // PST_ExportBtn
            // 
            this.PST_ExportBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.PST_ExportBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.PST_ExportBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.PST_ExportBtn.BorderColor = Color.DodgerBlue;
            this.PST_ExportBtn.BorderRadius = 10;
            this.PST_ExportBtn.BorderSize = 0;
            this.PST_ExportBtn.Cursor = Cursors.Hand;
            this.PST_ExportBtn.Dock = DockStyle.Fill;
            this.PST_ExportBtn.FlatAppearance.BorderSize = 0;
            this.PST_ExportBtn.FlatStyle = FlatStyle.Flat;
            this.PST_ExportBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.PST_ExportBtn.ForeColor = Color.WhiteSmoke;
            this.PST_ExportBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.PST_ExportBtn.Location = new Point(0, 42);
            this.PST_ExportBtn.Margin = new Padding(0, 2, 5, 2);
            this.PST_ExportBtn.Name = "PST_ExportBtn";
            this.PST_ExportBtn.Size = new Size(486, 36);
            this.PST_ExportBtn.TabIndex = 2;
            this.PST_ExportBtn.Text = "Dışa Aktar";
            this.PST_ExportBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.PST_ExportBtn.TextColor = Color.WhiteSmoke;
            this.PST_ExportBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.PST_ExportBtn.UseVisualStyleBackColor = false;
            // 
            // PST_AutoRefreshBtn
            // 
            this.PST_AutoRefreshBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.PST_AutoRefreshBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.PST_AutoRefreshBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.PST_AutoRefreshBtn.BorderColor = Color.DodgerBlue;
            this.PST_AutoRefreshBtn.BorderRadius = 10;
            this.PST_AutoRefreshBtn.BorderSize = 0;
            this.PST_AutoRefreshBtn.Cursor = Cursors.Hand;
            this.PST_AutoRefreshBtn.Dock = DockStyle.Fill;
            this.PST_AutoRefreshBtn.FlatAppearance.BorderSize = 0;
            this.PST_AutoRefreshBtn.FlatStyle = FlatStyle.Flat;
            this.PST_AutoRefreshBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.PST_AutoRefreshBtn.ForeColor = Color.WhiteSmoke;
            this.PST_AutoRefreshBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.PST_AutoRefreshBtn.Location = new Point(496, 42);
            this.PST_AutoRefreshBtn.Margin = new Padding(5, 2, 0, 2);
            this.PST_AutoRefreshBtn.Name = "PST_AutoRefreshBtn";
            this.PST_AutoRefreshBtn.Size = new Size(486, 36);
            this.PST_AutoRefreshBtn.TabIndex = 3;
            this.PST_AutoRefreshBtn.Text = "Otomatik Yenilemeyi Durdur";
            this.PST_AutoRefreshBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.PST_AutoRefreshBtn.TextColor = Color.WhiteSmoke;
            this.PST_AutoRefreshBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.PST_AutoRefreshBtn.UseVisualStyleBackColor = false;
            // 
            // PST_FilterPanel
            // 
            this.PST_FilterPanel.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.PST_FilterPanel.Controls.Add(this.PST_SortMode);
            this.PST_FilterPanel.Controls.Add(this.PST_OpenOnly);
            this.PST_FilterPanel.Location = new Point(13, 62);
            this.PST_FilterPanel.Name = "PST_FilterPanel";
            this.PST_FilterPanel.Size = new Size(590, 22);
            this.PST_FilterPanel.TabIndex = 2;
            this.PST_FilterPanel.WrapContents = false;
            // 
            // PST_SortMode
            // 
            this.PST_SortMode.AutoSize = true;
            this.PST_SortMode.BorderRadius = 2F;
            this.PST_SortMode.BorderThickness = 1F;
            this.PST_SortMode.CheckedColor = Color.DodgerBlue;
            this.PST_SortMode.CheckMarkColor = Color.White;
            this.PST_SortMode.Cursor = Cursors.Hand;
            this.PST_SortMode.DrawUncheckedFill = false;
            this.PST_SortMode.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.PST_SortMode.Location = new Point(0, 0);
            this.PST_SortMode.Margin = new Padding(0, 0, 16, 0);
            this.PST_SortMode.MaxBorderRadius = 8F;
            this.PST_SortMode.MaxBorderThickness = 4F;
            this.PST_SortMode.Name = "PST_SortMode";
            this.PST_SortMode.Size = new Size(113, 21);
            this.PST_SortMode.TabIndex = 0;
            this.PST_SortMode.Text = "Tersten sırala";
            this.PST_SortMode.UncheckedBackColor = Color.Transparent;
            this.PST_SortMode.UncheckedBorderColor = Color.Gray;
            this.PST_SortMode.UseVisualStyleBackColor = true;
            // 
            // PST_OpenOnly
            // 
            this.PST_OpenOnly.AutoSize = true;
            this.PST_OpenOnly.BorderRadius = 2F;
            this.PST_OpenOnly.BorderThickness = 1F;
            this.PST_OpenOnly.CheckedColor = Color.DodgerBlue;
            this.PST_OpenOnly.CheckMarkColor = Color.White;
            this.PST_OpenOnly.Cursor = Cursors.Hand;
            this.PST_OpenOnly.DrawUncheckedFill = false;
            this.PST_OpenOnly.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.PST_OpenOnly.Location = new Point(129, 0);
            this.PST_OpenOnly.Margin = new Padding(0);
            this.PST_OpenOnly.MaxBorderRadius = 8F;
            this.PST_OpenOnly.MaxBorderThickness = 4F;
            this.PST_OpenOnly.Name = "PST_OpenOnly";
            this.PST_OpenOnly.Size = new Size(148, 21);
            this.PST_OpenOnly.TabIndex = 1;
            this.PST_OpenOnly.Text = "Sadece açık portlar";
            this.PST_OpenOnly.UncheckedBackColor = Color.Transparent;
            this.PST_OpenOnly.UncheckedBorderColor = Color.Gray;
            this.PST_OpenOnly.UseVisualStyleBackColor = true;
            // 
            // PST_TotalCount
            // 
            this.PST_TotalCount.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.PST_TotalCount.BackColor = Color.Transparent;
            this.PST_TotalCount.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.PST_TotalCount.ImeMode = ImeMode.NoControl;
            this.PST_TotalCount.Location = new Point(691, 21);
            this.PST_TotalCount.Name = "PST_TotalCount";
            this.PST_TotalCount.Size = new Size(300, 25);
            this.PST_TotalCount.TabIndex = 15;
            this.PST_TotalCount.Text = "Aktif Port Sayısı:";
            this.PST_TotalCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // PST_SearchLabel
            // 
            this.PST_SearchLabel.AutoSize = true;
            this.PST_SearchLabel.BackColor = Color.Transparent;
            this.PST_SearchLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.PST_SearchLabel.ImeMode = ImeMode.NoControl;
            this.PST_SearchLabel.Location = new Point(10, 10);
            this.PST_SearchLabel.Name = "PST_SearchLabel";
            this.PST_SearchLabel.Size = new Size(33, 19);
            this.PST_SearchLabel.TabIndex = 11;
            this.PST_SearchLabel.Text = "Ara:";
            // 
            // PST_TextBox
            // 
            this.PST_TextBox.BackColor = Color.WhiteSmoke;
            this.PST_TextBox.BorderStyle = BorderStyle.FixedSingle;
            this.PST_TextBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.PST_TextBox.ForeColor = Color.Black;
            this.PST_TextBox.Location = new Point(13, 32);
            this.PST_TextBox.Margin = new Padding(3, 3, 0, 3);
            this.PST_TextBox.MaxLength = 256;
            this.PST_TextBox.Name = "PST_TextBox";
            this.PST_TextBox.Size = new Size(250, 25);
            this.PST_TextBox.TabIndex = 0;
            // 
            // PST_TotalCount_V
            // 
            this.PST_TotalCount_V.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.PST_TotalCount_V.BackColor = Color.Transparent;
            this.PST_TotalCount_V.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.PST_TotalCount_V.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.PST_TotalCount_V.ImeMode = ImeMode.NoControl;
            this.PST_TotalCount_V.Location = new Point(741, 44);
            this.PST_TotalCount_V.Name = "PST_TotalCount_V";
            this.PST_TotalCount_V.Size = new Size(250, 18);
            this.PST_TotalCount_V.TabIndex = 16;
            this.PST_TotalCount_V.Text = "N/A";
            this.PST_TotalCount_V.TextAlign = ContentAlignment.MiddleRight;
            // 
            // PST_RemoteHostLabel
            // 
            this.PST_RemoteHostLabel.AutoSize = true;
            this.PST_RemoteHostLabel.BackColor = Color.Transparent;
            this.PST_RemoteHostLabel.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.PST_RemoteHostLabel.ImeMode = ImeMode.NoControl;
            this.PST_RemoteHostLabel.Location = new Point(0, 5);
            this.PST_RemoteHostLabel.Margin = new Padding(0, 5, 4, 0);
            this.PST_RemoteHostLabel.Name = "PST_RemoteHostLabel";
            this.PST_RemoteHostLabel.Size = new Size(48, 17);
            this.PST_RemoteHostLabel.TabIndex = 17;
            this.PST_RemoteHostLabel.Text = "Hedef:";
            // 
            // PST_RemoteHostTextBox
            // 
            this.PST_RemoteHostTextBox.BackColor = Color.WhiteSmoke;
            this.PST_RemoteHostTextBox.BorderStyle = BorderStyle.FixedSingle;
            this.PST_RemoteHostTextBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.PST_RemoteHostTextBox.ForeColor = Color.Black;
            this.PST_RemoteHostTextBox.Location = new Point(52, 2);
            this.PST_RemoteHostTextBox.Margin = new Padding(0, 2, 16, 0);
            this.PST_RemoteHostTextBox.MaxLength = 255;
            this.PST_RemoteHostTextBox.Name = "PST_RemoteHostTextBox";
            this.PST_RemoteHostTextBox.Size = new Size(170, 25);
            this.PST_RemoteHostTextBox.TabIndex = 0;
            this.PST_RemoteHostTextBox.Text = "127.0.0.1";
            // 
            // PST_RemotePortsLabel
            // 
            this.PST_RemotePortsLabel.AutoSize = true;
            this.PST_RemotePortsLabel.BackColor = Color.Transparent;
            this.PST_RemotePortsLabel.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.PST_RemotePortsLabel.ImeMode = ImeMode.NoControl;
            this.PST_RemotePortsLabel.Location = new Point(238, 5);
            this.PST_RemotePortsLabel.Margin = new Padding(0, 5, 4, 0);
            this.PST_RemotePortsLabel.Name = "PST_RemotePortsLabel";
            this.PST_RemotePortsLabel.Size = new Size(53, 17);
            this.PST_RemotePortsLabel.TabIndex = 18;
            this.PST_RemotePortsLabel.Text = "Portlar:";
            // 
            // PST_RemotePortsTextBox
            // 
            this.PST_RemotePortsTextBox.BackColor = Color.WhiteSmoke;
            this.PST_RemotePortsTextBox.BorderStyle = BorderStyle.FixedSingle;
            this.PST_RemotePortsTextBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.PST_RemotePortsTextBox.ForeColor = Color.Black;
            this.PST_RemotePortsTextBox.Location = new Point(295, 2);
            this.PST_RemotePortsTextBox.Margin = new Padding(0, 2, 16, 0);
            this.PST_RemotePortsTextBox.MaxLength = 256;
            this.PST_RemotePortsTextBox.Name = "PST_RemotePortsTextBox";
            this.PST_RemotePortsTextBox.Size = new Size(150, 25);
            this.PST_RemotePortsTextBox.TabIndex = 1;
            this.PST_RemotePortsTextBox.Text = "1-1024";
            // 
            // PST_RemoteTimeoutLabel
            // 
            this.PST_RemoteTimeoutLabel.AutoSize = true;
            this.PST_RemoteTimeoutLabel.BackColor = Color.Transparent;
            this.PST_RemoteTimeoutLabel.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.PST_RemoteTimeoutLabel.ImeMode = ImeMode.NoControl;
            this.PST_RemoteTimeoutLabel.Location = new Point(461, 5);
            this.PST_RemoteTimeoutLabel.Margin = new Padding(0, 5, 4, 0);
            this.PST_RemoteTimeoutLabel.Name = "PST_RemoteTimeoutLabel";
            this.PST_RemoteTimeoutLabel.Size = new Size(120, 17);
            this.PST_RemoteTimeoutLabel.TabIndex = 19;
            this.PST_RemoteTimeoutLabel.Text = "Zaman Aşımı (ms):";
            // 
            // PST_RemoteTimeoutTextBox
            // 
            this.PST_RemoteTimeoutTextBox.BackColor = Color.WhiteSmoke;
            this.PST_RemoteTimeoutTextBox.BorderStyle = BorderStyle.FixedSingle;
            this.PST_RemoteTimeoutTextBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.PST_RemoteTimeoutTextBox.ForeColor = Color.Black;
            this.PST_RemoteTimeoutTextBox.Location = new Point(585, 2);
            this.PST_RemoteTimeoutTextBox.Margin = new Padding(0, 2, 0, 0);
            this.PST_RemoteTimeoutTextBox.MaxLength = 6;
            this.PST_RemoteTimeoutTextBox.Name = "PST_RemoteTimeoutTextBox";
            this.PST_RemoteTimeoutTextBox.Size = new Size(70, 25);
            this.PST_RemoteTimeoutTextBox.TabIndex = 2;
            this.PST_RemoteTimeoutTextBox.Text = "500";
            // 
            // PST_RemotePanel
            // 
            this.PST_RemotePanel.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.PST_RemotePanel.Controls.Add(this.PST_RemoteHostLabel);
            this.PST_RemotePanel.Controls.Add(this.PST_RemoteHostTextBox);
            this.PST_RemotePanel.Controls.Add(this.PST_RemotePortsLabel);
            this.PST_RemotePanel.Controls.Add(this.PST_RemotePortsTextBox);
            this.PST_RemotePanel.Controls.Add(this.PST_RemoteTimeoutLabel);
            this.PST_RemotePanel.Controls.Add(this.PST_RemoteTimeoutTextBox);
            this.PST_RemotePanel.Controls.Add(this.PST_IpInfoBtn);
            this.PST_RemotePanel.Location = new Point(13, 90);
            this.PST_RemotePanel.Name = "PST_RemotePanel";
            this.PST_RemotePanel.Size = new Size(982, 32);
            this.PST_RemotePanel.TabIndex = 3;
            this.PST_RemotePanel.WrapContents = false;
            // 
            // PST_IpInfoBtn
            // 
            this.PST_IpInfoBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.PST_IpInfoBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.PST_IpInfoBtn.BorderColor = Color.DodgerBlue;
            this.PST_IpInfoBtn.BorderRadius = 7;
            this.PST_IpInfoBtn.BorderSize = 0;
            this.PST_IpInfoBtn.Cursor = Cursors.Hand;
            this.PST_IpInfoBtn.Enabled = false;
            this.PST_IpInfoBtn.FlatAppearance.BorderSize = 0;
            this.PST_IpInfoBtn.FlatStyle = FlatStyle.Flat;
            this.PST_IpInfoBtn.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.PST_IpInfoBtn.ForeColor = Color.White;
            this.PST_IpInfoBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.PST_IpInfoBtn.Location = new Point(671, 2);
            this.PST_IpInfoBtn.Margin = new Padding(16, 2, 0, 0);
            this.PST_IpInfoBtn.Name = "PST_IpInfoBtn";
            this.PST_IpInfoBtn.Size = new Size(150, 25);
            this.PST_IpInfoBtn.TabIndex = 3;
            this.PST_IpInfoBtn.Text = "IP Bilgisi";
            this.PST_IpInfoBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.PST_IpInfoBtn.TextColor = Color.White;
            this.PST_IpInfoBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.PST_IpInfoBtn.UseVisualStyleBackColor = false;
            // 
            // PST_ToolTip
            // 
            this.PST_ToolTip.OwnerDraw = true;
            this.PST_ToolTip.Draw += new DrawToolTipEventHandler(this.PST_ToolTip_Draw);
            // 
            // PST_TextBoxClearBtn
            // 
            this.PST_TextBoxClearBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.PST_TextBoxClearBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.PST_TextBoxClearBtn.BorderColor = Color.DodgerBlue;
            this.PST_TextBoxClearBtn.BorderRadius = 3;
            this.PST_TextBoxClearBtn.BorderSize = 0;
            this.PST_TextBoxClearBtn.Cursor = Cursors.Hand;
            this.PST_TextBoxClearBtn.Enabled = false;
            this.PST_TextBoxClearBtn.FlatAppearance.BorderSize = 0;
            this.PST_TextBoxClearBtn.FlatStyle = FlatStyle.Flat;
            this.PST_TextBoxClearBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.PST_TextBoxClearBtn.ForeColor = Color.White;
            this.PST_TextBoxClearBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.PST_TextBoxClearBtn.Location = new Point(266, 31);
            this.PST_TextBoxClearBtn.Name = "PST_TextBoxClearBtn";
            this.PST_TextBoxClearBtn.Padding = new Padding(10, 0, 10, 0);
            this.PST_TextBoxClearBtn.Size = new Size(27, 27);
            this.PST_TextBoxClearBtn.TabIndex = 1;
            this.PST_TextBoxClearBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.PST_TextBoxClearBtn.TextColor = Color.White;
            this.PST_TextBoxClearBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.PST_TextBoxClearBtn.UseVisualStyleBackColor = false;
            // 
            // GlowPortScannerTool
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1008, 601);
            this.Controls.Add(this.PST_TextBoxClearBtn);
            this.Controls.Add(this.PST_FilterPanel);
            this.Controls.Add(this.PST_TotalCount);
            this.Controls.Add(this.PST_SearchLabel);
            this.Controls.Add(this.PST_TextBox);
            this.Controls.Add(this.PST_TotalCount_V);
            this.Controls.Add(this.PST_RemotePanel);
            this.Controls.Add(this.PST_BottomPanel);
            this.Controls.Add(this.PST_DataTable);
            this.DoubleBuffered = true;
            this.Icon = Resources.GlowLogo;
            this.MinimumSize = new Size(1024, 640);
            this.Name = "GlowPortScannerTool";
            this.Padding = new Padding(10);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "GlowPortScannerTool";
            this.Load += new EventHandler(this.GlowPortScannerTool_Load);
            ((ISupportInitialize)(this.PST_DataTable)).EndInit();
            this.PST_BottomPanel.ResumeLayout(false);
            this.PST_FilterPanel.ResumeLayout(false);
            this.PST_FilterPanel.PerformLayout();
            this.PST_RemotePanel.ResumeLayout(false);
            this.PST_RemotePanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DataGridView PST_DataTable;
        private TSCustomButton PST_OpenPortsBtn;
        private TableLayoutPanel PST_BottomPanel;
        private TSCustomButton PST_RemotePortBtn;
        private TSCustomButton PST_ExportBtn;
        private TSCustomButton PST_AutoRefreshBtn;
        private TSCustomButton PST_IpInfoBtn;
        private TSCustomButton PST_TextBoxClearBtn;
        private TSCustomCheckBox PST_SortMode;
        private FlowLayoutPanel PST_FilterPanel;
        internal Label PST_TotalCount;
        internal Label PST_SearchLabel;
        internal TextBox PST_TextBox;
        internal Label PST_TotalCount_V;
        private TSCustomCheckBox PST_OpenOnly;
        internal Label PST_RemoteHostLabel;
        internal TextBox PST_RemoteHostTextBox;
        internal Label PST_RemotePortsLabel;
        internal TextBox PST_RemotePortsTextBox;
        internal Label PST_RemoteTimeoutLabel;
        internal TextBox PST_RemoteTimeoutTextBox;
        private ToolTip PST_ToolTip;
        private FlowLayoutPanel PST_RemotePanel;
    }
}
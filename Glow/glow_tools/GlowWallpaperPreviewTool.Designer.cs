using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Glow.Properties;
namespace Glow.glow_tools
{
    partial class GlowWallpaperPreviewTool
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            this.BackPanel = new Panel();
            this.ImageDGV = new DataGridView();
            this.WPImage = new PictureBox();
            this.BtnWallpaperLocationBtn = new TSCustomButton();
            this.BackPanel.SuspendLayout();
            ((ISupportInitialize)(this.ImageDGV)).BeginInit();
            ((ISupportInitialize)(this.WPImage)).BeginInit();
            this.SuspendLayout();
            // 
            // BackPanel
            // 
            this.BackPanel.Controls.Add(this.ImageDGV);
            this.BackPanel.Controls.Add(this.WPImage);
            this.BackPanel.Controls.Add(this.BtnWallpaperLocationBtn);
            this.BackPanel.Dock = DockStyle.Fill;
            this.BackPanel.Location = new Point(0, 0);
            this.BackPanel.Name = "BackPanel";
            this.BackPanel.Padding = new Padding(10);
            this.BackPanel.Size = new Size(489, 511);
            this.BackPanel.TabIndex = 0;
            // 
            // ImageDGV
            // 
            this.ImageDGV.AllowUserToAddRows = false;
            this.ImageDGV.AllowUserToDeleteRows = false;
            this.ImageDGV.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.ImageDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.ImageDGV.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.ImageDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.ImageDGV.BackgroundColor = Color.WhiteSmoke;
            this.ImageDGV.BorderStyle = BorderStyle.None;
            this.ImageDGV.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            this.ImageDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.ImageDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ImageDGV.Cursor = Cursors.Default;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            this.ImageDGV.DefaultCellStyle = dataGridViewCellStyle3;
            this.ImageDGV.EnableHeadersVisualStyles = false;
            this.ImageDGV.GridColor = Color.Gray;
            this.ImageDGV.Location = new Point(10, 198);
            this.ImageDGV.Margin = new Padding(3, 3, 3, 20);
            this.ImageDGV.MultiSelect = false;
            this.ImageDGV.Name = "ImageDGV";
            this.ImageDGV.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            this.ImageDGV.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.ImageDGV.RowHeadersVisible = false;
            this.ImageDGV.ScrollBars = ScrollBars.Vertical;
            this.ImageDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.ImageDGV.Size = new Size(469, 244);
            this.ImageDGV.TabIndex = 0;
            this.ImageDGV.SelectionChanged += new EventHandler(this.ImageDGV_SelectionChanged);
            // 
            // WPImage
            // 
            this.WPImage.BackColor = Color.Transparent;
            this.WPImage.Dock = DockStyle.Top;
            this.WPImage.Location = new Point(10, 10);
            this.WPImage.Margin = new Padding(3, 3, 3, 20);
            this.WPImage.Name = "WPImage";
            this.WPImage.Size = new Size(469, 165);
            this.WPImage.SizeMode = PictureBoxSizeMode.Zoom;
            this.WPImage.TabIndex = 0;
            this.WPImage.TabStop = false;
            // 
            // BtnWallpaperLocationBtn
            // 
            this.BtnWallpaperLocationBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BtnWallpaperLocationBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.BtnWallpaperLocationBtn.BorderColor = Color.DodgerBlue;
            this.BtnWallpaperLocationBtn.BorderRadius = 10;
            this.BtnWallpaperLocationBtn.BorderSize = 0;
            this.BtnWallpaperLocationBtn.Cursor = Cursors.Hand;
            this.BtnWallpaperLocationBtn.Dock = DockStyle.Bottom;
            this.BtnWallpaperLocationBtn.FlatAppearance.BorderSize = 0;
            this.BtnWallpaperLocationBtn.FlatStyle = FlatStyle.Flat;
            this.BtnWallpaperLocationBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnWallpaperLocationBtn.ForeColor = Color.White;
            this.BtnWallpaperLocationBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.BtnWallpaperLocationBtn.Location = new Point(10, 465);
            this.BtnWallpaperLocationBtn.Name = "BtnWallpaperLocationBtn";
            this.BtnWallpaperLocationBtn.Padding = new Padding(5, 0, 5, 0);
            this.BtnWallpaperLocationBtn.Size = new Size(469, 36);
            this.BtnWallpaperLocationBtn.TabIndex = 1;
            this.BtnWallpaperLocationBtn.Text = "Open Wallpaper";
            this.BtnWallpaperLocationBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.BtnWallpaperLocationBtn.TextColor = Color.White;
            this.BtnWallpaperLocationBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnWallpaperLocationBtn.UseVisualStyleBackColor = false;
            this.BtnWallpaperLocationBtn.Click += new EventHandler(this.BtnWallpaperLocationBtn_Click);
            // 
            // GlowWallpaperPreviewTool
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new Size(489, 511);
            this.Controls.Add(this.BackPanel);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.GlowLogo;
            this.MaximizeBox = false;
            this.Name = "GlowWallpaperPreviewTool";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "GlowWallpaperPreview";
            this.FormClosing += new FormClosingEventHandler(this.GlowWallpaperPreview_FormClosing);
            this.Load += new EventHandler(this.GlowWallpaperPreviewTool_Load);
            this.BackPanel.ResumeLayout(false);
            ((ISupportInitialize)(this.ImageDGV)).EndInit();
            ((ISupportInitialize)(this.WPImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel BackPanel;
        private TSCustomButton BtnWallpaperLocationBtn;
        private PictureBox WPImage;
        private DataGridView ImageDGV;
    }
}
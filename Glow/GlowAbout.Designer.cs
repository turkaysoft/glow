using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Glow.Properties;
namespace Glow
{
    partial class GlowAbout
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
            this.PanelTxt = new Panel();
            this.About_DonateBtn = new TSCustomButton();
            this.About_GitHubBtn = new TSCustomButton();
            this.About_WebsiteBtn = new TSCustomButton();
            this.AboutTable = new DataGridView();
            this.LabelCopyright = new Label();
            this.LabelVersion = new Label();
            this.LabelDeveloper = new Label();
            this.LabelSoftware = new Label();
            this.PanelImg = new Panel();
            this.ImageAbout = new PictureBox();
            this.PanelTxt.SuspendLayout();
            ((ISupportInitialize)(this.AboutTable)).BeginInit();
            this.PanelImg.SuspendLayout();
            ((ISupportInitialize)(this.ImageAbout)).BeginInit();
            this.SuspendLayout();
            // 
            // PanelTxt
            // 
            this.PanelTxt.BackColor = Color.White;
            this.PanelTxt.Controls.Add(this.About_DonateBtn);
            this.PanelTxt.Controls.Add(this.About_GitHubBtn);
            this.PanelTxt.Controls.Add(this.About_WebsiteBtn);
            this.PanelTxt.Controls.Add(this.AboutTable);
            this.PanelTxt.Controls.Add(this.LabelCopyright);
            this.PanelTxt.Controls.Add(this.LabelVersion);
            this.PanelTxt.Controls.Add(this.LabelDeveloper);
            this.PanelTxt.Controls.Add(this.LabelSoftware);
            this.PanelTxt.Dock = DockStyle.Left;
            this.PanelTxt.Location = new Point(0, 0);
            this.PanelTxt.Name = "PanelTxt";
            this.PanelTxt.Padding = new Padding(15);
            this.PanelTxt.Size = new Size(365, 450);
            this.PanelTxt.TabIndex = 0;
            // 
            // About_DonateBtn
            // 
            this.About_DonateBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.About_DonateBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.About_DonateBtn.BorderColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.About_DonateBtn.BorderRadius = 10;
            this.About_DonateBtn.BorderSize = 0;
            this.About_DonateBtn.Cursor = Cursors.Hand;
            this.About_DonateBtn.FlatAppearance.BorderSize = 0;
            this.About_DonateBtn.FlatStyle = FlatStyle.Flat;
            this.About_DonateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.About_DonateBtn.ForeColor = Color.White;
            this.About_DonateBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.About_DonateBtn.Location = new Point(15, 174);
            this.About_DonateBtn.Margin = new Padding(3, 1, 1, 25);
            this.About_DonateBtn.Name = "About_DonateBtn";
            this.About_DonateBtn.Padding = new Padding(5, 0, 5, 0);
            this.About_DonateBtn.Size = new Size(335, 36);
            this.About_DonateBtn.TabIndex = 5;
            this.About_DonateBtn.Text = "Link / Donate";
            this.About_DonateBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.About_DonateBtn.TextColor = Color.White;
            this.About_DonateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.About_DonateBtn.UseVisualStyleBackColor = false;
            this.About_DonateBtn.Click += new EventHandler(this.About_DonateBtn_Click);
            // 
            // About_GitHubBtn
            // 
            this.About_GitHubBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.About_GitHubBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.About_GitHubBtn.BorderColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.About_GitHubBtn.BorderRadius = 10;
            this.About_GitHubBtn.BorderSize = 0;
            this.About_GitHubBtn.Cursor = Cursors.Hand;
            this.About_GitHubBtn.FlatAppearance.BorderSize = 0;
            this.About_GitHubBtn.FlatStyle = FlatStyle.Flat;
            this.About_GitHubBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.About_GitHubBtn.ForeColor = Color.White;
            this.About_GitHubBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.About_GitHubBtn.Location = new Point(184, 136);
            this.About_GitHubBtn.Margin = new Padding(1, 3, 3, 1);
            this.About_GitHubBtn.Name = "About_GitHubBtn";
            this.About_GitHubBtn.Padding = new Padding(5, 0, 5, 0);
            this.About_GitHubBtn.Size = new Size(166, 36);
            this.About_GitHubBtn.TabIndex = 4;
            this.About_GitHubBtn.Text = "Link / GitHub";
            this.About_GitHubBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.About_GitHubBtn.TextColor = Color.White;
            this.About_GitHubBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.About_GitHubBtn.UseVisualStyleBackColor = false;
            this.About_GitHubBtn.Click += new EventHandler(this.About_GitHubBtn_Click);
            // 
            // About_WebsiteBtn
            // 
            this.About_WebsiteBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.About_WebsiteBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.About_WebsiteBtn.BorderColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.About_WebsiteBtn.BorderRadius = 10;
            this.About_WebsiteBtn.BorderSize = 0;
            this.About_WebsiteBtn.Cursor = Cursors.Hand;
            this.About_WebsiteBtn.FlatAppearance.BorderSize = 0;
            this.About_WebsiteBtn.FlatStyle = FlatStyle.Flat;
            this.About_WebsiteBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.About_WebsiteBtn.ForeColor = Color.White;
            this.About_WebsiteBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.About_WebsiteBtn.Location = new Point(15, 136);
            this.About_WebsiteBtn.Margin = new Padding(3, 3, 1, 1);
            this.About_WebsiteBtn.Name = "About_WebsiteBtn";
            this.About_WebsiteBtn.Padding = new Padding(5, 0, 5, 0);
            this.About_WebsiteBtn.Size = new Size(166, 36);
            this.About_WebsiteBtn.TabIndex = 3;
            this.About_WebsiteBtn.Text = "Link / Website";
            this.About_WebsiteBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.About_WebsiteBtn.TextColor = Color.White;
            this.About_WebsiteBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.About_WebsiteBtn.UseVisualStyleBackColor = false;
            this.About_WebsiteBtn.Click += new EventHandler(this.About_WebsiteBtn_Click);
            // 
            // AboutTable
            // 
            this.AboutTable.AllowUserToAddRows = false;
            this.AboutTable.AllowUserToDeleteRows = false;
            this.AboutTable.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.AboutTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.AboutTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.AboutTable.BackgroundColor = Color.WhiteSmoke;
            this.AboutTable.BorderStyle = BorderStyle.None;
            this.AboutTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            this.AboutTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.AboutTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.AboutTable.Cursor = Cursors.Default;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            this.AboutTable.DefaultCellStyle = dataGridViewCellStyle3;
            this.AboutTable.EnableHeadersVisualStyles = false;
            this.AboutTable.GridColor = Color.Gray;
            this.AboutTable.Location = new Point(15, 238);
            this.AboutTable.MultiSelect = false;
            this.AboutTable.Name = "AboutTable";
            this.AboutTable.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            this.AboutTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.AboutTable.RowHeadersVisible = false;
            this.AboutTable.ScrollBars = ScrollBars.Vertical;
            this.AboutTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.AboutTable.Size = new Size(335, 144);
            this.AboutTable.TabIndex = 6;
            this.AboutTable.SelectionChanged += new EventHandler(this.AboutTable_SelectionChanged);
            // 
            // LabelCopyright
            // 
            this.LabelCopyright.BackColor = Color.Transparent;
            this.LabelCopyright.Dock = DockStyle.Bottom;
            this.LabelCopyright.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.LabelCopyright.ForeColor = Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.LabelCopyright.Location = new Point(15, 410);
            this.LabelCopyright.Margin = new Padding(0, 25, 0, 0);
            this.LabelCopyright.Name = "LabelCopyright";
            this.LabelCopyright.Size = new Size(335, 25);
            this.LabelCopyright.TabIndex = 7;
            this.LabelCopyright.Text = "© Copyright Text.";
            this.LabelCopyright.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LabelVersion
            // 
            this.LabelVersion.AutoSize = true;
            this.LabelVersion.BackColor = Color.Transparent;
            this.LabelVersion.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.LabelVersion.ForeColor = Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.LabelVersion.Location = new Point(17, 87);
            this.LabelVersion.Margin = new Padding(0, 5, 0, 25);
            this.LabelVersion.Name = "LabelVersion";
            this.LabelVersion.Size = new Size(62, 21);
            this.LabelVersion.TabIndex = 2;
            this.LabelVersion.Text = "vXX.XX";
            this.LabelVersion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // LabelDeveloper
            // 
            this.LabelDeveloper.BackColor = Color.Transparent;
            this.LabelDeveloper.Font = new Font("Segoe UI Black", 17F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.LabelDeveloper.ForeColor = Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.LabelDeveloper.Location = new Point(15, 9);
            this.LabelDeveloper.Margin = new Padding(0);
            this.LabelDeveloper.Name = "LabelDeveloper";
            this.LabelDeveloper.Size = new Size(335, 35);
            this.LabelDeveloper.TabIndex = 0;
            this.LabelDeveloper.Text = "Türkaysoft";
            this.LabelDeveloper.TextAlign = ContentAlignment.BottomLeft;
            // 
            // LabelSoftware
            // 
            this.LabelSoftware.BackColor = Color.Transparent;
            this.LabelSoftware.Font = new Font("Segoe UI Black", 17F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.LabelSoftware.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.LabelSoftware.Location = new Point(15, 42);
            this.LabelSoftware.Margin = new Padding(0, 0, 0, 5);
            this.LabelSoftware.Name = "LabelSoftware";
            this.LabelSoftware.Size = new Size(335, 35);
            this.LabelSoftware.TabIndex = 1;
            this.LabelSoftware.Text = "About";
            // 
            // PanelImg
            // 
            this.PanelImg.BackColor = Color.Transparent;
            this.PanelImg.Controls.Add(this.ImageAbout);
            this.PanelImg.Dock = DockStyle.Fill;
            this.PanelImg.Location = new Point(365, 0);
            this.PanelImg.Name = "PanelImg";
            this.PanelImg.Size = new Size(410, 450);
            this.PanelImg.TabIndex = 1;
            // 
            // ImageAbout
            // 
            this.ImageAbout.BackColor = Color.Transparent;
            this.ImageAbout.BackgroundImage = Resources.ts_about;
            this.ImageAbout.BackgroundImageLayout = ImageLayout.Zoom;
            this.ImageAbout.Dock = DockStyle.Fill;
            this.ImageAbout.Location = new Point(0, 0);
            this.ImageAbout.Name = "ImageAbout";
            this.ImageAbout.Size = new Size(410, 450);
            this.ImageAbout.TabIndex = 0;
            this.ImageAbout.TabStop = false;
            // 
            // GlowAbout
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.WhiteSmoke;
            this.ClientSize = new Size(775, 450);
            this.Controls.Add(this.PanelImg);
            this.Controls.Add(this.PanelTxt);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.Icon = Resources.GlowLogo;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GlowAbout";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "GlowAbout";
            this.Load += new EventHandler(this.GlowAbout_Load);
            this.PanelTxt.ResumeLayout(false);
            this.PanelTxt.PerformLayout();
            ((ISupportInitialize)(this.AboutTable)).EndInit();
            this.PanelImg.ResumeLayout(false);
            ((ISupportInitialize)(this.ImageAbout)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel PanelTxt;
        private Label LabelVersion;
        private Label LabelDeveloper;
        private Label LabelSoftware;
        private Panel PanelImg;
        private PictureBox ImageAbout;
        private Label LabelCopyright;
        private DataGridView AboutTable;
        private TSCustomButton About_DonateBtn;
        private TSCustomButton About_GitHubBtn;
        private TSCustomButton About_WebsiteBtn;
    }
}
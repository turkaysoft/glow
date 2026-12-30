using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Glow.Properties;
namespace Glow.glow_tools
{
    partial class GlowNetworkFixTool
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
            this.Panel_BG = new Panel();
            this.NFT_StartBtn = new TSCustomButton();
            this.NFT_ResultList = new TSCustomListBox();
            this.NFT_TitleLabel = new TSCustomLabel();
            this.Panel_BG.SuspendLayout();
            this.SuspendLayout();
            // 
            // Panel_BG
            // 
            this.Panel_BG.Controls.Add(this.NFT_StartBtn);
            this.Panel_BG.Controls.Add(this.NFT_ResultList);
            this.Panel_BG.Controls.Add(this.NFT_TitleLabel);
            this.Panel_BG.Dock = DockStyle.Fill;
            this.Panel_BG.Location = new Point(0, 0);
            this.Panel_BG.Name = "Panel_BG";
            this.Panel_BG.Padding = new Padding(10);
            this.Panel_BG.Size = new Size(534, 327);
            this.Panel_BG.TabIndex = 0;
            // 
            // NFT_StartBtn
            // 
            this.NFT_StartBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NFT_StartBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.NFT_StartBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.NFT_StartBtn.BorderColor = Color.DodgerBlue;
            this.NFT_StartBtn.BorderRadius = 10;
            this.NFT_StartBtn.BorderSize = 0;
            this.NFT_StartBtn.Cursor = Cursors.Hand;
            this.NFT_StartBtn.Dock = DockStyle.Bottom;
            this.NFT_StartBtn.FlatAppearance.BorderSize = 0;
            this.NFT_StartBtn.FlatStyle = FlatStyle.Flat;
            this.NFT_StartBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.NFT_StartBtn.ForeColor = Color.WhiteSmoke;
            this.NFT_StartBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.NFT_StartBtn.Location = new Point(10, 281);
            this.NFT_StartBtn.Margin = new Padding(3, 0, 3, 3);
            this.NFT_StartBtn.Name = "NFT_StartBtn";
            this.NFT_StartBtn.Size = new Size(514, 36);
            this.NFT_StartBtn.TabIndex = 2;
            this.NFT_StartBtn.Text = "Onarımı Başlat";
            this.NFT_StartBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.NFT_StartBtn.TextColor = Color.WhiteSmoke;
            this.NFT_StartBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.NFT_StartBtn.UseVisualStyleBackColor = false;
            this.NFT_StartBtn.Click += new EventHandler(this.NFT_StartBtn_Click);
            // 
            // NFT_ResultList
            // 
            this.NFT_ResultList.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.NFT_ResultList.BorderStyle = BorderStyle.FixedSingle;
            this.NFT_ResultList.Cursor = Cursors.Default;
            this.NFT_ResultList.DrawMode = DrawMode.OwnerDrawFixed;
            this.NFT_ResultList.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.NFT_ResultList.FormattingEnabled = true;
            this.NFT_ResultList.IntegralHeight = false;
            this.NFT_ResultList.ItemHeight = 23;
            this.NFT_ResultList.Location = new Point(10, 65);
            this.NFT_ResultList.Margin = new Padding(3, 0, 3, 20);
            this.NFT_ResultList.Name = "NFT_ResultList";
            this.NFT_ResultList.SelectedBackColor = Color.DodgerBlue;
            this.NFT_ResultList.SelectedForeColor = Color.White;
            this.NFT_ResultList.Size = new Size(514, 196);
            this.NFT_ResultList.TabIndex = 1;
            this.NFT_ResultList.SelectedIndexChanged += new EventHandler(this.NFT_ResultList_SelectedIndexChanged);
            // 
            // NFT_TitleLabel
            // 
            this.NFT_TitleLabel.BackColor = Color.White;
            this.NFT_TitleLabel.BorderRadius = 5;
            this.NFT_TitleLabel.Dock = DockStyle.Top;
            this.NFT_TitleLabel.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.NFT_TitleLabel.ImeMode = ImeMode.NoControl;
            this.NFT_TitleLabel.Location = new Point(10, 10);
            this.NFT_TitleLabel.Margin = new Padding(3, 0, 3, 20);
            this.NFT_TitleLabel.Name = "NFT_TitleLabel";
            this.NFT_TitleLabel.Padding = new Padding(10, 0, 10, 0);
            this.NFT_TitleLabel.Size = new Size(514, 35);
            this.NFT_TitleLabel.TabIndex = 0;
            this.NFT_TitleLabel.Text = "Ağ Onarım Aracı";
            this.NFT_TitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GlowNetworkFixTool
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(534, 327);
            this.Controls.Add(this.Panel_BG);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.GlowLogo;
            this.MaximizeBox = false;
            this.Name = "GlowNetworkFixTool";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "GlowNetworkFixTool";
            this.Load += new EventHandler(this.GlowNetworkFixTool_Load);
            this.Panel_BG.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel Panel_BG;
        internal TSCustomLabel NFT_TitleLabel;
        private TSCustomButton NFT_StartBtn;
        private TSCustomListBox NFT_ResultList;
    }
}
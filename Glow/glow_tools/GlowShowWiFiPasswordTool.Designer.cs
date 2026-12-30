using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Glow.Properties;
namespace Glow.glow_tools
{
    partial class GlowShowWiFiPasswordTool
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
            this.Panel_BG = new Panel();
            this.SWP_DGV = new DataGridView();
            this.SWPT_ExportBtn = new TSCustomButton();
            this.Panel_BG.SuspendLayout();
            ((ISupportInitialize)(this.SWP_DGV)).BeginInit();
            this.SuspendLayout();
            // 
            // Panel_BG
            // 
            this.Panel_BG.Controls.Add(this.SWP_DGV);
            this.Panel_BG.Controls.Add(this.SWPT_ExportBtn);
            this.Panel_BG.Dock = DockStyle.Fill;
            this.Panel_BG.Location = new Point(0, 0);
            this.Panel_BG.Name = "Panel_BG";
            this.Panel_BG.Padding = new Padding(10);
            this.Panel_BG.Size = new Size(584, 296);
            this.Panel_BG.TabIndex = 0;
            // 
            // SWP_DGV
            // 
            this.SWP_DGV.AllowUserToAddRows = false;
            this.SWP_DGV.AllowUserToDeleteRows = false;
            this.SWP_DGV.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.SWP_DGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.SWP_DGV.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.SWP_DGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.SWP_DGV.BackgroundColor = Color.White;
            this.SWP_DGV.BorderStyle = BorderStyle.None;
            this.SWP_DGV.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            this.SWP_DGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.SWP_DGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.SWP_DGV.Cursor = Cursors.Hand;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            this.SWP_DGV.DefaultCellStyle = dataGridViewCellStyle3;
            this.SWP_DGV.EnableHeadersVisualStyles = false;
            this.SWP_DGV.GridColor = Color.Gray;
            this.SWP_DGV.Location = new Point(10, 10);
            this.SWP_DGV.Margin = new Padding(3, 0, 3, 15);
            this.SWP_DGV.MultiSelect = false;
            this.SWP_DGV.Name = "SWP_DGV";
            this.SWP_DGV.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            this.SWP_DGV.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.SWP_DGV.RowHeadersVisible = false;
            this.SWP_DGV.ScrollBars = ScrollBars.Vertical;
            this.SWP_DGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.SWP_DGV.Size = new Size(564, 225);
            this.SWP_DGV.TabIndex = 0;
            this.SWP_DGV.CellDoubleClick += new DataGridViewCellEventHandler(this.SWP_DGV_CellDoubleClick);
            // 
            // SWPT_ExportBtn
            // 
            this.SWPT_ExportBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SWPT_ExportBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SWPT_ExportBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.SWPT_ExportBtn.BorderColor = Color.DodgerBlue;
            this.SWPT_ExportBtn.BorderRadius = 10;
            this.SWPT_ExportBtn.BorderSize = 0;
            this.SWPT_ExportBtn.Cursor = Cursors.Hand;
            this.SWPT_ExportBtn.Dock = DockStyle.Bottom;
            this.SWPT_ExportBtn.Enabled = false;
            this.SWPT_ExportBtn.FlatAppearance.BorderSize = 0;
            this.SWPT_ExportBtn.FlatStyle = FlatStyle.Flat;
            this.SWPT_ExportBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.SWPT_ExportBtn.ForeColor = Color.WhiteSmoke;
            this.SWPT_ExportBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.SWPT_ExportBtn.Location = new Point(10, 250);
            this.SWPT_ExportBtn.Margin = new Padding(3, 0, 3, 3);
            this.SWPT_ExportBtn.Name = "SWPT_ExportBtn";
            this.SWPT_ExportBtn.Size = new Size(564, 36);
            this.SWPT_ExportBtn.TabIndex = 1;
            this.SWPT_ExportBtn.Text = "Export Wi-Fi Password";
            this.SWPT_ExportBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.SWPT_ExportBtn.TextColor = Color.WhiteSmoke;
            this.SWPT_ExportBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.SWPT_ExportBtn.UseVisualStyleBackColor = false;
            this.SWPT_ExportBtn.Click += new EventHandler(this.SWPT_ExportBtn_Click);
            // 
            // GlowShowWiFiPasswordTool
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(584, 296);
            this.Controls.Add(this.Panel_BG);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.GlowLogo;
            this.MaximizeBox = false;
            this.Name = "GlowShowWiFiPasswordTool";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "GlowShowWiFiPasswordTool";
            this.Load += new EventHandler(this.GlowShowWiFiPasswordTool_Load);
            this.Panel_BG.ResumeLayout(false);
            ((ISupportInitialize)(this.SWP_DGV)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel Panel_BG;
        private TSCustomButton SWPT_ExportBtn;
        private DataGridView SWP_DGV;
    }
}
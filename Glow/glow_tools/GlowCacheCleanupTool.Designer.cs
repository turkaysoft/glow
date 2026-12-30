using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Glow.Properties;
namespace Glow.glow_tools
{
    partial class GlowCacheCleanupTool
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
            this.BG_Panel = new Panel();
            this.CCTTable = new DataGridView();
            this.CCT_SelectLabel = new TSCustomLabel();
            this.CCT_StartBtn = new TSCustomButton();
            this.BG_Panel.SuspendLayout();
            ((ISupportInitialize)(this.CCTTable)).BeginInit();
            this.SuspendLayout();
            // 
            // BG_Panel
            // 
            this.BG_Panel.BackColor = Color.Transparent;
            this.BG_Panel.Controls.Add(this.CCT_SelectLabel);
            this.BG_Panel.Controls.Add(this.CCTTable);
            this.BG_Panel.Controls.Add(this.CCT_StartBtn);
            this.BG_Panel.Dock = DockStyle.Fill;
            this.BG_Panel.Location = new Point(0, 0);
            this.BG_Panel.Name = "BG_Panel";
            this.BG_Panel.Padding = new Padding(10);
            this.BG_Panel.Size = new Size(759, 357);
            this.BG_Panel.TabIndex = 0;
            // 
            // CCTTable
            // 
            this.CCTTable.AllowUserToAddRows = false;
            this.CCTTable.AllowUserToDeleteRows = false;
            this.CCTTable.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.CCTTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.CCTTable.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.CCTTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.CCTTable.BackgroundColor = Color.White;
            this.CCTTable.BorderStyle = BorderStyle.None;
            this.CCTTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            this.CCTTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.CCTTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.CCTTable.Cursor = Cursors.Hand;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            this.CCTTable.DefaultCellStyle = dataGridViewCellStyle3;
            this.CCTTable.EnableHeadersVisualStyles = false;
            this.CCTTable.GridColor = Color.Gray;
            this.CCTTable.Location = new Point(10, 10);
            this.CCTTable.Margin = new Padding(3, 3, 3, 20);
            this.CCTTable.MultiSelect = false;
            this.CCTTable.Name = "CCTTable";
            this.CCTTable.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            this.CCTTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.CCTTable.RowHeadersVisible = false;
            this.CCTTable.ScrollBars = ScrollBars.Vertical;
            this.CCTTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.CCTTable.Size = new Size(739, 225);
            this.CCTTable.TabIndex = 0;
            this.CCTTable.CellClick += new DataGridViewCellEventHandler(this.CCTTable_CellClick);
            // 
            // CCT_SelectLabel
            // 
            this.CCT_SelectLabel.Anchor = ((AnchorStyles)(((AnchorStyles.Bottom | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.CCT_SelectLabel.BackColor = Color.White;
            this.CCT_SelectLabel.BorderRadius = 5;
            this.CCT_SelectLabel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.CCT_SelectLabel.ImeMode = ImeMode.NoControl;
            this.CCT_SelectLabel.Location = new Point(10, 255);
            this.CCT_SelectLabel.Margin = new Padding(3, 0, 3, 16);
            this.CCT_SelectLabel.Name = "CCT_SelectLabel";
            this.CCT_SelectLabel.Padding = new Padding(10, 0, 10, 0);
            this.CCT_SelectLabel.Size = new Size(739, 39);
            this.CCT_SelectLabel.TabIndex = 1;
            this.CCT_SelectLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CCT_StartBtn
            // 
            this.CCT_StartBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.CCT_StartBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.CCT_StartBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.CCT_StartBtn.BorderColor = Color.DodgerBlue;
            this.CCT_StartBtn.BorderRadius = 10;
            this.CCT_StartBtn.BorderSize = 0;
            this.CCT_StartBtn.Cursor = Cursors.Hand;
            this.CCT_StartBtn.Dock = DockStyle.Bottom;
            this.CCT_StartBtn.FlatAppearance.BorderSize = 0;
            this.CCT_StartBtn.FlatStyle = FlatStyle.Flat;
            this.CCT_StartBtn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.CCT_StartBtn.ForeColor = Color.WhiteSmoke;
            this.CCT_StartBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.CCT_StartBtn.Location = new Point(10, 311);
            this.CCT_StartBtn.Margin = new Padding(1);
            this.CCT_StartBtn.Name = "CCT_StartBtn";
            this.CCT_StartBtn.Size = new Size(739, 36);
            this.CCT_StartBtn.TabIndex = 2;
            this.CCT_StartBtn.Text = "TEMİZLE";
            this.CCT_StartBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.CCT_StartBtn.TextColor = Color.WhiteSmoke;
            this.CCT_StartBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.CCT_StartBtn.UseVisualStyleBackColor = false;
            this.CCT_StartBtn.Click += new EventHandler(this.CCT_StartBtn_Click);
            // 
            // GlowCacheCleanupTool
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.WhiteSmoke;
            this.ClientSize = new Size(759, 357);
            this.Controls.Add(this.BG_Panel);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.GlowLogo;
            this.MaximizeBox = false;
            this.Name = "GlowCacheCleanupTool";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Cache Cleanup Tool";
            this.FormClosing += new FormClosingEventHandler(this.GlowCacheCleanupTool_FormClosing);
            this.Load += new EventHandler(this.GlowCacheCleanupTool_Load);
            this.BG_Panel.ResumeLayout(false);
            ((ISupportInitialize)(this.CCTTable)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel BG_Panel;
        private TSCustomButton CCT_StartBtn;
        private DataGridView CCTTable;
        internal TSCustomLabel CCT_SelectLabel;
    }
}
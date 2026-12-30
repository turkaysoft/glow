using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Glow.Properties;
namespace Glow.glow_tools
{
    partial class GlowDNSTestTool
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
            this.DNSTable = new DataGridView();
            this.BGPanel = new Panel();
            this.INTERNALPanel = new Panel();
            this.DNS_PerfectResultLabel = new TSCustomLabel();
            this.Btn_FLP = new FlowLayoutPanel();
            this.DNS_TestStartBtn = new TSCustomButton();
            this.DNS_TestExportBtn = new TSCustomButton();
            ((ISupportInitialize)(this.DNSTable)).BeginInit();
            this.BGPanel.SuspendLayout();
            this.INTERNALPanel.SuspendLayout();
            this.Btn_FLP.SuspendLayout();
            this.SuspendLayout();
            // 
            // DNSTable
            // 
            this.DNSTable.AllowUserToAddRows = false;
            this.DNSTable.AllowUserToDeleteRows = false;
            this.DNSTable.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.DNSTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.DNSTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.DNSTable.BackgroundColor = Color.White;
            this.DNSTable.BorderStyle = BorderStyle.None;
            this.DNSTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            this.DNSTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DNSTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DNSTable.Cursor = Cursors.Hand;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            this.DNSTable.DefaultCellStyle = dataGridViewCellStyle3;
            this.DNSTable.Dock = DockStyle.Fill;
            this.DNSTable.EnableHeadersVisualStyles = false;
            this.DNSTable.GridColor = Color.Gray;
            this.DNSTable.Location = new Point(0, 0);
            this.DNSTable.MultiSelect = false;
            this.DNSTable.Name = "DNSTable";
            this.DNSTable.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            this.DNSTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.DNSTable.RowHeadersVisible = false;
            this.DNSTable.ScrollBars = ScrollBars.Vertical;
            this.DNSTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.DNSTable.Size = new Size(988, 434);
            this.DNSTable.TabIndex = 0;
            this.DNSTable.CellDoubleClick += new DataGridViewCellEventHandler(this.DNSTable_CellDoubleClick);
            // 
            // BGPanel
            // 
            this.BGPanel.Controls.Add(this.DNSTable);
            this.BGPanel.Controls.Add(this.INTERNALPanel);
            this.BGPanel.Dock = DockStyle.Fill;
            this.BGPanel.Location = new Point(10, 10);
            this.BGPanel.Name = "BGPanel";
            this.BGPanel.Padding = new Padding(0, 0, 0, 10);
            this.BGPanel.Size = new Size(988, 499);
            this.BGPanel.TabIndex = 0;
            // 
            // INTERNALPanel
            // 
            this.INTERNALPanel.Controls.Add(this.DNS_PerfectResultLabel);
            this.INTERNALPanel.Dock = DockStyle.Bottom;
            this.INTERNALPanel.Location = new Point(0, 434);
            this.INTERNALPanel.Name = "INTERNALPanel";
            this.INTERNALPanel.Padding = new Padding(0, 5, 0, 10);
            this.INTERNALPanel.Size = new Size(988, 55);
            this.INTERNALPanel.TabIndex = 1;
            // 
            // DNS_PerfectResultLabel
            // 
            this.DNS_PerfectResultLabel.BackColor = Color.White;
            this.DNS_PerfectResultLabel.BorderRadius = 5;
            this.DNS_PerfectResultLabel.Dock = DockStyle.Fill;
            this.DNS_PerfectResultLabel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.DNS_PerfectResultLabel.ImeMode = ImeMode.NoControl;
            this.DNS_PerfectResultLabel.Location = new Point(0, 5);
            this.DNS_PerfectResultLabel.Margin = new Padding(3, 0, 3, 20);
            this.DNS_PerfectResultLabel.Name = "DNS_PerfectResultLabel";
            this.DNS_PerfectResultLabel.Padding = new Padding(10, 0, 10, 0);
            this.DNS_PerfectResultLabel.Size = new Size(988, 40);
            this.DNS_PerfectResultLabel.TabIndex = 0;
            this.DNS_PerfectResultLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Btn_FLP
            // 
            this.Btn_FLP.AutoSize = true;
            this.Btn_FLP.Controls.Add(this.DNS_TestStartBtn);
            this.Btn_FLP.Controls.Add(this.DNS_TestExportBtn);
            this.Btn_FLP.Dock = DockStyle.Bottom;
            this.Btn_FLP.Location = new Point(10, 509);
            this.Btn_FLP.Name = "Btn_FLP";
            this.Btn_FLP.Size = new Size(988, 82);
            this.Btn_FLP.TabIndex = 1;
            // 
            // DNS_TestStartBtn
            // 
            this.DNS_TestStartBtn.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.DNS_TestStartBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DNS_TestStartBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DNS_TestStartBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.DNS_TestStartBtn.BorderColor = Color.DodgerBlue;
            this.DNS_TestStartBtn.BorderRadius = 10;
            this.DNS_TestStartBtn.BorderSize = 0;
            this.DNS_TestStartBtn.Cursor = Cursors.Hand;
            this.DNS_TestStartBtn.FlatAppearance.BorderSize = 0;
            this.DNS_TestStartBtn.FlatStyle = FlatStyle.Flat;
            this.DNS_TestStartBtn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.DNS_TestStartBtn.ForeColor = Color.WhiteSmoke;
            this.DNS_TestStartBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.DNS_TestStartBtn.Location = new Point(0, 0);
            this.DNS_TestStartBtn.Margin = new Padding(0, 0, 0, 10);
            this.DNS_TestStartBtn.Name = "DNS_TestStartBtn";
            this.DNS_TestStartBtn.Size = new Size(988, 36);
            this.DNS_TestStartBtn.TabIndex = 0;
            this.DNS_TestStartBtn.Text = "Başlat";
            this.DNS_TestStartBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.DNS_TestStartBtn.TextColor = Color.WhiteSmoke;
            this.DNS_TestStartBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.DNS_TestStartBtn.UseVisualStyleBackColor = false;
            this.DNS_TestStartBtn.Click += new EventHandler(this.DNS_TestStartBtn_Click);
            // 
            // DNS_TestExportBtn
            // 
            this.DNS_TestExportBtn.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.DNS_TestExportBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DNS_TestExportBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.DNS_TestExportBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.DNS_TestExportBtn.BorderColor = Color.DodgerBlue;
            this.DNS_TestExportBtn.BorderRadius = 10;
            this.DNS_TestExportBtn.BorderSize = 0;
            this.DNS_TestExportBtn.Cursor = Cursors.Hand;
            this.DNS_TestExportBtn.Enabled = false;
            this.DNS_TestExportBtn.FlatAppearance.BorderSize = 0;
            this.DNS_TestExportBtn.FlatStyle = FlatStyle.Flat;
            this.DNS_TestExportBtn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.DNS_TestExportBtn.ForeColor = Color.WhiteSmoke;
            this.DNS_TestExportBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.DNS_TestExportBtn.Location = new Point(0, 46);
            this.DNS_TestExportBtn.Margin = new Padding(0);
            this.DNS_TestExportBtn.Name = "DNS_TestExportBtn";
            this.DNS_TestExportBtn.Size = new Size(988, 36);
            this.DNS_TestExportBtn.TabIndex = 1;
            this.DNS_TestExportBtn.Text = "Dışa Aktar";
            this.DNS_TestExportBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.DNS_TestExportBtn.TextColor = Color.WhiteSmoke;
            this.DNS_TestExportBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.DNS_TestExportBtn.UseVisualStyleBackColor = false;
            this.DNS_TestExportBtn.Click += new EventHandler(this.DNS_TestExportBtn_Click);
            // 
            // GlowDNSTestTool
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1008, 601);
            this.Controls.Add(this.BGPanel);
            this.Controls.Add(this.Btn_FLP);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.GlowLogo;
            this.MaximizeBox = false;
            this.Name = "GlowDNSTestTool";
            this.Padding = new Padding(10);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "GlowDNSTestTool";
            this.Load += new EventHandler(this.GlowDNSTestTool_Load);
            ((ISupportInitialize)(this.DNSTable)).EndInit();
            this.BGPanel.ResumeLayout(false);
            this.INTERNALPanel.ResumeLayout(false);
            this.Btn_FLP.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private TSCustomButton DNS_TestStartBtn;
        private TSCustomButton DNS_TestExportBtn;
        private DataGridView DNSTable;
        private Panel BGPanel;
        private FlowLayoutPanel Btn_FLP;
        private Panel INTERNALPanel;
        internal TSCustomLabel DNS_PerfectResultLabel;
    }
}
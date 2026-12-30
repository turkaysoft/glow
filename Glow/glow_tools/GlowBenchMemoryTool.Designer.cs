using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Glow.Properties;
namespace Glow.glow_tools
{
    partial class GlowBenchMemoryTool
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
            ComponentResourceManager resources = new ComponentResourceManager(typeof(GlowBenchMemoryTool));
            this.Bench_TLP = new DataGridView();
            this.Bench_MStart = new TSCustomButton();
            this.Bench_MStop = new TSCustomButton();
            this.panel1 = new Panel();
            this.panel2 = new Panel();
            ((ISupportInitialize)(this.Bench_TLP)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // Bench_TLP
            // 
            this.Bench_TLP.AllowUserToAddRows = false;
            this.Bench_TLP.AllowUserToDeleteRows = false;
            this.Bench_TLP.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.Bench_TLP.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.Bench_TLP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Bench_TLP.BackgroundColor = Color.White;
            this.Bench_TLP.BorderStyle = BorderStyle.None;
            this.Bench_TLP.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            this.Bench_TLP.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.Bench_TLP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Bench_TLP.Cursor = Cursors.Default;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            this.Bench_TLP.DefaultCellStyle = dataGridViewCellStyle3;
            this.Bench_TLP.Dock = DockStyle.Fill;
            this.Bench_TLP.EnableHeadersVisualStyles = false;
            this.Bench_TLP.GridColor = Color.Gray;
            this.Bench_TLP.Location = new Point(10, 10);
            this.Bench_TLP.MultiSelect = false;
            this.Bench_TLP.Name = "Bench_TLP";
            this.Bench_TLP.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            this.Bench_TLP.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.Bench_TLP.RowHeadersVisible = false;
            this.Bench_TLP.ScrollBars = ScrollBars.Vertical;
            this.Bench_TLP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.Bench_TLP.Size = new Size(539, 187);
            this.Bench_TLP.TabIndex = 0;
            this.Bench_TLP.SelectionChanged += new EventHandler(this.Bench_TLP_SelectionChanged);
            // 
            // Bench_MStart
            // 
            this.Bench_MStart.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.Bench_MStart.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Bench_MStart.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Bench_MStart.BackgroundImageLayout = ImageLayout.Zoom;
            this.Bench_MStart.BorderColor = Color.DodgerBlue;
            this.Bench_MStart.BorderRadius = 10;
            this.Bench_MStart.BorderSize = 0;
            this.Bench_MStart.Cursor = Cursors.Hand;
            this.Bench_MStart.FlatAppearance.BorderSize = 0;
            this.Bench_MStart.FlatStyle = FlatStyle.Flat;
            this.Bench_MStart.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.Bench_MStart.ForeColor = Color.WhiteSmoke;
            this.Bench_MStart.ImageAlign = ContentAlignment.MiddleLeft;
            this.Bench_MStart.Location = new Point(10, 8);
            this.Bench_MStart.Margin = new Padding(0, 3, 3, 3);
            this.Bench_MStart.Name = "Bench_MStart";
            this.Bench_MStart.Size = new Size(265, 36);
            this.Bench_MStart.TabIndex = 0;
            this.Bench_MStart.Text = "BAŞLAT";
            this.Bench_MStart.TextAlign = ContentAlignment.MiddleLeft;
            this.Bench_MStart.TextColor = Color.WhiteSmoke;
            this.Bench_MStart.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.Bench_MStart.UseVisualStyleBackColor = false;
            this.Bench_MStart.Click += new EventHandler(this.Bench_MStart_Click);
            // 
            // Bench_MStop
            // 
            this.Bench_MStop.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.Bench_MStop.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Bench_MStop.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Bench_MStop.BackgroundImageLayout = ImageLayout.Zoom;
            this.Bench_MStop.BorderColor = Color.DodgerBlue;
            this.Bench_MStop.BorderRadius = 10;
            this.Bench_MStop.BorderSize = 0;
            this.Bench_MStop.Cursor = Cursors.Hand;
            this.Bench_MStop.Enabled = false;
            this.Bench_MStop.FlatAppearance.BorderSize = 0;
            this.Bench_MStop.FlatStyle = FlatStyle.Flat;
            this.Bench_MStop.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.Bench_MStop.ForeColor = Color.WhiteSmoke;
            this.Bench_MStop.ImageAlign = ContentAlignment.MiddleLeft;
            this.Bench_MStop.Location = new Point(284, 8);
            this.Bench_MStop.Margin = new Padding(3, 3, 0, 3);
            this.Bench_MStop.Name = "Bench_MStop";
            this.Bench_MStop.Size = new Size(265, 36);
            this.Bench_MStop.TabIndex = 1;
            this.Bench_MStop.Text = "DURDUR";
            this.Bench_MStop.TextAlign = ContentAlignment.MiddleLeft;
            this.Bench_MStop.TextColor = Color.WhiteSmoke;
            this.Bench_MStop.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.Bench_MStop.UseVisualStyleBackColor = false;
            this.Bench_MStop.Click += new EventHandler(this.Bench_MStop_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.Bench_MStop);
            this.panel1.Controls.Add(this.Bench_MStart);
            this.panel1.Dock = DockStyle.Bottom;
            this.panel1.Location = new Point(0, 207);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new Padding(10, 5, 10, 5);
            this.panel1.Size = new Size(559, 52);
            this.panel1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.Bench_TLP);
            this.panel2.Dock = DockStyle.Fill;
            this.panel2.Location = new Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new Padding(10);
            this.panel2.Size = new Size(559, 207);
            this.panel2.TabIndex = 0;
            // 
            // GlowBenchMemory
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(559, 261);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.GlowLogo;
            this.MaximizeBox = false;
            this.Name = "GlowBenchMemory";
            this.Padding = new Padding(0, 0, 0, 2);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "GlowBenchMemory";
            this.FormClosing += new FormClosingEventHandler(this.GlowBenchMemory_FormClosing);
            this.Load += new EventHandler(this.GlowBenchMemoryTool_Load);
            ((ISupportInitialize)(this.Bench_TLP)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DataGridView Bench_TLP;
        private TSCustomButton Bench_MStart;
        private TSCustomButton Bench_MStop;
        private Panel panel1;
        private Panel panel2;
    }
}
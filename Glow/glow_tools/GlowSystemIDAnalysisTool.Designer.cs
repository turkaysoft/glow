using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Glow.Properties;
namespace Glow.glow_tools
{
    partial class GlowSystemIDAnalysisTool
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
            this.Label_Info = new TSCustomLabel();
            this.DGV_MainTable = new DataGridView();
            this.Btn_Compare = new TSCustomButton();
            this.Btn_Save = new TSCustomButton();
            ((ISupportInitialize)(this.DGV_MainTable)).BeginInit();
            this.SuspendLayout();
            // 
            // Label_Info
            // 
            this.Label_Info.BackColor = Color.White;
            this.Label_Info.BorderRadius = 5;
            this.Label_Info.Dock = DockStyle.Top;
            this.Label_Info.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.Label_Info.ImeMode = ImeMode.NoControl;
            this.Label_Info.Location = new Point(10, 10);
            this.Label_Info.Margin = new Padding(3, 3, 3, 5);
            this.Label_Info.Name = "Label_Info";
            this.Label_Info.Padding = new Padding(10);
            this.Label_Info.Size = new Size(864, 140);
            this.Label_Info.TabIndex = 0;
            this.Label_Info.Text = "N/A Text";
            this.Label_Info.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DGV_MainTable
            // 
            this.DGV_MainTable.AllowUserToAddRows = false;
            this.DGV_MainTable.AllowUserToDeleteRows = false;
            this.DGV_MainTable.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.DGV_MainTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.DGV_MainTable.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.DGV_MainTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.DGV_MainTable.BackgroundColor = Color.White;
            this.DGV_MainTable.BorderStyle = BorderStyle.None;
            this.DGV_MainTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            this.DGV_MainTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DGV_MainTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_MainTable.Cursor = Cursors.Default;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            this.DGV_MainTable.DefaultCellStyle = dataGridViewCellStyle3;
            this.DGV_MainTable.EnableHeadersVisualStyles = false;
            this.DGV_MainTable.GridColor = Color.Gray;
            this.DGV_MainTable.Location = new Point(10, 158);
            this.DGV_MainTable.Margin = new Padding(3, 3, 3, 5);
            this.DGV_MainTable.MultiSelect = false;
            this.DGV_MainTable.Name = "DGV_MainTable";
            this.DGV_MainTable.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            this.DGV_MainTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.DGV_MainTable.RowHeadersVisible = false;
            this.DGV_MainTable.ScrollBars = ScrollBars.Vertical;
            this.DGV_MainTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.DGV_MainTable.Size = new Size(864, 250);
            this.DGV_MainTable.TabIndex = 1;
            this.DGV_MainTable.SelectionChanged += new EventHandler(this.DGV_MainTable_SelectionChanged);
            // 
            // Btn_Compare
            // 
            this.Btn_Compare.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.Btn_Compare.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Btn_Compare.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Btn_Compare.BorderColor = Color.DodgerBlue;
            this.Btn_Compare.BorderRadius = 10;
            this.Btn_Compare.BorderSize = 0;
            this.Btn_Compare.Cursor = Cursors.Hand;
            this.Btn_Compare.Enabled = false;
            this.Btn_Compare.FlatAppearance.BorderSize = 0;
            this.Btn_Compare.FlatStyle = FlatStyle.Flat;
            this.Btn_Compare.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.Btn_Compare.ForeColor = Color.White;
            this.Btn_Compare.ImageAlign = ContentAlignment.MiddleLeft;
            this.Btn_Compare.Location = new Point(10, 462);
            this.Btn_Compare.Margin = new Padding(3, 5, 3, 3);
            this.Btn_Compare.Name = "Btn_Compare";
            this.Btn_Compare.Padding = new Padding(10, 0, 10, 0);
            this.Btn_Compare.Size = new Size(864, 36);
            this.Btn_Compare.TabIndex = 3;
            this.Btn_Compare.Text = "Karşılaştır";
            this.Btn_Compare.TextAlign = ContentAlignment.MiddleLeft;
            this.Btn_Compare.TextColor = Color.White;
            this.Btn_Compare.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.Btn_Compare.UseVisualStyleBackColor = false;
            this.Btn_Compare.Click += new EventHandler(this.Btn_Compare_Click);
            // 
            // Btn_Save
            // 
            this.Btn_Save.Anchor = ((AnchorStyles)(((AnchorStyles.Bottom | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.Btn_Save.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Btn_Save.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.Btn_Save.BorderColor = Color.DodgerBlue;
            this.Btn_Save.BorderRadius = 10;
            this.Btn_Save.BorderSize = 0;
            this.Btn_Save.Cursor = Cursors.Hand;
            this.Btn_Save.FlatAppearance.BorderSize = 0;
            this.Btn_Save.FlatStyle = FlatStyle.Flat;
            this.Btn_Save.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.Btn_Save.ForeColor = Color.White;
            this.Btn_Save.ImageAlign = ContentAlignment.MiddleLeft;
            this.Btn_Save.Location = new Point(10, 418);
            this.Btn_Save.Margin = new Padding(3, 5, 3, 3);
            this.Btn_Save.Name = "Btn_Save";
            this.Btn_Save.Padding = new Padding(10, 0, 10, 0);
            this.Btn_Save.Size = new Size(864, 36);
            this.Btn_Save.TabIndex = 2;
            this.Btn_Save.Text = "Rapor Oluştur";
            this.Btn_Save.TextAlign = ContentAlignment.MiddleLeft;
            this.Btn_Save.TextColor = Color.White;
            this.Btn_Save.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.Btn_Save.UseVisualStyleBackColor = false;
            this.Btn_Save.Click += new EventHandler(this.Btn_Save_Click);
            // 
            // GlowSystemIDAnalysisTool
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(884, 511);
            this.Controls.Add(this.Btn_Compare);
            this.Controls.Add(this.DGV_MainTable);
            this.Controls.Add(this.Btn_Save);
            this.Controls.Add(this.Label_Info);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.GlowLogo;
            this.MaximizeBox = false;
            this.Name = "GlowSystemIDAnalysisTool";
            this.Padding = new Padding(10);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "GlowSystemIDGenerator";
            this.Load += new EventHandler(this.GlowSystemIDAnalysisTool_Load);
            ((ISupportInitialize)(this.DGV_MainTable)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private TSCustomButton Btn_Save;
        internal TSCustomLabel Label_Info;
        private DataGridView DGV_MainTable;
        private TSCustomButton Btn_Compare;
    }
}
using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Glow.Properties;
namespace Glow.glow_tools
{
    partial class GlowSFCandDISMAutoTool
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
            this.SADT_L1 = new Label();
            this.SADT_L2 = new Label();
            this.SADT_L4 = new Label();
            this.SADT_L3 = new Label();
            this.Back_Panel = new Panel();
            this.SAD_LastTimeFLP = new FlowLayoutPanel();
            this.SADT_StartBtn = new TSCustomButton();
            this.Back_Panel.SuspendLayout();
            this.SAD_LastTimeFLP.SuspendLayout();
            this.SuspendLayout();
            // 
            // SADT_L1
            // 
            this.SADT_L1.BackColor = Color.Transparent;
            this.SADT_L1.Dock = DockStyle.Top;
            this.SADT_L1.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            this.SADT_L1.ImeMode = ImeMode.NoControl;
            this.SADT_L1.Location = new Point(5, 5);
            this.SADT_L1.Margin = new Padding(3, 0, 3, 25);
            this.SADT_L1.Name = "SADT_L1";
            this.SADT_L1.Size = new Size(585, 32);
            this.SADT_L1.TabIndex = 0;
            this.SADT_L1.Text = "SFC and DISM Auto Tool";
            this.SADT_L1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SADT_L2
            // 
            this.SADT_L2.BackColor = Color.Transparent;
            this.SADT_L2.Dock = DockStyle.Fill;
            this.SADT_L2.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SADT_L2.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SADT_L2.ImeMode = ImeMode.NoControl;
            this.SADT_L2.Location = new Point(5, 37);
            this.SADT_L2.Margin = new Padding(3, 0, 3, 3);
            this.SADT_L2.Name = "SADT_L2";
            this.SADT_L2.Padding = new Padding(5);
            this.SADT_L2.Size = new Size(585, 151);
            this.SADT_L2.TabIndex = 1;
            this.SADT_L2.Text = "N/A";
            this.SADT_L2.TextAlign = ContentAlignment.TopCenter;
            // 
            // SADT_L4
            // 
            this.SADT_L4.AutoSize = true;
            this.SADT_L4.BackColor = Color.Transparent;
            this.SADT_L4.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SADT_L4.ForeColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SADT_L4.ImeMode = ImeMode.NoControl;
            this.SADT_L4.Location = new Point(178, 5);
            this.SADT_L4.Margin = new Padding(0, 5, 3, 20);
            this.SADT_L4.Name = "SADT_L4";
            this.SADT_L4.Size = new Size(37, 20);
            this.SADT_L4.TabIndex = 1;
            this.SADT_L4.Text = "N/A";
            this.SADT_L4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // SADT_L3
            // 
            this.SADT_L3.AutoSize = true;
            this.SADT_L3.BackColor = Color.Transparent;
            this.SADT_L3.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.SADT_L3.ImeMode = ImeMode.NoControl;
            this.SADT_L3.Location = new Point(0, 5);
            this.SADT_L3.Margin = new Padding(0, 5, 3, 20);
            this.SADT_L3.Name = "SADT_L3";
            this.SADT_L3.Size = new Size(175, 20);
            this.SADT_L3.TabIndex = 0;
            this.SADT_L3.Text = "SFC and DISM Auto Tool";
            this.SADT_L3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Back_Panel
            // 
            this.Back_Panel.Controls.Add(this.SADT_L2);
            this.Back_Panel.Controls.Add(this.SADT_L1);
            this.Back_Panel.Controls.Add(this.SAD_LastTimeFLP);
            this.Back_Panel.Controls.Add(this.SADT_StartBtn);
            this.Back_Panel.Dock = DockStyle.Fill;
            this.Back_Panel.Location = new Point(7, 5);
            this.Back_Panel.Name = "Back_Panel";
            this.Back_Panel.Padding = new Padding(5);
            this.Back_Panel.Size = new Size(595, 274);
            this.Back_Panel.TabIndex = 0;
            // 
            // SAD_LastTimeFLP
            // 
            this.SAD_LastTimeFLP.AutoSize = true;
            this.SAD_LastTimeFLP.Controls.Add(this.SADT_L3);
            this.SAD_LastTimeFLP.Controls.Add(this.SADT_L4);
            this.SAD_LastTimeFLP.Dock = DockStyle.Bottom;
            this.SAD_LastTimeFLP.Location = new Point(5, 188);
            this.SAD_LastTimeFLP.Name = "SAD_LastTimeFLP";
            this.SAD_LastTimeFLP.Size = new Size(585, 45);
            this.SAD_LastTimeFLP.TabIndex = 2;
            // 
            // SADT_StartBtn
            // 
            this.SADT_StartBtn.BackColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SADT_StartBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(95)))), ((int)(((byte)(146)))));
            this.SADT_StartBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.SADT_StartBtn.BorderColor = Color.DodgerBlue;
            this.SADT_StartBtn.BorderRadius = 10;
            this.SADT_StartBtn.BorderSize = 0;
            this.SADT_StartBtn.Cursor = Cursors.Hand;
            this.SADT_StartBtn.Dock = DockStyle.Bottom;
            this.SADT_StartBtn.FlatAppearance.BorderSize = 0;
            this.SADT_StartBtn.FlatStyle = FlatStyle.Flat;
            this.SADT_StartBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
            this.SADT_StartBtn.ForeColor = Color.WhiteSmoke;
            this.SADT_StartBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.SADT_StartBtn.Location = new Point(5, 233);
            this.SADT_StartBtn.Margin = new Padding(5);
            this.SADT_StartBtn.Name = "SADT_StartBtn";
            this.SADT_StartBtn.Size = new Size(585, 36);
            this.SADT_StartBtn.TabIndex = 3;
            this.SADT_StartBtn.Text = "Onarımı Başlat";
            this.SADT_StartBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.SADT_StartBtn.TextColor = Color.WhiteSmoke;
            this.SADT_StartBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.SADT_StartBtn.UseVisualStyleBackColor = false;
            this.SADT_StartBtn.Click += new EventHandler(this.SADT_StartBtn_Click);
            // 
            // GlowSFCandDISMAutoTool
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.WhiteSmoke;
            this.ClientSize = new Size(609, 286);
            this.Controls.Add(this.Back_Panel);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.GlowLogo;
            this.MaximizeBox = false;
            this.Name = "GlowSFCandDISMAutoTool";
            this.Padding = new Padding(7, 5, 7, 7);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "SFC and DISM Auto Tool";
            this.FormClosing += new FormClosingEventHandler(this.GlowSFCandDISMAutoTool_FormClosing);
            this.Load += new EventHandler(this.GlowSFCandDISMAutoTool_Load);
            this.Back_Panel.ResumeLayout(false);
            this.Back_Panel.PerformLayout();
            this.SAD_LastTimeFLP.ResumeLayout(false);
            this.SAD_LastTimeFLP.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal Label SADT_L1;
        internal Label SADT_L2;
        internal Label SADT_L4;
        internal Label SADT_L3;
        private TSCustomButton SADT_StartBtn;
        private Panel Back_Panel;
        private FlowLayoutPanel SAD_LastTimeFLP;
    }
}
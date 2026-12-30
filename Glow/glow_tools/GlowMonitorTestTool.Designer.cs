using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Glow.Properties;
namespace Glow.glow_tools
{
    partial class GlowMonitorTestTool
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
            ComponentResourceManager resources = new ComponentResourceManager(typeof(GlowMonitorTestTool));
            this.InfoLabel = new Label();
            this.SuspendLayout();
            // 
            // InfoLabel
            // 
            this.InfoLabel.AutoSize = true;
            this.InfoLabel.BackColor = Color.Transparent;
            this.InfoLabel.Cursor = Cursors.Hand;
            this.InfoLabel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.InfoLabel.Location = new Point(12, 12);
            this.InfoLabel.Margin = new Padding(3);
            this.InfoLabel.Name = "InfoLabel";
            this.InfoLabel.Padding = new Padding(5);
            this.InfoLabel.Size = new Size(206, 27);
            this.InfoLabel.TabIndex = 0;
            this.InfoLabel.Text = "Çıkmak için ESC tuşuna basınız.";
            this.InfoLabel.Click += new EventHandler(this.InfoLabel_Click);
            // 
            // GlowMonitorTestEngine
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(759, 411);
            this.Controls.Add(this.InfoLabel);
            this.DoubleBuffered = true;
            this.Icon = Resources.GlowLogo;
            this.MinimumSize = new Size(775, 450);
            this.Name = "GlowMonitorTestEngine";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "GlowMonitorTestEngine";
            this.FormClosing += new FormClosingEventHandler(this.GlowMonitorTestEngine_FormClosing);
            this.Load += new EventHandler(this.GlowMonitorTestTool_Load);
            this.KeyDown += new KeyEventHandler(this.GlowMonitorTestEngine_KeyDown);
            this.Resize += new EventHandler(this.GlowMonitorTestEngine_Resize);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label InfoLabel;
    }
}
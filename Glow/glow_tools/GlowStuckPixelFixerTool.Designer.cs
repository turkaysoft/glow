using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using Glow.Properties;
using System;
namespace Glow.glow_tools
{
    partial class GlowStuckPixelFixerTool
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
            this.components = new Container();
            ComponentResourceManager resources = new ComponentResourceManager(typeof(GlowStuckPixelFixerTool));
            this.MainToolTip = new ToolTip(this.components);
            this.SuspendLayout();
            // 
            // MainToolTip
            // 
            this.MainToolTip.OwnerDraw = true;
            this.MainToolTip.Draw += new DrawToolTipEventHandler(this.MainToolTip_Draw);
            // 
            // GlowStuckPixelFixerTool
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(434, 236);
            this.DoubleBuffered = true;
            this.Icon = Resources.GlowLogo;
            this.Name = "GlowStuckPixelFixerTool";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "GlowStuckPixelFixerTool";
            this.Load += new EventHandler(this.GlowStuckPixelFixerTool_Load);
            this.ResumeLayout(false);

        }

        #endregion

        public ToolTip MainToolTip;
    }
}
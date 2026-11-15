#nullable disable

namespace CoffeeOrderingApp.Views.POS
{
    partial class MainLayoutForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.topBar = new CoffeeOrderingApp.Views.POS.TopNavBar();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.SuspendLayout();

            // 
            // topBar
            // 
            this.topBar.BackColor = System.Drawing.Color.FromArgb(255, 250, 240);
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(0, 0);
            this.topBar.Name = "topBar";
            this.topBar.Size = new System.Drawing.Size(1280, 76);
            this.topBar.TabIndex = 0;
            this.topBar.TabStop = false;

            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 76);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(1280, 724);
            this.contentPanel.TabIndex = 1;

            // 
            // MainLayoutForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.topBar);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "MainLayoutForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ControlBox = false;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Text = "CoffeeOrderingApp";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.DoubleBuffered = true;
            this.ResumeLayout(false);
        }

        #endregion

        private CoffeeOrderingApp.Views.POS.TopNavBar topBar;
        private System.Windows.Forms.Panel contentPanel;
    }
}

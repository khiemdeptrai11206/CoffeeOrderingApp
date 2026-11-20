#nullable disable

using System.ComponentModel;

namespace CoffeeOrderingApp.Views.POS
{
    partial class MainLayoutForm
    {
        private IContainer components = null;
        
        private TopNavBar topBar;
        private Panel contentPanel;
        
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.topBar = new TopNavBar();
            this.contentPanel = new Panel();
            this.SuspendLayout();
            
            this.topBar.BackColor = Color.FromArgb(255, 252, 245);
            this.topBar.Dock = DockStyle.Top;
            this.topBar.Location = new Point(0, 0);
            this.topBar.Name = "topBar";
            this.topBar.Size = new Size(1280, 76);

           
            this.contentPanel.BackColor = Color.FromArgb(244, 235, 217);
            this.contentPanel.Dock = DockStyle.Fill;
            this.contentPanel.Location = new Point(0, 76);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new Size(1280, 724);

          
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.FromArgb(244, 235, 217);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.topBar);
            this.ControlBox = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;
            this.ResumeLayout(false);
        }
 
    }
}

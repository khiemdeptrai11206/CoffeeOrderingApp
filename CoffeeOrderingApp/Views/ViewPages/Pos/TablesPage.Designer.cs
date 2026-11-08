#nullable disable

namespace CoffeeOrderingApp.Views.POS
{
    partial class TablesPage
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
            this.floorCanvas = new CoffeeOrderingApp.Views.POS.FloorPlanCanvas();
            this.filterPanel = new System.Windows.Forms.Panel();
            this.legendBox = new CoffeeOrderingApp.Views.POS.LegendBox();
            this.floorTabs = new CoffeeOrderingApp.Views.POS.FloorTabStrip();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.btnMerge = new CoffeeOrderingApp.Views.POS.RetroButton();
            this.btnTransfer = new CoffeeOrderingApp.Views.POS.RetroButton();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.contentPanel.SuspendLayout();
            this.filterPanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();

            this.topBar.BackColor = System.Drawing.Color.FromArgb(255, 250, 240);
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(0, 0);
            this.topBar.Name = "topBar";
            this.topBar.Size = new System.Drawing.Size(1280, 76);
            this.topBar.TabIndex = 0;
            this.topBar.TabStop = false;
            this.topBar.UserInitials = "AN";
            this.topBar.UserName = "Anh Nam";
            this.topBar.UserRole = "Thu ngân";

            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.contentPanel.Controls.Add(this.floorCanvas);
            this.contentPanel.Controls.Add(this.filterPanel);
            this.contentPanel.Controls.Add(this.headerPanel);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 76);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(42, 24, 38, 28);
            this.contentPanel.Size = new System.Drawing.Size(1280, 724);
            this.contentPanel.TabIndex = 1;
            
            this.floorCanvas.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.floorCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.floorCanvas.Location = new System.Drawing.Point(42, 188);
            this.floorCanvas.MinimumSize = new System.Drawing.Size(480, 260);
            this.floorCanvas.Name = "floorCanvas";
            this.floorCanvas.Size = new System.Drawing.Size(1200, 508);
            this.floorCanvas.TabIndex = 2;
            this.floorCanvas.TabStop = false;

            this.filterPanel.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.filterPanel.Controls.Add(this.legendBox);
            this.filterPanel.Controls.Add(this.floorTabs);
            this.filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterPanel.Location = new System.Drawing.Point(42, 116);
            this.filterPanel.Name = "filterPanel";
            this.filterPanel.Size = new System.Drawing.Size(1200, 72);
            this.filterPanel.TabIndex = 1;

            this.legendBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.legendBox.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.legendBox.Location = new System.Drawing.Point(870, 0);
            this.legendBox.Name = "legendBox";
            this.legendBox.Size = new System.Drawing.Size(330, 50);
            this.legendBox.TabIndex = 1;
            this.legendBox.TabStop = false;

            this.floorTabs.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.floorTabs.Location = new System.Drawing.Point(0, 0);
            this.floorTabs.Name = "floorTabs";
            this.floorTabs.Size = new System.Drawing.Size(520, 50);
            this.floorTabs.TabIndex = 0;
            this.floorTabs.TabStop = false;

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.headerPanel.Controls.Add(this.btnMerge);
            this.headerPanel.Controls.Add(this.btnTransfer);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(42, 24);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1200, 92);
            this.headerPanel.TabIndex = 0;
   
            this.btnMerge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMerge.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.btnMerge.Icon = CoffeeOrderingApp.Views.POS.IconKind.Merge;
            this.btnMerge.Location = new System.Drawing.Point(1064, 2);
            this.btnMerge.Name = "btnMerge";
            this.btnMerge.Size = new System.Drawing.Size(136, 52);
            this.btnMerge.TabIndex = 3;
            this.btnMerge.Text = "Gộp bàn";

            this.btnTransfer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTransfer.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.btnTransfer.Icon = CoffeeOrderingApp.Views.POS.IconKind.Swap;
            this.btnTransfer.Location = new System.Drawing.Point(892, 2);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new System.Drawing.Size(160, 52);
            this.btnTransfer.TabIndex = 2;
            this.btnTransfer.Text = "Chuyển bàn";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(129, 118, 110);
            this.lblSubtitle.Location = new System.Drawing.Point(2, 56);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(244, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Chọn một chỗ ngồi thật ưng ý nha!";

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(27, 27, 27);
            this.lblTitle.Location = new System.Drawing.Point(0, 4);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(188, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Sơ đồ quán";

            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.topBar);
            this.MinimumSize = new System.Drawing.Size(1100, 680);
            this.Name = "TablesPage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CoffeeOrderingApp - Sơ đồ bàn";
            this.contentPanel.ResumeLayout(false);
            this.filterPanel.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CoffeeOrderingApp.Views.POS.TopNavBar topBar;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private CoffeeOrderingApp.Views.POS.RetroButton btnTransfer;
        private CoffeeOrderingApp.Views.POS.RetroButton btnMerge;
        private System.Windows.Forms.Panel filterPanel;
        private CoffeeOrderingApp.Views.POS.FloorTabStrip floorTabs;
        private CoffeeOrderingApp.Views.POS.LegendBox legendBox;
        private CoffeeOrderingApp.Views.POS.FloorPlanCanvas floorCanvas;
    }
}
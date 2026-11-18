#nullable disable

using CoffeeOrderingApp.Utils;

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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.contentPanel = new System.Windows.Forms.Panel();
            this.floorPanel = new CoffeeOrderingApp.Views.POS.FloorPanel();
            this.filterPanel = new System.Windows.Forms.Panel();
            this.legendBox = new System.Windows.Forms.Panel();
            this.lblFreeDot = new System.Windows.Forms.Label();
            this.lblFreeText = new System.Windows.Forms.Label();
            this.lblFreeCount = new System.Windows.Forms.Label();
            this.lblBusyDot = new System.Windows.Forms.Label();
            this.lblBusyText = new System.Windows.Forms.Label();
            this.lblBusyCount = new System.Windows.Forms.Label();
            this.floorTabs = new System.Windows.Forms.FlowLayoutPanel();
            this.btnFloor1 = new System.Windows.Forms.RadioButton();
            this.btnFloor2 = new System.Windows.Forms.RadioButton();
            this.btnFloor3 = new System.Windows.Forms.RadioButton();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.btnMerge = new System.Windows.Forms.Button();
            this.btnTransfer = new System.Windows.Forms.Button();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.contentPanel.SuspendLayout();
            this.filterPanel.SuspendLayout();
            this.legendBox.SuspendLayout();
            this.floorTabs.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();

            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.contentPanel.Controls.Add(this.floorPanel);
            this.contentPanel.Controls.Add(this.filterPanel);
            this.contentPanel.Controls.Add(this.headerPanel);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 0);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(42, 24, 38, 28);
            this.contentPanel.Size = new System.Drawing.Size(1280, 800);
            this.contentPanel.TabIndex = 0;

            // 
            // floorCanvas
            // 
            this.floorPanel.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.floorPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.floorPanel.Location = new System.Drawing.Point(42, 188);
            this.floorPanel.MinimumSize = new System.Drawing.Size(480, 260);
            this.floorPanel.Name = "floorPanel";
            this.floorPanel.Size = new System.Drawing.Size(1200, 584);
            this.floorPanel.TabIndex = 2;
            this.floorPanel.TabStop = false;

            // 
            // filterPanel
            // 
            this.filterPanel.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.filterPanel.Controls.Add(this.legendBox);
            this.filterPanel.Controls.Add(this.floorTabs);
            this.filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterPanel.Location = new System.Drawing.Point(42, 116);
            this.filterPanel.Name = "filterPanel";
            this.filterPanel.Size = new System.Drawing.Size(1200, 72);
            this.filterPanel.TabIndex = 1;

            // 
            // legendBox
            // 
            this.legendBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.legendBox.BackColor = System.Drawing.Color.FromArgb(255, 250, 240);
            this.legendBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.legendBox.Controls.Add(this.lblFreeDot);
            this.legendBox.Controls.Add(this.lblFreeText);
            this.legendBox.Controls.Add(this.lblFreeCount);
            this.legendBox.Controls.Add(this.lblBusyDot);
            this.legendBox.Controls.Add(this.lblBusyText);
            this.legendBox.Controls.Add(this.lblBusyCount);
            this.legendBox.Location = new System.Drawing.Point(870, 0);
            this.legendBox.Name = "legendBox";
            this.legendBox.Size = new System.Drawing.Size(330, 50);
            this.legendBox.TabIndex = 1;

            // 
            // lblFreeDot
            // 
            this.lblFreeDot.AutoSize = true;
            this.lblFreeDot.Font = AppTheme.Typography.Regular(10F);
            this.lblFreeDot.ForeColor = System.Drawing.Color.FromArgb(31, 111, 107);
            this.lblFreeDot.Location = new System.Drawing.Point(16, 15);
            this.lblFreeDot.Name = "lblFreeDot";
            this.lblFreeDot.Size = new System.Drawing.Size(15, 19);
            this.lblFreeDot.TabIndex = 0;
            this.lblFreeDot.Text = "●";

            // 
            // lblFreeText
            // 
            this.lblFreeText.AutoSize = true;
            this.lblFreeText.Font = AppTheme.Typography.Regular(10F);
            this.lblFreeText.ForeColor = System.Drawing.Color.FromArgb(129, 118, 110);
            this.lblFreeText.Location = new System.Drawing.Point(34, 16);
            this.lblFreeText.Name = "lblFreeText";
            this.lblFreeText.Size = new System.Drawing.Size(66, 19);
            this.lblFreeText.TabIndex = 1;
            this.lblFreeText.Text = "Bàn trống";

            // 
            // lblFreeCount
            // 
            this.lblFreeCount.AutoSize = true;
            this.lblFreeCount.Font = AppTheme.Typography.SemiBold(10.5F);
            this.lblFreeCount.ForeColor = System.Drawing.Color.FromArgb(27, 27, 27);
            this.lblFreeCount.Location = new System.Drawing.Point(116, 16);
            this.lblFreeCount.Name = "lblFreeCount";
            this.lblFreeCount.Size = new System.Drawing.Size(17, 19);
            this.lblFreeCount.TabIndex = 2;
            this.lblFreeCount.Text = "0";

            // 
            // lblBusyDot
            // 
            this.lblBusyDot.AutoSize = true;
            this.lblBusyDot.Font = AppTheme.Typography.Regular(10F);
            this.lblBusyDot.ForeColor = System.Drawing.Color.FromArgb(200, 69, 45);
            this.lblBusyDot.Location = new System.Drawing.Point(170, 15);
            this.lblBusyDot.Name = "lblBusyDot";
            this.lblBusyDot.Size = new System.Drawing.Size(15, 19);
            this.lblBusyDot.TabIndex = 3;
            this.lblBusyDot.Text = "●";

            // 
            // lblBusyText
            // 
            this.lblBusyText.AutoSize = true;
            this.lblBusyText.Font = AppTheme.Typography.Regular(10F);
            this.lblBusyText.ForeColor = System.Drawing.Color.FromArgb(129, 118, 110);
            this.lblBusyText.Location = new System.Drawing.Point(188, 16);
            this.lblBusyText.Name = "lblBusyText";
            this.lblBusyText.Size = new System.Drawing.Size(90, 19);
            this.lblBusyText.TabIndex = 4;
            this.lblBusyText.Text = "Đang phục vụ";

            // 
            // lblBusyCount
            // 
            this.lblBusyCount.AutoSize = true;
            this.lblBusyCount.Font = AppTheme.Typography.SemiBold(10.5F);
            this.lblBusyCount.ForeColor = System.Drawing.Color.FromArgb(27, 27, 27);
            this.lblBusyCount.Location = new System.Drawing.Point(292, 16);
            this.lblBusyCount.Name = "lblBusyCount";
            this.lblBusyCount.Size = new System.Drawing.Size(17, 19);
            this.lblBusyCount.TabIndex = 5;
            this.lblBusyCount.Text = "0";

            // 
            // floorTabs
            // 
            this.floorTabs.AutoSize = true;
            this.floorTabs.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.floorTabs.BackColor = System.Drawing.Color.FromArgb(232, 217, 190);
            this.floorTabs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.floorTabs.Controls.Add(this.btnFloor1);
            this.floorTabs.Controls.Add(this.btnFloor2);
            this.floorTabs.Controls.Add(this.btnFloor3);
            this.floorTabs.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.floorTabs.Location = new System.Drawing.Point(0, 0);
            this.floorTabs.Name = "floorTabs";
            this.floorTabs.Padding = new System.Windows.Forms.Padding(6);
            this.floorTabs.TabIndex = 0;
            this.floorTabs.WrapContents = false;

            // 
            // btnFloor1
            // 
            this.btnFloor1.Appearance = System.Windows.Forms.Appearance.Button;
            this.btnFloor1.BackColor = System.Drawing.Color.FromArgb(232, 217, 190);
            this.btnFloor1.Checked = true;
            this.btnFloor1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFloor1.FlatAppearance.BorderSize = 0;
            this.btnFloor1.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(31, 111, 107);
            this.btnFloor1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(232, 217, 190);
            this.btnFloor1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 217, 190);
            this.btnFloor1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFloor1.Font = AppTheme.Typography.Regular(10F);
            this.btnFloor1.ForeColor = System.Drawing.Color.White;
            this.btnFloor1.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnFloor1.Name = "btnFloor1";
            this.btnFloor1.Size = new System.Drawing.Size(160, 38);
            this.btnFloor1.TabIndex = 0;
            this.btnFloor1.Text = "Tầng 1 · 12 bàn";
            this.btnFloor1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnFloor1.UseVisualStyleBackColor = false;

            // 
            // btnFloor2
            // 
            this.btnFloor2.Appearance = System.Windows.Forms.Appearance.Button;
            this.btnFloor2.BackColor = System.Drawing.Color.FromArgb(232, 217, 190);
            this.btnFloor2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFloor2.FlatAppearance.BorderSize = 0;
            this.btnFloor2.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(31, 111, 107);
            this.btnFloor2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(232, 217, 190);
            this.btnFloor2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 217, 190);
            this.btnFloor2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFloor2.Font = AppTheme.Typography.Regular(10F);
            this.btnFloor2.ForeColor = System.Drawing.Color.FromArgb(27, 27, 27);
            this.btnFloor2.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnFloor2.Name = "btnFloor2";
            this.btnFloor2.Size = new System.Drawing.Size(160, 38);
            this.btnFloor2.TabIndex = 1;
            this.btnFloor2.Text = "Tầng 2 · 8 bàn";
            this.btnFloor2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnFloor2.UseVisualStyleBackColor = false;

            // 
            // btnFloor3
            // 
            this.btnFloor3.Appearance = System.Windows.Forms.Appearance.Button;
            this.btnFloor3.BackColor = System.Drawing.Color.FromArgb(232, 217, 190);
            this.btnFloor3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFloor3.FlatAppearance.BorderSize = 0;
            this.btnFloor3.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(31, 111, 107);
            this.btnFloor3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(232, 217, 190);
            this.btnFloor3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 217, 190);
            this.btnFloor3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFloor3.Font = AppTheme.Typography.Regular(10F);
            this.btnFloor3.ForeColor = System.Drawing.Color.FromArgb(27, 27, 27);
            this.btnFloor3.Margin = new System.Windows.Forms.Padding(0);
            this.btnFloor3.Name = "btnFloor3";
            this.btnFloor3.Size = new System.Drawing.Size(160, 38);
            this.btnFloor3.TabIndex = 2;
            this.btnFloor3.Text = "Sân thượng · 6 bàn";
            this.btnFloor3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnFloor3.UseVisualStyleBackColor = false;

            // 
            // headerPanel
            // 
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

            // 
            // btnMerge
            // 
            this.btnMerge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMerge.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.btnMerge.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMerge.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(27, 27, 27);
            this.btnMerge.FlatAppearance.BorderSize = 2;
            this.btnMerge.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.btnMerge.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.btnMerge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMerge.Font = AppTheme.Typography.SemiBold(10.5F);
            this.btnMerge.ForeColor = System.Drawing.Color.FromArgb(27, 27, 27);
            this.btnMerge.Location = new System.Drawing.Point(1064, 2);
            this.btnMerge.Name = "btnMerge";
            this.btnMerge.Size = new System.Drawing.Size(136, 52);
            this.btnMerge.TabIndex = 3;
            this.btnMerge.Text = "Gộp bàn";
            this.btnMerge.UseVisualStyleBackColor = false;

            // 
            // btnTransfer
            // 
            this.btnTransfer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTransfer.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.btnTransfer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTransfer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(27, 27, 27);
            this.btnTransfer.FlatAppearance.BorderSize = 2;
            this.btnTransfer.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.btnTransfer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.btnTransfer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransfer.Font = AppTheme.Typography.SemiBold(10.5F);
            this.btnTransfer.ForeColor = System.Drawing.Color.FromArgb(27, 27, 27);
            this.btnTransfer.Location = new System.Drawing.Point(892, 2);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new System.Drawing.Size(160, 52);
            this.btnTransfer.TabIndex = 2;
            this.btnTransfer.Text = "Chuyển bàn";
            this.btnTransfer.UseVisualStyleBackColor = false;

            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(129, 118, 110);
            this.lblSubtitle.Location = new System.Drawing.Point(2, 56);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(244, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Chọn một chỗ ngồi thật ưng ý nha!";

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(27, 27, 27);
            this.lblTitle.Location = new System.Drawing.Point(0, 4);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(188, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Sơ đồ quán";

            // 
            // TablesPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.Controls.Add(this.contentPanel);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Name = "TablesPage";
            this.Size = new System.Drawing.Size(1280, 800);
            this.contentPanel.ResumeLayout(false);
            this.filterPanel.ResumeLayout(false);
            this.legendBox.ResumeLayout(false);
            this.legendBox.PerformLayout();
            this.floorTabs.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnTransfer;
        private System.Windows.Forms.Button btnMerge;
        private System.Windows.Forms.Panel filterPanel;
        private System.Windows.Forms.FlowLayoutPanel floorTabs;
        private System.Windows.Forms.RadioButton btnFloor1;
        private System.Windows.Forms.RadioButton btnFloor2;
        private System.Windows.Forms.RadioButton btnFloor3;
        private System.Windows.Forms.Panel legendBox;
        private System.Windows.Forms.Label lblFreeDot;
        private System.Windows.Forms.Label lblFreeText;
        private System.Windows.Forms.Label lblFreeCount;
        private System.Windows.Forms.Label lblBusyDot;
        private System.Windows.Forms.Label lblBusyText;
        private System.Windows.Forms.Label lblBusyCount;
        private CoffeeOrderingApp.Views.POS.FloorPanel floorPanel;
    }
}

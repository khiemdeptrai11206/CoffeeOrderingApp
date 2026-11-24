#nullable enable
using System.ComponentModel;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

partial class SalesInvoiceDetailForm
{
    private IContainer? components;
    private TextBox detailText = null!;
    private Button closeButton = null!;
    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        detailText = new TextBox();
        closeButton = new Button();
        SuspendLayout();
        detailText.Name = "detailText";
        detailText.Dock = DockStyle.Fill;
        detailText.Multiline = true;
        detailText.ReadOnly = true;
        detailText.ScrollBars = ScrollBars.Vertical;
        detailText.BackColor = Color.White;
        detailText.BorderStyle = BorderStyle.None;
        detailText.Font = AppTheme.Typography.Regular(11F);
        closeButton.Text = "Đóng";
        closeButton.Dock = DockStyle.Bottom;
        closeButton.Height = 44;
        closeButton.DialogResult = DialogResult.Cancel;
        closeButton.FlatStyle = FlatStyle.Flat;
        closeButton.FlatAppearance.BorderSize = 0;
        closeButton.BackColor = AppTheme.Colors.TealPrimary;
        closeButton.ForeColor = Color.White;
        closeButton.UseVisualStyleBackColor = false;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(800, 600);
        MinimumSize = new Size(520, 400);
        Padding = new Padding(24);
        BackColor = Color.White;
        Font = AppTheme.Typography.Regular(10F);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Chi tiết hóa đơn";
        ShowInTaskbar = false;
        MinimizeBox = false;
        CancelButton = closeButton;
        Controls.Add(detailText);
        Controls.Add(closeButton);
        ResumeLayout(false);
        PerformLayout();
    }
}

using System;
using System.ComponentModel;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.POS;

// View mẫu được host trong MainLayoutForm, dùng chung TopNavBar của POS.
public partial class TransferTablePage : UserControl
{
    public event EventHandler? BackRequested;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string SelectedTable => destinationCodeLabel.Text;

    public TransferTablePage()
    {
        InitializeComponent();
        LoadSampleData();
    }

    private void LoadSampleData()
    {
        sourceCodeLabel.Text = "B01";
        sourceInfoLabel.Text = "2 khách · 3 món";
        destinationInfoLabel.Text = "Bàn trống · 4 chỗ";
        string[] codes = { "B03", "B05", "B06", "B08", "B09", "B10", "B12" };
        RadioButton[] choices = { tableB03, tableB05, tableB06, tableB08, tableB09, tableB10, tableB12 };
        for (int i = 0; i < choices.Length; i++)
        {
            choices[i].Tag = codes[i];
            choices[i].Text = codes[i] + Environment.NewLine + "4 chỗ";
        }
        tableB03.Checked = true;
    }

    private void TableChoice_CheckedChanged(object? sender, EventArgs e)
    {
        if (sender is not RadioButton choice || choice.Tag is not string code) return;
        choice.BackColor = choice.Checked ? AppTheme.Colors.TealLightBg : AppTheme.Colors.SurfacePaper;
        choice.ForeColor = choice.Checked ? AppTheme.Colors.TealPrimary : AppTheme.Colors.TextPrimary;
        choice.FlatAppearance.BorderColor = choice.Checked ? AppTheme.Colors.TealPrimary : AppTheme.Colors.Border;
        choice.Text = code + (choice.Checked ? "  ✓" : "") + Environment.NewLine + "4 chỗ";
        if (!choice.Checked) return;
        destinationCodeLabel.Text = code;
        confirmButton.Text = $"Xác nhận chuyển sang {code}";
    }

    private void BackButton_Click(object? sender, EventArgs e)
    {
        if (BackRequested != null)
            BackRequested.Invoke(this, EventArgs.Empty);
        else if (FindForm() is Form { Modal: true } dialog)
            dialog.Close();
    }

    private void ContentPanel_Layout(object? sender, LayoutEventArgs e)
    {
        // Tính vùng cuộn theo kích thước thực sau DPI scaling và khi các ô xuống hàng.
        var minimum = new System.Drawing.Size(
            pageLayout.MinimumSize.Width + contentPanel.Padding.Horizontal,
            pageLayout.Height + contentPanel.Padding.Vertical);
        if (contentPanel.AutoScrollMinSize != minimum)
            contentPanel.AutoScrollMinSize = minimum;
    }
}

using System.Globalization;

namespace CoffeeOrderingApp.Views.Admin.Controls;

public partial class AdminAccountBar : UserControl
{
    public event EventHandler? LogoutRequested;

    public AdminAccountBar()
    {
        InitializeComponent();
        DoubleBuffered = true;
    }

    public string ProfileName => accountName.Text;
    public string ProfileRole => roleBadge.Text;

    public void ShowUserProfile(string name, string role)
    {
        accountName.Text = name;
        roleBadge.Text = role;
        string[] words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        avatar.Text = words.Length == 0 ? "?" : (words.Length == 1
            ? words[0][..Math.Min(2, words[0].Length)]
            : $"{words[0][0]}{words[^1][0]}").ToUpper(CultureInfo.GetCultureInfo("vi-VN"));
    }

    private void LogoutButton_Click(object? sender, EventArgs e) => LogoutRequested?.Invoke(this, e);
}

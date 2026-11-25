using System.Globalization;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Views.Admin;

public partial class UserStatsPage : UserControl, IUserStatsView
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    private IReadOnlyList<UserStatsRowDto> _allUsers = Array.Empty<UserStatsRowDto>();
    private int _activeCount;
    private bool _activated, _loading, _viewClosed;

    public event EventHandler? LoadRequested;
    public event EventHandler? ExportRequested;
    public event EventHandler? ViewClosed;

    public UserStatsPage()
    {
        InitializeComponent();
        DoubleBuffered = true;

        refreshButton.Click += (_, _) =>
        {
            if (!_loading) LoadRequested?.Invoke(this, EventArgs.Empty);
        };
        exportButton.Click += (_, _) =>
        {
            if (!_loading) ExportRequested?.Invoke(this, EventArgs.Empty);
        };
        searchTextBox.TextChanged += (_, _) => ApplyClientFilters();
        roleComboBox.SelectedIndexChanged += (_, _) => ApplyClientFilters();
        statusComboBox.SelectedIndexChanged += (_, _) => ApplyClientFilters();
        usersGrid.CellFormatting += UsersGrid_CellFormatting;

        Disposed += NotifyViewClosed;
    }

    public void EnsureLoaded()
    {
        if (IsDisposed || DesignMode) return;
        if (!_activated)
        {
            _activated = true;
            LoadRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Reload()
    {
        if (IsDisposed || DesignMode || _loading) return;
        _activated = true;
        LoadRequested?.Invoke(this, EventArgs.Empty);
    }

    public string? SelectExportPath(string fileName)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Xuất thống kê người dùng",
            FileName = fileName,
            Filter = "Tệp CSV (*.csv)|*.csv",
            DefaultExt = "csv"
        };
        return dialog.ShowDialog(FindForm() ?? (IWin32Window)this) == DialogResult.OK ? dialog.FileName : null;
    }

    public void ShowLoading()
    {
        SetLoading(true);
        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Text = "Đang tải thống kê người dùng…";
    }

    public void ShowUserStats(UserStatsDto data)
    {
        _allUsers = data.Users;
        _activeCount = data.ActiveCount;

        totalUsersValue.Text = data.TotalUsers.ToString("N0", Vietnamese);
        customerValue.Text = data.CustomerCount.ToString("N0", Vietnamese);
        pointsValue.Text = $"{data.TotalPoints.ToString("N0", Vietnamese)} điểm";
        spentValue.Text = $"{data.TotalSpent.ToString("N0", Vietnamese)}đ";

        SetLoading(false);
        ApplyClientFilters();
    }

    public void ShowLoadError(string message)
    {
        _allUsers = Array.Empty<UserStatsRowDto>();
        usersGrid.Rows.Clear();
        SetLoading(false);
        subtitleLabel.ForeColor = AppTheme.Colors.RedAccent;
        subtitleLabel.Text = message;
    }

    public void ShowErrorMessage(string message) =>
        MessageBox.Show(FindForm() ?? (IWin32Window)this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public void ShowInfoMessage(string message) =>
        MessageBox.Show(FindForm() ?? (IWin32Window)this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void SetLoading(bool loading)
    {
        _loading = loading;
        refreshButton.Enabled = !loading;
        exportButton.Enabled = !loading;
    }

    private void ApplyClientFilters()
    {
        if (_loading) return;
        string keyword = searchTextBox.Text.Trim();
        int roleIndex = roleComboBox.SelectedIndex;
        int statusIndex = statusComboBox.SelectedIndex;

        var filtered = _allUsers.Where(u =>
        {
            bool matchRole = roleIndex switch
            {
                1 => u.Role == AppEnum.UserRole.Customer,
                2 => u.Role == AppEnum.UserRole.Admin,
                _ => true
            };
            if (!matchRole) return false;

            bool matchStatus = statusIndex switch
            {
                1 => u.Status == AppEnum.UserStatus.Active,
                2 => u.Status == AppEnum.UserStatus.Inactive,
                3 => u.Status == AppEnum.UserStatus.Banned,
                _ => true
            };
            if (!matchStatus) return false;

            if (keyword.Length == 0) return true;
            return u.Name.Contains(keyword, StringComparison.CurrentCultureIgnoreCase)
                || u.Phone.Contains(keyword, StringComparison.OrdinalIgnoreCase);
        }).ToList();

        usersGrid.Rows.Clear();
        foreach (var u in filtered)
        {
            int rowIdx = usersGrid.Rows.Add(
                u.Name,
                u.Phone,
                u.RoleText,
                u.CreatedAt.ToString("dd/MM/yyyy"),
                u.Points,
                u.PaidOrderCount,
                u.TotalSpent,
                u.StatusText);
            usersGrid.Rows[rowIdx].Tag = u;
        }
        usersGrid.ClearSelection();

        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Text = $"Hiển thị {filtered.Count}/{_allUsers.Count} tài khoản · {_activeCount} tài khoản đang hoạt động";
    }

    private void UsersGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= usersGrid.Rows.Count) return;
        if (usersGrid.Rows[e.RowIndex].Tag is not UserStatsRowDto u) return;

        if (e.ColumnIndex == statusColumn.Index)
        {
            e.CellStyle.ForeColor = u.Status switch
            {
                AppEnum.UserStatus.Active => AppTheme.Colors.Success,
                AppEnum.UserStatus.Banned => AppTheme.Colors.RedAccent,
                _ => Color.FromArgb(180, 110, 20)
            };
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            e.CellStyle.Font = AppTheme.Typography.SemiBoldFace(9.5F);
        }
        else if (e.ColumnIndex == roleColumn.Index && u.Role == AppEnum.UserRole.Admin)
        {
            e.CellStyle.ForeColor = AppTheme.Colors.TealPrimary;
            e.CellStyle.SelectionForeColor = AppTheme.Colors.TealPrimary;
            e.CellStyle.Font = AppTheme.Typography.SemiBoldFace(9.5F);
        }
    }

    private void NotifyViewClosed(object? sender, EventArgs e)
    {
        if (_viewClosed) return;
        _viewClosed = true;
        ViewClosed?.Invoke(this, EventArgs.Empty);
    }
}

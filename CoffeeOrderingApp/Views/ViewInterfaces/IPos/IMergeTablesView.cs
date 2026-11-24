using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Views.ViewInterfaces;

public interface IMergeTablesView
{
    IReadOnlyList<int> SelectedTableIds { get; }
    int GuestCount { get; }
    string? Note { get; }
    event EventHandler? LoadRequested;
    event EventHandler? RefreshRequested;
    event EventHandler? SelectionChanged;
    event EventHandler? MergeRequested;
    event EventHandler? ViewClosed;
    void SetLoading(bool loading);
    void ShowTables(IReadOnlyList<MergeTableDto> tables, IReadOnlyList<int> selectedIds);
    void ShowPreview(MergePreviewDto preview);
    void ShowStatus(string message);
    void ShowLoadError(string message);
    void ShowMessage(string message, bool isError);
}

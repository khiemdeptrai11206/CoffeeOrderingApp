using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Views.ViewInterfaces;

public interface IMergeTablesView
{
    IReadOnlyList<int> SelectedTableIds { get; }
    event EventHandler? LoadRequested;
    event EventHandler? RefreshRequested;
    event EventHandler? SelectionChanged;
    event EventHandler? ViewClosed;
    void SetLoading(bool loading);
    void ShowTables(IReadOnlyList<MergeTableDto> tables, IReadOnlyList<int> selectedIds);
    void ShowPreview(MergePreviewDto preview);
    void ShowStatus(string message);
    void ShowLoadError(string message);
}

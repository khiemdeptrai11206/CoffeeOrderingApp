using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Views.ViewInterfaces;

public interface ITransferTableView
{
    int? SelectedSourceTableId { get; }
    int? SelectedDestinationTableId { get; }
    event EventHandler? LoadRequested;
    event EventHandler? RefreshRequested;
    event EventHandler? SelectionChanged;
    event EventHandler? ConfirmRequested;
    event EventHandler? ViewClosed;
    void SetLoading(bool loading);
    void ShowTables(
        IReadOnlyList<ServingTableDto> sourceTables,
        int? selectedSourceId,
        IReadOnlyList<FreeTableDto> destinationTables,
        int? selectedDestinationId);
    void ShowSummary(ServingTableDto? source, FreeTableDto? destination);
    void ShowStatus(string message);
    void ShowLoadError(string message);
    void ShowMessage(string message, bool isError);
}

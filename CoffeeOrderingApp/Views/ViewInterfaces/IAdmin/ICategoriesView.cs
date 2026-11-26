using CoffeeOrderingApp.Models.DTO;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface ICategoriesView
{
    event EventHandler? LoadRequested;
    event EventHandler? AddRequested;
    event EventHandler<AdminCategoryItemDto>? EditRequested;
    event EventHandler<AdminCategoryItemDto>? DeleteRequested;
    event EventHandler? ViewClosed;

    void ShowLoading();
    void ShowCategories(IReadOnlyList<AdminCategoryItemDto> categories);
    void ShowLoadError(string message);
    AdminCategorySaveRequestDto? ShowCategoryDialog(AdminCategoryItemDto? existing, int suggestedSortOrder);
    bool ConfirmDelete(AdminCategoryItemDto category);
    void ShowFeedbackMessage(string message, bool isError = false);
}

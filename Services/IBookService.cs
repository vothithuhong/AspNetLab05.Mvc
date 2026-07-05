using AspNetLab05.Mvc.ViewModels;

namespace AspNetLab05.Mvc.Services;

public interface IBookService
{
    Task<List<BookListItemViewModel>> GetActiveBooksAsync();
    Task<BookDetailViewModel?> GetDetailAsync(int id);
    Task CreateAsync(BookCreateViewModel model);
    Task<bool> SoftDeleteAsync(int id);
    Task<List<BookTrashItemViewModel>> GetTrashAsync();
    Task<bool> RestoreAsync(int id);
}
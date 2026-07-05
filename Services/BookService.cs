using AspNetLab05.Mvc.Data;
using AspNetLab05.Mvc.Models;
using AspNetLab05.Mvc.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AspNetLab05.Mvc.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _context;
    private readonly ILogger<BookService> _logger;

    public BookService(
        AppDbContext context,
        ILogger<BookService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<BookListItemViewModel>>
        GetActiveBooksAsync()
    {
        return await _context.Books
            .AsNoTracking()
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new BookListItemViewModel
            {
                Id = b.Id,
                Title = b.Title,
                Price = b.Price,
                StockQuantity = b.StockQuantity,
                CreatedAt = b.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<BookDetailViewModel?>
        GetDetailAsync(int id)
    {
        return await _context.Books
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new BookDetailViewModel
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Price = b.Price,
                StockQuantity = b.StockQuantity,
                Description = b.Description,
                CreatedAt = b.CreatedAt,
                UpdatedAt = b.UpdatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task CreateAsync(BookCreateViewModel model)
    {
        var book = new Book
        {
            Title = model.Title,
            Author = model.Author,
            Price = model.Price,
            StockQuantity = model.StockQuantity,
            Description = model.Description,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
            IsDeleted = false
        };

        _context.Books.Add(book);

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Book created. BookId={BookId}",
            book.Id);
    }

    public async Task<bool> SoftDeleteAsync(int id)
    {
        var book = await _context.Books
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
            return false;

        book.IsDeleted = true;
        book.DeletedAt = DateTime.Now;
        book.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<BookTrashItemViewModel>>
        GetTrashAsync()
    {
        return await _context.Books
            .IgnoreQueryFilters()
            .Where(b => b.IsDeleted)
            .AsNoTracking()
            .Select(b => new BookTrashItemViewModel
            {
                Id = b.Id,
                Title = b.Title,
                DeletedAt = b.DeletedAt
            })
            .ToListAsync();
    }

    public async Task<bool> RestoreAsync(int id)
    {
        var book = await _context.Books
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(
                b => b.Id == id && b.IsDeleted);

        if (book == null)
            return false;

        book.IsDeleted = false;
        book.DeletedAt = null;
        book.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();

        return true;
    }
}
using AspNetLab05.Mvc.Data;
using AspNetLab05.Mvc.Models;
using AspNetLab05.Mvc.Services;
using AspNetLab05.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetLab05.Mvc.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;
        private readonly AppDbContext _context;
        private readonly ILogger<BooksController> _logger;

        public BooksController(
            IBookService bookService,
            AppDbContext context,
            ILogger<BooksController> logger)
        {
            _bookService = bookService;
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _bookService.GetActiveBooksAsync();
            return View(books);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var book = await _bookService.GetDetailAsync(id);

            if (book == null)
            {
                _logger.LogWarning(
                    "Invalid access. BookId={BookId} not found.",
                    id);

                return NotFound();
            }

            return View(book);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    _logger.LogWarning(
                        "Create book validation error: {Error}",
                        error.ErrorMessage);
                }

                return View(model);
            }

            var exists = await _context.Books
                .IgnoreQueryFilters()
                .AnyAsync(b => b.Author == model.Author);

            if (exists)
            {
                ModelState.AddModelError(nameof(model.Author), "Author này đã tồn tại.");

                _logger.LogWarning(
                    "Create book failed. Author {Author} already exists.",
                    model.Author);

                return View(model);
            }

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
                "Book created. BookId={BookId}, Author={Author}",
                book.Id,
                book.Author);

            TempData["Success"] = "Đã thêm sách thành công.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var book = await _context.Books
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                _logger.LogWarning(
                    "Invalid access. BookId={BookId} not found.",
                    id);

                return NotFound();
            }

            var vm = new BookEditViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Price = book.Price,
                StockQuantity = book.StockQuantity,
                Description = book.Description,
                RowVersion = Convert.ToBase64String(book.RowVersion)
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BookEditViewModel model)
        {
            if (id != model.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                _logger.LogWarning(
                    "Invalid access. BookId={BookId} not found.",
                    id);

                return NotFound();
            }

            book.Title = model.Title;
            book.Author = model.Author;
            book.Price = model.Price;
            book.StockQuantity = model.StockQuantity;
            book.Description = model.Description;
            book.UpdatedAt = DateTime.Now;

            _context.Entry(book)
                .Property(b => b.RowVersion)
                .OriginalValue =
                Convert.FromBase64String(model.RowVersion);

            try
            {
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Book updated. BookId={BookId}",
                    id);

                TempData["Success"] = "Đã cập nhật sách.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                _logger.LogWarning(
                    "Concurrency error while editing BookId={BookId}",
                    id);

                ModelState.AddModelError(
                    string.Empty,
                    "Dữ liệu đã được người khác cập nhật. Vui lòng tải lại trang.");

                return View(model);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                _logger.LogWarning(
                    "Invalid access. BookId={BookId} not found.",
                    id);

                return NotFound();
            }

            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeletePost(int id)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                _logger.LogWarning(
                    "Invalid access. BookId={BookId} not found.",
                    id);

                return NotFound();
            }

            book.IsDeleted = true;
            book.DeletedAt = DateTime.Now;
            book.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogWarning(
                "Book soft deleted. BookId={BookId}",
                id);

            TempData["Success"] = "Đã xóa mềm sách.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Trash()
        {
            var deletedBooks = await _context.Books
                .IgnoreQueryFilters()
                .Where(b => b.IsDeleted)
                .AsNoTracking()
                .Select(b => new BookTrashItemViewModel
                {
                    Id = b.Id,
                    Title = b.Title,
                    DeletedAt = b.DeletedAt ?? DateTime.Now
                })
                .ToListAsync();

            return View(deletedBooks);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var book = await _context.Books
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(b => b.Id == id && b.IsDeleted);

            if (book == null)
            {
                _logger.LogWarning(
                    "Invalid access. BookId={BookId} not found.",
                    id);

                return NotFound();
            }

            book.IsDeleted = false;
            book.DeletedAt = null;
            book.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Book restored. BookId={BookId}",
                id);

            TempData["Success"] = "Đã khôi phục sách.";

            return RedirectToAction(nameof(Trash));
        }
    }
}
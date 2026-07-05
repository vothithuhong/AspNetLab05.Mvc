using AspNetLab05.Mvc.Data;
using AspNetLab05.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetLab05.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new DashboardViewModel
        {
            TotalBooks= await _context.Books
                .IgnoreQueryFilters()
                .CountAsync(),

            ActiveBooks= await _context.Books
                .CountAsync(),

            DeletedBooks= await _context.Books
                .IgnoreQueryFilters()
                .CountAsync(p => p.IsDeleted),

            TodayLogs = 0
        };

        return View(model);
    }
}
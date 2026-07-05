using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using AspNetLab05.Mvc.ViewModels;

namespace AspNetLab05.Mvc.Controllers;

public class HealthController : Controller
{
    private readonly HealthCheckService _healthCheckService;

    public HealthController(
        HealthCheckService healthCheckService)
    {
        _healthCheckService = healthCheckService;
    }

    public async Task<IActionResult> Index()
    {
        var report =
            await _healthCheckService.CheckHealthAsync();

        var items = new List<HealthItemViewModel>();

        foreach (var entry in report.Entries)
        {
            items.Add(new HealthItemViewModel
            {
                Check = entry.Key,
                Status = entry.Value.Status.ToString(),
                Description =
                    entry.Key == "self"
                        ? "Application is running."
                        : "Database connection is healthy."
            });
        }

        items.Add(new HealthItemViewModel
        {
            Check = "Overall Status",
            Status = report.Status.ToString(),
            Description = "All checks are healthy."
        });

        return View(items);
    }
}
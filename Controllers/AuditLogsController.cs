using AspNetLab05.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AspNetLab05.Mvc.Controllers;

public class AuditLogsController : Controller
{
    public IActionResult Index()
    {
        var logs = new List<AuditLogViewModel>();

        var logDir = Path.Combine(
            Directory.GetCurrentDirectory(),
            "logs");

        if (!Directory.Exists(logDir))
            return View(logs);

        var latestFile = Directory
            .GetFiles(logDir, "*.txt")
            .OrderByDescending(f => f)
            .FirstOrDefault();

        if (latestFile == null)
            return View(logs);

        List<string> lines;

        using (var fs = new FileStream(
            latestFile,
            FileMode.Open,
            FileAccess.Read,
            FileShare.ReadWrite))
        using (var sr = new StreamReader(fs))
        {
            var content = sr.ReadToEnd();

            lines = content
                .Split(Environment.NewLine,
                    StringSplitOptions.RemoveEmptyEntries)
                .ToList();
        }

        foreach (var line in lines)
        {
            var item = new AuditLogViewModel();

            if (line.Contains("[INF]"))
                item.Level = "Information";
            else if (line.Contains("[WRN]"))
                item.Level = "Warning";
            else if (line.Contains("[ERR]"))
                item.Level = "Error";

            item.Time = line.Length >= 19
                ? line.Substring(0, 19)
                : "";

            item.Message = line;

            logs.Add(item);
        }

        return View(logs);
    }
}
namespace AspNetLab05.Mvc.ViewModels;

public class DashboardViewModel
{
    public int TotalBooks { get; set; }
    public int ActiveBooks { get; set; }
    public int DeletedBooks { get; set; }
    public int TodayLogs { get; set; }
}
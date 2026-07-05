namespace AspNetLab05.Mvc.ViewModels;

public class BookListItemViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = "";

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public int Stock { get; set; }

    public string CategoryName { get; set; } = "";

    public DateTime CreatedAt { get; set; }
}
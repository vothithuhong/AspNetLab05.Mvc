using System.ComponentModel.DataAnnotations;
using Serilog;
namespace AspNetLab05.Mvc.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }   // thay Name
    public string Author { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string Description { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public byte[] RowVersion { get; set; }
}
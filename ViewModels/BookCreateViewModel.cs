using System.ComponentModel.DataAnnotations;

public class BookCreateViewModel
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[A-Z0-9\-]+$")]
    public string Author { get; set; } = string.Empty;

    [Range(0, 100000000)]
    public decimal Price { get; set; }

    [Range(0, 100000)]
    public int StockQuantity { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }
}
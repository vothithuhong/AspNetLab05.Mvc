namespace AspNetLab05.Mvc.ViewModels;

public class BookTrashItemViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTime? DeletedAt { get; set; }
}
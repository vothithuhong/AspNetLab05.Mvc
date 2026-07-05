namespace AspNetLab05.Mvc.Services
{
    public interface IOrderService
    {
        Task CreateOrderAsync(int bookId, int quantity);
    }
}
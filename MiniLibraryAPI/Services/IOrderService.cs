using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.Services;

public interface IOrderService
{
    Task<Order> AddOrder(Order order);
    Task<Order> UpdateOrder(Order order);
    Task<int> DeleteOrder(int id);
    Task<List<Order>> GetOrders();
    Task<Order> GetOrderById(int id);
}
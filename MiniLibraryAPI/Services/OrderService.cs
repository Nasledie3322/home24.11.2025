using Microsoft.EntityFrameworkCore;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.Services;

public class OrderService(ApplicationDbContext context) : IOrderService
{
    public async Task<Order> AddOrder(Order order)
    {
        context.Orders.Add(order);
        await context.SaveChangesAsync();
        return order;    }

    public async Task<Order> UpdateOrder(Order order)
    {
        context.Orders.Update(order);
        await context.SaveChangesAsync();
        return order;    }

    public async Task<int> DeleteOrder(int id)
    {
        var order = await context.Orders.FindAsync(id);
        context.Orders.Remove(order);
        var i =  await context.SaveChangesAsync();
        return i;
    }

    public async Task<List<Order>> GetOrders()
    {
        return await context.Orders.ToListAsync();
    }

    public async Task<Order> GetOrderById(int id)
    {
        return await context.Orders.FirstOrDefaultAsync(a => a.Id == id);
    }
}
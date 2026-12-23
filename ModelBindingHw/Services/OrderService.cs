using Microsoft.EntityFrameworkCore;
using ModelBindingHw.Models;
using ModelBindingHw.Repository;

namespace ModelBindingHw.Services;

public class OrderService
{
    private readonly AppDbContext _dbContext;

    public OrderService(AppDbContext context)
    {
        _dbContext = context;
    }

    public async Task<List<Order>> GetOrders()
    {
        return await _dbContext.Orders.ToListAsync();
    }

    public async Task<Order?> GetOrder(int id)
    {
        return await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<Order> CreateOrder(Order order)
    {
        await _dbContext.Orders.AddAsync(order);
        await _dbContext.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> UpdateOrder(Order order)
    {
        var foundedOrder = await GetOrder(order.Id);
        if (foundedOrder == null)
        {
            return null;
        }

        foundedOrder.Number = order.Number;
        foundedOrder.Total = order.Total;
        foundedOrder.CreatedAt = order.CreatedAt;
        await _dbContext.SaveChangesAsync();
        return foundedOrder;
    }

    public async Task<Order?> DeleteOrder(int id)
    {
        var foundOrder = await GetOrder(id);
        if (foundOrder == null)
        {
            return null;
        }

        _dbContext.Orders.Remove(foundOrder);
        await _dbContext.SaveChangesAsync();
        return foundOrder;
    }
}

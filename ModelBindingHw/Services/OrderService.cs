using Microsoft.EntityFrameworkCore;
using ModelBindingHw.DTO;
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
        var orders = await _dbContext.Orders.ToListAsync();
        return orders;
    }

    public async Task<Order?> GetOrder(int id)
    {
        var order = await _dbContext.Orders.FindAsync(id);
        if (order == null)
        {
            return null;
        }
        return order;
    }

    public async Task<List<Order>> SearchOrders(string number, decimal? minTotal)
    {
        var query = _dbContext.Orders.AsQueryable();

        query = query.Where(o => EF.Functions.ILike(o.Number, $"%{number}%"));

        if (minTotal.HasValue)
        {
            query = query.Where(o => o.Total >= minTotal.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<Order?> UpdateOrder(int id, OrderDTO order)
    {
        var existingOrder = await _dbContext.Orders.FindAsync(id);
        if (existingOrder == null)
        {
            return null;
        }

        existingOrder.Number = order.Number;
        existingOrder.Total = order.Total;
        existingOrder.CreatedAt = order.CreatedAt;
        await _dbContext.SaveChangesAsync();
        return existingOrder;
    }

    public async Task<bool> DeleteOrder(int id)
    {
        var order = await _dbContext.Orders.FindAsync(id);
        if (order == null)
        {
            return false;
        }

        _dbContext.Orders.Remove(order);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<Order> CreateOrder(OrderDTO order)
    {
        var createOrder = new Order
        {
            CreatedAt =  DateTime.UtcNow,
            Number = order.Number,
            Total = order.Total
        };
        var newOrder = await _dbContext.AddAsync(createOrder);
        await _dbContext.SaveChangesAsync();
        return newOrder.Entity;
    }

}
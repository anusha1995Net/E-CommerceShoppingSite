using ShoppingSite.Application.Interfaces;
using ShoppingSite.Domain.Entities;
using ShoppingSite.Infrastructure.Data;
using System.Threading.Tasks;

namespace ShoppingSite.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ShoppingSiteDbContext _context;

    public OrderRepository(ShoppingSiteDbContext context)
    {
        _context = context;
    }

    public async Task<Order> AddAsync(Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }
}

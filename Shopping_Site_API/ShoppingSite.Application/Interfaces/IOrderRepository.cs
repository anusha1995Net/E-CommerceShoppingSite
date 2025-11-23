using ShoppingSite.Domain.Entities;
using System.Threading.Tasks;

namespace ShoppingSite.Application.Interfaces;

public interface IOrderRepository
{
    Task<Order> AddAsync(Order order);
}

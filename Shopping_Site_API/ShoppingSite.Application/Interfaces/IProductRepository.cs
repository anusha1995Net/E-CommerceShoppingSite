using ShoppingSite.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShoppingSite.Application.Interfaces;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product> AddAsync(Product product);
}

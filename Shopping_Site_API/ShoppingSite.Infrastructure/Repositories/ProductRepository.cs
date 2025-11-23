using Microsoft.EntityFrameworkCore;
using ShoppingSite.Application.Interfaces;
using ShoppingSite.Domain.Entities;
using ShoppingSite.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShoppingSite.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ShoppingSiteDbContext _context;

    public ProductRepository(ShoppingSiteDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task<Product> AddAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }
}

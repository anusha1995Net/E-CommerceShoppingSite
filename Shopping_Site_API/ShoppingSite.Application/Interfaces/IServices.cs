using ShoppingSite.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShoppingSite.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllProductsAsync();
    Task<ProductDto?> GetProductByIdAsync(int id);
}

public interface IOrderService
{
    Task<OrderResultDto> CreateOrderAsync(CreateOrderDto createOrderDto);
}

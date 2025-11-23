using ShoppingSite.Application.DTOs;
using ShoppingSite.Application.Interfaces;
using ShoppingSite.Domain.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ShoppingSite.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderResultDto> CreateOrderAsync(CreateOrderDto createOrderDto)
    {
        var order = new Order
        {
            OrderDate = DateTime.UtcNow,
            Items = createOrderDto.Items.Select(i => new OrderItem
            {
                ProductId = i.Id,
                Quantity = i.Quantity,
                UnitPrice = i.Price
            }).ToList(),
            TotalAmount = createOrderDto.Items.Sum(i => i.Price * i.Quantity)
        };

        await _orderRepository.AddAsync(order);

        return new OrderResultDto
        {
            Success = true,
            Message = "Order placed successfully!",
            OrderId = order.Id
        };
    }
}

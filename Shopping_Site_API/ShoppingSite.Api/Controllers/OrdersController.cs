using Microsoft.AspNetCore.Mvc;
using ShoppingSite.Application.DTOs;
using ShoppingSite.Application.Interfaces;
using System.Threading.Tasks;

namespace ShoppingSite.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost("checkout")]
    public async Task<ActionResult<OrderResultDto>> Checkout([FromBody] CreateOrderDto createOrderDto)
    {
        var result = await _orderService.CreateOrderAsync(createOrderDto);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }
}

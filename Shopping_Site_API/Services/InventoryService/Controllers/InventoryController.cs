using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryService.Data;
using InventoryService.Models;

namespace InventoryService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly InventoryDbContext _context;
    private readonly ILogger<InventoryController> _logger;

    public InventoryController(InventoryDbContext context, ILogger<InventoryController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all products with inventory
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        var products = await _context.Products.ToListAsync();
        return Ok(products);
    }

    /// <summary>
    /// Get product by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound(new { message = $"Product {id} not found" });
        }

        return Ok(product);
    }

    /// <summary>
    /// Update product stock (admin endpoint)
    /// </summary>
    [HttpPut("{id}/stock")]
    public async Task<ActionResult> UpdateStock(int id, [FromBody] UpdateStockRequest request)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound(new { message = $"Product {id} not found" });
        }

        var previousStock = product.Stock;
        product.Stock = request.Stock;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated stock for Product {ProductId} ({ProductName}): {PreviousStock} -> {NewStock}",
            product.Id, product.Title, previousStock, product.Stock);

        return Ok(new { 
            productId = product.Id,
            productName = product.Title,
            previousStock = previousStock,
            newStock = product.Stock
        });
    }

    /// <summary>
    /// Check stock availability for multiple products
    /// </summary>
    [HttpPost("check-availability")]
    public async Task<ActionResult> CheckAvailability([FromBody] CheckAvailabilityRequest request)
    {
        var results = new List<StockAvailability>();

        foreach (var item in request.Items)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            
            if (product == null)
            {
                results.Add(new StockAvailability
                {
                    ProductId = item.ProductId,
                    IsAvailable = false,
                    RequestedQuantity = item.Quantity,
                    AvailableQuantity = 0,
                    Message = "Product not found"
                });
            }
            else
            {
                results.Add(new StockAvailability
                {
                    ProductId = item.ProductId,
                    ProductName = product.Title,
                    IsAvailable = product.Stock >= item.Quantity,
                    RequestedQuantity = item.Quantity,
                    AvailableQuantity = product.Stock,
                    Message = product.Stock >= item.Quantity 
                        ? "In stock" 
                        : $"Only {product.Stock} available"
                });
            }
        }

        return Ok(new { items = results });
    }
}

public class UpdateStockRequest
{
    public int Stock { get; set; }
}

public class CheckAvailabilityRequest
{
    public List<CheckAvailabilityItem> Items { get; set; } = new();
}

public class CheckAvailabilityItem
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class StockAvailability
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public int RequestedQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public string Message { get; set; } = string.Empty;
}

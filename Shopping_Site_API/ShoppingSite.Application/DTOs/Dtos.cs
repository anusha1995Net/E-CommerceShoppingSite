namespace ShoppingSite.Application.DTOs;

public class ProductDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public RatingDto Rating { get; set; } = new();
    public int Stock { get; set; }
}

public class RatingDto
{
    public double Rate { get; set; }
    public int Count { get; set; }
}

public class CreateOrderDto
{
    public List<CartItemDto> Items { get; set; } = new();
}

public class CartItemDto
{
    public int Id { get; set; } // Product Id
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

public class OrderResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int OrderId { get; set; }
}

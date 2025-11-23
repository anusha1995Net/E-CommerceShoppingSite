namespace ShoppingSite.Shared.Messages;

/// <summary>
/// Base class for all events
/// </summary>
public abstract class BaseEvent
{
    public Guid EventId { get; set; } = Guid.NewGuid();
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Event published when a new order is created
/// </summary>
public class OrderCreatedEvent : BaseEvent
{
    public int OrderId { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public DateTime OrderDate { get; set; }
}

/// <summary>
/// Event published when inventory is successfully updated
/// </summary>
public class InventoryUpdatedEvent : BaseEvent
{
    public int OrderId { get; set; }
    public List<InventoryUpdateDto> UpdatedItems { get; set; } = new();
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// Event published when a product is out of stock
/// </summary>
public class OutOfStockEvent : BaseEvent
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int RequestedQuantity { get; set; }
    public int AvailableQuantity { get; set; }
}

/// <summary>
/// DTO for order items
/// </summary>
public class OrderItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

/// <summary>
/// DTO for inventory updates
/// </summary>
public class InventoryUpdateDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int PreviousStock { get; set; }
    public int NewStock { get; set; }
    public int QuantityReduced { get; set; }
}

using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using InventoryService.Data;
using Microsoft.EntityFrameworkCore;
using ShoppingSite.Shared.Messages;

namespace InventoryService.Services;

public class OrderCreatedConsumer : BackgroundService
{
    private readonly ILogger<OrderCreatedConsumer> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;
    private IConnection? _connection;
    private IModel? _channel;

    public OrderCreatedConsumer(
        ILogger<OrderCreatedConsumer> logger,
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Wait a bit for RabbitMQ to be ready
        await Task.Delay(5000, stoppingToken);

        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMQ:Host"] ?? "localhost",
            Port = int.Parse(_configuration["RabbitMQ:Port"] ?? "5672"),
            UserName = _configuration["RabbitMQ:Username"] ?? "guest",
            Password = _configuration["RabbitMQ:Password"] ?? "guest",
            AutomaticRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
        };

        try
        {
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.QueueDeclare(
                queue: "order-created",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            _channel.BasicQos(prefetchSize: 0, prefetchCount: 1, global: false);

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    var orderCreatedEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(message);

                    if (orderCreatedEvent != null)
                    {
                        _logger.LogInformation("Received OrderCreated event for Order {OrderId}", orderCreatedEvent.OrderId);
                        await ProcessOrderAsync(orderCreatedEvent);
                        _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing OrderCreated event");
                    _channel.BasicNack(deliveryTag: ea.DeliveryTag, multiple: false, requeue: true);
                }
            };

            _channel.BasicConsume(queue: "order-created", autoAck: false, consumer: consumer);
            _logger.LogInformation("Started listening for OrderCreated events");

            // Keep the service running
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to connect to RabbitMQ");
        }
    }

    private async Task ProcessOrderAsync(OrderCreatedEvent orderEvent)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
        var publisher = scope.ServiceProvider.GetRequiredService<IMessagePublisher>();

        var outOfStockItems = new List<OrderItemDto>();
        var updatedItems = new List<InventoryUpdateDto>();

        foreach (var item in orderEvent.Items)
        {
            var product = await context.Products.FindAsync(item.ProductId);
            
            if (product == null)
            {
                _logger.LogWarning("Product {ProductId} not found", item.ProductId);
                continue;
            }

            if (product.Stock < item.Quantity)
            {
                // Out of stock
                _logger.LogWarning("Product {ProductId} ({ProductName}) is out of stock. Requested: {Requested}, Available: {Available}",
                    product.Id, product.Title, item.Quantity, product.Stock);

                outOfStockItems.Add(item);

                var outOfStockEvent = new OutOfStockEvent
                {
                    OrderId = orderEvent.OrderId,
                    ProductId = product.Id,
                    ProductName = product.Title,
                    RequestedQuantity = item.Quantity,
                    AvailableQuantity = product.Stock
                };

                await publisher.PublishAsync("out-of-stock", outOfStockEvent);
            }
            else
            {
                // Reduce stock
                var previousStock = product.Stock;
                product.Stock -= item.Quantity;
                await context.SaveChangesAsync();

                _logger.LogInformation("Reduced stock for Product {ProductId} ({ProductName}): {PreviousStock} -> {NewStock}",
                    product.Id, product.Title, previousStock, product.Stock);

                updatedItems.Add(new InventoryUpdateDto
                {
                    ProductId = product.Id,
                    ProductName = product.Title,
                    PreviousStock = previousStock,
                    NewStock = product.Stock,
                    QuantityReduced = item.Quantity
                });
            }
        }

        // If all items were successfully updated, publish InventoryUpdated event
        if (updatedItems.Any() && !outOfStockItems.Any())
        {
            var inventoryUpdatedEvent = new InventoryUpdatedEvent
            {
                OrderId = orderEvent.OrderId,
                UpdatedItems = updatedItems,
                Message = $"Inventory updated for order {orderEvent.OrderId}"
            };

            await publisher.PublishAsync("inventory-updated", inventoryUpdatedEvent);
            _logger.LogInformation("Published InventoryUpdated event for Order {OrderId}", orderEvent.OrderId);
        }
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}

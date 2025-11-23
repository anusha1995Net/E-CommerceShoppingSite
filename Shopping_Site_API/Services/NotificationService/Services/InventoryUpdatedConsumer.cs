using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using NotificationService.Data;
using NotificationService.Models;
using ShoppingSite.Shared.Messages;

namespace NotificationService.Services;

public class InventoryUpdatedConsumer : BackgroundService
{
    private readonly ILogger<InventoryUpdatedConsumer> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;
    private IConnection? _connection;
    private IModel? _channel;

    public InventoryUpdatedConsumer(
        ILogger<InventoryUpdatedConsumer> logger,
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Wait for RabbitMQ to be ready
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
                queue: "inventory-updated",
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
                    var inventoryUpdatedEvent = JsonSerializer.Deserialize<InventoryUpdatedEvent>(message);

                    if (inventoryUpdatedEvent != null)
                    {
                        await ProcessInventoryUpdatedAsync(inventoryUpdatedEvent);
                        _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing InventoryUpdated event");
                    _channel.BasicNack(deliveryTag: ea.DeliveryTag, multiple: false, requeue: true);
                }
            };

            _channel.BasicConsume(queue: "inventory-updated", autoAck: false, consumer: consumer);
            _logger.LogInformation("Started listening for InventoryUpdated events");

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

    private async Task ProcessInventoryUpdatedAsync(InventoryUpdatedEvent inventoryEvent)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();

        var itemsSummary = string.Join(", ", inventoryEvent.UpdatedItems.Select(i => 
            $"{i.ProductName} (Stock: {i.PreviousStock} → {i.NewStock})"));

        var message = $"✅ Order #{inventoryEvent.OrderId} confirmed! Inventory updated: {itemsSummary}";

        var notification = new Notification
        {
            OrderId = inventoryEvent.OrderId,
            Type = NotificationType.InventoryUpdated,
            Message = message,
            CreatedAt = DateTime.UtcNow,
            Metadata = new Dictionary<string, string>
            {
                ["EventId"] = inventoryEvent.EventId.ToString(),
                ["ItemCount"] = inventoryEvent.UpdatedItems.Count.ToString(),
                ["Timestamp"] = inventoryEvent.Timestamp.ToString("O")
            }
        };

        context.Notifications.Add(notification);
        await context.SaveChangesAsync();

        // Log notification (simulating sending notification)
        _logger.LogInformation("📧 NOTIFICATION: {Message}", message);
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n{'=',-60}");
        Console.WriteLine($"📧 NOTIFICATION SENT");
        Console.WriteLine($"{'=',-60}");
        Console.WriteLine($"Order ID: {inventoryEvent.OrderId}");
        Console.WriteLine($"Status: SUCCESS ✅");
        Console.WriteLine($"Message: {message}");
        Console.WriteLine($"Time: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"{'=',-60}\n");
        Console.ResetColor();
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

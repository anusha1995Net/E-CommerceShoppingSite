using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using NotificationService.Data;
using NotificationService.Models;
using ShoppingSite.Shared.Messages;

namespace NotificationService.Services;

public class OutOfStockConsumer : BackgroundService
{
    private readonly ILogger<OutOfStockConsumer> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;
    private IConnection? _connection;
    private IModel? _channel;

    public OutOfStockConsumer(
        ILogger<OutOfStockConsumer> logger,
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
                queue: "out-of-stock",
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
                    var outOfStockEvent = JsonSerializer.Deserialize<OutOfStockEvent>(message);

                    if (outOfStockEvent != null)
                    {
                        await ProcessOutOfStockAsync(outOfStockEvent);
                        _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing OutOfStock event");
                    _channel.BasicNack(deliveryTag: ea.DeliveryTag, multiple: false, requeue: true);
                }
            };

            _channel.BasicConsume(queue: "out-of-stock", autoAck: false, consumer: consumer);
            _logger.LogInformation("Started listening for OutOfStock events");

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

    private async Task ProcessOutOfStockAsync(OutOfStockEvent outOfStockEvent)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();

        var message = $"❌ Order #{outOfStockEvent.OrderId} failed! Product '{outOfStockEvent.ProductName}' is out of stock. " +
                     $"Requested: {outOfStockEvent.RequestedQuantity}, Available: {outOfStockEvent.AvailableQuantity}";

        var notification = new Notification
        {
            OrderId = outOfStockEvent.OrderId,
            Type = NotificationType.OutOfStock,
            Message = message,
            CreatedAt = DateTime.UtcNow,
            Metadata = new Dictionary<string, string>
            {
                ["EventId"] = outOfStockEvent.EventId.ToString(),
                ["ProductId"] = outOfStockEvent.ProductId.ToString(),
                ["ProductName"] = outOfStockEvent.ProductName,
                ["RequestedQuantity"] = outOfStockEvent.RequestedQuantity.ToString(),
                ["AvailableQuantity"] = outOfStockEvent.AvailableQuantity.ToString(),
                ["Timestamp"] = outOfStockEvent.Timestamp.ToString("O")
            }
        };

        context.Notifications.Add(notification);
        await context.SaveChangesAsync();

        // Log notification (simulating sending notification)
        _logger.LogWarning("📧 NOTIFICATION: {Message}", message);
        
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n{'=',-60}");
        Console.WriteLine($"📧 NOTIFICATION SENT");
        Console.WriteLine($"{'=',-60}");
        Console.WriteLine($"Order ID: {outOfStockEvent.OrderId}");
        Console.WriteLine($"Status: OUT OF STOCK ❌");
        Console.WriteLine($"Product: {outOfStockEvent.ProductName} (ID: {outOfStockEvent.ProductId})");
        Console.WriteLine($"Requested: {outOfStockEvent.RequestedQuantity}");
        Console.WriteLine($"Available: {outOfStockEvent.AvailableQuantity}");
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

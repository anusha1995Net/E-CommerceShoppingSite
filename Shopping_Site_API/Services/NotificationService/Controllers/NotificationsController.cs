using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotificationService.Data;
using NotificationService.Models;

namespace NotificationService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly NotificationDbContext _context;
    private readonly ILogger<NotificationsController> _logger;

    public NotificationsController(NotificationDbContext context, ILogger<NotificationsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all notifications
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Notification>>> GetNotifications()
    {
        var notifications = await _context.Notifications
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        return Ok(notifications);
    }

    /// <summary>
    /// Get notifications for a specific order
    /// </summary>
    [HttpGet("order/{orderId}")]
    public async Task<ActionResult<IEnumerable<Notification>>> GetNotificationsByOrder(int orderId)
    {
        var notifications = await _context.Notifications
            .Where(n => n.OrderId == orderId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        return Ok(notifications);
    }

    /// <summary>
    /// Get notification by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Notification>> GetNotification(int id)
    {
        var notification = await _context.Notifications.FindAsync(id);

        if (notification == null)
        {
            return NotFound(new { message = $"Notification {id} not found" });
        }

        return Ok(notification);
    }

    /// <summary>
    /// Get notification statistics
    /// </summary>
    [HttpGet("stats")]
    public async Task<ActionResult> GetStats()
    {
        var total = await _context.Notifications.CountAsync();
        var byType = await _context.Notifications
            .GroupBy(n => n.Type)
            .Select(g => new { type = g.Key.ToString(), count = g.Count() })
            .ToListAsync();

        var recentNotifications = await _context.Notifications
            .OrderByDescending(n => n.CreatedAt)
            .Take(10)
            .ToListAsync();

        return Ok(new
        {
            totalNotifications = total,
            notificationsByType = byType,
            recentNotifications = recentNotifications
        });
    }
}

using MediatR;
using TianJi.Application.Events;

namespace TianJi.Infrastructure.Handlers;

/// <summary>
/// 邮件通知事件处理器
/// </summary>
public class EmailNotificationHandler : INotificationHandler<OrderCreatedEvent>
{
    public Task Handle(OrderCreatedEvent notification, CancellationToken cancellationToken)
    {
        // 模拟发送邮件通知
        Console.WriteLine($"📧 发送订单确认邮件 - 订单号: {notification.Order.Id}");
        Console.WriteLine($"📦 包裹总数: {notification.Order.PackageAllocations.Count}");
        Console.WriteLine($"💰 订单总额: {notification.Order.TotalAmount}");
        
        return Task.CompletedTask;
    }
}

/// <summary>
/// 库存更新事件处理器
/// </summary>
public class InventoryUpdateHandler : INotificationHandler<OrderCreatedEvent>
{
    public Task Handle(OrderCreatedEvent notification, CancellationToken cancellationToken)
    {
        // 模拟库存扣减
        Console.WriteLine($"🔄 更新库存 - 订单号: {notification.Order.Id}");
        foreach (var item in notification.Order.Items)
        {
            Console.WriteLine($"   产品: {item.ProductCode}, 数量: {item.Quantity}");
        }
        
        return Task.CompletedTask;
    }
}
using MediatR;
using TianJi.Domain.Entities;

namespace TianJi.Application.Events;

/// <summary>
/// 订单创建事件
/// </summary>
public record OrderCreatedEvent : INotification
{
    public Order Order { get; }

    public OrderCreatedEvent(Order order)
    {
        Order = order;
    }
}
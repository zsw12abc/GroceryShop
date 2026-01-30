using MediatR;
using TianJi.Domain.Entities;

namespace TianJi.Application.Commands;

/// <summary>
/// 创建订单命令
/// </summary>
public record CreateOrderCommand : IRequest<CreateOrderResult>
{
    public required List<OrderItemDto> Items { get; init; }
}

/// <summary>
/// 订单项DTO
/// </summary>
public record OrderItemDto
{
    public required string ProductCode { get; init; }
    public required int Quantity { get; init; }
    public required decimal UnitPrice { get; init; }
}

/// <summary>
/// 创建订单结果
/// </summary>
public record CreateOrderResult
{
    public required Guid OrderId { get; init; }
    public required List<PackageAllocationDto> PackageAllocations { get; init; }
    public required decimal TotalAmount { get; init; }
    public required bool IsSuccess { get; init; }
    public string? ErrorMessage { get; init; }
}

/// <summary>
/// 包裹分配DTO
/// </summary>
public record PackageAllocationDto
{
    public required string ProductCode { get; init; }
    public required int PackageSize { get; init; }
    public required int Count { get; init; }
    public required decimal PackagePrice { get; init; }
}
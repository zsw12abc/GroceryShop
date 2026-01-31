using MediatR;
using TianJi.Application.Commands;
using TianJi.Application.Events;
using TianJi.Domain.Entities;
using TianJi.Domain.Services;

namespace TianJi.Application.Handlers;

/// <summary>
/// 创建订单命令处理器
/// </summary>
public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, CreateOrderResult>
{
    private readonly IPackagingStrategy _packagingStrategy;
    private readonly IMediator _mediator;

    public CreateOrderCommandHandler(IPackagingStrategy packagingStrategy, IMediator mediator)
    {
        _packagingStrategy = packagingStrategy;
        _mediator = mediator;
    }

    public async Task<CreateOrderResult> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // 创建订单聚合根
            var order = Order.Create();
            
            // 添加订单项
            foreach (var itemDto in request.Items)
            {
                var orderItem = new OrderItem
                {
                    ProductCode = ProductCode.Create(itemDto.ProductCode),
                    Quantity = itemDto.Quantity,
                    UnitPrice = Money.Create(itemDto.UnitPrice)
                };
                order.AddItem(orderItem);
            }

            // 计算每个产品的最优包装方案
            var packageAllocations = new List<PackageAllocation>();
            var availablePackages = GetAvailablePackages(); // 模拟获取可用包装
            
            foreach (var item in order.Items)
            {
                var result = _packagingStrategy.CalculateOptimalPackages(
                    item.ProductCode, 
                    item.Quantity, 
                    availablePackages);
                
                if (!result.IsSuccess)
                {
                    return new CreateOrderResult
                    {
                        OrderId = order.Id,
                        PackageAllocations = [],
                        TotalAmount = 0,
                        IsSuccess = false,
                        ErrorMessage = $"产品 {item.ProductCode} 包装计算失败: {result.ErrorMessage}"
                    };
                }
                
                packageAllocations.AddRange(result.Allocations);
            }

            // 设置包裹分配
            order.SetPackageAllocations(packageAllocations);

            // 发布订单创建事件
            await _mediator.Publish(new OrderCreatedEvent(order), cancellationToken);

            // 返回结果
            return new CreateOrderResult
            {
                OrderId = order.Id,
                PackageAllocations = packageAllocations.Select(pa => new PackageAllocationDto
                {
                    ProductCode = pa.Package.ProductCode.Value,
                    PackageSize = pa.Package.Size,
                    Count = pa.Count,
                    PackagePrice = pa.Package.Price.Amount
                }).ToList(),
                TotalAmount = order.TotalAmount.Amount,
                IsSuccess = true
            };
        }
        catch (Exception ex)
        {
            return new CreateOrderResult
            {
                OrderId = Guid.Empty,
                PackageAllocations = [],
                TotalAmount = 0,
                IsSuccess = false,
                ErrorMessage = $"订单创建失败: {ex.Message}"
            };
        }
    }

    private IEnumerable<PackageOption> GetAvailablePackages()
    {
        // 模拟产品包装信息 - 添加更多包装规格以提高灵活性
        return new[]
        {
            // CE产品包装选项
            PackageOption.Create(ProductCode.Create("CE"), 1, Money.Create(6)),  // 单件装
            PackageOption.Create(ProductCode.Create("CE"), 3, Money.Create(15)),
            PackageOption.Create(ProductCode.Create("CE"), 5, Money.Create(20)),
            PackageOption.Create(ProductCode.Create("CE"), 9, Money.Create(30)),
            
            // HM产品包装选项
            PackageOption.Create(ProductCode.Create("HM"), 1, Money.Create(5)),   // 单件装
            PackageOption.Create(ProductCode.Create("HM"), 3, Money.Create(12)),
            PackageOption.Create(ProductCode.Create("HM"), 5, Money.Create(18)),
            PackageOption.Create(ProductCode.Create("HM"), 9, Money.Create(27))
        };
    }
}
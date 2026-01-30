using System.Collections.Immutable;

namespace TianJi.Domain.Entities;

/// <summary>
/// 订单聚合根
/// </summary>
public class Order
{
    public Guid Id { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public ImmutableList<OrderItem> Items { get; private set; }
    public ImmutableList<PackageAllocation> PackageAllocations { get; private set; }
    public Money TotalAmount { get; private set; }

    private Order()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        Items = ImmutableList<OrderItem>.Empty;
        PackageAllocations = ImmutableList<PackageAllocation>.Empty;
        TotalAmount = Money.Create(0);
    }

    public static Order Create()
    {
        return new Order();
    }

    public void AddItem(OrderItem item)
    {
        Items = Items.Add(item);
        RecalculateTotal();
    }

    public void SetPackageAllocations(IEnumerable<PackageAllocation> allocations)
    {
        PackageAllocations = allocations.ToImmutableList();
        RecalculateTotal();
    }

    private void RecalculateTotal()
    {
        var itemTotal = Items.Aggregate(Money.Create(0), (sum, item) => sum.Add(item.TotalPrice));
        var packageTotal = PackageAllocations.Aggregate(Money.Create(0), (sum, alloc) => sum.Add(alloc.Package.Price));
        TotalAmount = itemTotal.Add(packageTotal);
    }
}

/// <summary>
/// 订单项
/// </summary>
public record OrderItem
{
    public required ProductCode ProductCode { get; init; }
    public required int Quantity { get; init; }
    public required Money UnitPrice { get; init; }
    public Money TotalPrice => Money.Create(UnitPrice.Amount * Quantity, UnitPrice.Currency);
}

/// <summary>
/// 包裹分配
/// </summary>
public record PackageAllocation
{
    public required PackageOption Package { get; init; }
    public required int Count { get; init; }
}
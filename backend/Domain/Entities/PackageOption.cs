namespace TianJi.Domain.Entities;

/// <summary>
/// 包装选项值对象
/// </summary>
public record PackageOption
{
    public ProductCode ProductCode { get; }
    public int Size { get; }
    public Money Price { get; }

    private PackageOption(ProductCode productCode, int size, Money price)
    {
        if (size <= 0)
            throw new ArgumentException("包装规格必须大于0", nameof(size));
        
        ProductCode = productCode ?? throw new ArgumentNullException(nameof(productCode));
        Size = size;
        Price = price ?? throw new ArgumentNullException(nameof(price));
    }

    public static PackageOption Create(ProductCode productCode, int size, Money price)
    {
        return new PackageOption(productCode, size, price);
    }

    public override string ToString() => $"{ProductCode.Value} x{Size} ({Price})";
}
namespace TianJi.Domain.Entities;

/// <summary>
/// 产品代码值对象
/// </summary>
public record ProductCode
{
    public string Value { get; }

    private ProductCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("产品代码不能为空", nameof(value));
        
        Value = value.ToUpper().Trim();
    }

    public static ProductCode Create(string value)
    {
        return new ProductCode(value);
    }

    public override string ToString() => Value;
}
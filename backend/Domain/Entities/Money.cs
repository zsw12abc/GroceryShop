namespace TianJi.Domain.Entities;

/// <summary>
/// 金额值对象
/// </summary>
public record Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Money(decimal amount, string currency = "CNY")
    {
        if (amount < 0)
            throw new ArgumentException("金额不能为负数", nameof(amount));
        
        Amount = Math.Round(amount, 2); // 保留两位小数
        Currency = currency ?? "CNY";
    }

    public static Money Create(decimal amount, string currency = "CNY")
    {
        return new Money(amount, currency);
    }

    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException("货币单位不匹配");
        
        return new Money(Amount + other.Amount, Currency);
    }

    public override string ToString() => $"{Amount:F2} {Currency}";
}
using TianJi.Domain.Entities;

namespace TianJi.Domain.Services;

/// <summary>
/// 包装策略领域服务接口
/// 负责计算最小包裹数的分配方案
/// </summary>
public interface IPackagingStrategy
{
    /// <summary>
    /// 计算最优包裹分配方案
    /// </summary>
    /// <param name="productCode">产品代码</param>
    /// <param name="quantity">需求数量</param>
    /// <param name="availablePackages">可用的包装选项</param>
    /// <returns>包裹分配结果</returns>
    PackagingResult CalculateOptimalPackages(
        ProductCode productCode, 
        int quantity, 
        IEnumerable<PackageOption> availablePackages);
}

/// <summary>
/// 包裹分配结果
/// </summary>
public record PackagingResult
{
    public bool IsSuccess { get; init; }
    public IEnumerable<PackageAllocation> Allocations { get; init; } = Enumerable.Empty<PackageAllocation>();
    public int TotalPackages { get; init; }
    public string ErrorMessage { get; init; } = string.Empty;

    public static PackagingResult Success(IEnumerable<PackageAllocation> allocations)
    {
        var allocationList = allocations.ToList();
        return new PackagingResult
        {
            IsSuccess = true,
            Allocations = allocationList,
            TotalPackages = allocationList.Sum(a => a.Count)
        };
    }

    public static PackagingResult Failure(string errorMessage)
    {
        return new PackagingResult
        {
            IsSuccess = false,
            ErrorMessage = errorMessage
        };
    }
}
using TianJi.Domain.Entities;
using TianJi.Domain.Services;

namespace TianJi.Application.Services;

/// <summary>
/// 包装服务实现 - 使用动态规划算法
/// </summary>
public class PackagingService : IPackagingStrategy
{
    public PackagingResult CalculateOptimalPackages(
        ProductCode productCode, 
        int quantity, 
        IEnumerable<PackageOption> availablePackages)
    {
        if (quantity <= 0)
            return PackagingResult.Failure("需求数量必须大于0");

        var packages = availablePackages.Where(p => p.ProductCode.Equals(productCode)).ToList();
        
        if (!packages.Any())
            return PackagingResult.Failure($"未找到产品 {productCode} 的包装选项");

        // 动态规划求解最小包裹数
        var dp = new int[quantity + 1];
        var parent = new int[quantity + 1];
        
        // 初始化：dp[0] = 0, 其余设为无穷大
        for (int i = 1; i <= quantity; i++)
        {
            dp[i] = int.MaxValue;
            parent[i] = -1;
        }

        // 动态规划填表
        for (int i = 1; i <= quantity; i++)
        {
            foreach (var package in packages)
            {
                if (package.Size <= i && dp[i - package.Size] != int.MaxValue)
                {
                    if (dp[i - package.Size] + 1 < dp[i])
                    {
                        dp[i] = dp[i - package.Size] + 1;
                        parent[i] = package.Size;
                    }
                }
            }
        }

        // 如果无法满足需求
        if (dp[quantity] == int.MaxValue)
        {
            var availableSizes = string.Join(", ", packages.Select(p => $"{p.Size}件装"));
            return PackagingResult.Failure($"无法用现有包装规格({availableSizes})满足 {quantity} 件的需求，请调整订购数量或联系客服");
        }

        // 回溯构造解 - 优化版本
        var allocationDict = new Dictionary<int, int>();
        var remaining = quantity;
        
        while (remaining > 0)
        {
            var packageSize = parent[remaining];
            allocationDict[packageSize] = allocationDict.GetValueOrDefault(packageSize, 0) + 1;
            remaining -= packageSize;
        }

        // 构造最终结果
        var allocations = allocationDict.Select(kvp => 
            new PackageAllocation 
            { 
                Package = packages.First(p => p.Size == kvp.Key), 
                Count = kvp.Value 
            }).ToList();

        return PackagingResult.Success(allocations);
    }
}
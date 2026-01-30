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
            return PackagingResult.Failure($"无法用现有包装规格满足 {quantity} 件的需求");

        // 回溯构造解
        var allocations = new List<PackageAllocation>();
        var remaining = quantity;
        
        while (remaining > 0)
        {
            var packageSize = parent[remaining];
            var package = packages.First(p => p.Size == packageSize);
            
            var existingAllocation = allocations.FirstOrDefault(a => a.Package.Size == packageSize);
            if (existingAllocation != null)
            {
                allocations.Remove(existingAllocation);
                allocations.Add(existingAllocation with { Count = existingAllocation.Count + 1 });
            }
            else
            {
                allocations.Add(new PackageAllocation { Package = package, Count = 1 });
            }
            
            remaining -= packageSize;
        }

        return PackagingResult.Success(allocations);
    }
}
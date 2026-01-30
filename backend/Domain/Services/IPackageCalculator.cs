using Domain.Entities;
using Domain.ValueObjects;

namespace Domain.Services
{
    public interface IPackageCalculator
    {
        /// <summary>
        /// 计算最小包裹数
        /// </summary>
        /// <param name="quantity">产品数量</param>
        /// <param name="packageOptions">可用的包装选项</param>
        /// <returns>最优的包裹分配方案</returns>
        List<int> CalculateMinimumPackages(int quantity, List<PackageOption> packageOptions);

        /// <summary>
        /// 获取指定容量的最优包装组合
        /// </summary>
        /// <param name="capacity">所需总容量</param>
        /// <param name="packageOptions">可用的包装选项</param>
        /// <returns>各种包装类型的数量</returns>
        Dictionary<PackageOption, int> GetOptimalPackageCombination(int capacity, List<PackageOption> packageOptions);
    }
}
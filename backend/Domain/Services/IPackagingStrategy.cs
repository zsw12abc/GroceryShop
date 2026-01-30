using Domain.Entities;
using Domain.ValueObjects;

namespace Domain.Services
{
    public interface IPackagingStrategy
    {
        /// <summary>
        /// 计算最优包装策略，使用最少的包裹数来包装所有商品
        /// </summary>
        /// <param name="productQuantities">产品数量字典，键为产品代码，值为数量</param>
        /// <param name="packageOptions">可用的包装选项</param>
        /// <returns>订单对象，包含计算后的包装详情</returns>
        Order CalculateOptimalPackaging(Dictionary<string, int> productQuantities, List<PackageOption> packageOptions);
    }
}
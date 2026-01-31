import type { CreateOrderResponse } from '../services/api';

interface PackageResultProps {
  result: CreateOrderResponse;
}

export default function PackageResult({ result }: PackageResultProps) {
  const { packageAllocations, totalAmount } = result;

  // 按产品分组包裹
  const groupedPackages = packageAllocations.reduce((acc, allocation) => {
    if (!acc[allocation.productCode]) {
      acc[allocation.productCode] = [];
    }
    acc[allocation.productCode].push(allocation);
    return acc;
  }, {} as Record<string, typeof packageAllocations>);

  return (
    <div className="bg-green-50 border border-green-200 rounded-lg p-6">
      <h3 className="text-xl font-semibold text-green-800 mb-4">
        📦 最优包装方案
      </h3>
      
      <div className="space-y-6">
        {Object.entries(groupedPackages).map(([productCode, allocations]) => (
          <div key={productCode} className="bg-white rounded-lg p-4 shadow-sm">
            <h4 className="font-medium text-gray-800 mb-3">
              产品: {productCode}
            </h4>
            
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              {allocations.map((allocation, index) => (
                <div key={index} className="border border-gray-200 rounded-lg p-3">
                  <div className="text-center">
                    <div className="text-2xl font-bold text-blue-600">
                      {allocation.count}
                    </div>
                    <div className="text-sm text-gray-600">
                      个 {allocation.packageSize}件装
                    </div>
                    <div className="mt-1 text-sm font-medium text-gray-800">
                      ¥{(allocation.packagePrice * allocation.count).toFixed(2)}
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </div>
        ))}
        
        <div className="border-t border-gray-200 pt-4">
          <div className="flex justify-between items-center">
            <span className="text-lg font-semibold text-gray-800">总计:</span>
            <span className="text-2xl font-bold text-green-600">
              ¥{totalAmount.toFixed(2)}
            </span>
          </div>
        </div>
      </div>
    </div>
  );
}
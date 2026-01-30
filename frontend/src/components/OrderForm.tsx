import { useState } from 'react';
import { useProducts, useCreateOrder } from '../hooks/useOrder';
import PackageResult from './PackageResult';

interface OrderItem {
  productCode: string;
  quantity: number;
  unitPrice: number;
}

export default function OrderForm() {
  const [orderItems, setOrderItems] = useState<OrderItem[]>([
    { productCode: '', quantity: 1, unitPrice: 0 }
  ]);
  
  const { data: products, isLoading: productsLoading, error: productsError } = useProducts();
  const createOrderMutation = useCreateOrder();

  const handleAddItem = () => {
    setOrderItems([...orderItems, { productCode: '', quantity: 1, unitPrice: 0 }]);
  };

  const handleRemoveItem = (index: number) => {
    if (orderItems.length > 1) {
      const newItems = [...orderItems];
      newItems.splice(index, 1);
      setOrderItems(newItems);
    }
  };

  const handleItemChange = (index: number, field: keyof OrderItem, value: string | number) => {
    const newItems = [...orderItems];
    newItems[index] = { ...newItems[index], [field]: value };
    
    // 自动设置单价
    if (field === 'productCode' && products) {
      const product = products.find(p => p.code === value);
      if (product && product.packages.length > 0) {
        // 使用最小包装的价格作为单价
        const minPackage = product.packages.reduce((min, pkg) => 
          pkg.size < min.size ? pkg : min
        );
        newItems[index].unitPrice = minPackage.price / minPackage.size;
      }
    }
    
    setOrderItems(newItems);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    // 过滤掉无效的订单项
    const validItems = orderItems.filter(item => 
      item.productCode && item.quantity > 0
    );

    if (validItems.length === 0) {
      alert('请至少添加一个有效的订单项');
      return;
    }

    try {
      await createOrderMutation.mutateAsync({
        items: validItems
      });
    } catch (error) {
      console.error('创建订单失败:', error);
    }
  };

  if (productsLoading) {
    return (
      <div className="flex justify-center items-center h-64">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-500"></div>
      </div>
    );
  }

  if (productsError) {
    return (
      <div className="bg-red-50 border border-red-200 rounded-lg p-4 text-center">
        <p className="text-red-800">加载产品数据失败: {productsError.message}</p>
      </div>
    );
  }

  return (
    <div className="bg-white rounded-lg shadow-md p-6">
      <form onSubmit={handleSubmit} className="space-y-6">
        <div className="space-y-4">
          <h2 className="text-xl font-semibold text-gray-800">订单详情</h2>
          
          {orderItems.map((item, index) => (
            <div key={index} className="grid grid-cols-1 md:grid-cols-12 gap-4 p-4 bg-gray-50 rounded-lg">
              <div className="md:col-span-4">
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  产品 *
                </label>
                <select
                  value={item.productCode}
                  onChange={(e) => handleItemChange(index, 'productCode', e.target.value)}
                  className="w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500"
                  required
                >
                  <option value="">请选择产品</option>
                  {products?.map(product => (
                    <option key={product.code} value={product.code}>
                      {product.name} ({product.code})
                    </option>
                  ))}
                </select>
              </div>
              
              <div className="md:col-span-3">
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  数量 *
                </label>
                <input
                  type="number"
                  min="1"
                  value={item.quantity}
                  onChange={(e) => handleItemChange(index, 'quantity', parseInt(e.target.value) || 0)}
                  className="w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500"
                  required
                />
              </div>
              
              <div className="md:col-span-3">
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  单价
                </label>
                <input
                  type="number"
                  step="0.01"
                  min="0"
                  value={item.unitPrice}
                  readOnly
                  className="w-full rounded-md border-gray-300 bg-gray-100 shadow-sm"
                />
              </div>
              
              <div className="md:col-span-2 flex items-end">
                <button
                  type="button"
                  onClick={() => handleRemoveItem(index)}
                  disabled={orderItems.length <= 1}
                  className="w-full px-3 py-2 bg-red-100 text-red-700 rounded-md hover:bg-red-200 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
                >
                  删除
                </button>
              </div>
            </div>
          ))}
        </div>

        <div className="flex flex-col sm:flex-row gap-3">
          <button
            type="button"
            onClick={handleAddItem}
            className="px-4 py-2 bg-green-100 text-green-700 rounded-md hover:bg-green-200 transition-colors"
          >
            + 添加产品
          </button>
          
          <button
            type="submit"
            disabled={createOrderMutation.isPending}
            className="px-6 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
          >
            {createOrderMutation.isPending ? '计算中...' : '计算最优包装'}
          </button>
        </div>
      </form>

      {createOrderMutation.isSuccess && (
        <div className="mt-8">
          <PackageResult result={createOrderMutation.data} />
        </div>
      )}

      {createOrderMutation.isError && (
        <div className="mt-6 bg-red-50 border border-red-200 rounded-lg p-4">
          <p className="text-red-800">
            订单计算失败: {(createOrderMutation.error as Error)?.message || '未知错误'}
          </p>
        </div>
      )}
    </div>
  );
}
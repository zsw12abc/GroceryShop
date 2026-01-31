import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '../services/api';
import type { Product, CreateOrderRequest, CreateOrderResponse } from '../services/api';

// 查询键常量
export const QUERY_KEYS = {
  PRODUCTS: ['products'],
  ORDERS: ['orders'],
};

// 获取产品列表
export const useProducts = () => {
  return useQuery<Product[], Error>({
    queryKey: QUERY_KEYS.PRODUCTS,
    queryFn: () => apiClient.getProducts(),
    staleTime: 1000 * 60 * 5, // 5分钟缓存
  });
};

// 创建订单
export const useCreateOrder = () => {
  const queryClient = useQueryClient();
  
  return useMutation<CreateOrderResponse, Error, CreateOrderRequest>({
    mutationFn: (request: CreateOrderRequest) => apiClient.createOrder(request),
    onSuccess: () => {
      // 订单创建成功后，可以清除相关缓存
      queryClient.invalidateQueries({ queryKey: QUERY_KEYS.ORDERS });
    },
  });
};
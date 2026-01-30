// API客户端配置
const API_BASE_URL = 'http://localhost:5110/api';

export interface Product {
  code: string;
  name: string;
  packages: Package[];
}

export interface Package {
  size: number;
  price: number;
}

export interface OrderItem {
  productCode: string;
  quantity: number;
  unitPrice: number;
}

export interface CreateOrderRequest {
  items: OrderItem[];
}

export interface PackageAllocation {
  productCode: string;
  packageSize: number;
  count: number;
  packagePrice: number;
}

export interface CreateOrderResponse {
  orderId: string;
  packageAllocations: PackageAllocation[];
  totalAmount: number;
  message: string;
}

export interface ApiError {
  error: string;
}

class ApiClient {
  private baseUrl: string;

  constructor(baseUrl: string = API_BASE_URL) {
    this.baseUrl = baseUrl;
  }

  async getProducts(): Promise<Product[]> {
    const response = await fetch(`${this.baseUrl}/products`);
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    return await response.json();
  }

  async createOrder(request: CreateOrderRequest): Promise<CreateOrderResponse> {
    const response = await fetch(`${this.baseUrl}/orders`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(request),
    });

    if (!response.ok) {
      const errorData: ApiError = await response.json();
      throw new Error(errorData.error || `HTTP error! status: ${response.status}`);
    }

    return await response.json();
  }
}

export const apiClient = new ApiClient();
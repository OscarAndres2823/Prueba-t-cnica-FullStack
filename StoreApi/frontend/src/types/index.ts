export interface User {
  id: number;
  username: string;
  email: string;
  isActive: boolean;
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  message: string;
  user: {
    id: number;
    username: string;
    email: string;
  };
}

export interface Category {
  id: number;
  name: string;
  description: string;
}

export interface Supplier {
  id: number;
  name: string;
  contactEmail: string;
  phone: string;
}

export interface Product {
  id: number;
  name: string;
  description: string;
  price: number;
  stock: number;
  categoryId: number;
  supplierId: number;
  categoryName?: string;
  supplierName?: string;
}

export interface OrderItem {
  id: number;
  productId: number;
  quantity: number;
  unitPrice: number;
  productName?: string;
}

export interface Order {
  id: number;
  orderDate: string;
  userId: number;
  items: OrderItem[];
  username?: string;
}

export interface ApiResponse<T> {
  data?: T;
  message?: string;
  error?: string;
}

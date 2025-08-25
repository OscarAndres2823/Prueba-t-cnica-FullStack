import axios, { AxiosInstance } from 'axios';
import { LoginRequest, LoginResponse, User, Category, Supplier, Product, Order } from '../types';

class ApiService {
  private api: AxiosInstance;

  constructor() {
    this.api = axios.create({
      baseURL: 'http://localhost:5000',
      withCredentials: true,
    });

    // Interceptor para manejar errores
    this.api.interceptors.response.use(
      (response) => response,
      (error) => {
        if (error.response?.status === 401) {
          // Token expirado o inválido
          localStorage.removeItem('user');
          window.location.href = '/login';
        }
        return Promise.reject(error);
      }
    );
  }

  // Auth endpoints
  async login(credentials: LoginRequest): Promise<LoginResponse> {
    const response = await this.api.post<LoginResponse>('/auth/login', credentials);
    return response.data;
  }

  async logout(): Promise<void> {
    await this.api.post('/auth/logout');
  }

  async verifyToken(): Promise<any> {
    const response = await this.api.get('/auth/verify');
    return response.data;
  }

  // User endpoints
  async getUsers(): Promise<User[]> {
    const response = await this.api.get<User[]>('/users');
    return response.data;
  }

  async getUser(id: number): Promise<User> {
    const response = await this.api.get<User>(`/users/${id}`);
    return response.data;
  }

  async createUser(user: Omit<User, 'id'>): Promise<User> {
    const response = await this.api.post<User>('/users', user);
    return response.data;
  }

  async updateUser(id: number, user: Partial<User>): Promise<User> {
    const response = await this.api.put<User>(`/users/${id}`, user);
    return response.data;
  }

  async deleteUser(id: number): Promise<void> {
    await this.api.delete(`/users/${id}`);
  }

  // Category endpoints
  async getCategories(): Promise<Category[]> {
    const response = await this.api.get<Category[]>('/categories');
    return response.data;
  }

  async getCategory(id: number): Promise<Category> {
    const response = await this.api.get<Category>(`/categories/${id}`);
    return response.data;
  }

  async createCategory(category: Omit<Category, 'id'>): Promise<Category> {
    const response = await this.api.post<Category>('/categories', category);
    return response.data;
  }

  async updateCategory(id: number, category: Partial<Category>): Promise<Category> {
    const response = await this.api.put<Category>(`/categories/${id}`, category);
    return response.data;
  }

  async deleteCategory(id: number): Promise<void> {
    await this.api.delete(`/categories/${id}`);
  }

  // Supplier endpoints
  async getSuppliers(): Promise<Supplier[]> {
    const response = await this.api.get<Supplier[]>('/suppliers');
    return response.data;
  }

  async getSupplier(id: number): Promise<Supplier> {
    const response = await this.api.get<Supplier>(`/suppliers/${id}`);
    return response.data;
  }

  async createSupplier(supplier: Omit<Supplier, 'id'>): Promise<Supplier> {
    const response = await this.api.post<Supplier>('/suppliers', supplier);
    return response.data;
  }

  async updateSupplier(id: number, supplier: Partial<Supplier>): Promise<Supplier> {
    const response = await this.api.put<Supplier>(`/suppliers/${id}`, supplier);
    return response.data;
  }

  async deleteSupplier(id: number): Promise<void> {
    await this.api.delete(`/suppliers/${id}`);
  }

  // Product endpoints
  async getProducts(): Promise<Product[]> {
    const response = await this.api.get<Product[]>('/products');
    return response.data;
  }

  async getProduct(id: number): Promise<Product> {
    const response = await this.api.get<Product>(`/products/${id}`);
    return response.data;
  }

  async createProduct(product: Omit<Product, 'id'>): Promise<Product> {
    const response = await this.api.post<Product>('/products', product);
    return response.data;
  }

  async updateProduct(id: number, product: Partial<Product>): Promise<Product> {
    const response = await this.api.put<Product>(`/products/${id}`, product);
    return response.data;
  }

  async deleteProduct(id: number): Promise<void> {
    await this.api.delete(`/products/${id}`);
  }

  // Order endpoints
  async getOrders(): Promise<Order[]> {
    const response = await this.api.get<Order[]>('/orders');
    return response.data;
  }

  async getOrder(id: number): Promise<Order> {
    const response = await this.api.get<Order>(`/orders/${id}`);
    return response.data;
  }

  async createOrder(order: Omit<Order, 'id'>): Promise<Order> {
    const response = await this.api.post<Order>('/orders', order);
    return response.data;
  }

  async updateOrder(id: number, order: Partial<Order>): Promise<Order> {
    const response = await this.api.put<Order>(`/orders/${id}`, order);
    return response.data;
  }

  async deleteOrder(id: number): Promise<void> {
    await this.api.delete(`/orders/${id}`);
  }
}

export const apiService = new ApiService();
export default apiService;

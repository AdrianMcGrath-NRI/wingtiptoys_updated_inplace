import apiClient from "./api";
import type {
  Product,
  CreateProductRequest,
  UpdateProductRequest,
} from "../types";

export const productService = {
  async getProducts(params?: {
    categoryId?: number;
    search?: string;
    featured?: boolean;
  }): Promise<Product[]> {
    const response = await apiClient.get<Product[]>("/products", { params });
    return response.data;
  },

  async getProduct(id: number): Promise<Product> {
    const response = await apiClient.get<Product>(`/products/${id}`);
    return response.data;
  },

  async createProduct(data: CreateProductRequest): Promise<Product> {
    const response = await apiClient.post<Product>("/products", data);
    return response.data;
  },

  async updateProduct(id: number, data: UpdateProductRequest): Promise<void> {
    await apiClient.put(`/products/${id}`, data);
  },

  async deleteProduct(id: number): Promise<void> {
    await apiClient.delete(`/products/${id}`);
  },
};

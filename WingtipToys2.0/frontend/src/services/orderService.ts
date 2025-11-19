import apiClient from './api';
import type { Order, CreateOrderRequest } from '../types';

export const orderService = {
  async getOrders(): Promise<Order[]> {
    const response = await apiClient.get<Order[]>('/orders');
    return response.data;
  },

  async getOrder(id: number): Promise<Order> {
    const response = await apiClient.get<Order>(`/orders/${id}`);
    return response.data;
  },

  async createOrder(data: CreateOrderRequest): Promise<Order> {
    const response = await apiClient.post<Order>('/orders', data);
    return response.data;
  },

  async markAsShipped(id: number): Promise<void> {
    await apiClient.put(`/orders/${id}/ship`);
  },
};

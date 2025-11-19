import apiClient from "./api";
import type { Cart, AddToCartRequest, UpdateCartItemRequest } from "../types";

export const cartService = {
  async getCart(): Promise<Cart> {
    const response = await apiClient.get<Cart>("/cart");
    return response.data;
  },

  async addToCart(data: AddToCartRequest): Promise<Cart> {
    const response = await apiClient.post<Cart>("/cart", data);
    return response.data;
  },

  async updateCartItem(
    itemId: string,
    data: UpdateCartItemRequest
  ): Promise<Cart> {
    const response = await apiClient.put<Cart>(`/cart/${itemId}`, data);
    return response.data;
  },

  async removeCartItem(itemId: string): Promise<Cart> {
    const response = await apiClient.delete<Cart>(`/cart/${itemId}`);
    return response.data;
  },

  async clearCart(): Promise<void> {
    await apiClient.delete("/cart");
  },
};

import React, { createContext, useContext, useState, useEffect } from 'react';
import type { ReactNode } from 'react';
import { cartService } from '../services/cartService';
import type { Cart, AddToCartRequest } from '../types';

interface CartContextType {
  cart: Cart | null;
  isLoading: boolean;
  refreshCart: () => Promise<void>;
  addToCart: (data: AddToCartRequest) => Promise<void>;
  updateQuantity: (itemId: string, quantity: number) => Promise<void>;
  removeItem: (itemId: string) => Promise<void>;
  clearCart: () => Promise<void>;
}

const CartContext = createContext<CartContextType | undefined>(undefined);

export const useCart = () => {
  const context = useContext(CartContext);
  if (!context) {
    throw new Error('useCart must be used within CartProvider');
  }
  return context;
};

interface CartProviderProps {
  children: ReactNode;
}

export const CartProvider: React.FC<CartProviderProps> = ({ children }) => {
  const [cart, setCart] = useState<Cart | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  const refreshCart = async () => {
    try {
      const data = await cartService.getCart();
      setCart(data);
    } catch (error) {
      console.error('Failed to fetch cart:', error);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    refreshCart();
  }, []);

  const addToCart = async (data: AddToCartRequest) => {
    const updatedCart = await cartService.addToCart(data);
    setCart(updatedCart);
  };

  const updateQuantity = async (itemId: string, quantity: number) => {
    const updatedCart = await cartService.updateCartItem(itemId, { quantity });
    setCart(updatedCart);
  };

  const removeItem = async (itemId: string) => {
    const updatedCart = await cartService.removeCartItem(itemId);
    setCart(updatedCart);
  };

  const clearCart = async () => {
    await cartService.clearCart();
    setCart({ cartId: '', items: [], total: 0, itemCount: 0 });
  };

  const value: CartContextType = {
    cart,
    isLoading,
    refreshCart,
    addToCart,
    updateQuantity,
    removeItem,
    clearCart,
  };

  return <CartContext.Provider value={value}>{children}</CartContext.Provider>;
};

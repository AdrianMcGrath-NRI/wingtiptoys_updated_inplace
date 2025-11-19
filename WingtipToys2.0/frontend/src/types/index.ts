export interface Product {
  productID: number;
  productName: string;
  description: string;
  imagePath?: string;
  unitPrice?: number;
  categoryID?: number;
  categoryName?: string;
}

export interface Category {
  categoryID: number;
  categoryName: string;
  description?: string;
}

export interface CartItem {
  itemId: string;
  cartId: string;
  productId: number;
  productName: string;
  imagePath?: string;
  unitPrice?: number;
  quantity: number;
  total: number;
}

export interface Cart {
  cartId: string;
  items: CartItem[];
  total: number;
  itemCount: number;
}

export interface OrderDetail {
  orderDetailId: number;
  productId: number;
  productName: string;
  quantity: number;
  unitPrice?: number;
  total: number;
}

export interface Order {
  orderId: number;
  orderDate: string;
  username?: string;
  firstName: string;
  lastName: string;
  address: string;
  city: string;
  state: string;
  postalCode: string;
  country: string;
  phone?: string;
  email: string;
  total: number;
  paymentTransactionId?: string;
  hasBeenShipped: boolean;
  orderDetails: OrderDetail[];
}

export interface User {
  id: string;
  email: string;
  firstName?: string;
  lastName?: string;
  roles: string[];
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  confirmPassword: string;
  firstName?: string;
  lastName?: string;
}

export interface AuthResponse {
  token: string;
  refreshToken: string;
  expiration: string;
  user: User;
}

export interface CreateProductRequest {
  productName: string;
  description: string;
  imagePath?: string;
  unitPrice?: number;
  categoryID?: number;
}

export interface UpdateProductRequest {
  productName: string;
  description: string;
  imagePath?: string;
  unitPrice?: number;
  categoryID?: number;
}

export interface AddToCartRequest {
  productId: number;
  quantity: number;
}

export interface UpdateCartItemRequest {
  quantity: number;
}

export interface CreateOrderRequest {
  firstName: string;
  lastName: string;
  address: string;
  city: string;
  state: string;
  postalCode: string;
  country: string;
  phone?: string;
  email: string;
}

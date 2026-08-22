export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  expiresAtUtc: string;
  email: string;
}

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
}

export interface Product {
  id: string;
  name: string;
  sessionCount: number;
  priceGbp: number;
  isActive: boolean;
  createdAt: string;
}

export interface CreateProductRequest {
  name: string;
  sessionCount: number;
  priceGbp: number;
}

export interface UpdateProductRequest extends CreateProductRequest {
  isActive: boolean;
}

export interface Customer {
  id: string;
  name: string;
  contactInfo: string | null;
  createdAt: string;
  portalPath: string;
}

export interface CreateCustomerRequest {
  name: string;
  contactInfo?: string | null;
}

export interface GymSession {
  id: string;
  customerId: string;
  customerName: string;
  date: string;
  notes: string | null;
}

export interface CreateSessionRequest {
  customerId: string;
  date: string;
  notes?: string | null;
}

export interface Payment {
  id: string;
  customerId: string;
  customerName: string;
  productId: string | null;
  productName: string | null;
  amountGbp: number;
  date: string;
  notes: string | null;
}

export interface CreatePaymentRequest {
  customerId: string;
  productId?: string | null;
  amountGbp: number;
  date: string;
  notes?: string | null;
}

export interface PortalStatus {
  name: string;
  totalSessionsAttended: number;
  totalPaidGbp: number;
  sessionsPurchased: number;
  sessionsRemaining: number;
  sessions: { date: string; notes: string | null }[];
  payments: { amountGbp: number; date: string; productName: string | null }[];
}

// Auth
export interface RegisterRequest {
  username: string;
  password: string;
  firstName: string;
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface AuthResponse {
  token: string;
}

// Appointments
export interface CreateAppointmentRequest {
  haircutTypeId: number;
  scheduledAt: string; // ISO 8601
}

export interface EditAppointmentRequest {
  haircutTypeId?: number;
  scheduledAt?: string; // ISO 8601
}

export interface AppointmentResponse {
  id: number;
  customerId: number;
  haircutTypeId: number;
  scheduledAt: string;
  createdAt: string;
}

export interface AppointmentDetailResponse {
  appointmentId: number;
  customerId: number;
  customerName: string;
  haircutTypeName: string;
  durationMinutes: number;
  scheduledAt: string;
  createdAt: string;
  basePriceILS: number;
  discountPercentage: number;
  discountAmount: number;
  finalPriceILS: number;
}

// Haircut Types
export interface HaircutTypeResponse {
  id: number;
  name: string;
  durationMinutes: number;
  basePriceILS: number;
}

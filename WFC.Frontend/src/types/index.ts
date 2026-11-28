// src/types/index.ts
// UPDATE YOUR EXISTING TYPES FILE OR CREATE THIS

export interface Match {
  matchId: number;
  matchDate: string;
  location: string;
  totalSlots: number;
  availableSlots: number;
  pricePerSlot: number;
  description: string;
  isActive: boolean;
  bookedPlayerNames: string[];
}

export interface CreateMatchDTO {
  matchDate: string;
  location: string;
  totalSlots: number;
  pricePerSlot: number;
  description: string;
}

export interface UpdateMatchDTO {
  matchDate?: string;
  location?: string;
  totalSlots?: number;
  pricePerSlot?: number;
  description?: string;
  isActive?: boolean;
}

export interface Booking {
  bookingId: number;
  matchId: number;
  playerName: string;
  mobileNumber: string;
  email: string;
  numberOfPlayers: number;
  totalAmount: number;
  bookingStatus: string;
  paymentStatus: string;
  bookingDate: string;
  match?: Match;
}

export interface CreateBookingDTO {
  matchId: number;
  playerName: string;
  mobileNumber: string;
  email: string;
  numberOfPlayers: number;
}

export interface BookingResponse {
  bookingId: number;
  razorpayOrderId: string;
  razorpayKey: string;
  amount: number;
  currency: string;
  playerName: string;
  email: string;
  mobileNumber: string;
}

export interface DashboardStats {
  totalMatches: number;
  totalBookings: number;
  totalRevenue: number;
  activeWaitingLists: number;
}
// src/services/api.ts
// REPLACE YOUR EXISTING api.ts WITH THIS FILE

import axios from 'axios';
import { Match, Booking, CreateBookingDTO, BookingResponse, DashboardStats } from '@/types';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add token to requests
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('adminToken');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Handle responses - extract data from backend format
api.interceptors.response.use(
  (response) => {
    // Backend returns: { success: true, message: "...", data: {...} }
    // We extract the data property
    if (response.data && response.data.success && response.data.data !== undefined) {
      return { ...response, data: response.data.data };
    }
    return response;
  },
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('adminToken');
      if (window.location.pathname.startsWith('/admin')) {
        window.location.href = '/admin/login';
      }
    }
    return Promise.reject(error);
  }
);

// ============================================
// PUBLIC API CALLS
// ============================================

export const getUpcomingMatches = async (): Promise<Match[]> => {
  const response = await api.get('/Match/upcoming');
  return response.data;
};

export const getMatchDetails = async (matchId: number): Promise<Match> => {
  const response = await api.get(`/Match/${matchId}/booking-details`);
  return response.data;
};

export const createBooking = async (data: CreateBookingDTO): Promise<BookingResponse> => {
  const response = await api.post('/Booking', data);
  return response.data;
};

export const confirmBooking = async (
  bookingId: number,
  paymentData: {
    razorpayOrderId: string;
    razorpayPaymentId: string;
    razorpaySignature: string;
  }
) => {
  const response = await api.post(`/Booking/${bookingId}/confirm`, paymentData);
  return response.data;
};

export const getBookingById = async (bookingId: number): Promise<Booking> => {
  const response = await api.get(`/Booking/${bookingId}`);
  return response.data;
};

export const getMyBookings = async (email: string): Promise<Booking[]> => {
  const response = await api.get(`/Booking/my-bookings?email=${encodeURIComponent(email)}`);
  return response.data;
};

export const cancelBooking = async (bookingId: number, email: string, reason: string) => {
  const response = await api.post('/Booking/cancel', {
    bookingId,
    email,
    cancellationReason: reason,
  });
  return response.data;
};

// ============================================
// ADMIN API CALLS
// ============================================

export const adminLogin = async (credentials: { username: string; password: string }) => {
  const response = await api.post('/Admin/login', credentials);
  const { token, username, email } = response.data;
  
  // Store token and user info
  localStorage.setItem('adminToken', token);
  localStorage.setItem('adminUser', JSON.stringify({ username, email }));
  
  return response.data;
};

export const adminLogout = () => {
  localStorage.removeItem('adminToken');
  localStorage.removeItem('adminUser');
  window.location.href = '/admin/login';
};

export const isAdminAuthenticated = (): boolean => {
  return !!localStorage.getItem('adminToken');
};

export const getAllMatches = async (): Promise<Match[]> => {
  const response = await api.get('/Match');
  return response.data;
};

export const createMatch = async (matchData: {
  matchDate: string;
  location: string;
  totalSlots: number;
  pricePerSlot: number;
  description: string;
}): Promise<Match> => {
  const response = await api.post('/Match', matchData);
  return response.data;
};

export const updateMatch = async (matchId: number, matchData: any): Promise<Match> => {
  const response = await api.put(`/Match/${matchId}`, matchData);
  return response.data;
};

export const deleteMatch = async (matchId: number): Promise<boolean> => {
  const response = await api.delete(`/Match/${matchId}`);
  return response.data;
};

export const getBookingsForMatch = async (matchId: number): Promise<Booking[]> => {
  const response = await api.get(`/Booking/match/${matchId}`);
  return response.data;
};

// Dashboard stats - mock for now since we don't have this endpoint
export const getDashboardStats = async (): Promise<DashboardStats> => {
  try {
    const matches = await getAllMatches();
    const now = new Date();
    const thisMonth = matches.filter(m => {
      const matchDate = new Date(m.matchDate);
      return matchDate.getMonth() === now.getMonth() && 
             matchDate.getFullYear() === now.getFullYear();
    });

    // Calculate stats from available data
    const totalMatches = thisMonth.length;
    const totalBookings = thisMonth.reduce((sum, m) => sum + (m.totalSlots - m.availableSlots), 0);
    const totalRevenue = thisMonth.reduce((sum, m) => {
      const bookedSlots = m.totalSlots - m.availableSlots;
      return sum + (bookedSlots * m.pricePerSlot);
    }, 0);

    return {
      totalMatches,
      totalBookings,
      totalRevenue,
      activeWaitingLists: 0, // We don't have this data yet
    };
  } catch (error) {
    return {
      totalMatches: 0,
      totalBookings: 0,
      totalRevenue: 0,
      activeWaitingLists: 0,
    };
  }
};

// Recent bookings - we'll need to fetch all bookings and filter
export const getRecentBookings = async (limit: number = 5): Promise<Booking[]> => {
  try {
    // For now, return empty array since we need to implement
    // a proper endpoint for recent bookings across all matches
    return [];
  } catch (error) {
    return [];
  }
};

export default api;
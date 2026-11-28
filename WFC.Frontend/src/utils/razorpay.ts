// src/utils/razorpay.ts
// CREATE THIS FILE

import { BookingResponse } from '@/types';

declare global {
  interface Window {
    Razorpay: any;
  }
}

interface RazorpayCallbacks {
  onSuccess: (response: {
    razorpay_order_id: string;
    razorpay_payment_id: string;
    razorpay_signature: string;
  }) => void;
  onFailure: (error: string) => void;
  onDismiss: () => void;
}

export const loadRazorpayScript = (): Promise<boolean> => {
  return new Promise((resolve) => {
    if (window.Razorpay) {
      resolve(true);
      return;
    }

    const script = document.createElement('script');
    script.src = 'https://checkout.razorpay.com/v1/checkout.js';
    script.onload = () => resolve(true);
    script.onerror = () => resolve(false);
    document.body.appendChild(script);
  });
};

export const initiateRazorpayPayment = async (
  bookingResponse: BookingResponse,
  callbacks: RazorpayCallbacks
) => {
  // Load Razorpay script
  const scriptLoaded = await loadRazorpayScript();
  if (!scriptLoaded) {
    callbacks.onFailure('Failed to load payment gateway. Please refresh and try again.');
    return;
  }

  if (!window.Razorpay) {
    callbacks.onFailure('Payment gateway not available. Please refresh the page.');
    return;
  }

  const options = {
    key: bookingResponse.razorpayKey,
    amount: Math.round(bookingResponse.amount * 100), // Convert to paise
    currency: bookingResponse.currency || 'INR',
    order_id: bookingResponse.razorpayOrderId,
    name: 'WFC Football Club',
    description: 'Match Booking Payment',
    image: '/logo.png', // Optional: Add your logo
    prefill: {
      name: bookingResponse.playerName,
      email: bookingResponse.email,
      contact: bookingResponse.mobileNumber,
    },
    theme: {
      color: '#16a34a', // Green color from your theme
    },
    handler: (response: any) => {
      callbacks.onSuccess({
        razorpay_order_id: response.razorpay_order_id,
        razorpay_payment_id: response.razorpay_payment_id,
        razorpay_signature: response.razorpay_signature,
      });
    },
    modal: {
      ondismiss: () => {
        callbacks.onDismiss();
      },
    },
  };

  try {
    const razorpay = new window.Razorpay(options);
    razorpay.on('payment.failed', (response: any) => {
      callbacks.onFailure(
        response.error?.description || 'Payment failed. Please try again.'
      );
    });
    razorpay.open();
  } catch (error) {
    callbacks.onFailure('Failed to open payment gateway. Please try again.');
  }
};
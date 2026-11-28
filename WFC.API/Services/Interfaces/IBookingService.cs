using WFC.API.Models.DTOs;
using WFC.API.Models.Responses;

namespace WFC.API.Services.Interfaces
{
    public interface IBookingService
    {
        Task<ApiResponse<BookingResponse>> CreateBookingAsync(CreateBookingDTO createBookingDto);
        Task<ApiResponse<BookingDTO>> GetBookingByIdAsync(int bookingId);
        Task<ApiResponse<IEnumerable<BookingDTO>>> GetBookingsByMatchIdAsync(int matchId);
        Task<ApiResponse<IEnumerable<BookingDTO>>> GetMyBookingsAsync(string email);
        Task<ApiResponse<PaymentResponse>> ConfirmBookingAsync(int bookingId, VerifyPaymentDTO verifyPaymentDto);
        Task<ApiResponse<bool>> CancelBookingAsync(CancelBookingDTO cancelBookingDto);
        Task<ApiResponse<bool>> ProcessExpiredBookingsAsync();
    }
}
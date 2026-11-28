using WFC.API.Models.DTOs;
using WFC.API.Models.Responses;

namespace WFC.API.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<ApiResponse<BookingResponse>> CreateOrderAsync(int bookingId);
        Task<ApiResponse<PaymentResponse>> VerifyPaymentAsync(VerifyPaymentDTO verifyPaymentDto);
        Task<ApiResponse<bool>> ProcessRefundAsync(int bookingId, string reason);
        Task<ApiResponse<PaymentDTO>> GetPaymentByOrderIdAsync(string orderId);
    }
}
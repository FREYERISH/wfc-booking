using WFC.API.Models.Entities;

namespace WFC.API.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        Task<Payment> GetByIdAsync(int paymentId);
        Task<Payment> GetByOrderIdAsync(string razorpayOrderId);
        Task<Payment> GetByBookingIdAsync(int bookingId);
        Task<IEnumerable<Payment>> GetAllAsync();
        Task<Payment> CreateAsync(Payment payment);
        Task<Payment> UpdateAsync(Payment payment);
        Task<bool> DeleteAsync(int paymentId);
        Task<IEnumerable<Payment>> GetSuccessfulPaymentsAsync();
        Task<IEnumerable<Payment>> GetFailedPaymentsAsync();
    }
}
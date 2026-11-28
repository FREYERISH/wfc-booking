using Microsoft.EntityFrameworkCore;
using WFC.API.Data;
using WFC.API.Models.Entities;
using WFC.API.Repositories.Interfaces;
using WFC.API.Utilities;

namespace WFC.API.Repositories.Implementations
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Payment> GetByIdAsync(int paymentId)
        {
            return await _context.Payments
                .Include(p => p.Booking)
                .ThenInclude(b => b.Match)
                .FirstOrDefaultAsync(p => p.PaymentId == paymentId);
        }

        public async Task<Payment> GetByOrderIdAsync(string razorpayOrderId)
        {
            return await _context.Payments
                .Include(p => p.Booking)
                .ThenInclude(b => b.Match)
                .FirstOrDefaultAsync(p => p.RazorpayOrderId == razorpayOrderId);
        }

        public async Task<Payment> GetByBookingIdAsync(int bookingId)
        {
            return await _context.Payments
                .Include(p => p.Booking)
                .ThenInclude(b => b.Match)
                .FirstOrDefaultAsync(p => p.BookingId == bookingId);
        }

        public async Task<IEnumerable<Payment>> GetAllAsync()
        {
            return await _context.Payments
                .Include(p => p.Booking)
                .ThenInclude(b => b.Match)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Payment> CreateAsync(Payment payment)
        {
            payment.CreatedAt = DateTime.Now;
            payment.UpdatedAt = DateTime.Now;

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<Payment> UpdateAsync(Payment payment)
        {
            payment.UpdatedAt = DateTime.Now;
            _context.Payments.Update(payment);
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<bool> DeleteAsync(int paymentId)
        {
            var payment = await _context.Payments.FindAsync(paymentId);
            if (payment == null) return false;

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Payment>> GetSuccessfulPaymentsAsync()
        {
            return await _context.Payments
                .Where(p => p.PaymentStatus == Constants.RazorpayStatusCaptured)
                .Include(p => p.Booking)
                .ThenInclude(b => b.Match)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetFailedPaymentsAsync()
        {
            return await _context.Payments
                .Where(p => p.PaymentStatus == Constants.RazorpayStatusFailed)
                .Include(p => p.Booking)
                .ThenInclude(b => b.Match)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }
    }
}
using Microsoft.EntityFrameworkCore.Storage;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Interfaces;

public interface IPaymentRepository
{
    Task<IEnumerable<Payment>> GetAllAsync();

    Task<Payment?> GetByIdAsync(
        int paymentId);

    Task<Payment?> GetByBookingIdAsync(
        int bookingId);

    Task<IEnumerable<Payment>> GetByUserIdAsync(
        int userId);

    Task<IEnumerable<Payment>> GetByOperatorIdAsync(
        int operatorId);

    Task AddAsync(Payment payment);

    Task UpdateAsync(Payment payment);

    Task<IDbContextTransaction>
        BeginTransactionAsync();

    Task SaveChangesAsync();
}
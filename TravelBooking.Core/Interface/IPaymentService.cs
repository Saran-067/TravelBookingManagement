using TravelBooking.Core.DTO.Payment;

namespace TravelBooking.Core.Interface;

public interface IPaymentService
{
    Task<IEnumerable<PaymentDto>> GetAllAsync();

    Task<PaymentDto?> GetByIdAsync(
        int paymentId);

    Task<IEnumerable<PaymentDto>>
        GetMyPaymentsAsync(
            int currentUserId);

    Task<IEnumerable<PaymentDto>>
        GetOperatorPaymentsAsync(
            int currentUserId);

    Task<PaymentDto> CreateAsync(
        int currentUserId,
        CreatePaymentDto dto);

    Task<PaymentDto> UpdateStatusAsync(
        int currentUserId,
        int paymentId,
        UpdatePaymentStatusDto dto);
}
using TravelBooking.Core.DTO.Cancellation;

namespace TravelBooking.Core.Interface;

public interface ICancellationService
{
    Task<IEnumerable<CancellationDto>> GetAllAsync();

    Task<CancellationDto?> GetByIdAsync(
        int cancellationId);

    Task<IEnumerable<CancellationDto>>
        GetMyCancellationsAsync(
            int currentUserId);

    Task<IEnumerable<CancellationDto>>
        GetOperatorCancellationsAsync(
            int currentUserId);

    Task<CancellationDto> RequestAsync(
        int currentUserId,
        CreateCancellationDto dto);

    Task<CancellationDto> ApproveAsync(
        int currentUserId,
        int cancellationId,
        ApproveCancellationDto dto);

    Task<CancellationDto> RejectAsync(
        int currentUserId,
        int cancellationId,
        RejectCancellationDto dto);
}
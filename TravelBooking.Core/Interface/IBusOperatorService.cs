using TravelBooking.Core.DTO.BusOperator;

namespace TravelBooking.Core.Interface;

public interface IBusOperatorService
{
    Task<IEnumerable<BusOperatorDto>> GetAllAsync();

    Task<BusOperatorDto?> GetMyProfileAsync(
        int currentUserId);

    Task<BusOperatorDto> CreateMyProfileAsync(
        int currentUserId,
        CreateBusOperatorDto dto);

    Task<BusOperatorDto> UpdateMyProfileAsync(
        int currentUserId,
        UpdateBusOperatorDto dto);

    Task DeleteMyProfileAsync(
        int currentUserId);
}
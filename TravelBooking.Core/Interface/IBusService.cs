using TravelBooking.Core.DTO.Bus;

namespace TravelBooking.Core.Interface;

public interface IBusService
{
    Task<IEnumerable<BusDto>> GetAllAsync();

    Task<IEnumerable<BusDto>> GetMyBusesAsync(
        int currentUserId);

    Task<BusDto?> GetByIdAsync(int busId);

    Task<BusDto> GetMyBusByIdAsync(
        int currentUserId,
        int busId);

    Task<BusDto> CreateAsync(
        int currentUserId,
        CreateBusDto dto);

    Task<BusDto> UpdateAsync(
        int currentUserId,
        int busId,
        UpdateBusDto dto);

    Task DeleteAsync(
        int currentUserId,
        int busId);
}
using TravelBooking.Core.DTO.BusType;

namespace TravelBooking.Core.Interfaces;

public interface IBusTypeService
{
    Task<IEnumerable<BusTypeDto>> GetAllAsync();

    Task<BusTypeDto?> GetByIdAsync(int busTypeId);

    Task<BusTypeDto> CreateAsync(
        CreateBusType dto);

    Task<BusTypeDto> UpdateAsync(
        int busTypeId,
        UpdateBusTypeDto dto);

    Task DeleteAsync(int busTypeId);
}
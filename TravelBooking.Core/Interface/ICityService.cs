using TravelBooking.Core.DTO.City;

namespace TravelBooking.Core.Interface;

public interface ICityService
{
    Task<IEnumerable<CityDto>> GetAllAsync();

    Task<CityDto?> GetByIdAsync(int cityId);

    Task<CityDto> CreateAsync(
        CreateCityDto dto);

    Task<CityDto> UpdateAsync(
        int cityId,
        UpdateCityDto dto);

    Task DeleteAsync(int cityId);
}
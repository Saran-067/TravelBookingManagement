using TravelBooking.Core.DTO.Route;

namespace TravelBooking.Core.Interface;

public interface IRoutesService
{
    Task<IEnumerable<RouteDto>> GetAllAsync();

    Task<RouteDto?> GetByIdAsync(int routeId);

    Task<RouteDto> CreateAsync(
        CreateRouteDto dto);

    Task<RouteDto> UpdateAsync(
        int routeId,
        UpdateRouteDto dto);

    Task DeleteAsync(int routeId);
}
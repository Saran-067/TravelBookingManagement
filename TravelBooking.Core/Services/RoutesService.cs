using AutoMapper;
using TravelBooking.Core.DTO.Route;
using TravelBooking.Core.Interface;
using TravelBooking.Core.Interfaces;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Core.Services;

public class RoutesService : IRoutesService
{
    private readonly IRoutesRepository
        _routesRepository;

    private readonly ICityRepository
        _cityRepository;

    private readonly IMapper _mapper;

    public RoutesService(
        IRoutesRepository routesRepository,
        ICityRepository cityRepository,
        IMapper mapper)
    {
        _routesRepository = routesRepository;
        _cityRepository = cityRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<RouteDto>>
        GetAllAsync()
    {
        var routes =
            await _routesRepository.GetAllAsync();

        return _mapper.Map<IEnumerable<RouteDto>>(
            routes);
    }

    public async Task<RouteDto?> GetByIdAsync(
        int routeId)
    {
        ValidateRouteId(routeId);

        var route =
            await _routesRepository.GetByIdAsync(
                routeId);

        return route is null
            ? null
            : _mapper.Map<RouteDto>(route);
    }

    public async Task<RouteDto> CreateAsync(
        CreateRouteDto dto)
    {
        await ValidateCitiesAsync(
            dto.SourceCityId,
            dto.DestinationCityId);

        var existingRoute =
            await _routesRepository.GetByCitiesAsync(
                dto.SourceCityId,
                dto.DestinationCityId);

        if (existingRoute is not null)
        {
            throw new InvalidOperationException(
                "A route with the same source and " +
                "destination already exists.");
        }

        var route =
            _mapper.Map<Routes>(dto);

        route.SourceCityId = dto.SourceCityId;
        route.DestinationCityId =
            dto.DestinationCityId;

        route.Distance = dto.Distance;

        route.EstimatedDuration =
            dto.EstimatedDuration?.Trim();

        route.Status =
            string.IsNullOrWhiteSpace(dto.Status)
                ? "Active"
                : NormalizeStatus(dto.Status);

        await _routesRepository.AddAsync(route);
        await _routesRepository.SaveChangesAsync();

        var createdRoute =
            await _routesRepository.GetByIdAsync(
                route.RouteId)
            ?? route;

        return _mapper.Map<RouteDto>(
            createdRoute);
    }

    public async Task<RouteDto> UpdateAsync(
        int routeId,
        UpdateRouteDto dto)
    {
        ValidateRouteId(routeId);

        var route =
            await _routesRepository.GetByIdAsync(
                routeId);

        if (route is null)
        {
            throw new KeyNotFoundException(
                $"Route with ID {routeId} was not found.");
        }

        await ValidateCitiesAsync(
            dto.SourceCityId,
            dto.DestinationCityId);

        var duplicateRoute =
            await _routesRepository.GetByCitiesAsync(
                dto.SourceCityId,
                dto.DestinationCityId);

        if (duplicateRoute is not null &&
            duplicateRoute.RouteId != routeId)
        {
            throw new InvalidOperationException(
                "Another route with the same source " +
                "and destination already exists.");
        }

        _mapper.Map(dto, route);

        route.SourceCityId = dto.SourceCityId;

        route.DestinationCityId =
            dto.DestinationCityId;

        route.Distance = dto.Distance;

        route.EstimatedDuration =
            dto.EstimatedDuration?.Trim();

        route.Status =
            string.IsNullOrWhiteSpace(dto.Status)
                ? route.Status ?? "Active"
                : NormalizeStatus(dto.Status);

        await _routesRepository.UpdateAsync(route);
        await _routesRepository.SaveChangesAsync();

        var updatedRoute =
            await _routesRepository.GetByIdAsync(
                routeId)
            ?? route;

        return _mapper.Map<RouteDto>(
            updatedRoute);
    }

    public async Task DeleteAsync(int routeId)
    {
        ValidateRouteId(routeId);

        var route =
            await _routesRepository.GetByIdAsync(
                routeId);

        if (route is null)
        {
            throw new KeyNotFoundException(
                $"Route with ID {routeId} was not found.");
        }

        await _routesRepository.DeleteAsync(routeId);
        await _routesRepository.SaveChangesAsync();
    }

    private async Task ValidateCitiesAsync(
        int sourceCityId,
        int destinationCityId)
    {
        if (sourceCityId == destinationCityId)
        {
            throw new InvalidOperationException(
                "Source city and destination city " +
                "cannot be the same.");
        }

        var sourceCity =
            await _cityRepository.GetByIdAsync(
                sourceCityId);

        if (sourceCity is null)
        {
            throw new KeyNotFoundException(
                $"Source city with ID {sourceCityId} " +
                "was not found.");
        }

        var destinationCity =
            await _cityRepository.GetByIdAsync(
                destinationCityId);

        if (destinationCity is null)
        {
            throw new KeyNotFoundException(
                $"Destination city with ID " +
                $"{destinationCityId} was not found.");
        }
    }

    private static string NormalizeStatus(
        string status)
    {
        return status.Trim().Equals(
            "Active",
            StringComparison.OrdinalIgnoreCase)
                ? "Active"
                : "Inactive";
    }

    private static void ValidateRouteId(
        int routeId)
    {
        if (routeId <= 0)
        {
            throw new ArgumentException(
                "Route ID must be greater than zero.");
        }
    }
}
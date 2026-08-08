using AutoMapper;
using TravelBooking.Core.DTO.City;
using TravelBooking.Core.Interface;
using TravelBooking.Core.Interfaces;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Core.Services;

public class CityService : ICityService
{
    private readonly ICityRepository _cityRepository;
    private readonly IMapper _mapper;

    public CityService(
        ICityRepository cityRepository,
        IMapper mapper)
    {
        _cityRepository = cityRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CityDto>> GetAllAsync()
    {
        var cities =
            await _cityRepository.GetAllAsync();

        return _mapper.Map<IEnumerable<CityDto>>(cities);
    }

    public async Task<CityDto?> GetByIdAsync(int cityId)
    {
        if (cityId <= 0)
        {
            throw new ArgumentException(
                "City ID must be greater than zero.");
        }

        var city =
            await _cityRepository.GetByIdAsync(cityId);

        return city is null
            ? null
            : _mapper.Map<CityDto>(city);
    }

    public async Task<CityDto> CreateAsync(
        CreateCityDto dto)
    {
        var cityName = dto.CityName.Trim();
        var state = dto.State.Trim();

        var existingCity =
            await _cityRepository.GetByNameAndStateAsync(
                cityName,
                state);

        if (existingCity is not null)
        {
            throw new InvalidOperationException(
                $"{cityName}, {state} already exists.");
        }

        var city = _mapper.Map<City>(dto);

        city.CityName = cityName;
        city.State = state;

        await _cityRepository.AddAsync(city);
        await _cityRepository.SaveChangesAsync();

        return _mapper.Map<CityDto>(city);
    }

    public async Task<CityDto> UpdateAsync(
        int cityId,
        UpdateCityDto dto)
    {
        if (cityId <= 0)
        {
            throw new ArgumentException(
                "City ID must be greater than zero.");
        }

        var city =
            await _cityRepository.GetByIdAsync(cityId);

        if (city is null)
        {
            throw new KeyNotFoundException(
                $"City with ID {cityId} was not found.");
        }

        var cityName = dto.CityName.Trim();
        var state = dto.State.Trim();

        var duplicateCity =
            await _cityRepository.GetByNameAndStateAsync(
                cityName,
                state);

        if (duplicateCity is not null &&
            duplicateCity.CityId != cityId)
        {
            throw new InvalidOperationException(
                $"{cityName}, {state} already exists.");
        }

        _mapper.Map(dto, city);

        city.CityName = cityName;
        city.State = state;

        await _cityRepository.UpdateAsync(city);
        await _cityRepository.SaveChangesAsync();

        return _mapper.Map<CityDto>(city);
    }

    public async Task DeleteAsync(int cityId)
    {
        if (cityId <= 0)
        {
            throw new ArgumentException(
                "City ID must be greater than zero.");
        }

        var city =
            await _cityRepository.GetByIdAsync(cityId);

        if (city is null)
        {
            throw new KeyNotFoundException(
                $"City with ID {cityId} was not found.");
        }

        await _cityRepository.DeleteAsync(cityId);
        await _cityRepository.SaveChangesAsync();
    }
}
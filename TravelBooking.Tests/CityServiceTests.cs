using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Moq;
using TravelBooking.Core.DTO.City;
using TravelBooking.Core.Services;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;
using Xunit;

namespace TravelBooking.Tests;

public class CityServiceTests
{
    private readonly Mock<ICityRepository> _cityRepoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly CityService _cityService;

    public CityServiceTests()
    {
        _cityRepoMock = new Mock<ICityRepository>();
        _mapperMock = new Mock<IMapper>();
        _cityService = new CityService(_cityRepoMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedCityDtos()
    {
        // Arrange
        var cities = new List<City>
        {
            new City { CityId = 1, CityName = "Chennai", State = "TN" },
            new City { CityId = 2, CityName = "Bangalore", State = "KA" }
        };

        var cityDtos = new List<CityDto>
        {
            new CityDto { CityId = 1, CityName = "Chennai", State = "TN" },
            new CityDto { CityId = 2, CityName = "Bangalore", State = "KA" }
        };

        _cityRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(cities);
        _mapperMock.Setup(m => m.Map<IEnumerable<CityDto>>(cities)).Returns(cityDtos);

        // Act
        var result = await _cityService.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, ((List<CityDto>)result).Count);
        _cityRepoMock.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ValidCity_AddsAndReturnsCityDto()
    {
        // Arrange
        var createDto = new CreateCityDto { CityName = "Hyderabad", State = "TS" };
        var cityEntity = new City { CityId = 10, CityName = "Hyderabad", State = "TS" };
        var expectedDto = new CityDto { CityId = 10, CityName = "Hyderabad", State = "TS" };

        _cityRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<City>());
        _mapperMock.Setup(m => m.Map<City>(createDto)).Returns(cityEntity);
        _cityRepoMock.Setup(r => r.AddAsync(cityEntity)).Returns(Task.CompletedTask);
        _cityRepoMock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
        _cityRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(cityEntity);
        _mapperMock.Setup(m => m.Map<CityDto>(cityEntity)).Returns(expectedDto);

        // Act
        var result = await _cityService.CreateAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Hyderabad", result.CityName);
        _cityRepoMock.Verify(r => r.AddAsync(cityEntity), Times.Once);
        _cityRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}

import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { TravelService } from './travel.service';
import { City, RouteModel } from '../models/models';

describe('TravelService', () => {
  let service: TravelService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [TravelService],
    });

    service = TestBed.inject(TravelService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should fetch cities list from API', () => {
    const mockCities: City[] = [
      { cityId: 1, cityName: 'Chennai', state: 'Tamil Nadu' },
      { cityId: 2, cityName: 'Bangalore', state: 'Karnataka' },
    ];

    service.getCities().subscribe((cities) => {
      expect(cities.length).toBe(2);
      expect(cities[0].cityName).toBe('Chennai');
    });

    const req = httpMock.expectOne('https://localhost:44344/api/Cities');
    expect(req.request.method).toBe('GET');
    req.flush(mockCities);
  });

  it('should post new city to API', () => {
    const newCity = { cityName: 'Hyderabad', state: 'Telangana' };
    const mockCreatedCity: City = { cityId: 3, cityName: 'Hyderabad', state: 'Telangana' };

    service.createCity(newCity).subscribe((city) => {
      expect(city.cityId).toBe(3);
      expect(city.cityName).toBe('Hyderabad');
    });

    const req = httpMock.expectOne('https://localhost:44344/api/Cities');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(newCity);
    req.flush(mockCreatedCity);
  });

  it('should post new route to API', () => {
    const newRoute = {
      sourceCityId: 1,
      destinationCityId: 2,
      distance: 350,
      estimatedDuration: '06:30:00',
      status: 'Active',
    };

    const mockCreatedRoute: RouteModel = {
      routeId: 10,
      ...newRoute,
    };

    service.createRoute(newRoute).subscribe((route) => {
      expect(route.routeId).toBe(10);
      expect(route.distance).toBe(350);
    });

    const req = httpMock.expectOne('https://localhost:44344/api/Routes');
    expect(req.request.method).toBe('POST');
    req.flush(mockCreatedRoute);
  });
});

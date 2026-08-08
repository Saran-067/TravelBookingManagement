import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  User,
  City,
  BusType,
  RouteModel,
  Bus,
  MasterSeat,
  Schedule,
  ScheduleSeat,
  CreateBookingRequest,
  Booking,
  CreatePaymentRequest,
  Payment,
  CreateCancellationRequest,
  Cancellation,
  Review,
  BusOperatorProfile,
} from '../models/models';

@Injectable({
  providedIn: 'root',
})
export class TravelService {
  private http = inject(HttpClient);
  private readonly baseUrl = 'https://localhost:44344/api';

  // --- City Endpoints ---
  getCities(): Observable<City[]> {
    return this.http.get<City[]>(`${this.baseUrl}/Cities`);
  }

  createCity(dto: { cityName: string; state: string }): Observable<City> {
    return this.http.post<City>(`${this.baseUrl}/Cities`, dto);
  }

  updateCity(cityId: number, dto: { cityName: string; state: string }): Observable<City> {
    return this.http.put<City>(`${this.baseUrl}/Cities/${cityId}`, dto);
  }

  deleteCity(cityId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/Cities/${cityId}`);
  }

  // --- BusType Endpoints ---
  getBusTypes(): Observable<BusType[]> {
    return this.http.get<BusType[]>(`${this.baseUrl}/BusTypes`);
  }

  createBusType(dto: { busTypeName: string }): Observable<BusType> {
    return this.http.post<BusType>(`${this.baseUrl}/BusTypes`, dto);
  }

  updateBusType(busTypeId: number, dto: { busTypeName: string }): Observable<BusType> {
    return this.http.put<BusType>(`${this.baseUrl}/BusTypes/${busTypeId}`, dto);
  }

  deleteBusType(busTypeId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/BusTypes/${busTypeId}`);
  }

  // --- Routes Endpoints ---
  getRoutes(): Observable<RouteModel[]> {
    return this.http.get<RouteModel[]>(`${this.baseUrl}/Routes`);
  }

  createRoute(dto: {
    sourceCityId: number;
    destinationCityId: number;
    distance: number;
    estimatedDuration: string;
    status: string;
  }): Observable<RouteModel> {
    return this.http.post<RouteModel>(`${this.baseUrl}/Routes`, dto);
  }

  updateRoute(
    routeId: number,
    dto: {
      sourceCityId: number;
      destinationCityId: number;
      distance: number;
      estimatedDuration: string;
      status: string;
    }
  ): Observable<RouteModel> {
    return this.http.put<RouteModel>(`${this.baseUrl}/Routes/${routeId}`, dto);
  }

  deleteRoute(routeId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/Routes/${routeId}`);
  }

  // --- Buses Endpoints ---
  getBuses(): Observable<Bus[]> {
    return this.http.get<Bus[]>(`${this.baseUrl}/Buses`);
  }

  getMyBuses(): Observable<Bus[]> {
    return this.http.get<Bus[]>(`${this.baseUrl}/Buses/my-buses`);
  }

  createBus(dto: {
    operatorId?: number;
    busTypeId: number;
    registrationNumber: string;
    status: string;
    totalSeat: number;
  }): Observable<Bus> {
    return this.http.post<Bus>(`${this.baseUrl}/Buses`, dto);
  }

  updateBus(busId: number, dto: { busTypeId: number; registrationNumber: string; status: string; totalSeat: number }): Observable<Bus> {
    return this.http.put<Bus>(`${this.baseUrl}/Buses/${busId}`, dto);
  }

  // --- Seats Endpoints ---
  createMasterSeat(dto: { busId: number; seatNumber: string; seatType: string; seatStatus: string; fare: number }): Observable<MasterSeat> {
    return this.http.post<MasterSeat>(`${this.baseUrl}/Seats`, dto);
  }

  getSeatsByBus(busId: number): Observable<MasterSeat[]> {
    return this.http.get<MasterSeat[]>(`${this.baseUrl}/Seats/bus/${busId}`);
  }

  // --- Schedules Endpoints ---
  getSchedules(): Observable<Schedule[]> {
    return this.http.get<Schedule[]>(`${this.baseUrl}/Schedules`);
  }

  getMySchedules(): Observable<Schedule[]> {
    return this.http.get<Schedule[]>(`${this.baseUrl}/Schedules/my-schedules`);
  }

  createSchedule(dto: {
    busId: number;
    routeId: number;
    driverId: number;
    departureDateTime: string;
    arrivalDateTime: string;
    scheduleStatus: string;
  }): Observable<Schedule> {
    return this.http.post<Schedule>(`${this.baseUrl}/Schedules`, dto);
  }

  // --- ScheduleSeats Endpoints ---
  getAvailableScheduleSeats(scheduleId: number): Observable<ScheduleSeat[]> {
    return this.http.get<ScheduleSeat[]>(`${this.baseUrl}/ScheduleSeats/schedule/${scheduleId}/available`);
  }

  createScheduleSeatsFromBus(scheduleId: number): Observable<ScheduleSeat[]> {
    return this.http.post<ScheduleSeat[]>(`${this.baseUrl}/ScheduleSeats/schedule/${scheduleId}/create-from-bus`, {});
  }

  // --- Bookings Endpoints ---
  createBooking(dto: CreateBookingRequest): Observable<Booking> {
    return this.http.post<Booking>(`${this.baseUrl}/Bookings`, dto);
  }

  getMyBookings(): Observable<Booking[]> {
    return this.http.get<Booking[]>(`${this.baseUrl}/Bookings/my-bookings`);
  }

  getMyBookingById(bookingId: number): Observable<Booking> {
    return this.http.get<Booking>(`${this.baseUrl}/Bookings/my-bookings/${bookingId}`);
  }

  getOperatorBookings(): Observable<Booking[]> {
    return this.http.get<Booking[]>(`${this.baseUrl}/Bookings/operator-bookings`);
  }

  getAllBookingsAdmin(): Observable<Booking[]> {
    return this.http.get<Booking[]>(`${this.baseUrl}/Bookings`);
  }

  // --- Payments Endpoints ---
  createPayment(dto: CreatePaymentRequest): Observable<Payment> {
    return this.http.post<Payment>(`${this.baseUrl}/Payments`, dto);
  }

  getMyPayments(): Observable<Payment[]> {
    return this.http.get<Payment[]>(`${this.baseUrl}/Payments/my-payments`);
  }

  getOperatorPayments(): Observable<Payment[]> {
    return this.http.get<Payment[]>(`${this.baseUrl}/Payments/operator-payments`);
  }

  getAllPaymentsAdmin(): Observable<Payment[]> {
    return this.http.get<Payment[]>(`${this.baseUrl}/Payments`);
  }

  updatePaymentStatus(paymentId: number, dto: { paymentStatus: string; transactionId: string }): Observable<Payment> {
    return this.http.put<Payment>(`${this.baseUrl}/Payments/${paymentId}/status`, dto);
  }

  // --- Cancellations Endpoints ---
  requestCancellation(dto: CreateCancellationRequest): Observable<Cancellation> {
    return this.http.post<Cancellation>(`${this.baseUrl}/Cancellations/request`, dto);
  }

  getMyCancellations(): Observable<Cancellation[]> {
    return this.http.get<Cancellation[]>(`${this.baseUrl}/Cancellations/my-cancellations`);
  }

  getOperatorCancellations(): Observable<Cancellation[]> {
    return this.http.get<Cancellation[]>(`${this.baseUrl}/Cancellations/operator-cancellations`);
  }

  getAllCancellationsAdmin(): Observable<Cancellation[]> {
    return this.http.get<Cancellation[]>(`${this.baseUrl}/Cancellations`);
  }

  approveCancellation(cancellationId: number, dto: { refundAmount: number; refundMethod: string; transactionId: string }): Observable<Cancellation> {
    return this.http.put<Cancellation>(`${this.baseUrl}/Cancellations/${cancellationId}/approve`, dto);
  }

  rejectCancellation(cancellationId: number, dto: { rejectionReason: string }): Observable<Cancellation> {
    return this.http.put<Cancellation>(`${this.baseUrl}/Cancellations/${cancellationId}/reject`, dto);
  }

  // --- Reviews Endpoints ---
  createReview(dto: { bookingId: number; rating: number; comments: string }): Observable<Review> {
    return this.http.post<Review>(`${this.baseUrl}/Reviews`, dto);
  }

  getMyReviews(): Observable<Review[]> {
    return this.http.get<Review[]>(`${this.baseUrl}/Reviews/my-reviews`);
  }

  getOperatorReviews(): Observable<Review[]> {
    return this.http.get<Review[]>(`${this.baseUrl}/Reviews/operator-reviews`);
  }

  updateReview(reviewId: number, dto: { rating: number; comments: string }): Observable<Review> {
    return this.http.put<Review>(`${this.baseUrl}/Reviews/${reviewId}`, dto);
  }

  deleteReview(reviewId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/Reviews/${reviewId}`);
  }

  // --- Users & Operators Management ---
  getAllUsers(): Observable<User[]> {
    return this.http.get<User[]>(`${this.baseUrl}/Users`);
  }

  getUserById(userId: number): Observable<User> {
    return this.http.get<User>(`${this.baseUrl}/Users/${userId}`);
  }

  createBusOperatorUser(dto: any): Observable<User> {
    return this.http.post<User>(`${this.baseUrl}/Users/busoperators/create`, dto);
  }

  createDriverUser(dto: any): Observable<User> {
    return this.http.post<User>(`${this.baseUrl}/Users/driver/create`, dto);
  }

  updateUser(userId: number, dto: any): Observable<User> {
    return this.http.put<User>(`${this.baseUrl}/Users/${userId}`, dto);
  }

  toggleUserActiveStatus(userId: number): Observable<void> {
    return this.http.patch<void>(`${this.baseUrl}/Users/${userId}`, {});
  }

  // --- BusOperator Profile ---
  getMyOperatorProfile(): Observable<BusOperatorProfile> {
    return this.http.get<BusOperatorProfile>(`${this.baseUrl}/BusOperators/my-profile`);
  }

  updateMyOperatorProfile(dto: { operatorName: string; phone: string; address: string }): Observable<BusOperatorProfile> {
    return this.http.put<BusOperatorProfile>(`${this.baseUrl}/BusOperators/my-profile`, dto);
  }
}

export interface User {
  userId: number;
  roleId: number;
  name: string;
  email: string;
  phone?: string;
  gender?: string;
  address?: string;
  isActive: boolean;
}

export interface AuthResponse {
  token: string;
  expiration: string;
  user: User;
}

export interface City {
  cityId: number;
  cityName: string;
  state: string;
}

export interface BusType {
  busTypeId: number;
  busTypeName: string;
}

export interface RouteModel {
  routeId: number;
  sourceCityId: number;
  sourceCityName?: string;
  destinationCityId: number;
  destinationCityName?: string;
  distance: number;
  estimatedDuration: string;
  status: string;
}

export interface Bus {
  busId: number;
  operatorId: number;
  operatorName?: string;
  busTypeId: number;
  busTypeName?: string;
  registrationNumber: string;
  status: string;
  totalSeat: number;
}

export interface MasterSeat {
  busId: number;
  seatNumber: string;
  seatType: string;
  seatStatus: string;
  fare: number;
}

export interface Schedule {
  scheduleId: number;
  busId: number;
  registrationNumber?: string;
  routeId: number;
  sourceCityName?: string;
  destinationCityName?: string;
  driverId: number;
  driverName?: string;
  departureDateTime: string;
  arrivalDateTime: string;
  scheduleStatus: string;
}

export interface ScheduleSeat {
  scheduleId: number;
  busId: number;
  seatNumber: string;
  seatStatus: string;
  fare: number;
}

export interface BookingSeatRequest {
  seatNumber: string;
  passengerName: string;
  age: number;
  gender: string;
}

export interface BookingSeatResponse {
  bookingId: number;
  scheduleId: number;
  busId: number;
  seatNumber: string;
  passengerName: string;
  age: number;
  gender: string;
  fare: number;
}

export interface CreateBookingRequest {
  scheduleId: number;
  seats: BookingSeatRequest[];
}

export interface Booking {
  bookingId: number;
  userId: number;
  scheduleId: number;
  bookingDate: string;
  bookingStatus: string;
  totalAmount: number;
  noOfSeats: number;
  seats?: BookingSeatResponse[];
}

export interface CreatePaymentRequest {
  bookingId: number;
  paymentMethod: string;
  transactionId: string;
}

export interface Payment {
  paymentId: number;
  bookingId: number;
  amount: number;
  paymentMethod: string;
  transactionId: string;
  paymentStatus: string;
  paymentDate: string;
}

export interface CreateCancellationRequest {
  bookingId: number;
  cancelReason: string;
}

export interface Cancellation {
  cancellationId: number;
  bookingId: number;
  cancelReason: string;
  refundAmount: number | null;
  cancellationDate: string;
  refundDate: string | null;
  status: string;
  refundMethod: string | null;
  transactionId: string | null;
}

export interface Review {
  reviewId: number;
  bookingId: number;
  userId: number;
  rating: number;
  comments: string;
  reviewDate: string;
}

export interface BusOperatorProfile {
  operatorId: number;
  userId: number;
  operatorName: string;
  phone: string;
  address: string;
  status: string;
}

using AutoMapper;
using TravelBooking.Core.DTO;
using TravelBooking.Core.DTO.Booking;
using TravelBooking.Core.DTO.BookingSeat;
using TravelBooking.Core.DTO.Bus;
using TravelBooking.Core.DTO.BusOperator;
using TravelBooking.Core.DTO.BusType;
using TravelBooking.Core.DTO.Cancellation;
using TravelBooking.Core.DTO.City;
using TravelBooking.Core.DTO.Payment;
using TravelBooking.Core.DTO.Review;
using TravelBooking.Core.DTO.Role;
using TravelBooking.Core.DTO.Route;
using TravelBooking.Core.DTO.Schedule;
using TravelBooking.Core.DTO.ScheduleSeats;
using TravelBooking.Core.DTO.Seat;
using TravelBooking.Core.DTO.User;
using TravelBooking.Infra.Models;

namespace TravelBooking.Core.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            ConfigureRole();
            ConfigureUser();
            ConfigureCity();
            ConfigureBusOperator();
            ConfigureBusType();
            ConfigureRoute();
            ConfigureBus();
            ConfigureSchedule();
            ConfigureSeat();
            ConfigureBooking();
            ConfigureScheduleSeat();
            ConfigurePayment();
            ConfigureCancellation();
            ConfigureReview();

        }

        private void ConfigureRole()
        {

            CreateMap<Role, RoleDto>();


            CreateMap<CreateRoleDto, Role>()
                .ForMember(
                    destination => destination.RoleId,
                    option => option.Ignore())
                .ForMember(
                    destination => destination.RoleName,
                    option => option.MapFrom(
                        source => source.RoleName.Trim()));


            CreateMap<UpdateRoleDto, Role>()
                .ForMember(
                    destination => destination.RoleId,
                    option => option.Ignore())
                .ForMember(
                    destination => destination.RoleName,
                    option => option.MapFrom(
                        source => source.RoleName.Trim()));
        }
        private void ConfigureUser()
        {
            CreateMap<RegisterUserDto, User>()
                .ForMember(
                    destination => destination.UserId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.PasswordHash,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.IsActive,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.CreatedDate,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.UpdatedDate,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Role,
                    options => options.Ignore());

            CreateMap<CreateUserDto, User>()
                .ForMember(
                    destination => destination.UserId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.PasswordHash,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.IsActive,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.CreatedDate,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.UpdatedDate,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Role,
                    options => options.Ignore());

            CreateMap<UpdateUserDto, User>()
                .ForMember(
                    destination => destination.UserId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.RoleId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.PasswordHash,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.CreatedDate,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.UpdatedDate,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Role,
                    options => options.Ignore());

            CreateMap<User, UserDto>();
        }
        private void ConfigureCity()
        {
            CreateMap<CreateCityDto, City>()
                .ForMember(
                    destination => destination.CityId,
                    options => options.Ignore());

            CreateMap<UpdateCityDto, City>()
                .ForMember(
                    destination => destination.CityId,
                    options => options.Ignore());

            CreateMap<City, CityDto>();
        }

        private void ConfigureBusOperator()
        {
            CreateMap<CreateBusOperatorDto, BusOperator>()
                .ForMember(
                    destination => destination.OperatorId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.UserId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Status,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Buses,
                    options => options.Ignore());

            CreateMap<UpdateBusOperatorDto, BusOperator>()
                .ForMember(
                    destination => destination.OperatorId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.UserId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Status,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Buses,
                    options => options.Ignore());

            CreateMap<BusOperator, BusOperatorDto>();
        }

        private void ConfigureBusType()
        {
            CreateMap<CreateBusType, BusType>()
                .ForMember(
                    destination => destination.BusTypeId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Buses,
                    options => options.Ignore());

            CreateMap<UpdateBusTypeDto, BusType>()
                .ForMember(
                    destination => destination.BusTypeId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Buses,
                    options => options.Ignore());

            CreateMap<BusType, BusTypeDto>();
        }

        private void ConfigureRoute()
        {
            CreateMap<CreateRouteDto, Routes>()
                .ForMember(
                    destination => destination.RouteId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.SourceCity,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.DestinationCity,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Schedules,
                    options => options.Ignore());

            CreateMap<UpdateRouteDto, Routes>()
                .ForMember(
                    destination => destination.RouteId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.SourceCity,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.DestinationCity,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Schedules,
                    options => options.Ignore());

            CreateMap<Routes, RouteDto>()
                .ForMember(
                    destination => destination.SourceCityName,
                    options => options.MapFrom(source =>
                        source.SourceCity != null
                            ? source.SourceCity.CityName
                            : string.Empty))
                .ForMember(
                    destination =>
                        destination.DestinationCityName,
                    options => options.MapFrom(source =>
                        source.DestinationCity != null
                            ? source.DestinationCity.CityName
                            : string.Empty));
        }

        private void ConfigureBus()
        {
            CreateMap<CreateBusDto, Bus>()
                .ForMember(
                    destination => destination.BusId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.OperatorId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Operator,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.BusType,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Schedules,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Seats,
                    options => options.Ignore());

            CreateMap<UpdateBusDto, Bus>()
                .ForMember(
                    destination => destination.BusId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.OperatorId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Operator,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.BusType,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Schedules,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Seats,
                    options => options.Ignore());

            CreateMap<Bus, BusDto>()
                .ForMember(
                    destination => destination.OperatorName,
                    options => options.MapFrom(source =>
                        source.Operator != null
                            ? source.Operator.OperatorName
                            : string.Empty))
                .ForMember(
                    destination => destination.BusTypeName,
                    options => options.MapFrom(source =>
                        source.BusType != null
                            ? source.BusType.BusTypeName
                            : string.Empty));
        }
        private void ConfigureSchedule()
        {
            CreateMap<CreateScheduleDto, Schedule>()
                .ForMember(
                    destination => destination.ScheduleId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Bus,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Driver,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Route,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Bookings,
                    options => options.Ignore());

            CreateMap<UpdateScheduleDto, Schedule>()
                .ForMember(
                    destination => destination.ScheduleId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Bus,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Driver,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Route,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Bookings,
                    options => options.Ignore());

            CreateMap<Schedule, ScheduleDto>()
                .ForMember(
                    destination =>
                        destination.RegistrationNumber,
                    options => options.MapFrom(source =>
                        source.Bus != null
                            ? source.Bus.RegistrationNumber
                            : string.Empty))
                .ForMember(
                    destination =>
                        destination.SourceCityName,
                    options => options.MapFrom(source =>
                        source.Route != null &&
                        source.Route.SourceCity != null
                            ? source.Route.SourceCity.CityName
                            : string.Empty))
                .ForMember(
                    destination =>
                        destination.DestinationCityName,
                    options => options.MapFrom(source =>
                        source.Route != null &&
                        source.Route.DestinationCity != null
                            ? source.Route
                                .DestinationCity.CityName
                            : string.Empty))
                .ForMember(
                    destination => destination.DriverName,
                    options => options.MapFrom(source =>
                        source.Driver != null
                            ? source.Driver.Name
                            : string.Empty));
        }

        private void ConfigureBooking()
        {
            CreateMap<Booking, BookingDto>()
                .ForMember(
                    destination => destination.Seats,
                    options => options.MapFrom(source =>
                        source.BookingSeats));

            CreateMap<BookingSeat, BookingSeatDto>();

            CreateMap<CreateBookingSeatDto, BookingSeat>()
                .ForMember(
                    destination => destination.BookingId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.ScheduleId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.BusId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.SeatNumber,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Fare,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Booking,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.ScheduleSeat,
                    options => options.Ignore());
        }
        private void ConfigureSeat()
        {
            CreateMap<CreateSeatDto, Seat>()
                .ForMember(
                    destination => destination.Bus,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.ScheduleSeats,
                    options => options.Ignore());

            CreateMap<UpdateSeatDto, Seat>()
                .ForMember(
                    destination => destination.BusId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.SeatNumber,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Bus,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.ScheduleSeats,
                    options => options.Ignore());

            CreateMap<Seat, SeatDto>();
        }

        private void ConfigureScheduleSeat()
        {
            CreateMap<CreateScheduleSeatDto, ScheduleSeat>()
                .ForMember(
                    destination => destination.Schedule,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Seat,
                    options => options.Ignore())
                .ForMember(
                    destination =>
                        destination.BookingSeats,
                    options => options.Ignore());

            CreateMap<UpdateScheduleSeatDto, ScheduleSeat>()
                .ForMember(
                    destination =>
                        destination.ScheduleId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.BusId,
                    options => options.Ignore())
                .ForMember(
                    destination =>
                        destination.SeatNumber,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Schedule,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Seat,
                    options => options.Ignore())
                .ForMember(
                    destination =>
                        destination.BookingSeats,
                    options => options.Ignore());

            CreateMap<ScheduleSeat, ScheduleSeatDto>();
        }

        private void ConfigurePayment()
        {
            CreateMap<Payment, PaymentDto>();

            CreateMap<CreatePaymentDto, Payment>()
                .ForMember(
                    destination => destination.PaymentId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Amount,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.PaymentStatus,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.PaymentDate,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Booking,
                    options => options.Ignore());

            CreateMap<UpdatePaymentStatusDto, Payment>()
                .ForMember(
                    destination => destination.PaymentId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.BookingId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Amount,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.PaymentMethod,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.PaymentDate,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Booking,
                    options => options.Ignore());
        }

        private void ConfigureCancellation()
        {
            CreateMap<Cancellation, CancellationDto>();

            CreateMap<CreateCancellationDto, Cancellation>()
                .ForMember(
                    destination => destination.CancellationId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.RefundAmount,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.CancellationDate,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.RefundDate,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Status,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.RefundMethod,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.TransactionId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Booking,
                    options => options.Ignore());

            CreateMap<ApproveCancellationDto, Cancellation>()
                .ForMember(
                    destination => destination.CancellationId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.BookingId,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.CancelReason,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.CancellationDate,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.RefundDate,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Status,
                    options => options.Ignore())
                .ForMember(
                    destination => destination.Booking,
                    options => options.Ignore());

            CreateMap<RejectCancellationDto, Cancellation>()
                .ForAllMembers(
                    options => options.Ignore());
        }

        private void ConfigureReview()

        {

            CreateMap<Review, ReviewDto>();

        }
    }
}






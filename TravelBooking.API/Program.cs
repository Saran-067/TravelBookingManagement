using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using TravelBooking.API.Middleware;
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
using TravelBooking.Core.Interface;
using TravelBooking.Core.Interfaces;
using TravelBooking.Core.Mapping;
using TravelBooking.Core.Services;
using TravelBooking.Core.Validator.Booking;
using TravelBooking.Core.Validator.Bus;
using TravelBooking.Core.Validator.BusOperator;
using TravelBooking.Core.Validator.BusType;
using TravelBooking.Core.Validator.Cancellation;
using TravelBooking.Core.Validator.City;
using TravelBooking.Core.Validator.Payment;
using TravelBooking.Core.Validator.Review;
using TravelBooking.Core.Validator.Role;
using TravelBooking.Core.Validator.Routes;
using TravelBooking.Core.Validator.Schedule;
using TravelBooking.Core.Validator.ScheduleSeat;
using TravelBooking.Core.Validator.Seat;
using TravelBooking.Core.Validators;
using TravelBooking.Core.Validators.Role;
using TravelBooking.Infra.Data;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;
using TravelBooking.Infra.Repositories;
using TravelBooking.Infra.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});



builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ApplicationDbContext>(opt =>
 opt.UseSqlServer(
     builder.Configuration.GetConnectionString("SQLServerConnection"))
 );

builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);

builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IValidator<CreateRoleDto>, CreateRoleDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateRoleDto>, UpdateRoleDtoValidator>();
builder.Services.AddScoped<IRoleService, RoleService>();

builder.Services.AddScoped<
    IUserRepository,
    UserRepository>();

builder.Services.AddScoped<
    IAuthService,
    AuthService>();

builder.Services.AddScoped<
    IUserService,
    UserService>();

builder.Services.AddScoped<
    IPasswordHasher<User>,
    PasswordHasher<User>>();

builder.Services.AddScoped<
    IValidator<RegisterUserDto>,
    RegisterUserDtoValidator>();

builder.Services.AddScoped<
    IValidator<LoginDto>,
    LoginDtoValidator>();

builder.Services.AddScoped<
    IValidator<CreateUserDto>,
    CreateUserDtoValidator>();

builder.Services.AddScoped<
    IValidator<UpdateUserDto>,
    UpdateUserDtoValidator>();

builder.Services.AddScoped<
    ICityRepository,
    CityRepository>();

builder.Services.AddScoped<
    ICityService,
    CityService>();

builder.Services.AddScoped<
    IValidator<CreateCityDto>,
    CreateCityDtoValidator>();

builder.Services.AddScoped<
    IValidator<UpdateCityDto>,
    UpdateCityDtoValidator>();

builder.Services.AddScoped<
    IRoutesRepository,
    RoutesRepository>();

builder.Services.AddScoped<
    IValidator<CreateRouteDto>,
    CreateRouteDtoValidator>();

builder.Services.AddScoped<
    IValidator<UpdateRouteDto>,
    UpdateRouteDtoValidator>();

builder.Services.AddScoped<
    IRoutesService,
    RoutesService>();


builder.Services.AddScoped<IBusOperatorService, BusOperatorService>();
builder.Services.AddScoped<IBusOperatorRepository, BusOperatorRepository>();
builder.Services.AddScoped<
IValidator<CreateBusOperatorDto>,
CreateBusOperatorDtoValidator>();

builder.Services.AddScoped<

IValidator<UpdateBusOperatorDto>,

UpdateBusOperatorDtoValidator>();

builder.Services.AddScoped<
    IBusTypeRepository,
    BusTypeRepository>();

builder.Services.AddScoped<
    IBusTypeService,
    BusTypeService>();

builder.Services.AddScoped<
    IValidator<CreateBusType>,
    CreateBusTypeValidator>();

builder.Services.AddScoped<
    IValidator<UpdateBusTypeDto>,
    UpdateBusTypeDtoValidator>();


builder.Services.AddScoped<
    IBusRepository,
    BusRepository>();

builder.Services.AddScoped<
    IBusService,
    BusService>();

builder.Services.AddScoped<
    ISeatRepository,
    SeatRepository>();

builder.Services.AddScoped<
    ISeatService,
    SeatService>();

builder.Services.AddScoped<
    IValidator<CreateSeatDto>,
    CreateSeatDtoValidator>();

builder.Services.AddScoped<
    IValidator<UpdateSeatDto>,
    UpdateSeatDtoValidator>();

builder.Services.AddScoped<
    IValidator<CreateBusDto>,
    CreateBusDtoValidator>();

builder.Services.AddScoped<
    IValidator<UpdateBusDto>,
    UpdateBusDtoValidator>();

builder.Services.AddScoped<
    IScheduleRepository,
    ScheduleRepository>();

builder.Services.AddScoped<
    IScheduleService,
    ScheduleService>();

builder.Services.AddScoped<
    IValidator<CreateScheduleDto>,
    CreateScheduleDtoValidator>();

builder.Services.AddScoped<
    IValidator<UpdateScheduleDto>,
    UpdateScheduleDtoValidator>();

builder.Services.AddScoped<
    IScheduleSeatRepository,
    ScheduleSeatRepository>();

builder.Services.AddScoped<
    IScheduleSeatService,
    ScheduleSeatService>();

builder.Services.AddScoped<
    IValidator<CreateScheduleSeatDto>,
    CreateScheduleSeatDtoValidator>();

builder.Services.AddScoped<
    IValidator<UpdateScheduleSeatDto>,
    UpdateScheduleSeatDtoValidator>();
// Booking repository
builder.Services.AddScoped<
    IBookingRepository,
    BookingRepository>();

// ScheduleSeat repository used during booking
builder.Services.AddScoped<
    IScheduleSeatRepository,
    ScheduleSeatRepository>();

// Booking service
builder.Services.AddScoped<
    IBookingService,
    BookingService>();

// Booking validators
builder.Services.AddScoped<
    IValidator<CreateBookingDto>,
    CreateBookingDtoValidator>();

builder.Services.AddScoped<
    IValidator<CreateBookingSeatDto>,
    CreateBookingSeatDtoValidator>();

builder.Services.AddScoped<
    IValidator<UpdateBookingDto>,
    UpdateBookingDtoValidator>();


builder.Services.AddScoped<
    IPaymentRepository,
    PaymentRepository>();

builder.Services.AddScoped<
    IPaymentService,
    PaymentService>();

builder.Services.AddScoped<
    IValidator<CreatePaymentDto>,
    CreatePaymentDtoValidator>();

builder.Services.AddScoped<
    IValidator<UpdatePaymentStatusDto>,
    UpdatePaymentStatusDtoValidator>();


builder.Services.AddScoped<
    ICancellationRepository,
    CancellationRepository>();

builder.Services.AddScoped<
    ICancellationService,
    CancellationService>();

builder.Services.AddScoped<
    IValidator<CreateCancellationDto>,
    CreateCancellationDtoValidator>();

builder.Services.AddScoped<
    IValidator<ApproveCancellationDto>,
    ApproveCancellationDtoValidator>();

builder.Services.AddScoped<
    IValidator<RejectCancellationDto>,
    RejectCancellationDtoValidator>();


builder.Services.AddScoped<
    IReviewRepository,
    ReviewRepository>();

builder.Services.AddScoped<
    IReviewService,
    ReviewService>();

builder.Services.AddScoped<
    IValidator<CreateReviewDto>,
    CreateReviewDtoValidator>();

builder.Services.AddScoped<
    IValidator<UpdateReviewDto>,
    UpdateReviewDtoValidator>();


Log.Logger = new LoggerConfiguration()
    .WriteTo.File("Logs/app.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();
builder.Host.UseSerilog();

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)

        .AddJwtBearer(options =>

        {

            options.TokenValidationParameters =

            new TokenValidationParameters

            {

                ValidateIssuer = true,

                ValidateAudience = true,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                ValidIssuer =

                    builder.Configuration["Jwt:Issuer"],

                ValidAudience =

                    builder.Configuration["Jwt:Audience"],

                IssuerSigningKey =

                    new SymmetricSecurityKey(

                        Encoding.UTF8.GetBytes(

                        builder.Configuration["Jwt:Key"]!)

                    )

            };

        });



builder.Services.AddAuthentication();


var app = builder.Build();




// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();



using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Moq;
using TravelBooking.Core.DTO.Payment;
using TravelBooking.Core.Services;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;
using Xunit;

namespace TravelBooking.Tests;

public class PaymentServiceTests
{
    private readonly Mock<IPaymentRepository> _paymentRepoMock;
    private readonly Mock<IBookingRepository> _bookingRepoMock;
    private readonly Mock<IScheduleSeatRepository> _scheduleSeatRepoMock;
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly Mock<IBusOperatorRepository> _busOperatorRepoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly PaymentService _paymentService;

    public PaymentServiceTests()
    {
        _paymentRepoMock = new Mock<IPaymentRepository>();
        _bookingRepoMock = new Mock<IBookingRepository>();
        _scheduleSeatRepoMock = new Mock<IScheduleSeatRepository>();
        _userRepoMock = new Mock<IUserRepository>();
        _busOperatorRepoMock = new Mock<IBusOperatorRepository>();
        _mapperMock = new Mock<IMapper>();

        _paymentService = new PaymentService(
            _paymentRepoMock.Object,
            _bookingRepoMock.Object,
            _scheduleSeatRepoMock.Object,
            _userRepoMock.Object,
            _busOperatorRepoMock.Object,
            _mapperMock.Object
        );
    }

    [Fact]
    public async Task CreateAsync_ValidPayment_AutomaticallyApprovesAndConfirmsBooking()
    {
        // Arrange
        int currentUserId = 2;
        var dto = new CreatePaymentDto
        {
            BookingId = 100,
            PaymentMethod = "UPI",
            TransactionId = "AUTO_TEST_123"
        };

        var user = new User { UserId = currentUserId, RoleId = 2, IsActive = true };
        var booking = new Booking
        {
            BookingId = 100,
            UserId = currentUserId,
            ScheduleId = 1,
            TotalAmount = 500,
            BookingStatus = "PaymentPending",
            BookingSeats = new List<BookingSeat>
            {
                new BookingSeat { BookingId = 100, ScheduleId = 1, BusId = 10, SeatNumber = "A1" }
            }
        };

        var seat = new ScheduleSeat
        {
            ScheduleId = 1,
            BusId = 10,
            SeatNumber = "A1",
            SeatStatus = "Available"
        };

        var paymentEntity = new Payment
        {
            PaymentId = 50,
            BookingId = 100,
            Amount = 500,
            PaymentMethod = "UPI",
            TransactionId = "AUTO_TEST_123",
            PaymentStatus = "Success"
        };

        var expectedDto = new PaymentDto
        {
            PaymentId = 50,
            BookingId = 100,
            Amount = 500,
            PaymentStatus = "Success"
        };

        _userRepoMock.Setup(r => r.GetByIdAsync(currentUserId)).ReturnsAsync(user);
        _bookingRepoMock.Setup(r => r.GetByIdAndUserIdAsync(100, currentUserId)).ReturnsAsync(booking);
        _paymentRepoMock.Setup(r => r.GetByBookingIdAsync(100)).ReturnsAsync((Payment?)null);
        _scheduleSeatRepoMock.Setup(r => r.GetByIdAsync(1, 10, "A1")).ReturnsAsync(seat);

        _mapperMock.Setup(m => m.Map<Payment>(dto)).Returns(paymentEntity);
        _paymentRepoMock.Setup(r => r.AddAsync(paymentEntity)).Returns(Task.CompletedTask);
        _paymentRepoMock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
        _bookingRepoMock.Setup(r => r.UpdateAsync(booking)).Returns(Task.CompletedTask);
        _bookingRepoMock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
        _scheduleSeatRepoMock.Setup(r => r.UpdateAsync(seat)).Returns(Task.CompletedTask);
        _scheduleSeatRepoMock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        _paymentRepoMock.Setup(r => r.GetByIdAsync(50)).ReturnsAsync(paymentEntity);
        _mapperMock.Setup(m => m.Map<PaymentDto>(It.IsAny<Payment>())).Returns(expectedDto);

        // Act
        var result = await _paymentService.CreateAsync(currentUserId, dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Success", result.PaymentStatus);
        Assert.Equal("Confirmed", booking.BookingStatus);
        Assert.Equal("Booked", seat.SeatStatus);

        _paymentRepoMock.Verify(r => r.AddAsync(It.Is<Payment>(p => p.PaymentStatus == "Success")), Times.Once);
        _bookingRepoMock.Verify(r => r.UpdateAsync(It.Is<Booking>(b => b.BookingStatus == "Confirmed")), Times.Once);
    }
}

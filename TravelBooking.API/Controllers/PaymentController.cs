
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.Payment;
using TravelBooking.Core.Interface;
using TravelBooking.Infra.Models;

namespace TravelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService
        _paymentService;

    public PaymentsController(
        IPaymentService paymentService)
    {
        _paymentService =
            paymentService;
    }

    // GET: /api/Payments
    // Admin views all transactions.
    [Authorize(Roles = RoleNames.Admin)]
    [HttpGet]
    public async Task<
        ActionResult<IEnumerable<PaymentDto>>>
        GetAll()
    {
        var payments =
            await _paymentService.GetAllAsync();

        return Ok(payments);
    }

    // GET: /api/Payments/1
    // Admin views a transaction by ID.
    [Authorize(Roles = RoleNames.Admin)]
    [HttpGet("{paymentId:int}")]
    public async Task<ActionResult<PaymentDto>>
        GetById(int paymentId)
    {
        try
        {
            var payment =
                await _paymentService.GetByIdAsync(
                    paymentId);

            if (payment is null)
            {
                return NotFound(new
                {
                    message =
                        $"Payment with ID {paymentId} " +
                        "was not found."
                });
            }

            return Ok(payment);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }

    // GET: /api/Payments/my-payments
    //
    // Passenger or BusOperator views transaction
    // history for personal bookings.
    [Authorize(
        Roles =
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpGet("my-payments")]
    public async Task<
        ActionResult<IEnumerable<PaymentDto>>>
        GetMyPayments()
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var payments =
                await _paymentService
                    .GetMyPaymentsAsync(
                        currentUserId);

            return Ok(payments);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
        catch (UnauthorizedAccessException exception)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new
                {
                    message = exception.Message
                });
        }
    }

    // GET: /api/Payments/operator-payments
    //
    // BusOperator views transactions for schedules
    // using buses owned by the operator.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpGet("operator-payments")]
    public async Task<
        ActionResult<IEnumerable<PaymentDto>>>
        GetOperatorPayments()
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var payments =
                await _paymentService
                    .GetOperatorPaymentsAsync(
                        currentUserId);

            return Ok(payments);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
        catch (UnauthorizedAccessException exception)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new
                {
                    message = exception.Message
                });
        }
    }

    // POST: /api/Payments
    //
    // Passenger or BusOperator creates a payment
    // for a personally owned booking.
    [Authorize(
        Roles =
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpPost]
    public async Task<ActionResult<PaymentDto>>
        Create(
            [FromBody] CreatePaymentDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var payment =
                await _paymentService.CreateAsync(
                    currentUserId,
                    dto);

            return StatusCode(
                StatusCodes.Status201Created,
                payment);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new
            {
                message = exception.Message
            });
        }
        catch (UnauthorizedAccessException exception)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new
                {
                    message = exception.Message
                });
        }
    }

    // PUT: /api/Payments/1/status
    //
    // BusOperator verifies a payment belonging to
    // a schedule using an owned bus.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpPut("{paymentId:int}/status")]
    public async Task<ActionResult<PaymentDto>>
        UpdateStatus(
            int paymentId,
            [FromBody]
            UpdatePaymentStatusDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var payment =
                await _paymentService
                    .UpdateStatusAsync(
                        currentUserId,
                        paymentId,
                        dto);

            return Ok(payment);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new
            {
                message = exception.Message
            });
        }
        catch (UnauthorizedAccessException exception)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new
                {
                    message = exception.Message
                });
        }
    }

    private int GetCurrentUserId()
    {
        var userIdValue =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        if (!int.TryParse(
                userIdValue,
                out var userId))
        {
            throw new UnauthorizedAccessException(
                "The authenticated user ID is " +
                "missing or invalid.");
        }

        return userId;
    }
}
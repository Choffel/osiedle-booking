using System.Security.Claims;
using Bookings.Application.Abstractions.Services;
using Bookings.Application.DTOs;
using Bookings.Domain.Entities.Booking.Value_objects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using osiedle_booking.BuildingBlocks.Roles;
using osiedle_booking.WebApi.Extensions;


namespace osiedle_booking.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;
    
    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }
    
    [HttpGet("available-slots")]
    public async Task<ActionResult<IReadOnlyList<TimeSlot>>> GetAvailableSlotsAsync(
        [FromQuery] GetAvailableSlotsRequest request,
        CancellationToken ct)
    {
        return (await _bookingService.GetAvailableSlotsAsync(request, ct)).ToActionResult();
    }
    
    [Authorize]
    [HttpPost("booking")]
    public async Task<ActionResult> CreateBookingAsync([FromQuery]  CreateBookingRequest request, CancellationToken ct)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        var email = User.FindFirstValue(ClaimTypes.Email);
        
        var result = await _bookingService.CreateBookingAsync(request, ClientId.From(userId), ct, email);
        return result.ToActionResult();
    }
    
    [Authorize]
    [HttpGet("reservations")]
    public async Task<ActionResult<IReadOnlyCollection<MyReservationDTO>>> GetMyReservationsAsync(CancellationToken ct)
    {
        var clientId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        return (await _bookingService.GetMyReservationsAsync(ClientId.From(clientId), ct)).ToActionResult();
    }

    [Authorize(Roles = UserRoles.BusinessOwner)]
    [HttpGet("business/{businessId:guid}")]
    public async Task<ActionResult<IReadOnlyCollection<BusinessBookingDto>>> GetBusinessBookingsAsync(
        Guid businessId,
        DateOnly startDay,
        DateOnly endDay,
        CancellationToken ct)
    {
        return (await _bookingService.GetBusinessBookingsAsync(BusinessId.From(businessId),startDay, endDay, ct)).ToActionResult();
    }

    [Authorize]
    [HttpDelete("reservations")]
    public async Task<ActionResult> CancelBookingByIdAsync(CancelBookingRequest request, CancellationToken ct)
    {
        var clientId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        
        var result = await _bookingService.CancelBookingAsync(request, ClientId.From(clientId),  ct);
        return result.ToActionResult();
    }
}
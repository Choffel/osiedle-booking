using Bookings.Application.DTOs;
using Bookings.Domain.Entities.Booking.Value_objects;
using osiedle_booking.BuildingBlocks;
using osiedle_booking.BuildingBlocks.ValueObjects;

namespace Bookings.Application.Abstractions.Services;

public interface IBookingService
{
    Task<Result<IReadOnlyList<TimeSlot>>> GetAvailableSlotsAsync(GetAvailableSlotsRequest request, CancellationToken ct);
    Task<Result> CreateBookingAsync(CreateBookingRequest request, ClientId clientId, CancellationToken ct, string clientEmail);
    Task<Result<IReadOnlyCollection<MyReservationDTO>>> GetMyReservationsAsync(ClientId clientId, CancellationToken ct);
    Task<Result<IReadOnlyCollection<BusinessBookingDto>>> GetBusinessBookingsAsync(BusinessId businessId,
        DateOnly StartDay, DateOnly EndDay, CancellationToken ct);
    Task<Result> CancelBookingAsync(CancelBookingRequest request, ClientId clientId, CancellationToken ct);
}
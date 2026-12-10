using Bookings.Domain.Entities.Booking.Enum;

namespace Bookings.Application.DTOs;

public sealed record BusinessBookingDto(
    Guid BookingId,
    Guid BusinessId,
    Guid StaffId,
    Guid ServiceId,
    Guid ClientId,
    DateTime StartTime,
    DateTime EndTime,
    decimal Price,
    string Currency,
    BookingStatus Status);

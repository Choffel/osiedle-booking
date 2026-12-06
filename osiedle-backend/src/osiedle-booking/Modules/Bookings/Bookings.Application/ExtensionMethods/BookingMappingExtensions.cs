using Bookings.Application.DTOs;
using Bookings.Domain.Entities.Booking;

namespace Bookings.Application.ExtensionMethods;

public static class BookingMappingExtensions
{
    public static BusinessBookingDto ToBusinessBookingDto(this Booking booking)
    {
        return new BusinessBookingDto(
            booking.Id.Value,
            booking.BusinessId.Value,
            booking.StaffId.Value,
            booking.ServiceId.Value,
            booking.ClientId.Value,
            booking.Slot.Start,
            booking.Slot.End,
            booking.Price.Amount,
            booking.Price.Currency,
            booking.Status);
    }
}

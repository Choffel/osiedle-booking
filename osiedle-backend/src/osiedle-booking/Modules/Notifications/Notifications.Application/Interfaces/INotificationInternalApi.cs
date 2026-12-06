using Notifications.Application.DTOs.Booking;

namespace Notifications.Application.Interfaces;

public interface INotificationInternalApi
{
    Task SendVerificationCodeAsync(string email, string code, CancellationToken ct);

    Task SendBookingConfirmationAsync(string email, BookingConfirmationDto booking, CancellationToken ct);
}

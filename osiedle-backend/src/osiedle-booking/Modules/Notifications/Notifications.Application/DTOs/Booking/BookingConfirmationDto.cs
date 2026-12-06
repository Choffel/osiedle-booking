namespace Notifications.Application.DTOs.Booking;

public record BookingConfirmationDto(
    string ServiceName,
    string EmployeeName,
    DateTime StartTime,
    DateTime EndTime,
    decimal Price
);

using System.Globalization;
using Notifications.Application.Interfaces;
using Notifications.Domain.Enums;
using osiedle_booking.BuildingBlocks.Interfaces;

namespace Notifications.Application.Services;

public class NotificationService : INotificationModule
{
    private static readonly CultureInfo PolishCulture = CultureInfo.GetCultureInfo("pl-PL");

    private readonly INotificationDispatcher _dispatcher;

    public NotificationService(INotificationDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    public async Task SendVerificationCodeAsync(string email, string code, CancellationToken ct = default)
    {
        var model = new Dictionary<string, string>
        {
            ["code"] = code
        };
        
        await _dispatcher.DispatchAsync(
            channel: NotificationChannel.Email,
            recipient: email,
            subject: "Kod potwierdzenia konta",
            templateName: "VerificationCode", 
            model: model,
            ct: ct
        );   
    }

    public async Task SendBookingConfirmationAsync(
        string email,
        string serviceName,
        string employeeName,
        DateTime startTime,
        DateTime endTime,
        decimal price,
        CancellationToken ct = default)
    {
        var model = new Dictionary<string, string>
        {
            ["service_name"] = serviceName,
            ["employee_name"] = employeeName,
            ["booking_date"] = startTime.ToString("dd.MM.yyyy", PolishCulture),
            ["start_time"] = startTime.ToString("HH:mm", PolishCulture),
            ["end_time"] = endTime.ToString("HH:mm", PolishCulture),
            ["price"] = price.ToString("0.00", PolishCulture) + " zł"
        };

        await _dispatcher.DispatchAsync(
            channel: NotificationChannel.Email,
            recipient: email,
            subject: "Potwierdzenie rezerwacji",
            templateName: "BookingConfirmation",
            model: model,
            ct: ct
        );
    }
}

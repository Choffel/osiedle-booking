using Notifications.Application.Interfaces;
using Notifications.Domain.Enums;
using osiedle_booking.BuildingBlocks.Interfaces;

namespace Notifications.Application.Services;

public class NotificationService : INotificationModule
{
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
}

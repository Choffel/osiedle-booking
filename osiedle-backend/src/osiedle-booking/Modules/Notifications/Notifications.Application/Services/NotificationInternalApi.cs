using Notifications.Application.Interfaces;
using osiedle_booking.BuildingBlocks.Interfaces;

namespace Notifications.Application.Services;

public class NotificationInternalApi : INotificationInternalApi
{
    private readonly INotificationModule _notificationModule;

    public NotificationInternalApi(INotificationModule notificationModule)
    {
        _notificationModule = notificationModule;
    }
    
    public async Task SendVerificationCodeAsync(string email, string code, CancellationToken ct) 
    {
        await _notificationModule.SendVerificationCodeAsync(email, code, ct);
    }
}

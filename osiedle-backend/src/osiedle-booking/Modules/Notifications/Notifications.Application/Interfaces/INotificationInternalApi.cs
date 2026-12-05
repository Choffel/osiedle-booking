namespace Notifications.Application.Interfaces;

public interface INotificationInternalApi
{
    Task SendVerificationCodeAsync(string email, string code, CancellationToken ct);
}

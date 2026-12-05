namespace osiedle_booking.BuildingBlocks.Interfaces;

public interface INotificationModule
{
    Task SendVerificationCodeAsync(string email, string code, CancellationToken ct = default);
}

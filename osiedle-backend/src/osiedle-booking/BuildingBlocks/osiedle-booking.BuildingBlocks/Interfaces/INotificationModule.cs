namespace osiedle_booking.BuildingBlocks.Interfaces;

public interface INotificationModule
{
    Task SendVerificationCodeAsync(string email, string code, CancellationToken ct = default);

    Task SendBookingConfirmationAsync(
        string email,
        string serviceName,
        string employeeName,
        DateTime startTime,
        DateTime endTime,
        decimal price,
        CancellationToken ct = default);
}

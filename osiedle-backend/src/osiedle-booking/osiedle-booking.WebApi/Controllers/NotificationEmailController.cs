using Microsoft.AspNetCore.Mvc;
using Notifications.Application.Interfaces;


namespace osiedle_booking.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationEmailController : ControllerBase
{
    private readonly INotificationInternalApi _notificationInternalApi;
    
    public NotificationEmailController(INotificationInternalApi notificationSender)
    {
        _notificationInternalApi = notificationSender;
    }
    
    
    [HttpPost("send-code")]
    public async Task<IActionResult> SendCodeAsync(string email, string code, CancellationToken ct)
    {
        await _notificationInternalApi.SendVerificationCodeAsync(email, code, ct);
        return Ok();
    }
}

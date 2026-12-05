using Bookings.Application.Abstractions.Services;
using Bookings.Domain.Entities.Booking.Enum;
using Bookings.Domain.Entities.Booking.Value_objects;
using Bookings.Infrastructure.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BookingsModule.Integration;

public class CreateBookingFlowTests : IntegrationTestBase
{
    [Fact]
    public async Task CreateBooking_ValidSlot_PersistsConfirmedBooking()
    {
        using var scope = CreateScope();
        var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();

        var result = await bookingService.CreateBookingAsync(Request(At(10, 0), At(10, 30)), ClientId.From(Client), CancellationToken.None);

        result.IsSuccess.Should().BeTrue(result.Error.Description);

        using var verifyScope = CreateScope();
        var db = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var booking = await db.Bookings.AsNoTracking().SingleAsync();

        booking.Status.Should().Be(BookingStatus.Confirmed);
        booking.BusinessId.Value.Should().Be(Business);
        booking.StaffId.Value.Should().Be(Staff);
        booking.ClientId.Value.Should().Be(Client);
        booking.ServiceId.Value.Should().Be(Service);
        booking.Slot.Start.Should().Be(At(10, 0));
        booking.Slot.End.Should().Be(At(10, 30));
        booking.Price.Amount.Should().Be(100m);
        booking.Cancellation.Should().BeNull();
    }

    [Fact]
    public async Task CreateBooking_WithClientEmail_SendsConfirmationWithBookingDetails()
    {
        using var scope = CreateScope();
        var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();

        var result = await bookingService.CreateBookingAsync(
            Request(At(11, 0), At(11, 30)),
            ClientId.From(Client),
            CancellationToken.None,
            "client@example.com");

        result.IsSuccess.Should().BeTrue(result.Error.Description);

        var sent = Notifications.BookingConfirmations.Should().ContainSingle().Subject;
        sent.Email.Should().Be("client@example.com");
        sent.Booking.ServiceName.Should().Be("Test service");
        sent.Booking.EmployeeName.Should().Be("Test Employee");
        sent.Booking.StartTime.Should().Be(At(11, 0));
        sent.Booking.EndTime.Should().Be(At(11, 30));
        sent.Booking.Price.Should().Be(100m);
    }

    [Fact]
    public async Task CreateBooking_WithoutClientEmail_DoesNotSendConfirmation()
    {
        using var scope = CreateScope();
        var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();

        var result = await bookingService.CreateBookingAsync(
            Request(At(11, 30), At(12, 0)),
            ClientId.From(Client),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue(result.Error.Description);
        Notifications.BookingConfirmations.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateBooking_OverlappingSlot_FailsAndNothingIsPersisted()
    {
        using var scope = CreateScope();
        var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();
        await CreateBookingAsync(bookingService, At(10, 0), At(10, 30));

        var result = await bookingService.CreateBookingAsync(
            Request(At(10, 15), At(10, 45)), ClientId.From(Client), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(BookingError.Overlapping);

        using var verifyScope = CreateScope();
        var db = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        (await db.Bookings.AsNoTracking().CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task CreateBooking_AdjacentSlot_Succeeds()
    {
        using var scope = CreateScope();
        var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();
        await CreateBookingAsync(bookingService, At(10, 0), At(10, 30));

        var result = await bookingService.CreateBookingAsync(
            Request(At(10, 30), At(11, 0)), ClientId.From(Client), CancellationToken.None);

        result.IsSuccess.Should().BeTrue(result.Error.Description);

        using var verifyScope = CreateScope();
        var db = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        (await db.Bookings.AsNoTracking().CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task CreateBooking_SameTimeDifferentStaff_Succeeds()
    {
        using var scope = CreateScope();
        var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();
        await CreateBookingAsync(bookingService, At(10, 0), At(10, 30));

        var result = await bookingService.CreateBookingAsync(
            Request(At(10, 0), At(10, 30), staff: OtherStaff), ClientId.From(Client), CancellationToken.None);

        result.IsSuccess.Should().BeTrue(result.Error.Description);

        using var verifyScope = CreateScope();
        var db = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        (await db.Bookings.AsNoTracking().CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task CreateBooking_BeforeWorkingHours_Fails()
    {
        using var scope = CreateScope();
        var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();

        var result = await bookingService.CreateBookingAsync(Request(At(8, 0), At(8, 30)), ClientId.From(Client), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(BookingError.Overlapping);

        using var verifyScope = CreateScope();
        var db = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        (await db.Bookings.AsNoTracking().CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task CreateBooking_EndingAfterWorkingHours_Fails()
    {
        using var scope = CreateScope();
        var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();

        var result = await bookingService.CreateBookingAsync(Request(At(17, 45), At(18, 15)), ClientId.From(Client), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(BookingError.Overlapping);

        using var verifyScope = CreateScope();
        var db = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        (await db.Bookings.AsNoTracking().CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task CreateBooking_SlotInPast_IsAcceptedByDomain()
    {
        // The domain has no past-slot invariant anymore: only working hours are enforced,
        // so a yesterday slot inside 09:00-18:00 is booked normally.
        using var scope = CreateScope();
        var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();
        var past = DateTime.UtcNow.Date.AddDays(-1).AddHours(10);

        var result = await bookingService.CreateBookingAsync(
            Request(past, past.AddMinutes(30)), ClientId.From(Client), CancellationToken.None);

        result.IsSuccess.Should().BeTrue(result.Error.Description);

        using var verifyScope = CreateScope();
        var db = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        (await db.Bookings.AsNoTracking().CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task CreateBooking_EndBeforeStart_ThrowsArgumentException()
    {
        using var scope = CreateScope();
        var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();

        var act = () => bookingService.CreateBookingAsync(
            Request(At(10, 30), At(10, 0)), ClientId.From(Client), CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();

        using var verifyScope = CreateScope();
        var db = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        (await db.Bookings.AsNoTracking().CountAsync()).Should().Be(0);
    }
}

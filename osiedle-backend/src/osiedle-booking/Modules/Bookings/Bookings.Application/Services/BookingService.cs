using Bookings.Application.Abstractions;
using Bookings.Application.Abstractions.Services;
using Bookings.Application.DTOs;
using Bookings.Domain.Entities.Booking.Value_objects;
using Bookings.Application.Abstractions.Repositories;
using Bookings.Application.ExtensionMethods;
using Bookings.Domain.Entities.Booking;
using Bookings.Domain.Entities.Booking.Enum;
using Bookings.Domain.Errors;
using Bookings.Domain.Services;
using Business.Application.DTOs.BookableServiceDTOs;
using Business.Application.DTOs.EmployeeDTOs;
using Business.Application.Interfaces.BookableService;
using Business.Application.Interfaces.Employee;
using Business.Domain.ValueObject;
using Business.Domain.ValueObjects;
using Notifications.Application.DTOs.Booking;
using Notifications.Application.Interfaces;
using osiedle_booking.BuildingBlocks;
using BusinessId = Bookings.Domain.Entities.Booking.Value_objects.BusinessId;

namespace Bookings.Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IBookingReadRepository _bookingReadRepository;
    private readonly ISlotCalculator _slotCalculator;
    private readonly IEmployeeInternalApi _employeeInternalApi;
    private readonly IBookableServiceInternalApi _bookableServiceInternalApi;
    private readonly INotificationInternalApi _notificationInternalApi;
    private readonly IUnitOfWork _unitOfWork;
    
    public BookingService(IBookingRepository bookingRepository, IBookingReadRepository bookingReadRepository,
        ISlotCalculator slotCalculator, IEmployeeInternalApi employeeInternalApi,
        IBookableServiceInternalApi bookableServiceInternalApi, INotificationInternalApi notificationInternalApi,
        IUnitOfWork unitOfWork)
    {
        _bookingRepository = bookingRepository;
        _bookingReadRepository = bookingReadRepository;
        _slotCalculator = slotCalculator;
        _employeeInternalApi = employeeInternalApi;
        _bookableServiceInternalApi = bookableServiceInternalApi;
        _notificationInternalApi = notificationInternalApi;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<TimeSlot>>> GetAvailableSlotsAsync(GetAvailableSlotsRequest request, CancellationToken ct)
    {
        var employeeId = EmployeeId.From(request.StaffId);
        var serviceId = BookableServiceId.From(request.ServiceId);
        var serviceInfo = await _bookableServiceInternalApi.GetServiceInfoAsync(serviceId, ct);
        if (serviceInfo.IsFailure)
            return Result<IReadOnlyList<TimeSlot>>.Failure(serviceInfo.Error);

        if (!await _bookableServiceInternalApi.BelongsToEmployeeAsync(serviceId, employeeId, ct))
            return Result.Failure<IReadOnlyList<TimeSlot>>(BookingError.ServiceNotProvidedByStaff);

        var availableSlots = await _bookingReadRepository.GetByStaffAndDateAsync(StaffId.From(request.StaffId), request.Date, ct);
        
        var barberWorkHours = await _employeeInternalApi.GetWorkingHoursAsync(
            EmployeeId.From(request.StaffId),
            request.Date,
            ct);
        if (barberWorkHours.IsFailure)
            return Result<IReadOnlyList<TimeSlot>>.Failure(barberWorkHours.Error);
        var timeSlot = TimeSlot.ConvertBarberWorksHoursToTimeSlot(barberWorkHours.Value.Date,
            barberWorkHours.Value.StartTime, barberWorkHours.Value.EndTime);
        
        var occupiedSlots = availableSlots
            .Where(b => b.Status == BookingStatus.Confirmed)
            .Select(b => b.Slot)
            .ToList();

        var freeSlots = await _slotCalculator.CalculateAvailableSlots(
            timeSlot,
            occupiedSlots,
            serviceInfo.Value.Duration,
            new TimeSpan(0, 10, 0)
            );
        
        var result = Result<IReadOnlyList<TimeSlot>>.Success(freeSlots);
        
        return result;
    }

    public async Task<Result> CreateBookingAsync(
        CreateBookingRequest request,
        ClientId clientId,
        CancellationToken ct,
        string clientEmail)
    {
            var slot = TimeSlot.Create(request.StartTime, request.EndTime);

            var serviceId = BookableServiceId.From(request.ServiceId);
            var employeeId = EmployeeId.From(request.StaffId);
            var serviceInfo = await _bookableServiceInternalApi.GetServiceInfoAsync(serviceId, ct);
            if (serviceInfo.IsFailure)
                return Result.Failure(serviceInfo.Error);

            if (!await _bookableServiceInternalApi.BelongsToEmployeeAsync(serviceId, employeeId, ct))
                return Result.Failure(BookingError.ServiceNotProvidedByStaff);
            
            var barberWorkHours = await _employeeInternalApi.GetWorkingHoursAsync(
                employeeId,
                DateOnly.FromDateTime(request.StartTime),
                ct);
            if (barberWorkHours.IsFailure)
                return Result.Failure(barberWorkHours.Error);
            var timeSlot = TimeSlot.ConvertBarberWorksHoursToTimeSlot(barberWorkHours.Value.Date,
                barberWorkHours.Value.StartTime, barberWorkHours.Value.EndTime);
            
            if(await _bookingRepository.HasOverlappingAsync(StaffId.From(request.StaffId), slot, ct) ||
               !await _slotCalculator.RelevantSlot(slot, timeSlot, ct))
                return Result.Failure(BookingError.Overlapping);
            
            var moneyMok = Money.Pln(serviceInfo.Value.Price); // TODO: Change this when methods from the Business service become available

            var booking = Booking.Create(
                StaffId.From(request.StaffId),
                BusinessId.From(request.BusinessId),
                clientId,
                ServiceId.From(request.ServiceId),
                slot,
                moneyMok
            );

            _bookingRepository.Add(booking);
            
            await _unitOfWork.SaveChangesAsync(ct);

            if (!string.IsNullOrWhiteSpace(clientEmail))
            {
                await SendBookingConfirmationAsync(clientEmail, request.StaffId, slot, serviceInfo.Value, ct);
            }

            return Result.Success();
    }

    private async Task SendBookingConfirmationAsync(
        string clientEmail,
        Guid staffId,
        TimeSlot slot,
        ServiceShortInfoDto serviceInfo,
        CancellationToken ct)
    {
        var employeeName = "Specjalista";

        var employeeInfo = await _employeeInternalApi.GetShortInfoAsync(EmployeeId.From(staffId), ct);
        if (employeeInfo.IsSuccess)
        {
            var fullName = $"{employeeInfo.Value.FirstName} {employeeInfo.Value.LastName}".Trim();
            if (!string.IsNullOrWhiteSpace(fullName))
                employeeName = fullName;
        }

        await _notificationInternalApi.SendBookingConfirmationAsync(
            clientEmail,
            new BookingConfirmationDto(
                serviceInfo.ServiceName,
                employeeName,
                slot.Start,
                slot.End,
                serviceInfo.Price),
            ct);
    }

    public async Task<Result<IReadOnlyCollection<MyReservationDTO>>> GetMyReservationsAsync(ClientId clientId, CancellationToken ct)
    {
        var reservations = await _bookingReadRepository.GetByClientIdAsync(clientId, ct);
        
        var response = new List<MyReservationDTO>(
            reservations.Select( r => new MyReservationDTO(
                r.Id.ToString(),
                r.BusinessId.ToString(),
                r.StaffId.ToString(),
                r.Slot.Start
            )));

        return Result<IReadOnlyCollection<MyReservationDTO>>.Success(response);
    }

    public async Task<Result<IReadOnlyCollection<BusinessBookingDto>>> GetBusinessBookingsAsync(
        BusinessId businessId,DateOnly startDay,DateOnly endDay, CancellationToken ct)
    {
        var bookings = await _bookingReadRepository.GetByBusinessIdAndDateRangeAsync(businessId, startDay, endDay, ct);

        var response = new List<BusinessBookingDto>(
            bookings.Select(booking => booking.ToBusinessBookingDto()));

        if (response is null)
        {
            return Result.Failure<IReadOnlyCollection<BusinessBookingDto>>(BookingError.NotFound);
        }

        return Result<IReadOnlyCollection<BusinessBookingDto>>.Success(response);
    }

    public async Task<Result> CancelBookingAsync(CancelBookingRequest request, ClientId clientId, CancellationToken ct)
    {
        var bookingId = BookingId.From(request.BookingId);
        
        var booking = await _bookingRepository.GetByIdAsync(bookingId, ct);
        
        if(booking is null)
        {
            return Result.Failure(BookingError.NotFound);
        }
        if(!booking.IsOwnedBy(clientId))
        {
            return Result.Failure(BookingError.NotOwnedByClient);
        }
        
        booking.CancelByClient(clientId, DateTime.UtcNow);

        await _unitOfWork.SaveChangesAsync(ct);
        
        return Result.Success();
    }
}
using Business.Application.DTOs.EmployeeDTOs;
using Business.Application.Interfaces;
using Business.Application.Interfaces.Business;
using Business.Domain.Entities;
using Business.Domain.Enums;
using Business.Domain.Errors;
using Business.Domain.ValueObjects;
using osiedle_booking.BuildingBlocks;
using osiedle_booking.BuildingBlocks.ValueObjects;

namespace Business.Application.Services.BusinessServices;

public class BusinessWorkingHoursService : IBusinessWorkingHoursService
{
    private readonly IBusinessRepository _businessRepository;
    private readonly IBusinessWorkingHoursRepository _workingHoursRepository;
    private readonly IUnitOfWork _unitOfWork;

    public BusinessWorkingHoursService(
        IBusinessRepository businessRepository,
        IBusinessWorkingHoursRepository workingHoursRepository,
        IUnitOfWork unitOfWork)
    {
        _businessRepository = businessRepository;
        _workingHoursRepository = workingHoursRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> SetWorkingHoursAsync(
        UserId currentUserId,
        BusinessId businessId,
        SetWorkingHoursDto dto,
        CancellationToken ct = default)
    {
        var business = await _businessRepository.GetBusinessByIdAsync(businessId, ct);
        if (business is null)
            return Result.Failure(BusinessErrors.NotFound);
        if (business.OwnerId != currentUserId)
            return Result.Failure(BusinessErrors.Forbidden);
        if (business.Status == BusinessStatus.Archived)
            return Result.Failure(BusinessErrors.Archived);

        var workingHours = await _workingHoursRepository.GetWorkingHoursByDateAsync(businessId, dto.Date, ct);
        if (workingHours is null)
        {
            _workingHoursRepository.AddWorkingHours(
                WorkingHours.Create(businessId, dto.Date, dto.StartTime, dto.EndTime));
        }
        else
        {
            workingHours.UpdateTime(dto.StartTime, dto.EndTime);
        }

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> ClearWorkingHoursAsync(
        UserId currentUserId,
        BusinessId businessId,
        DateOnly date,
        CancellationToken ct = default)
    {
        var business = await _businessRepository.GetBusinessByIdAsync(businessId, ct);
        if (business is null)
            return Result.Failure(BusinessErrors.NotFound);
        if (business.OwnerId != currentUserId)
            return Result.Failure(BusinessErrors.Forbidden);

        var workingHours = await _workingHoursRepository.GetWorkingHoursByDateAsync(businessId, date, ct);
        if (workingHours is not null)
        {
            _workingHoursRepository.RemoveWorkingHours(workingHours);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        return Result.Success();
    }

    public async Task<Result<IReadOnlyCollection<WorkingHoursDto>>> GetWorkingHoursForRangeAsync(
        BusinessId businessId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken ct = default)
    {
        if (endDate < startDate)
            return Result.Failure<IReadOnlyCollection<WorkingHoursDto>>(BusinessErrors.InvalidDateRange);

        var business = await _businessRepository.GetBusinessByIdAsync(businessId, ct);
        if (business is null)
            return Result.Failure<IReadOnlyCollection<WorkingHoursDto>>(BusinessErrors.NotFound);

        var workingHours = await _workingHoursRepository.GetWorkingHoursForRangeAsync(
            businessId, startDate, endDate, ct);
        return Result.Success(workingHours);
    }
}

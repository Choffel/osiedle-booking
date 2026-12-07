using Business.Application.DTOs.EmployeeDTOs;
using Business.Domain.ValueObjects;
using osiedle_booking.BuildingBlocks;
using osiedle_booking.BuildingBlocks.ValueObjects;

namespace Business.Application.Interfaces.Business;

public interface IBusinessWorkingHoursService
{
    Task<Result> SetWorkingHoursAsync(
        UserId currentUserId,
        BusinessId businessId,
        SetWorkingHoursDto dto,
        CancellationToken ct = default);

    Task<Result> ClearWorkingHoursAsync(
        UserId currentUserId,
        BusinessId businessId,
        DateOnly date,
        CancellationToken ct = default);

    Task<Result<IReadOnlyCollection<WorkingHoursDto>>> GetWorkingHoursForRangeAsync(
        BusinessId businessId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken ct = default);
}

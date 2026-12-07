using Business.Application.DTOs.EmployeeDTOs;
using Business.Domain.Entities;
using Business.Domain.ValueObjects;

namespace Business.Application.Interfaces.Business;

public interface IBusinessWorkingHoursRepository
{
    Task<IReadOnlyCollection<WorkingHoursDto>> GetWorkingHoursForRangeAsync(
        BusinessId businessId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken ct);

    Task<WorkingHours?> GetWorkingHoursByDateAsync(
        BusinessId businessId,
        DateOnly date,
        CancellationToken ct);

    void AddWorkingHours(WorkingHours workingHours);

    void RemoveWorkingHours(WorkingHours workingHours);
}

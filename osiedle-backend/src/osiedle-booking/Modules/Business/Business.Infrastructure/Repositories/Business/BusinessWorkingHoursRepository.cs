using Business.Application.DTOs.EmployeeDTOs;
using Business.Application.Interfaces.Business;
using Business.Domain.Entities;
using Business.Domain.ValueObjects;
using Business.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Business.Infrastructure.Repositories.Business;

public class BusinessWorkingHoursRepository : IBusinessWorkingHoursRepository
{
    private readonly BusinessDbContext _dbContext;

    public BusinessWorkingHoursRepository(BusinessDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<WorkingHoursDto>> GetWorkingHoursForRangeAsync(
        BusinessId businessId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken ct)
    {
        return await _dbContext.WorkingHours
            .AsNoTracking()
            .Where(w => w.BusinessId == businessId && w.Date >= startDate && w.Date <= endDate)
            .Select(w => new WorkingHoursDto(w.Date, w.StartTime, w.EndTime))
            .ToListAsync(ct);
    }

    public Task<WorkingHours?> GetWorkingHoursByDateAsync(
        BusinessId businessId,
        DateOnly date,
        CancellationToken ct)
    {
        return _dbContext.WorkingHours
            .FirstOrDefaultAsync(w => w.BusinessId == businessId && w.Date == date, ct);
    }

    public void AddWorkingHours(WorkingHours workingHours)
    {
        _dbContext.WorkingHours.Add(workingHours);
    }

    public void RemoveWorkingHours(WorkingHours workingHours)
    {
        _dbContext.WorkingHours.Remove(workingHours);
    }
}

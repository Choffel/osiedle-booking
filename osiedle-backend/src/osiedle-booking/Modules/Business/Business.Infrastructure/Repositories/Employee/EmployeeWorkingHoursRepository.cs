using Business.Application.Interfaces.Employee;
using Business.Domain.ValueObjects;
using Business.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Business.Infrastructure.Repositories.Employee;

public class EmployeeWorkingHoursRepository : IEmployeeWorkingHoursRepository
{
    private readonly BusinessDbContext _dbContext;

    public EmployeeWorkingHoursRepository(BusinessDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<WorkDaySchedule?> GetWorkDaySchedulesAsync(
        EmployeeId employeeId,
        DateOnly date,
        CancellationToken ct = default)
    {
        var employee = await _dbContext.Employees
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.Id == employeeId, ct);

        if (employee is null)
            return null;

        return employee.WorkDaySchedules
            .Where(schedule => schedule.Day == date.DayOfWeek)
            .Select(schedule => (WorkDaySchedule?)schedule)
            .SingleOrDefault();
    }
}
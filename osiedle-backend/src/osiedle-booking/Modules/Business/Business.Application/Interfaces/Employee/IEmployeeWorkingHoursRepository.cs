using Business.Domain.ValueObjects;

namespace Business.Application.Interfaces.Employee;

public interface IEmployeeWorkingHoursRepository
{
    Task<WorkDaySchedule?> GetWorkDaySchedulesAsync(
        EmployeeId employeeId,
        DateOnly date,
        CancellationToken ct = default);
}
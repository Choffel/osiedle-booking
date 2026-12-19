using Business.Application.DTOs.EmployeeDTOs;
using Business.Application.Interfaces.Employee;
using Business.Domain.Entities;
using Business.Domain.ValueObjects;
using Business.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using osiedle_booking.BuildingBlocks.ValueObjects;

namespace Business.Infrastructure.Repositories.Employee;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly BusinessDbContext _context;
    
    public EmployeeRepository(BusinessDbContext context)
    {
        _context = context;
    }


    public Task<Domain.Aggregates.Employee?> GetEmployeeByIdAsync(EmployeeId employeeId, CancellationToken ct = default)
    {
        return _context.Employees
            .Include(e => e.BookableServices)
            .SingleOrDefaultAsync(e => e.Id == employeeId, ct);
    }

    public Task<bool> ExistsByUserIdAndBusinessIdAsync(
        UserId userId, BusinessId businessId, CancellationToken ct = default)
    {
        return _context.Employees
            .AsNoTracking()
            .AnyAsync(e => e.UserId == userId && e.BusinessId == businessId, ct);
    }

    public async Task<IReadOnlyCollection<Domain.Aggregates.Employee>> GetAllEmployeesByBusinessIdAsync(BusinessId businessId, CancellationToken ct = default)
    {
        return await _context.Employees
            .AsNoTracking()
            .Where(e => e.BusinessId == businessId)
            .ToListAsync(ct);
    }

    public Task<bool> ExistsEmployeeAsync(EmployeeId employeeId, CancellationToken ct = default)
    {
        return _context.Employees
            .AsNoTracking()
            .AnyAsync(e => e.Id == employeeId, ct);
    }

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
    {
        return _context.Employees
            .AsNoTracking()
            .AnyAsync(e => e.Email == email.ToLower().Trim(), ct);
    }

    public async Task<EmployeeStatusDto?> GetStatusAsync(EmployeeId employeeId, CancellationToken ct = default)
    {
        return await _context.Employees
            .AsNoTracking()
            .Where(e => e.Id == employeeId)
            .Select(e => new EmployeeStatusDto(
                e.Status,
                e.BusinessId != null ? e.BusinessId.Value : null
            ))
            .SingleOrDefaultAsync(ct);
    }

    public async Task<EmployeeShortInfoDto?> GetShortInfoAsync(EmployeeId employeeId, CancellationToken ct = default)
    {
        return await _context.Employees
            .AsNoTracking()
            .Where(e => e.Id == employeeId)
            .Select(e => new EmployeeShortInfoDto(
                e.Id.Value,
                e.FirstName,
                e.LastName,
                e.Position,
                "test"
            ))
            .SingleOrDefaultAsync(ct);
    }

    public void AddEmployee(Domain.Aggregates.Employee employee)
    {
        _context.Employees.Add(employee);
    }

    public Task<WorkingHours?> GetWorkingHoursAsync(EmployeeId employeeId, DateOnly date, CancellationToken ct = default)
    {
        return _context.WorkingHours
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.EmployeeId == employeeId && w.DayOfWeek == date.DayOfWeek, ct);
    }

    public async Task<WorkingHours?> SetWorkingHoursAsync(WorkingHours workingHours, CancellationToken ct = default)
    {
        var existing = await _context.WorkingHours.FirstOrDefaultAsync(w => w.EmployeeId == workingHours.EmployeeId 
        && w.DayOfWeek == workingHours.DayOfWeek, ct);

        if(existing is null)
        {
            _context.WorkingHours.Add(workingHours);
        }

        existing.UpdateTime(workingHours.StartTime, workingHours.EndTime);

        return existing;
    }
}
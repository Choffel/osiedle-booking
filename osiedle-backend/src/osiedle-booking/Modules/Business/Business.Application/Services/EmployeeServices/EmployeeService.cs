using Business.Application.DTOs.EmployeeDTOs;
using Business.Application.DTOs.WorkingHoursDTOs;
using Business.Application.ExtensionMethods;
using Business.Application.Interfaces;
using Business.Application.Interfaces.Business;
using Business.Application.Interfaces.Employee;
using Business.Domain.Aggregates;
using Business.Domain.Entities;
using Business.Domain.Enums;
using Business.Domain.Errors;
using Business.Domain.ValueObjects;
using osiedle_booking.BuildingBlocks;
using osiedle_booking.BuildingBlocks.ValueObjects;

namespace Business.Application.Services.EmployeeServices;

public class EmployeeService : IEmployeeManagementService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IBusinessRepository _businessRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EmployeeService(
        IEmployeeRepository employeeRepository,
        IBusinessRepository businessRepository,
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _employeeRepository = employeeRepository;
        _businessRepository = businessRepository;
    }
    
   
    public async Task<Result<EmployeeId>> CreateEmployeeAsync(UserId currentUserId, EmployeeCreateDto dto, CancellationToken ct = default)
    {
        var businessId = BusinessId.FromNullable(dto.BusinessId);

    
        if (businessId is not null)
        {
            var business = await _businessRepository.GetBusinessByIdAsync(businessId.Value, ct);
            if (business is null)
                return Result.Failure<EmployeeId>(EmployeeErrors.BusinessNotFound);
            if (business.OwnerId != currentUserId)
                return Result.Failure<EmployeeId>(EmployeeErrors.Forbidden);
        }

        var employee = Employee.Create(
            businessId,
            dto.FirstName,
            dto.LastName,
            dto.Position,
            dto.Email,
            businessId is null ? currentUserId : null);

        var existing = await _employeeRepository.ExistsByEmailAsync(employee.Email, ct);

        if (existing)
        {
            return Result.Failure<EmployeeId>(EmployeeErrors.AlreadyExists);
        }
        _employeeRepository.AddEmployee(employee);

        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success(employee.Id);
    }

    public async Task<Result<EmployeeId>> CreateBusinessOwnerEmployeeAsync(
        UserId currentUserId, BusinessId businessId, EmployeeCreateDto dto, CancellationToken ct = default)
    {
        var business = await _businessRepository.GetBusinessByIdAsync(businessId, ct);
        if (business is null)
            return Result.Failure<EmployeeId>(EmployeeErrors.BusinessNotFound);
        if (business.OwnerId != currentUserId)
            return Result.Failure<EmployeeId>(EmployeeErrors.Forbidden);

        if (await _employeeRepository.ExistsByUserIdAndBusinessIdAsync(currentUserId, businessId, ct))
            return Result.Failure<EmployeeId>(EmployeeErrors.AlreadyExists);

        var employee = Employee.Create(
            businessId,
            dto.FirstName,
            dto.LastName,
            dto.Position,
            dto.Email,
            currentUserId);

        if (await _employeeRepository.ExistsByEmailAsync(employee.Email, ct))
            return Result.Failure<EmployeeId>(EmployeeErrors.AlreadyExists);

        _employeeRepository.AddEmployee(employee);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success(employee.Id);
    }

    public async Task<Result<IReadOnlyCollection<EmployeeResponseDto>>> GetAllEmployeesByBusinessIdAsync(BusinessId businessId, CancellationToken ct)
    {
        var employees = await _employeeRepository
            .GetAllEmployeesByBusinessIdAsync(businessId, ct);

        IReadOnlyCollection<EmployeeResponseDto> employeeDtos =
            employees.Select(employee => employee.ToResponseDto()).ToList();

        return Result.Success(employeeDtos);
    }

    public async Task<Result<IReadOnlyCollection<EmployeePublicDto>>> GetPublicEmployeesByBusinessIdAsync(
        BusinessId businessId, CancellationToken ct = default)
    {
        var employees = await _employeeRepository.GetAllEmployeesByBusinessIdAsync(businessId, ct);
        if (employees is null || employees.Count == 0)
            return Result.Failure<IReadOnlyCollection<EmployeePublicDto>>(EmployeeErrors.NotFound);

        IReadOnlyCollection<EmployeePublicDto> publicEmployees = employees
            .Where(e => e.Status == EmploymentStatus.Active)
            .Select(e => e.ToPublicDto())
            .ToList();

        if (publicEmployees.Count == 0)
            return Result.Failure<IReadOnlyCollection<EmployeePublicDto>>(EmployeeErrors.NotFound);

        return Result.Success(publicEmployees);
    }

    public async Task<Result> UpdateProfileAsync(UserId currentUserId, EmployeeId employeeId, UpdateEmployeeProfileDto dto, CancellationToken ct = default)
    {
        var employee = await _employeeRepository.GetEmployeeByIdAsync(employeeId, ct);
        if (employee == null)
        {
            return Result.Failure(EmployeeErrors.NotFound);
        }

        var canManage = await CanManageAsync(employee, currentUserId, ct);
        if (!canManage)
            return Result.Failure(EmployeeErrors.Forbidden);

        var normalizedEmail = Employee.NormalizeEmail(dto.Email);
        
        var isEmailChanged = !string.Equals(employee.Email, normalizedEmail, StringComparison.Ordinal);
    
        if (isEmailChanged && await _employeeRepository.ExistsByEmailAsync(normalizedEmail, ct))
        {
            return Result.Failure(EmployeeErrors.AlreadyExists);
        }
        
        employee.UpdateInfo(dto.FirstName, dto.LastName, dto.Position, dto.Review, normalizedEmail);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> DeactivateEmployeeAsync(UserId currentUserId, EmployeeId employeeId, CancellationToken ct = default)
    {
        var employee = await _employeeRepository.GetEmployeeByIdAsync(employeeId, ct);
        
        if (employee == null)
        {
            return Result.Failure(EmployeeErrors.NotFound);
        }

        var canManage = await CanManageAsync(employee, currentUserId, ct);
        if (!canManage)
            return Result.Failure(EmployeeErrors.Forbidden);
        
        employee.ChangeStatus(EmploymentStatus.Terminated);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    private async Task<bool> CanManageAsync(Employee employee, UserId currentUserId, CancellationToken ct)
    {
        if (employee.UserId == currentUserId)
            return true;

        if (employee.BusinessId is null)
            return false;

        var business = await _businessRepository.GetBusinessByIdAsync(employee.BusinessId.Value, ct);

        return business?.OwnerId == currentUserId;
}   

    public async Task<Result<WorkingHoursDto>> SetWorkingHoursToEmployeeAsync(UserId currentUserId, EmployeeId employeeId, WorkingHoursDto dto, 
    CancellationToken ct)
    {
        var employee = await _employeeRepository.GetEmployeeByIdAsync(employeeId, ct);
        if (employee == null)
        {
            return Result.Failure<WorkingHoursDto>(EmployeeErrors.NotFound);
        }

        var canManage = await CanManageAsync(employee, currentUserId, ct);
        if (!canManage)
            return Result.Failure<WorkingHoursDto>(EmployeeErrors.Forbidden);

        var workingHours = WorkingHours.Create(employeeId, dto.Day, dto.StartTime, dto.EndTime);

        var saved = await _employeeRepository.SetWorkingHoursAsync(workingHours, ct);

        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success(new WorkingHoursDto(saved.DayOfWeek, saved.StartTime, saved.EndTime));
    }

    public async Task<Result<WorkingHoursDto>> GetWorkingHoursOfEmployeeAsync(UserId currentUserId, EmployeeId employeeId, DateOnly date, CancellationToken ct)
    {
        var employee = await _employeeRepository.GetEmployeeByIdAsync(employeeId, ct);

        if(employee == null)
        {
            return Result.Failure<WorkingHoursDto>(EmployeeErrors.NotFound);
        }

        var canManage = await CanManageAsync(employee, currentUserId, ct);
        if (!canManage)
            return Result.Failure<WorkingHoursDto>(EmployeeErrors.Forbidden);

        var workingHours = await _employeeRepository.GetWorkingHoursAsync(employeeId, date, ct);

        if(workingHours == null)
        {
            return Result.Failure<WorkingHoursDto>(EmployeeErrors.WorkingHoursNotFound);
        }

        return Result.Success(new WorkingHoursDto(workingHours.DayOfWeek, workingHours.StartTime, workingHours.EndTime));
    }
}

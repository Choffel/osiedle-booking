using Business.Application.DTOs.EmployeeDTOs;
using Business.Application.DTOs.WorkingHoursDTOs;
using Business.Domain.ValueObjects;
using osiedle_booking.BuildingBlocks;
using osiedle_booking.BuildingBlocks.ValueObjects;

namespace Business.Application.Interfaces.Employee;

public interface IEmployeeManagementService
{
    Task<Result<EmployeeId>> CreateEmployeeAsync(UserId currentUserId, EmployeeCreateDto dto, CancellationToken ct = default);

    Task<Result<EmployeeId>> CreateBusinessOwnerEmployeeAsync(
        UserId currentUserId, BusinessId businessId, EmployeeCreateDto dto, CancellationToken ct = default);
    
    Task<Result<IReadOnlyCollection<EmployeeResponseDto>>> GetAllEmployeesByBusinessIdAsync(BusinessId businessId, CancellationToken ct);

    Task<Result<IReadOnlyCollection<EmployeePublicDto>>> GetPublicEmployeesByBusinessIdAsync(
        BusinessId businessId, CancellationToken ct = default);
    
    
    //подумать над правильным айди(сотрудник или владелец)
    Task<Result> UpdateProfileAsync(UserId currentUserId, EmployeeId employeeId, UpdateEmployeeProfileDto dto, CancellationToken ct);
    
    Task<Result> DeactivateEmployeeAsync(UserId currentUserId, EmployeeId employeeId, CancellationToken ct);

    Task<Result<WorkingHoursDto>> SetWorkingHoursToEmployeeAsync(UserId currentUserId, EmployeeId employeeId,
     WorkingHoursDto dto, CancellationToken ct);

     Task<Result<WorkingHoursDto>> GetWorkingHoursOfEmployeeAsync(UserId currentUserId, EmployeeId employeeId,
     DateOnly date, CancellationToken ct);
}

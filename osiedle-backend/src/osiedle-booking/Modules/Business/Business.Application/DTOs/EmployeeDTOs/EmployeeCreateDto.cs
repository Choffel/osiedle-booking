using Business.Application.DTOs.WorkingHoursDTOs;

namespace Business.Application.DTOs.EmployeeDTOs;

public record EmployeeCreateDto(
    Guid? BusinessId,
    string FirstName,
    string LastName,
    string Position,
    string Email,
    WorkingHoursDto? WorkingHours = null
    );
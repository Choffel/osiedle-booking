namespace Business.Application.DTOs.EmployeeDTOs;

/// <summary>
/// Employee data safe to expose to customers: no email, no internal identifiers
/// </summary>
public record EmployeePublicDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Position);

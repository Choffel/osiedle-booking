namespace Business.Application.DTOs.EmployeeDTOs;

public record SetWorkingHoursDto(
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime
    );

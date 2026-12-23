namespace Business.Application.DTOs.WorkingHoursDTOs;

public record WorkingHoursDto(
    DayOfWeek Day,
    TimeOnly StartTime,
    TimeOnly EndTime
);
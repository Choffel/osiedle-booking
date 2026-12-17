using Bookings.Domain.Entities.Booking.Value_objects;
using Business.Application.DTOs.WorkingHoursDTOs;

namespace Bookings.Application.ExtensionMethods;

public static  class WorkingHoursMapper
{
    public static TimeSlot ToTimeSlot(
        this WorkingHoursDto workingHours,
        DateOnly targetDate,
        DateTimeKind kind = DateTimeKind.Unspecified)
    {
        if (targetDate.DayOfWeek != workingHours.Day)
        {
            throw new ArgumentException(
                $"Date {targetDate} is {targetDate.DayOfWeek}, expected {workingHours.Day}.",
                nameof(targetDate));
        }

        DateTime start = targetDate.ToDateTime(workingHours.StartTime, kind);
        
        DateOnly endDate = workingHours.EndTime < workingHours.StartTime
            ? targetDate.AddDays(1)
            : targetDate;

        DateTime end = endDate.ToDateTime(workingHours.EndTime, kind);

        return TimeSlot.Create(start, end);
    }
}
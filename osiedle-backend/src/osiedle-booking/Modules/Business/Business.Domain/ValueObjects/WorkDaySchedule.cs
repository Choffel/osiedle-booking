using System.Text.Json.Serialization;
using Business.Domain.Entities;

namespace Business.Domain.ValueObjects;

public readonly record struct WorkDaySchedule
{
    public DayOfWeek Day { get; }
    public TimeOnly StartTime { get; }
    public TimeOnly EndTime { get; }

    [JsonConstructor]
    public WorkDaySchedule(DayOfWeek day, TimeOnly startTime, TimeOnly endTime)
    {
        if (endTime <= startTime)
            throw new ArgumentException("End time must be after start time.", nameof(endTime));

        Day = day;
        StartTime = startTime;
        EndTime = endTime;
    }

    public void ConvertToWorkingHours(EmployeeId employeeId, DateOnly date, out WorkingHours workingHours)
    {
        if (date.DayOfWeek != Day)
            throw new ArgumentException($"The provided date {date} does not match the scheduled day {Day}.", nameof(date));

        workingHours = WorkingHours.Create(employeeId, date, StartTime, EndTime);
    }
}
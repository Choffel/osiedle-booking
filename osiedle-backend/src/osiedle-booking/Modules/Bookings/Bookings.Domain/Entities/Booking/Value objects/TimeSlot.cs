namespace Bookings.Domain.Entities.Booking.Value_objects;

public record struct TimeSlot
{
    public DateTime Start { get; init; }
    public DateTime End { get; init; }

    private TimeSlot(DateTime start, DateTime end)
    {
        if (end <= start)
            throw new ArgumentException("End time must be after start time.", nameof(end));
        
        Start = start;
        End = end;
    }

    public static TimeSlot Create(DateTime start, DateTime end)
    {
        return new TimeSlot(start, end);
    }

    public bool Overlaps(TimeSlot other) =>
        Start < other.End && other.Start < End;
    
    public static TimeSlot ConvertBarberWorksHoursToTimeSlot(DateOnly date, TimeOnly startTime, TimeOnly endTime)
    {
        return new TimeSlot(
            date.ToDateTime(startTime),
            date.ToDateTime(endTime)
        );
    }
}
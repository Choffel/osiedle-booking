using Business.Domain.ValueObjects;
using osiedle_booking.BuildingBlocks.Domain.Entity;

namespace Business.Domain.Entities;

public class WorkingHours : Entity<WorkingHoursId>
{
    public EmployeeId? EmployeeId { get; private set; }

    public BusinessId? BusinessId { get; private set; }

    public DateOnly Date { get; private set; }

    public TimeOnly StartTime { get; private set; }

    public TimeOnly EndTime { get; private set; }

    private WorkingHours() { }

    private WorkingHours(
        WorkingHoursId id,
        EmployeeId? employeeId,
        BusinessId? businessId,
        DateOnly date,
        TimeOnly startTime,
        TimeOnly endTime) : base(id)
    {
        if ((employeeId is null) == (businessId is null))
            throw new ArgumentException("Working hours must belong to exactly one employee or business.");

        if (endTime <= startTime)
            throw new ArgumentException("End time must be after start time.", nameof(endTime));
        
        EmployeeId = employeeId;
        BusinessId = businessId;
        Date = date;
        StartTime = startTime;
        EndTime = endTime;
    }

    public static WorkingHours Create(EmployeeId employeeId, DateOnly date, TimeOnly startTime, TimeOnly endTime)
    {
        var id = WorkingHoursId.New();
        return new WorkingHours(id, employeeId, null, date, startTime, endTime);
    }

    public static WorkingHours Create(WorkingHoursId id, EmployeeId employeeId, DateOnly date,
        TimeOnly startTime, TimeOnly endTime)
        => new(id, employeeId, null, date, startTime, endTime);

    public static WorkingHours Create(BusinessId businessId, DateOnly date, TimeOnly startTime, TimeOnly endTime)
    {
        var id = WorkingHoursId.New();
        return new WorkingHours(id, null, businessId, date, startTime, endTime);
    }

    public void UpdateTime(TimeOnly startTime, TimeOnly endTime)
    {
        if (endTime <= startTime)
            throw new ArgumentException("End time must be after start time.", nameof(endTime));
        
        StartTime = startTime;
        EndTime = endTime;
        UpdatedAt = DateTime.UtcNow;
    }
}

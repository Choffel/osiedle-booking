using Business.Domain.Entities;
using Business.Domain.ValueObjects;

namespace Business.Domain.Tests.ValueObjects;

public class WorkDayScheduleTests
{
    [Fact]
    public void Employee_SetWorkDaySchedule_AddsOrReplacesScheduleForDay()
    {
        var employee = Business.Domain.Aggregates.Employee.Create(
            null, null, "Jan", "Kowalski", "Barber", "jan@example.com");
        var friday = new WorkDaySchedule(DayOfWeek.Friday, new TimeOnly(9, 0), new TimeOnly(17, 0));
        var updatedFriday = new WorkDaySchedule(DayOfWeek.Friday, new TimeOnly(10, 0), new TimeOnly(18, 0));

        employee.SetWorkDaySchedule(friday);
        employee.SetWorkDaySchedule(updatedFriday);

        Assert.Equal(updatedFriday, Assert.Single(employee.WorkDaySchedules));
    }

    [Fact]
    public void ConvertToWorkingHours_WhenDateMatchesSchedule_CreatesWorkingHoursForDate()
    {
        var date = new DateOnly(2026, 10, 23);
        var employeeId = EmployeeId.New();
        var schedule = new WorkDaySchedule(date.DayOfWeek, new TimeOnly(9, 0), new TimeOnly(17, 0));

        schedule.ConvertToWorkingHours(employeeId, date, out var workingHours);

        Assert.Equal(employeeId, workingHours.EmployeeId);
        Assert.Equal(date, workingHours.Date);
        Assert.Equal(new TimeOnly(9, 0), workingHours.StartTime);
        Assert.Equal(new TimeOnly(17, 0), workingHours.EndTime);
    }

    [Fact]
    public void ConvertToWorkingHours_WhenDateDoesNotMatchSchedule_Throws()
    {
        var schedule = new WorkDaySchedule(DayOfWeek.Friday, new TimeOnly(9, 0), new TimeOnly(17, 0));

        Assert.Throws<ArgumentException>(() =>
            schedule.ConvertToWorkingHours(EmployeeId.New(), new DateOnly(2026, 10, 24), out _));
    }

    [Fact]
    public void Constructor_WhenEndIsNotAfterStart_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new WorkDaySchedule(DayOfWeek.Friday, new TimeOnly(17, 0), new TimeOnly(9, 0)));
    }
}

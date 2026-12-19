using Business.Domain.Entities;
using Business.Domain.ValueObjects;

namespace Business.Domain.Tests.ValueObjects;

public class WorkDayScheduleTests
{
    [Fact]
    public void Constructor_WhenEndIsNotAfterStart_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new WorkDaySchedule(DayOfWeek.Friday, new TimeOnly(17, 0), new TimeOnly(9, 0)));
    }
}

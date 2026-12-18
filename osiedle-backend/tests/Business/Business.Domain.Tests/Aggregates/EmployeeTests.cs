using Business.Domain.Aggregates;
using Business.Domain.Entities;
using Business.Domain.Enums;
using Business.Domain.ValueObject;
using Business.Domain.ValueObjects;
using osiedle_booking.BuildingBlocks.ValueObjects;

namespace Business.Domain.Tests.Aggregates;

public class EmployeeTests
{
    [Fact]
    public void Create_WithValidData_InitializesActiveAggregate()
    {
        var businessId = BusinessId.New();
        var before = DateTime.UtcNow;

        var employee = Employee.Create(businessId, null, "Jan", "Kowalski", "Barber", "jan@example.com");

        Assert.NotEqual(Guid.Empty, employee.Id.Value);
        Assert.Equal(businessId, employee.BusinessId);
        Assert.Equal("Jan", employee.FirstName);
        Assert.Equal("Kowalski", employee.LastName);
        Assert.Equal("Barber", employee.Position);
        Assert.Equal(EmploymentStatus.Active, employee.Status);
        Assert.InRange(employee.CreatedAt, before, DateTime.UtcNow);
        Assert.Null(employee.UpdatedAt);
        Assert.Empty(employee.BookableServices);
    }

    [Fact]
    public void Create_NormalizesEmailToLowerCaseAndTrims()
    {
        var employee = Employee.Create(null, null, "Jan", "Kowalski", "Barber", "  Jan.Kowalski@Example.COM  ");

        Assert.Equal("jan.kowalski@example.com", employee.Email);
    }

    [Fact]
    public void Create_WithoutBusiness_LeavesBusinessIdNull()
    {
        var employee = Employee.Create(null, null, "Jan", "Kowalski", "Barber", "jan@example.com");

        Assert.Null(employee.BusinessId);
    }

    [Theory]
    [InlineData("", "Kowalski", "Barber", "jan@example.com")]
    [InlineData("Jan", "", "Barber", "jan@example.com")]
    [InlineData("Jan", "Kowalski", "", "jan@example.com")]
    [InlineData("Jan", "Kowalski", "Barber", "")]
    public void Create_WithInvalidData_Throws(
        string firstName,
        string lastName,
        string position,
        string email)
    {
        Assert.Throws<ArgumentException>(() =>
            Employee.Create(null, null, firstName, lastName, position, email));
    }

    [Fact]
    public void UpdateInfo_UpdatesFieldsAndSetsUpdatedAt()
    {
        var employee = Employee.Create(null, null, "Jan", "Kowalski", "Barber", "jan@example.com");

        employee.UpdateInfo("Adam", "Nowak", "Stylist", "Very good", "Adam.Nowak@Example.COM");

        Assert.Equal("Adam", employee.FirstName);
        Assert.Equal("Nowak", employee.LastName);
        Assert.Equal("Stylist", employee.Position);
        Assert.Equal("adam.nowak@example.com", employee.Email);
        Assert.NotNull(employee.UpdatedAt);
    }

    [Fact]
    public void ChangeStatus_SetsNewStatus()
    {
        var employee = Employee.Create(null, null, "Jan", "Kowalski", "Barber", "jan@example.com");

        employee.ChangeStatus(EmploymentStatus.OnLeave);

        Assert.Equal(EmploymentStatus.OnLeave, employee.Status);
    }

    [Fact]
    public void ChangeStatus_ToTheSameStatus_DoesNotThrow()
    {
        var employee = Employee.Create(null, null, "Jan", "Kowalski", "Barber", "jan@example.com");

        employee.ChangeStatus(EmploymentStatus.Active);

        Assert.Equal(EmploymentStatus.Active, employee.Status);
    }

    [Fact]
    public void ChangeStatus_FromTerminated_Throws()
    {
        var employee = Employee.Create(null, null, "Jan", "Kowalski", "Barber", "jan@example.com");
        employee.ChangeStatus(EmploymentStatus.Terminated);

        Assert.Throws<InvalidOperationException>(() => employee.ChangeStatus(EmploymentStatus.Active));
    }

    [Fact]
    public void AddBookableService_AddsServiceAssignedToEmployee()
    {
        var employee = Employee.Create(null, null, "Jan", "Kowalski", "Barber", "jan@example.com");
        var service = BookableService.Create(
            employee.Id, "Haircut", "Description", 50m, TimeSpan.FromMinutes(30));

        employee.AddBookableService(service);

        Assert.Same(service, Assert.Single(employee.BookableServices));
        Assert.NotNull(employee.UpdatedAt);
    }

    [Fact]
    public void AddBookableService_RejectsServiceAssignedToAnotherEmployee()
    {
        var employee = Employee.Create(null, null, "Jan", "Kowalski", "Barber", "jan@example.com");
        var service = BookableService.Create(
            EmployeeId.New(), "Haircut", "Description", 50m, TimeSpan.FromMinutes(30));

        Assert.Throws<InvalidOperationException>(() => employee.AddBookableService(service));
    }

    [Fact]
    public void AddBookableService_RejectsNonActiveEmployee()
    {
        var employee = Employee.Create(null, null, "Jan", "Kowalski", "Barber", "jan@example.com");
        employee.ChangeStatus(EmploymentStatus.OnLeave);
        var service = BookableService.Create(
            employee.Id, "Haircut", "Description", 50m, TimeSpan.FromMinutes(30));

        Assert.Throws<InvalidOperationException>(() => employee.AddBookableService(service));
    }
}

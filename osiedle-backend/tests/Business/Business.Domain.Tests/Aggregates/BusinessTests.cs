using Business.Domain.Entities;
using Business.Domain.Enums;
using Business.Domain.ValueObject;
using Business.Domain.ValueObjects;
using osiedle_booking.BuildingBlocks.ValueObjects;
using BusinessAggregate = Business.Domain.Aggregates.Business;

namespace Business.Domain.Tests.Aggregates;

public class BusinessTests
{
    private static readonly UserId OwnerId = UserId.New();
    private static readonly Location ValidLocation = Location.Create("Warsaw", "Main Street 1", "00-001", "1", null);

    [Fact]
    public void Create_WithValidData_InitializesPendingAggregate()
    {
        var before = DateTime.UtcNow;

        var business = BusinessAggregate.Create("Beauty Salon", OwnerId, "Haircuts and more", ValidLocation);

        Assert.NotEqual(Guid.Empty, business.Id.Value);
        Assert.Equal("Beauty Salon", business.Name);
        Assert.Equal(OwnerId, business.OwnerId);
        Assert.Equal("Haircuts and more", business.Description);
        Assert.Equal(ValidLocation, business.Location);
        Assert.Equal("Warsaw", business.Location.City);
        Assert.Equal("Main Street 1", business.Location.Street);
        Assert.Equal(BusinessStatus.Pending, business.Status);
        Assert.InRange(business.CreatedAt, before, DateTime.UtcNow);
        Assert.Null(business.UpdatedAt);
        Assert.Null(business.DeletedAt);
        Assert.Empty(business.Services);
        Assert.Empty(business.EmployeeIds);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyName_Throws(string name)
    {
        Assert.Throws<ArgumentException>(() => BusinessAggregate.Create(name, OwnerId, "Description", ValidLocation));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyDescription_Throws(string description)
    {
        Assert.Throws<ArgumentException>(() => BusinessAggregate.Create("Name", OwnerId, description, ValidLocation));
    }

    [Fact]
    public void Create_WithDefaultLocation_Throws()
    {
        Assert.Throws<ArgumentException>(() => BusinessAggregate.Create("Name", OwnerId, "Description", default));
    }

    [Fact]
    public void Create_WithEmptyOwnerId_Throws()
    {
        Assert.Throws<ArgumentException>(() => BusinessAggregate.Create("Name", UserId.From(Guid.Empty), "Description", ValidLocation));
    }

    [Fact]
    public void UpdateInfo_UpdatesFieldsAndSetsUpdatedAt()
    {
        var business = BusinessAggregate.Create("Old name", OwnerId, "Old description", ValidLocation);
        var newLocation = Location.Create("Krakow", "New Street 2", "31-001", "2", null);

        business.UpdateInfo("New name", "New description", newLocation);

        Assert.Equal("New name", business.Name);
        Assert.Equal("New description", business.Description);
        Assert.Equal(newLocation, business.Location);
        Assert.NotNull(business.UpdatedAt);
    }

    [Fact]
    public void UpdateInfo_WithDefaultLocation_Throws()
    {
        var business = BusinessAggregate.Create("Old name", OwnerId, "Old description", ValidLocation);

        Assert.Throws<ArgumentException>(() => business.UpdateInfo("New name", "New description", default));
    }

    [Theory]
    [InlineData("", "Description")]
    [InlineData("Name", "")]
    public void UpdateInfo_WithEmptyValues_Throws(string name, string description)
    {
        var business = BusinessAggregate.Create("Old name", OwnerId, "Old description", ValidLocation);

        Assert.Throws<ArgumentException>(() => business.UpdateInfo(name, description, ValidLocation));
    }

    [Fact]
    public void ArchiveBusiness_SetsArchivedStatusAndDeletedAt()
    {
        var business = BusinessAggregate.Create("Name", OwnerId, "Description", ValidLocation);

        business.ArchiveBusiness();

        Assert.Equal(BusinessStatus.Archived, business.Status);
        Assert.NotNull(business.DeletedAt);
    }

    [Fact]
    public void AddEmployee_AddsEmployeeOnlyOnce()
    {
        var business = BusinessAggregate.Create("Name", OwnerId, "Description", ValidLocation);
        var employeeId = EmployeeId.New();

        business.AddEmployee(employeeId);
        business.AddEmployee(employeeId);

        Assert.Single(business.EmployeeIds);
        Assert.Contains(employeeId, business.EmployeeIds);
    }

    [Fact]
    public void AddService_WhenBusinessIsArchived_Throws()
    {
        var business = BusinessAggregate.Create("Name", OwnerId, "Description", ValidLocation);
        var service = BookableService.Create(
            EmployeeId.New(), "Haircut", "Description", 50m, TimeSpan.FromMinutes(30));
        service.AddToBusiness(business.Id);
        business.ArchiveBusiness();

        Assert.Throws<InvalidOperationException>(() => business.AddService(service));
    }

    [Fact]
    public void AddService_AddsBusinessAssociatedService()
    {
        var business = BusinessAggregate.Create("Name", OwnerId, "Description", ValidLocation);
        var service = BookableService.Create(
            EmployeeId.New(), "Haircut", "Description", 50m, TimeSpan.FromMinutes(30));
        service.AddToBusiness(business.Id);

        business.AddService(service);

        Assert.Single(business.Services);
        Assert.Same(service, Assert.Single(business.Services));
        Assert.NotNull(business.UpdatedAt);
    }

    [Fact]
    public void AddService_RejectsServiceAssignedToDifferentBusiness()
    {
        var business = BusinessAggregate.Create("Name", OwnerId, "Description", ValidLocation);
        var service = BookableService.Create(
            EmployeeId.New(), "Haircut", "Description", 50m, TimeSpan.FromMinutes(30));
        service.AddToBusiness(BusinessId.New());

        Assert.Throws<InvalidOperationException>(() => business.AddService(service));
    }

    [Fact]
    public void AddService_RejectsDuplicateNameIgnoringCase()
    {
        var business = BusinessAggregate.Create("Name", OwnerId, "Description", ValidLocation);
        var firstService = BookableService.Create(
            EmployeeId.New(), "Haircut", "Description", 50m, TimeSpan.FromMinutes(30));
        firstService.AddToBusiness(business.Id);
        business.AddService(firstService);
        var duplicate = BookableService.Create(
            EmployeeId.New(), "haircut", "Other description", 60m, TimeSpan.FromMinutes(40));
        duplicate.AddToBusiness(business.Id);

        Assert.Throws<InvalidOperationException>(() => business.AddService(duplicate));
    }
}

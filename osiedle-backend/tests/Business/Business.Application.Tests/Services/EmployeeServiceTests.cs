using Business.Application.DTOs.EmployeeDTOs;
using Business.Application.Interfaces;
using Business.Application.Interfaces.Business;
using Business.Application.Interfaces.Employee;
using Business.Application.Services.EmployeeServices;
using Business.Domain.Enums;
using Business.Domain.Errors;
using Business.Domain.ValueObjects;
using osiedle_booking.BuildingBlocks.ValueObjects;
using EmployeeAggregate = Business.Domain.Aggregates.Employee;

namespace Business.Application.Tests.Services;

public class EmployeeServiceTests
{
    private readonly Mock<IEmployeeRepository> _employeeRepository = new();
    private readonly Mock<IBusinessRepository> _businessRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly EmployeeService _sut;

    public EmployeeServiceTests()
    {
        _sut = new EmployeeService(
            _employeeRepository.Object,
            _businessRepository.Object,
            _unitOfWork.Object);
    }

    [Fact]
    public async Task CreateEmployeeAsync_WithNewEmail_AddsNormalizedEmployeeAndSaves()
    {
        var dto = new EmployeeCreateDto(
            null, "Jan", "Kowalski", "Barber", "  Jan.Kowalski@Example.COM  ");
        EmployeeAggregate? added = null;

        _employeeRepository
            .Setup(r => r.ExistsByEmailAsync("jan.kowalski@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _employeeRepository
            .Setup(r => r.AddEmployee(It.IsAny<EmployeeAggregate>()))
            .Callback<EmployeeAggregate>(employee => added = employee);
        _unitOfWork
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _sut.CreateEmployeeAsync(UserId.New(), dto);

        Assert.True(result.IsSuccess);
        Assert.NotNull(added);
        Assert.Equal(dto.FirstName, added!.FirstName);
        Assert.Equal(dto.LastName, added.LastName);
        Assert.Equal(dto.Position, added.Position);
        Assert.Equal(added.Id, result.Value);
        _employeeRepository.Verify(
            r => r.ExistsByEmailAsync("jan.kowalski@example.com", It.IsAny<CancellationToken>()),
            Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateEmployeeAsync_WhenEmailAlreadyExists_ReturnsConflict()
    {
        var dto = new EmployeeCreateDto(null, "Jan", "Kowalski", "Barber", "jan@example.com");

        _employeeRepository
            .Setup(r => r.ExistsByEmailAsync(dto.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _sut.CreateEmployeeAsync(UserId.New(), dto);

        Assert.True(result.IsFailure);
        Assert.Equal(EmployeeErrors.AlreadyExists, result.Error);
        _employeeRepository.Verify(r => r.AddEmployee(It.IsAny<EmployeeAggregate>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateEmployeeAsync_WithBusinessId_PassesBusinessIdToAggregate()
    {
        var businessId = BusinessId.New();
        var currentUserId = UserId.New();
        var dto = new EmployeeCreateDto(businessId, "Jan", "Kowalski", "Barber", "jan@example.com");
        EmployeeAggregate? added = null;
        var business = Business.Domain.Aggregates.Business.Create(
            "Salon", currentUserId, "Description", Location.Create("Warsaw", "Location", "00-001", "1", null));
        businessId = business.Id;
        dto = dto with { BusinessId = businessId.Value };

        _employeeRepository
            .Setup(r => r.ExistsByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _businessRepository
            .Setup(r => r.GetBusinessByIdAsync(businessId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(business);
        _employeeRepository
            .Setup(r => r.AddEmployee(It.IsAny<EmployeeAggregate>()))
            .Callback<EmployeeAggregate>(employee => added = employee);
        _unitOfWork
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        await _sut.CreateEmployeeAsync(currentUserId, dto);

        Assert.NotNull(added);
        Assert.Equal(businessId, added!.BusinessId);
    }

    [Fact]
    public async Task CreateBusinessOwnerEmployeeAsync_CreatesEmployeeLinkedToOwnerAndBusiness()
    {
        var ownerId = UserId.New();
        var business = Business.Domain.Aggregates.Business.Create(
            "Salon", ownerId, "Description", Location.Create("Warsaw", "Location", "00-001", "1", null));
        var dto = new EmployeeCreateDto(
            business.Id.Value, "Jan", "Kowalski", "Barber", "jan@example.com");
        EmployeeAggregate? added = null;

        _businessRepository
            .Setup(r => r.GetBusinessByIdAsync(business.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(business);
        _employeeRepository
            .Setup(r => r.ExistsByUserIdAndBusinessIdAsync(ownerId, business.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _employeeRepository
            .Setup(r => r.ExistsByEmailAsync(dto.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _employeeRepository
            .Setup(r => r.AddEmployee(It.IsAny<EmployeeAggregate>()))
            .Callback<EmployeeAggregate>(employee => added = employee);
        _unitOfWork
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _sut.CreateBusinessOwnerEmployeeAsync(ownerId, business.Id, dto);

        Assert.True(result.IsSuccess);
        Assert.NotNull(added);
        Assert.Equal(business.Id, added!.BusinessId);
        Assert.Equal(ownerId, added.UserId);
        Assert.Equal(result.Value, added.Id);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateBusinessOwnerEmployeeAsync_WhenCallerDoesNotOwnBusiness_ReturnsForbidden()
    {
        var business = Business.Domain.Aggregates.Business.Create(
            "Salon", UserId.New(), "Description", Location.Create("Warsaw", "Location", "00-001", "1", null));
        _businessRepository
            .Setup(r => r.GetBusinessByIdAsync(business.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(business);

        var result = await _sut.CreateBusinessOwnerEmployeeAsync(
            UserId.New(),
            business.Id,
            new EmployeeCreateDto(business.Id.Value, "Jan", "Kowalski", "Barber", "jan@example.com"));

        Assert.True(result.IsFailure);
        Assert.Equal(EmployeeErrors.Forbidden, result.Error);
        _employeeRepository.Verify(r => r.AddEmployee(It.IsAny<EmployeeAggregate>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateEmployeeAsync_WithUnknownBusinessId_ReturnsValidationError()
    {
        var businessId = BusinessId.New();
        var dto = new EmployeeCreateDto(businessId, "Jan", "Kowalski", "Barber", "jan@example.com");

        _employeeRepository
            .Setup(r => r.ExistsByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _businessRepository
            .Setup(r => r.GetBusinessByIdAsync(businessId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Business.Domain.Aggregates.Business?)null);

        var result = await _sut.CreateEmployeeAsync(UserId.New(), dto);

        Assert.True(result.IsFailure);
        Assert.Equal(EmployeeErrors.BusinessNotFound, result.Error);
        _employeeRepository.Verify(r => r.AddEmployee(It.IsAny<EmployeeAggregate>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateProfileAsync_WhenEmailBelongsToAnotherEmployee_ReturnsConflict()
    {
        var currentUserId = UserId.New();
        var employee = EmployeeAggregate.Create(
            null, "Jan", "Kowalski", "Barber", "jan@example.com", currentUserId);
        var dto = new UpdateEmployeeProfileDto("Jan", "Kowalski", "Barber", "Great", "taken@example.com");

        _employeeRepository
            .Setup(r => r.GetEmployeeByIdAsync(It.IsAny<EmployeeId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);
        _employeeRepository
            .Setup(r => r.ExistsByEmailAsync("taken@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _sut.UpdateProfileAsync(currentUserId, employee.Id, dto);

        Assert.True(result.IsFailure);
        Assert.Equal(EmployeeErrors.AlreadyExists, result.Error);
        Assert.Equal("jan@example.com", employee.Email);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateProfileAsync_WhenEmailIsUnchanged_DoesNotCheckEmailAvailability()
    {
        var currentUserId = UserId.New();
        var employee = EmployeeAggregate.Create(
            null, "Jan", "Kowalski", "Barber", "jan@example.com", currentUserId);
        var dto = new UpdateEmployeeProfileDto("Jan", "Kowalski", "Barber", "Great", "  JAN@Example.COM  ");

        _employeeRepository
            .Setup(r => r.GetEmployeeByIdAsync(It.IsAny<EmployeeId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);
        _unitOfWork
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _sut.UpdateProfileAsync(currentUserId, employee.Id, dto);

        Assert.True(result.IsSuccess);
        _employeeRepository.Verify(
            r => r.ExistsByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateProfileAsync_WhenEmployeeExists_UpdatesFieldsAndSaves()
    {
        var currentUserId = UserId.New();
        var employee = EmployeeAggregate.Create(
            null, "Jan", "Kowalski", "Barber", "jan@example.com", currentUserId);
        var dto = new UpdateEmployeeProfileDto("Adam", "Nowak", "Stylist", "Very good", "adam@example.com");

        _employeeRepository
            .Setup(r => r.GetEmployeeByIdAsync(It.IsAny<EmployeeId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);
        _unitOfWork
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _sut.UpdateProfileAsync(currentUserId, employee.Id, dto);

        Assert.True(result.IsSuccess);
        Assert.Equal(dto.FirstName, employee.FirstName);
        Assert.Equal(dto.LastName, employee.LastName);
        Assert.Equal(dto.Position, employee.Position);
        Assert.NotNull(employee.UpdatedAt);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateProfileAsync_WhenEmployeeMissing_ReturnsNotFound()
    {
        var currentUserId = UserId.New();
        _employeeRepository
            .Setup(r => r.GetEmployeeByIdAsync(It.IsAny<EmployeeId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((EmployeeAggregate?)null);

        var result = await _sut.UpdateProfileAsync(currentUserId, EmployeeId.New(),
            new UpdateEmployeeProfileDto("Adam", "Nowak", "Stylist", "Very good", "adam@example.com"));

        Assert.True(result.IsFailure);
        Assert.Equal(EmployeeErrors.NotFound, result.Error);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeactivateEmployeeAsync_WhenEmployeeExists_TerminatesEmployeeAndSaves()
    {
        var currentUserId = UserId.New();
        var employee = EmployeeAggregate.Create(
            null, "Jan", "Kowalski", "Barber", "jan@example.com", currentUserId);

        _employeeRepository
            .Setup(r => r.GetEmployeeByIdAsync(It.IsAny<EmployeeId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);
        _unitOfWork
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _sut.DeactivateEmployeeAsync(currentUserId, employee.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal(EmploymentStatus.Terminated, employee.Status);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeactivateEmployeeAsync_WhenEmployeeMissing_ReturnsNotFound()
    {
        var currentUserId = UserId.New();
        _employeeRepository
            .Setup(r => r.GetEmployeeByIdAsync(It.IsAny<EmployeeId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((EmployeeAggregate?)null);

        var result = await _sut.DeactivateEmployeeAsync(currentUserId, EmployeeId.New());

        Assert.True(result.IsFailure);
        Assert.Equal(EmployeeErrors.NotFound, result.Error);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateProfileAsync_WhenIndependentEmployeeBelongsToAnotherUser_ReturnsForbidden()
    {
        var ownerUserId = UserId.New();
        var currentUserId = UserId.New();
        var employee = EmployeeAggregate.Create(
            null, "Jan", "Kowalski", "Barber", "jan@example.com", ownerUserId);

        _employeeRepository
            .Setup(r => r.GetEmployeeByIdAsync(employee.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        var result = await _sut.UpdateProfileAsync(
            currentUserId,
            employee.Id,
            new UpdateEmployeeProfileDto("Jan", "Nowak", "Barber", null, "jan@example.com"));

        Assert.True(result.IsFailure);
        Assert.Equal(EmployeeErrors.Forbidden, result.Error);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeactivateEmployeeAsync_WhenBusinessBelongsToAnotherOwner_ReturnsForbidden()
    {
        var ownerUserId = UserId.New();
        var currentUserId = UserId.New();
        var business = Business.Domain.Aggregates.Business.Create(
            "Salon", ownerUserId, "Description", Location.Create("Warsaw", "Location", "00-001", "1", null));
        var employee = EmployeeAggregate.Create(
            business.Id, "Jan", "Kowalski", "Barber", "jan@example.com");

        _employeeRepository
            .Setup(r => r.GetEmployeeByIdAsync(employee.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);
        _businessRepository
            .Setup(r => r.GetBusinessByIdAsync(business.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(business);

        var result = await _sut.DeactivateEmployeeAsync(currentUserId, employee.Id);

        Assert.True(result.IsFailure);
        Assert.Equal(EmployeeErrors.Forbidden, result.Error);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}

using Business.Domain.Entities;
using Business.Domain.Enums;
using Business.Domain.ValueObjects;
using osiedle_booking.BuildingBlocks.Domain;
using osiedle_booking.BuildingBlocks.ValueObjects;

namespace Business.Domain.Aggregates;

public class Employee : AggregateRoot<EmployeeId>
{
    public WorkDaySchedule? WorkDaySchedule { get; private set; } = null;
    public string FirstName { get; private set; }
    
    public string LastName { get; private set; }
    
    //  public string? Review { get; private set; }
    
    public string Position { get; private set; }
    
    public string Email { get; private set; }

    public BusinessId? BusinessId { get; private set; } = null;

    public UserId? UserId { get; private set; }
    
    public EmploymentStatus Status { get; private set; } = EmploymentStatus.Active;
    
    private readonly List<BookableService> _bookableServices = new();
    public IReadOnlyCollection<BookableService> BookableServices => _bookableServices;
    
    private readonly List<WorkDaySchedule> _workDaySchedules = new();
    public IReadOnlyCollection<WorkDaySchedule> WorkDaySchedules => _workDaySchedules;

    private Employee(){}
    
    
    private Employee(
        EmployeeId id, BusinessId? businessId, UserId? userId, WorkDaySchedule? workDaySchedule,
        string firstName, 
        string lastName, 
        string position,
        string email
        ) : base(id)
    {
        BusinessId = businessId;
        UserId = userId;
        WorkDaySchedule = workDaySchedule;
        if (workDaySchedule is { } schedule)
            _workDaySchedules.Add(schedule);
        ValidateAndAssign(firstName, lastName, position, email);
    }
    
    public void UpdateInfo(string firstName, string lastName, string position, string? review, string email)
    {
        ValidateAndAssign(firstName, lastName, position, email);
        UpdatedAt = DateTime.UtcNow; 
    }

    public void AddBookableService(BookableService service)
    {
        ArgumentNullException.ThrowIfNull(service);

        if (Status != EmploymentStatus.Active)
            throw new InvalidOperationException("Only active employees can be assigned services.");

        if (service.EmployeeId != Id)
            throw new InvalidOperationException("Service is assigned to another employee.");

        if (_bookableServices.Any(existing => existing.Id == service.Id))
            return;

        _bookableServices.Add(service);
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetWorkDaySchedule(WorkDaySchedule schedule)
    {
        var existingIndex = _workDaySchedules.FindIndex(existing => existing.Day == schedule.Day);
        if (existingIndex >= 0)
            _workDaySchedules[existingIndex] = schedule;
        else
            _workDaySchedules.Add(schedule);

        WorkDaySchedule = schedule;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AssociateWithBusiness(BusinessId businessId)
    {
        if (BusinessId is not null && BusinessId != businessId)
            throw new InvalidOperationException("Employee is already associated with another business.");

        if (BusinessId == businessId)
            return;

        BusinessId = businessId;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void ChangeStatus(EmploymentStatus newStatus)
    {
        if (Status == newStatus)
            return;
        
        if (Status == EmploymentStatus.Terminated)
        {
            throw new InvalidOperationException("employee is terminated.");
        }

        Status = newStatus;
    }
    
    private void ValidateAndAssign(string firstName, string lastName, string position, string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
        ArgumentException.ThrowIfNullOrWhiteSpace(position);

        FirstName = firstName;
        LastName = lastName;
        Position = position;
        Email = NormalizeEmail(email);
    }

    public static string NormalizeEmail(string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        return email.Trim().ToLowerInvariant();
    }
    
    //can UserId be null?
    public static Employee Create(BusinessId? businessId,
        WorkDaySchedule? workDaySchedule, string firstName,
        string lastName, string position, string email, UserId? userId = null)
    {
        var employeeId = EmployeeId.New();
        return new Employee(employeeId, businessId, userId, workDaySchedule, firstName, lastName, position, email);
    }

    public static Employee Create(EmployeeId id, BusinessId? businessId,
        WorkDaySchedule? workDaySchedule, string firstName, string lastName,
        string position, string email, UserId? userId = null)
        => new(id, businessId, userId, workDaySchedule, firstName, lastName, position, email);
}
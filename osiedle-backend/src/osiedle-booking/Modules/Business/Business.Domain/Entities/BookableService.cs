using Business.Domain.Enums;
using Business.Domain.ValueObject;
using Business.Domain.ValueObjects;
using osiedle_booking.BuildingBlocks.Domain.Entity;

namespace Business.Domain.Entities;

public class BookableService : Entity<BookableServiceId>
{
    public EmployeeId EmployeeId { get; private set; }

    public BusinessId? BusinessId { get; private set; }
    
    public string ServiceName { get; private set; }
    
    public string Description { get; private set; }
    
    public decimal Price { get; private set; }
    
    public TimeSpan Duration { get; private set; }
    
    public ServiceStatus Status { get; private set; }
    
    private BookableService() { }
    
    private BookableService(BookableServiceId id, EmployeeId employeeId, string serviceName,
        string description, decimal price, TimeSpan duration) : base(id)   
    {
        ValidateAndAssign(employeeId,serviceName, description, price, duration);
        Status = ServiceStatus.Active;
    }
    
    public static BookableService Create(EmployeeId employeeId,  string serviceName, string description, decimal price, TimeSpan duration)
    {
        var id = BookableServiceId.New();
        return new BookableService(id, employeeId, serviceName, description, price, duration);
    }
    //data seeding
    public static BookableService Create(BookableServiceId id, EmployeeId employeeId, string serviceName,
        string description, decimal price, TimeSpan duration)
        => new(id, employeeId, serviceName, description, price, duration);
    
    public void ChangeServiceName(string newServiceName)
    {
        if (string.IsNullOrWhiteSpace(newServiceName))
            throw new ArgumentException("Service name cannot be null or whitespace.", nameof(newServiceName));

        ServiceName = newServiceName;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void ChangeDescription(string newDescription)
    {
        if (string.IsNullOrWhiteSpace(newDescription))
            throw new ArgumentException("Service description cannot be null or whitespace.", nameof(newDescription));

        Description = newDescription;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void ChangePrice(decimal newPrice)
    {
        if (newPrice <= 0)
            throw new ArgumentException("Service price must be greater than zero.", nameof(newPrice));

        Price = newPrice;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void ChangeDuration(TimeSpan newDuration)
    {
        if (newDuration <= TimeSpan.Zero)
            throw new ArgumentException("Service duration must be greater than zero.", nameof(newDuration));

        Duration = newDuration;
        UpdatedAt = DateTime.UtcNow;
    }
    
    
    //ownerId
    private void ValidateAndAssign(EmployeeId employeeId,string serviceName, string description, decimal price, TimeSpan duration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceName);

        if (price <= 0)
            throw new ArgumentException("Service price must be greater than zero.", nameof(price));

        if (duration <= TimeSpan.Zero)
            throw new ArgumentException("Service duration must be greater than zero.", nameof(duration));

        EmployeeId = employeeId;
        ServiceName = serviceName;
        Description = description;
        Price = price;
        Duration = duration;
    }

    public void AddToBusiness(BusinessId businessId)
    {
        if (BusinessId is not null && BusinessId != businessId)
            throw new InvalidOperationException("Service is already associated with another business.");

        if (BusinessId == businessId)
            return;

        BusinessId = businessId;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void DeactivateService()
    {
        if (Status == ServiceStatus.Inactive)
            return; 

        Status = ServiceStatus.Inactive;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void ActivateService()
    {
        if (Status == ServiceStatus.Active)
            return;

        Status = ServiceStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void ArchiveService()
    {
        if (Status == ServiceStatus.Archived)
            return;

        Status = ServiceStatus.Archived;
        UpdatedAt = DateTime.UtcNow;
    }
}

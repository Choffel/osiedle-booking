using Business.Domain.Entities;
using Business.Domain.Enums;
using Business.Domain.ValueObjects;
using osiedle_booking.BuildingBlocks.Domain;
using osiedle_booking.BuildingBlocks.ValueObjects;

namespace Business.Domain.Aggregates;

public class Business : AggregateRoot<BusinessId> 
{
    public string Name { get; private set; } = null!;
    public UserId OwnerId { get; private set; } 
    
    public string Description { get; private set; }
    public Location Location { get; private set; } 
    
    private readonly List<BookableService> _services = new();
    public IReadOnlyList<BookableService> Services => _services;

    private readonly List<WorkingHours> _workingHours = new();
    public IReadOnlyCollection<WorkingHours> WorkingHours => _workingHours.AsReadOnly();
    
    private readonly List<EmployeeId> _employeeIds = new();
    public IReadOnlyList<EmployeeId> EmployeeIds => _employeeIds.AsReadOnly();
    
    public BusinessStatus Status { get; private set; }
    
    private Business() { }

    private Business(BusinessId id, string name, Location location, UserId ownerId, string description) : base(id)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Business name cannot be empty.", nameof(name));

        if (string.IsNullOrWhiteSpace(location.City) || string.IsNullOrWhiteSpace(location.Street))
            throw new ArgumentException("Business location cannot be empty.", nameof(location));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Business description cannot be empty.", nameof(description));

        if (ownerId.Value == Guid.Empty)
            throw new ArgumentException("Business owner id cannot be empty.", nameof(ownerId));

        Name = name;
        OwnerId = ownerId;
        Description = description;
        Location = location;
        Status = BusinessStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }
    
    public static Business Create(string name, UserId ownerId, string description, Location location)
    {
        var businessId = BusinessId.New();
        return new Business(businessId, name, location, ownerId, description);
    }

    public static Business Create(BusinessId id, string name, UserId ownerId, string description,
        Location location)
        => new(id, name, location, ownerId, description);

    public void AddService(BookableService service)
    {
        ArgumentNullException.ThrowIfNull(service);

        if (Status == BusinessStatus.Archived)
            throw new InvalidOperationException("Cannot modify an archived business.");

        if (service.BusinessId != Id)
            throw new InvalidOperationException("Service is not associated with this business.");

        if (_services.Any(s =>
                s.Id == service.Id ||
                string.Equals(s.ServiceName, service.ServiceName, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Service with this name already exists.");

        _services.Add(service);
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddEmployee(EmployeeId employeeId)
    {
        if (_employeeIds.Contains(employeeId))
            return;

        _employeeIds.Add(employeeId);
    }

    public void UpdateInfo(string newName, string newDescription, Location newLocation)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("New business name cannot be empty.", nameof(newName));
        
        if (string.IsNullOrWhiteSpace(newDescription))
            throw new ArgumentException("New business description cannot be empty.", nameof(newDescription));

        if (string.IsNullOrWhiteSpace(newLocation.City) || string.IsNullOrWhiteSpace(newLocation.Street))
            throw new ArgumentException("New business location cannot be empty.", nameof(newLocation));

        Name = newName;
        Location = newLocation;
        Description = newDescription;
        UpdatedAt = DateTime.UtcNow;
    }
    
    
    public void ChangeName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("New business name cannot be empty.", nameof(newName));

        Name = newName;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void ChangeDescription(string newDescription)
    {
        if (string.IsNullOrWhiteSpace(newDescription))
            throw new ArgumentException("New business description cannot be empty.", nameof(newDescription));

        Description = newDescription;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void ChangeLocation(Location newLocation)
    {
        if (string.IsNullOrWhiteSpace(newLocation.City) || string.IsNullOrWhiteSpace(newLocation.Street))
            throw new ArgumentException("New business location cannot be empty.", nameof(newLocation));

        Location = newLocation;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void ArchiveBusiness()
    {
        Status = BusinessStatus.Archived;
        DeletedAt = DateTime.UtcNow;
    }
}

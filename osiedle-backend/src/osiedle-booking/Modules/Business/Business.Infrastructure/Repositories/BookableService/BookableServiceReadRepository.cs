using Business.Application.DTOs.BookableServiceDTOs;
using Business.Application.Interfaces.BookableService;
using Business.Domain.ValueObject;
using Business.Domain.ValueObjects;
using Business.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Business.Infrastructure.Repositories.BookableService;

public class BookableServiceReadRepository : IBookableServiceReadRepository
{
    private readonly BusinessDbContext _dbContext;

    public BookableServiceReadRepository(BusinessDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<IReadOnlyCollection<ServiceShortInfoDto>> GetBusinessServiceByBusinessId(BusinessId businessId,
        CancellationToken ct = default)
    {
        return await _dbContext.BookableServices
            .AsNoTracking()
            .Where(s => s.BusinessId == businessId)
            .Select(s => new ServiceShortInfoDto(
                s.Id.Value,
                s.EmployeeId.Value,
                s.ServiceName,
                s.Price,
                s.Duration
            ))
            .ToListAsync(ct);
    }
    
    public async Task<ServiceShortInfoDto?> GetBasicInfoByIdAsync(BookableServiceId id, CancellationToken ct)
    {
        return await _dbContext.BookableServices
            .AsNoTracking()
            .Where(s => s.Id == id) 
            .Select(s => new ServiceShortInfoDto(
                s.Id.Value,         
                s.EmployeeId.Value,
                s.ServiceName,
                s.Price,
                s.Duration
            ))
            .SingleOrDefaultAsync(ct);
    }
    
    public async Task<IReadOnlyList<ServiceShortInfoDto>> GetShortInfosByEmployeeIdAsync(EmployeeId employeeId, CancellationToken ct = default)
    {
        return await _dbContext.BookableServices
            .AsNoTracking()
            .Where(s => s.EmployeeId == employeeId)
            .Select(s => new ServiceShortInfoDto(
                s.Id.Value,
                s.EmployeeId.Value,
                s.ServiceName,
                s.Price,
                s.Duration
            ))
            .ToListAsync(ct);
    }

    public Task<bool> ExistsAsync(BookableServiceId id, CancellationToken ct = default)
    {
        return _dbContext.BookableServices
            .AsNoTracking()
            .AnyAsync(s => s.Id == id, ct);
    }

    public Task<bool> ExistsByNameForEmployeeAsync(string serviceName, EmployeeId employeeId, CancellationToken ct = default)
    {
        return _dbContext.BookableServices
            .AnyAsync(s => s.ServiceName == serviceName && s.EmployeeId == employeeId, ct);
    }
    
    public Task<bool> BelongsToEmployeeAsync(BookableServiceId id, EmployeeId employeeId, CancellationToken ct = default)
    {
        return _dbContext.BookableServices
            .AsNoTracking()
            .AnyAsync(s => s.Id == id && s.EmployeeId == employeeId, ct);
    }
}
using Business.Application.DTOs.BookableServiceDTOs;
using Business.Application.Interfaces.BookableService;
using Business.Domain.Entities;
using Business.Domain.ValueObject;
using Business.Domain.ValueObjects;
using Business.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Business.Infrastructure.Repositories.BookableService;

public class BookableServiceRepository : IBookableServiceRepository
{
    private readonly BusinessDbContext _dbContext;

    public BookableServiceRepository(BusinessDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public Task <Domain.Entities.BookableService?> GetByIdAsync(BookableServiceId id, CancellationToken ct)
    {
        return  _dbContext.BookableServices
            .SingleOrDefaultAsync(bookableService => bookableService.Id == id, ct);
            
    }

    public Task<bool> ExistsByNameForEmployeeAsync(string serviceName, EmployeeId employeeId, CancellationToken ct)
    {
        return _dbContext.BookableServices
            .AnyAsync(s => s.ServiceName == serviceName && s.EmployeeId == employeeId, ct);
    }

    public void Add(Domain.Entities.BookableService service, CancellationToken ct)
    {
        _dbContext.BookableServices.Add(service);
    }
}

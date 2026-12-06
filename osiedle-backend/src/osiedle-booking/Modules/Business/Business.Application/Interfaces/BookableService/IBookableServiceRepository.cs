using Business.Application.DTOs.BookableServiceDTOs;
using Business.Domain.ValueObject;
using Business.Domain.ValueObjects;

namespace Business.Application.Interfaces.BookableService;

public interface IBookableServiceRepository 
{
    Task <Domain.Entities.BookableService?> GetByIdAsync(BookableServiceId id, CancellationToken ct);
    
    void Add(Domain.Entities.BookableService service, CancellationToken ct);
}

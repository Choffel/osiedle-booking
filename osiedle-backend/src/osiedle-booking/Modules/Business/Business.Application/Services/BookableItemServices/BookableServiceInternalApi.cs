using Business.Application.DTOs.BookableServiceDTOs;
using Business.Application.Interfaces.BookableService;
using Business.Domain.Errors;
using Business.Domain.ValueObject;
using Business.Domain.ValueObjects;
using osiedle_booking.BuildingBlocks;

namespace Business.Application.Services.BookableItemServices;

public class BookableServiceInternalApi : IBookableServiceInternalApi
{
    private readonly IBookableServiceRepository _bookableServiceRepository;
    private readonly IBookableServiceReadRepository _bookableServiceReadRepository;
    
    public BookableServiceInternalApi(IBookableServiceRepository bookableServiceRepository,
        IBookableServiceReadRepository bookableServiceReadRepository)
    {
        _bookableServiceRepository = bookableServiceRepository;
        _bookableServiceReadRepository = bookableServiceReadRepository;
    }

    public Task<bool> ExistsAsync(BookableServiceId id, CancellationToken ct = default)
    {
        return _bookableServiceReadRepository.ExistsAsync(id, ct);
    }

    public Task<bool> BelongsToEmployeeAsync(BookableServiceId id, EmployeeId employeeId, CancellationToken ct = default)
    {
        return _bookableServiceReadRepository.BelongsToEmployeeAsync(id, employeeId, ct);
    }

    public async Task<Result<ServiceShortInfoDto>> GetServiceInfoAsync(BookableServiceId id, CancellationToken ct = default)
    {
        var serviceInfo = await _bookableServiceReadRepository.GetBasicInfoByIdAsync(id, ct);

        if (serviceInfo == null)
        {
            return Result.Failure<ServiceShortInfoDto>(BookableServiceErrors.NotFound);
        }

        return Result.Success(serviceInfo);
    }

    public async Task<Result<IReadOnlyCollection<ServiceShortInfoDto>>> GetServicesByEmployeeAsync(EmployeeId employeeId, CancellationToken ct = default)
    {
        var services = await _bookableServiceReadRepository.GetShortInfosByEmployeeIdAsync(employeeId, ct);

        return Result.Success<IReadOnlyCollection<ServiceShortInfoDto>>(services);
    }
}

using Business.Application.DTOs.BookableServiceDTOs;
using Business.Domain.ValueObject;
using Business.Domain.ValueObjects;

namespace Business.Application.Interfaces.BookableService;

public interface IBookableServiceReadRepository
{
    Task<IReadOnlyCollection<ServiceShortInfoDto>> GetBusinessServiceByBusinessId(BusinessId businessId, CancellationToken ct = default);

    Task<IReadOnlyList<ServiceShortInfoDto>> GetShortInfosByEmployeeIdAsync(EmployeeId employeeId,
        CancellationToken ct = default);
    Task<ServiceShortInfoDto?> GetBasicInfoByIdAsync(BookableServiceId id, CancellationToken ct = default);
    Task<bool> ExistsByNameForEmployeeAsync(string serviceName, EmployeeId employeeId, CancellationToken ct = default);
    Task<bool> ExistsAsync(BookableServiceId id, CancellationToken ct = default);
    Task<bool> BelongsToEmployeeAsync(BookableServiceId id, EmployeeId employeeId, CancellationToken ct = default);
}
using Business.Application.DTOs;
using Business.Application.DTOs.BusinessDTOs;
using Business.Domain.ValueObjects;

namespace Business.Application.Interfaces.Business;

public interface IBusinessReadRepository
{
    Task<BusinessResponseDto?> GetBusinessByIdForReadAsync(BusinessId businessId, CancellationToken ct = default);
    Task<BusinessShortInfoDto?> GetBusinessPage(BusinessId businessId, CancellationToken ct = default);
}
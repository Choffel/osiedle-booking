using Business.Application.DTOs;
using Business.Application.DTOs.BookableServiceDTOs;
using Business.Application.DTOs.BusinessDTOs;
using Business.Domain.ValueObjects;
using osiedle_booking.BuildingBlocks;
using osiedle_booking.BuildingBlocks.ValueObjects;

namespace Business.Application.Interfaces.Business;

public interface IBusinessManagementService
{
    Task<Result<BusinessResponseDto>> CreateBusinessAsync(CreateBusinessDto createBusinessDto, CancellationToken cancellationToken);
    Task<Result<BusinessResponseDto>> GetBusinessByIdAsync(BusinessId businessId, CancellationToken cancellationToken);
    Task<Result<BusinessShortInfoDto>> GetBusinessPage(BusinessId businessId, CancellationToken ct = default);
    Task<Result<BookableServiceResponseDto>> AddBookableServiceToBusinessAsync(
        UserId userId,
        BusinessId businessId,
        CreateBookableServiceDto dto,
        CancellationToken cancellationToken);
    Task<Result<BusinessResponseDto>> UpdateBusinessInfoAsync(UserId ownerId, BusinessId businessId, 
        UpdateBusinessInfoDto updateBusinessInfoDto, CancellationToken cancellationToken);
    
    Task<Result<BusinessResponseDto>> ArchiveBusinessAsync(UserId ownerId, BusinessId businessId, 
        CancellationToken cancellationToken);

    Task<Result<IReadOnlyCollection<MyBusinessesDto>>> GetMyBusinessByUserIdAsync(UserId userId,
        CancellationToken ct = default);
}

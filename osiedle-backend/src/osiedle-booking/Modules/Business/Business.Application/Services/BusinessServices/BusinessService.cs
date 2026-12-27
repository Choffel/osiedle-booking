using Business.Application.DTOs;
using Business.Application.DTOs.BookableServiceDTOs;
using Business.Application.DTOs.BusinessDTOs;
using Business.Application.ExtensionMethods;
using Business.Application.Interfaces;
using Business.Application.Interfaces.Business;
using Business.Application.Interfaces.Employee;
using Business.Domain.Entities;
using Business.Domain.Enums;
using Business.Domain.Errors;
using Business.Domain.ValueObjects;
using osiedle_booking.BuildingBlocks;
using osiedle_booking.BuildingBlocks.ValueObjects;

namespace Business.Application.Services.BusinessServices;

public class BusinessService : IBusinessManagementService
{
    private readonly IBusinessRepository _businessRepository;
    private readonly IBusinessReadRepository _businessReadRepositoryRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private const int DefaultPageSize = 3;
    private const int MaxPageSize = 50;

    public BusinessService(
        IBusinessRepository businessRepository,
        IBusinessReadRepository businessReadRepositoryRepository,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _businessRepository = businessRepository;
        _businessReadRepositoryRepository = businessReadRepositoryRepository;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<BusinessResponseDto>> CreateBusinessAsync(CreateBusinessDto createBusinessDto, CancellationToken cancellationToken = default)
    {
        var ownerId = UserId.From(createBusinessDto.OwnerId);
        
        var existingBusiness = await _businessRepository.ExistsByOwnerIdAsync(
            ownerId, 
            cancellationToken);
        
        if (existingBusiness)
        {
            return Result<BusinessResponseDto>.Failure(BusinessErrors.AlreadyExists);
        }
        
        
        var location = Location.Create(createBusinessDto.Location.City, createBusinessDto.Location.Street, createBusinessDto.Location.PostalCode, 
            createBusinessDto.Location.HouseNumber, createBusinessDto.Location.LocationDescription);

        var business = Domain.Aggregates.Business.Create(
            createBusinessDto.Name, 
            ownerId, 
            createBusinessDto.Description, 
            location
            );
        
        _businessRepository.Add(business, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return business.ToResponseDto();
    }
    
    public async Task<Result<BusinessResponseDto>> GetBusinessByIdAsync(BusinessId businessId, CancellationToken cancellationToken = default)
    {
        var business = await _businessReadRepositoryRepository.GetBusinessByIdForReadAsync(businessId, cancellationToken);
        if (business is null)
            return BusinessErrors.NotFound;

        return Result.Success(business);
    }

    public async Task<Result<BusinessShortInfoDto>> GetBusinessPage(BusinessId businessId,
        CancellationToken ct = default)
    {
        var business = await _businessReadRepositoryRepository.GetBusinessPage(businessId, ct);
        if (business is null)
            return BusinessErrors.NotFound;

        return Result.Success(business);
    }

    public async Task<Result<BookableServiceResponseDto>> AddBookableServiceToBusinessAsync(
        UserId userId,
        BusinessId businessId,
        CreateBookableServiceDto dto,
        CancellationToken cancellationToken = default)
    {
        var business = await _businessRepository.GetBusinessByIdAsync(businessId, cancellationToken);
        if (business is null)
            return Result.Failure<BookableServiceResponseDto>(BusinessErrors.NotFound);

        if (business.OwnerId != userId)
            return Result.Failure<BookableServiceResponseDto>(BusinessErrors.Forbidden);

        if (business.Status == BusinessStatus.Archived)
            return Result.Failure<BookableServiceResponseDto>(BusinessErrors.Archived);
        
        if (business.Services.Any(service =>
                string.Equals(service.ServiceName, dto.ServiceName, StringComparison.OrdinalIgnoreCase)))
            return Result.Failure<BookableServiceResponseDto>(BookableServiceErrors.NameAlreadyTaken);

        var employeeId = EmployeeId.From(dto.EmployeeId);
        var employee = await _employeeRepository.GetEmployeeByIdAsync(employeeId, cancellationToken);
        if (employee is null)
            return Result.Failure<BookableServiceResponseDto>(BookableServiceErrors.EmployeeNotFound);

        if (employee.Status != EmploymentStatus.Active)
            return Result.Failure<BookableServiceResponseDto>(BookableServiceErrors.EmployeeNotActive);

        if (employee.BusinessId != businessId)
            return Result.Failure<BookableServiceResponseDto>(BookableServiceErrors.EmployeeNotBelongToBusiness);

        var service = BookableService.Create(
            employeeId,
            dto.ServiceName,
            dto.ServiceDescription,
            dto.ServicePrice,
            dto.ServiceDuration);
        service.AddToBusiness(businessId);
        business.AddService(service);
        employee.AddBookableService(service);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new BookableServiceResponseDto(
            service.EmployeeId.Value,
            service.Id.Value,
            service.ServiceName,
            service.Description,
            service.Price,
            service.Duration));
    }
    
    public async Task<Result<BusinessResponseDto>> UpdateBusinessInfoAsync(UserId userId, BusinessId businessId,
        UpdateBusinessInfoDto updateBusinessInfoDto, CancellationToken cancellationToken = default)
    {
        var business = await _businessRepository.GetBusinessByIdAsync(businessId, cancellationToken);

        if (business is null)
        {
            return Result<BusinessResponseDto>.Failure(BusinessErrors.NotFound);
        }
        if (business.OwnerId != userId)
            return Result<BusinessResponseDto>.Failure(BusinessErrors.Forbidden);
        
        var newLocation = Location.Create(updateBusinessInfoDto.NewLocation.City,
            updateBusinessInfoDto.NewLocation.Street,
            updateBusinessInfoDto.NewLocation.PostalCode,
            updateBusinessInfoDto.NewLocation.HouseNumber,
            updateBusinessInfoDto.NewLocation.LocationDescription);

        business.UpdateInfo(updateBusinessInfoDto.NewName, updateBusinessInfoDto.NewDescription, newLocation);
        
        business.ChangeName(updateBusinessInfoDto.NewName);
        
        business.ChangeDescription(updateBusinessInfoDto.NewDescription);
        
        business.ChangeLocation(newLocation);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return business.ToResponseDto();
    }

    public async Task<Result<BusinessResponseDto>> ArchiveBusinessAsync(UserId userId, BusinessId businessId,
        CancellationToken cancellationToken = default)
    {
        var business = await _businessRepository.GetBusinessByIdAsync(businessId, cancellationToken);

        if (business is null)
            return BusinessErrors.NotFound;
        if (business.OwnerId != userId)
            return Result<BusinessResponseDto>.Failure(BusinessErrors.Forbidden);

        business.ArchiveBusiness();
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return business.ToResponseDto();
    }

    public async Task<Result<IReadOnlyCollection<MyBusinessesDto>>> GetMyBusinessByUserIdAsync(UserId userId,
        CancellationToken ct = default)
    {
        var businesses = await _businessReadRepositoryRepository.GetMyBusinessesByUserIdAsync(userId, ct);

        return Result.Success(businesses);
    }
}

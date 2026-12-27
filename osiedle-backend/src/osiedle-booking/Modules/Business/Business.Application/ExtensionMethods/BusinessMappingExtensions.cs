using Business.Application.DTOs;
using Business.Application.DTOs.BookableServiceDTOs;
using Business.Application.DTOs.BusinessDTOs;
using Business.Application.DTOs.EmployeeDTOs;
using Business.Domain.Enums;

namespace Business.Application.ExtensionMethods;

public static class BusinessMappingExtensions
{
    public static BusinessResponseDto ToResponseDto(this Domain.Aggregates.Business business)
    {
        return new BusinessResponseDto(
            business.Id.Value,
            business.OwnerId.Value,
            business.Name,
            business.Description,
            new LocationDto(business.Location.City, business.Location.Street, business.Location.PostalCode,
            business.Location.HouseNumber, business.Location.LocationDescription),
            business.Status.ToString(),
            business.CreatedAt,
            business.UpdatedAt
        );
    }
}
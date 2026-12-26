namespace Business.Application.DTOs.BusinessDTOs;

public record LocationDto(
    string City,
    string Street,
    string PostalCode,
    string HouseNumber,
    string? LocationDescription
);

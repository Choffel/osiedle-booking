using Business.Application.DTOs;
using Business.Application.DTOs.BusinessDTOs;
using Business.Application.Interfaces.Business;
using Business.Domain.ValueObjects;
using Business.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Business.Infrastructure.Repositories.Business;

public class BusinessReadRepository : IBusinessReadRepository
{
    private readonly BusinessDbContext _context;
    public BusinessReadRepository(BusinessDbContext context)
    {
        _context = context;
    }
    
    public async Task<BusinessResponseDto?> GetBusinessByIdForReadAsync(BusinessId businessId, CancellationToken ct = default)
    {
        var business = await _context.Businesses
            .AsNoTracking()
            .Where(b => b.Id == businessId)
            .Select(b => new BusinessResponseDto(
                b.Id.Value,
                b.OwnerId.Value,
                b.Name,
                b.Description,
                new LocationDto(b.Location.City, b.Location.Street),
                b.Status.ToString(),
                b.CreatedAt,
                b.UpdatedAt
            ))
            .FirstOrDefaultAsync(ct);

        return business;
    }
    
    public async Task<BusinessShortInfoDto?> GetBusinessPage(BusinessId businessId, CancellationToken ct)
    {
        var businessDto = await _context.Businesses
            .AsNoTracking()
            .Where(b => b.Id == businessId)
            .Select(s => new BusinessShortInfoDto(
                s.Id.Value,
                s.OwnerId.Value,
                s.Name,
                string.Empty,
                s.Description,
                new LocationDto(s.Location.City, s.Location.Street)
            ))
            .FirstOrDefaultAsync(ct);

        return businessDto;
    }
}
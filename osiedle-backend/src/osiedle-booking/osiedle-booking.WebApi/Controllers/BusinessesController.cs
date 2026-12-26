using System.Security.Claims;
using Business.Application.DTOs;
using Business.Application.DTOs.BookableServiceDTOs;
using Business.Application.DTOs.BusinessDTOs;
using Business.Application.Interfaces.Business;
using Business.Domain.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using osiedle_booking.BuildingBlocks;
using osiedle_booking.BuildingBlocks.ValueObjects;
using osiedle_booking.WebApi.Extensions;

namespace osiedle_booking.WebApi.Controllers;

[ApiController]
[Route("api/Business/[controller]")]
[Authorize]
public class BusinessesController : ControllerBase
{
    private readonly IBusinessManagementService _businessManagementService;

    public BusinessesController(IBusinessManagementService businessManagementService)
    {
        _businessManagementService = businessManagementService;
    }

    [HttpPost]
    public async Task<ActionResult<BusinessResponseDto>> CreateBusinessAsync(
        [FromBody] CreateBusinessDto dto,
        CancellationToken ct = default)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return (await _businessManagementService.CreateBusinessAsync(dto with { OwnerId = userId }, ct)).ToActionResult();
    }

    /*[HttpGet("{businessId:guid}")] 
    [AllowAnonymous]
    public async Task<ActionResult<BusinessResponseDto>> GetBusinessByIdAsync( 
        [FromRoute] Guid businessId,
        CancellationToken ct = default)
    {
        var business = BusinessId.From(businessId);
        return (await _businessManagementService.GetBusinessByIdAsync(business, ct)).ToActionResult();
    }
    */
    
    [HttpGet("my")]
    public async Task<ActionResult<IReadOnlyCollection<MyBusinessesDto>>> GetMyBusinessesAsync(
        CancellationToken ct = default)
    {
        var userId = UserId.From(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
        return (await _businessManagementService.GetMyBusinessByUserIdAsync(userId, ct)).ToActionResult();
    }

    [HttpGet("{businessId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<BusinessShortInfoDto>> GetBusinessByIdAsync(
        [FromRoute] Guid businessId,
        CancellationToken ct = default)
    {
        var business = BusinessId.From(businessId);
        return (await _businessManagementService.GetBusinessPage(business, ct)).ToActionResult();
    }

    [HttpPost("{businessId:guid}/services")]
    public async Task<ActionResult<BookableServiceResponseDto>> AddBookableServiceToBusinessAsync(
        [FromRoute] Guid businessId,
        [FromBody] CreateBookableServiceDto dto,
        CancellationToken ct = default)
    {
        var ownerId = UserId.From(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
        return (await _businessManagementService.AddBookableServiceToBusinessAsync(
            ownerId, BusinessId.From(businessId), dto, ct)).ToActionResult();
    }
    
    [HttpPut("{businessId:guid}")]
    public async Task<ActionResult<BusinessResponseDto>> UpdateBusinessInfoAsync(
        Guid businessId,
        [FromBody] UpdateBusinessInfoDto dto,
        CancellationToken ct = default)
    {
        var business = BusinessId.From(businessId);
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = UserId.From(userId);
        
        return (await _businessManagementService.UpdateBusinessInfoAsync(user, business, dto, ct)).ToActionResult();
    }

    [HttpPost("{businessId:guid}/archive")]
    public async Task<ActionResult<BusinessResponseDto>> ArchiveBusinessAsync(
        [FromRoute] Guid businessId,
        CancellationToken ct = default)
    {
        var business = BusinessId.From(businessId);
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = UserId.From(userId);
        
        return (await _businessManagementService.ArchiveBusinessAsync(user, business, ct)).ToActionResult();
    }
}

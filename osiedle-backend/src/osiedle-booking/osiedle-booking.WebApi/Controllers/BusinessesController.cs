using System.Security.Claims;
using Business.Application.DTOs;
using Business.Application.DTOs.BookableServiceDTOs;
using Business.Application.DTOs.BusinessDTOs;
using Business.Application.DTOs.EmployeeDTOs;
using Business.Application.Interfaces.Business;
using Business.Domain.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using osiedle_booking.BuildingBlocks;
using osiedle_booking.BuildingBlocks.ValueObjects;
using osiedle_booking.WebApi.Extensions;

namespace osiedle_booking.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BusinessesController : ControllerBase
{
    private readonly IBusinessManagementService _businessManagementService;
    private readonly IBusinessWorkingHoursService _businessWorkingHoursService;

    public BusinessesController(
        IBusinessManagementService businessManagementService,
        IBusinessWorkingHoursService businessWorkingHoursService)
    {
        _businessManagementService = businessManagementService;
        _businessWorkingHoursService = businessWorkingHoursService;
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

    [HttpPut("{businessId:guid}/working-hours")]
    public async Task<ActionResult> SetWorkingHoursAsync(
        Guid businessId,
        [FromBody] SetWorkingHoursDto dto,
        CancellationToken ct = default)
    {
        var userId = UserId.From(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
        return (await _businessWorkingHoursService.SetWorkingHoursAsync(
            userId, BusinessId.From(businessId), dto, ct)).ToActionResult();
    }

    [HttpDelete("{businessId:guid}/working-hours")]
    public async Task<ActionResult> ClearWorkingHoursAsync(
        Guid businessId,
        [FromQuery] DateOnly date,
        CancellationToken ct = default)
    {
        var userId = UserId.From(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
        return (await _businessWorkingHoursService.ClearWorkingHoursAsync(
            userId, BusinessId.From(businessId), date, ct)).ToActionResult();
    }

    [AllowAnonymous]
    [HttpGet("{businessId:guid}/working-hours")]
    public async Task<ActionResult<IReadOnlyCollection<WorkingHoursDto>>> GetWorkingHoursForRangeAsync(
        Guid businessId,
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate,
        CancellationToken ct = default)
    {
        return (await _businessWorkingHoursService.GetWorkingHoursForRangeAsync(
            BusinessId.From(businessId), startDate, endDate, ct)).ToActionResult();
    }
}

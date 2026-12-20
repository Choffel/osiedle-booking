using System.Security.Claims;
using Business.Application.DTOs.EmployeeDTOs;
using Business.Application.DTOs.WorkingHoursDTOs;
using Business.Application.Interfaces.Employee;
using Business.Domain.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using osiedle_booking.BuildingBlocks.ValueObjects;
using osiedle_booking.WebApi.Extensions;

namespace osiedle_booking.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeManagementService _employeeManagementService;
    
    public EmployeesController(
        IEmployeeManagementService employeeManagementService,
        IEmployeeWorkingHoursService employeeWorkingHoursService)
    {
        _employeeManagementService = employeeManagementService;
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeId>> CreateEmployeeAsync(
        [FromBody] EmployeeCreateDto dto,
        CancellationToken ct = default)
    {
        var userId = UserId.From(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
        return (await _employeeManagementService.CreateEmployeeAsync(userId, dto, ct)).ToActionResult();
    }

    [HttpPost("business/{businessId:guid}/self")]
    public async Task<ActionResult<EmployeeId>> CreateBusinessOwnerEmployeeAsync(
        Guid businessId,
        [FromBody] EmployeeCreateDto dto,
        CancellationToken ct = default)
    {
        var userId = UserId.From(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
        return (await _employeeManagementService.CreateBusinessOwnerEmployeeAsync(
            userId, BusinessId.From(businessId), dto, ct)).ToActionResult();
    }
    
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<EmployeeResponseDto>>> GetAllEmployeesByBusinessIdAsync(
        Guid businessId,
        CancellationToken ct = default)
    {
        var business = BusinessId.From(businessId);
        return (await _employeeManagementService.GetAllEmployeesByBusinessIdAsync(business, ct)).ToActionResult();
    }

    /// <summary>
    /// Public list of active employees for a business. Does not expose emails.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("public/{businessId:guid}")]
    public async Task<ActionResult<IReadOnlyCollection<EmployeePublicDto>>> GetPublicEmployeesByBusinessIdAsync(
        Guid businessId,
        CancellationToken ct = default)
    {
        var business = BusinessId.From(businessId);
        return (await _employeeManagementService.GetPublicEmployeesByBusinessIdAsync(business, ct)).ToActionResult();
    }

    [HttpPut("{employeeId:guid}/profile")]
    public async Task<ActionResult> UpdateProfileAsync(
        Guid employeeId,
        [FromBody] UpdateEmployeeProfileDto dto,
        CancellationToken ct = default)
    {
        var employee = EmployeeId.From(employeeId);
        var userId = UserId.From(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));

        return (await _employeeManagementService.UpdateProfileAsync(userId, employee, dto, ct))
            .ToActionResult();
    }

    [HttpPost("{employeeId:guid}/deactivate")]
    public async Task<ActionResult> DeactivateEmployeeAsync(
        Guid employeeId,
        CancellationToken ct = default)
    {
        var employee = EmployeeId.From(employeeId);
        var userId = UserId.From(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));

        return (await _employeeManagementService.DeactivateEmployeeAsync(userId, employee, ct))
            .ToActionResult();
    }

    [HttpPut("{employeeId:guid}/working-hours")]
    public async Task<ActionResult<WorkingHoursDto>> SetWorkingHoursAsync(
        Guid employeeId,
        [FromBody] WorkingHoursDto dto,
        CancellationToken ct = default)
    {
        var employee = EmployeeId.From(employeeId);
        var userId = UserId.From(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));

        return (await _employeeManagementService.SetWorkingHoursToEmployeeAsync(userId, employee, dto, ct)).ToActionResult();
    }

    // [HttpDelete("{employeeId:guid}/working-hours")]
    // public async Task<ActionResult> ClearWorkingHoursAsync(
    //     Guid employeeId,
    //     [FromQuery] DateOnly date,
    //     CancellationToken ct = default)
    // {
    //     var employee = EmployeeId.From(employeeId);
    //     var userId = UserId.From(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));

    //     return (await _employeeManagementService.(userId, employee, date, ct)).ToActionResult();
    // }

    [HttpGet("{employeeId:guid}/working-hours")]
    public async Task<ActionResult<WorkingHoursDto>> GetWorkingHoursAsync(
        Guid employeeId,
        [FromQuery] DateOnly date,
        CancellationToken ct = default)
    {
        var employee = EmployeeId.From(employeeId);
        var userId = UserId.From(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
        
        return (await _employeeManagementService.GetWorkingHoursOfEmployeeAsync(userId, 
        employee, date, ct)).ToActionResult();
    }
}

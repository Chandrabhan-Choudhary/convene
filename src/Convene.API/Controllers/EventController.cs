using System.Security.Claims;
using Convene.Application.DTOs;
using Convene.Application.Interfaces;
using Convene.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Convene.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService) => _eventService = eventService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventResponse>>> GetAll([FromQuery] string? category, [FromQuery] string? search)
        => Ok(await _eventService.GetAllAsync(category, search));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventResponse>> GetById(int id)
        => Ok(await _eventService.GetByIdAsync(id));

    [Authorize(Roles = $"{Roles.EventOrganiser},{Roles.SuperAdmin}")]
    [HttpPost]
    public async Task<ActionResult<EventResponse>> Create(CreateEventRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var created = await _eventService.CreateAsync(userId, request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [Authorize(Roles = $"{Roles.EventOrganiser},{Roles.SuperAdmin}")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<EventResponse>> Update(int id, UpdateEventRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role)!;
        return Ok(await _eventService.UpdateAsync(id, userId, role, request));
    }

    [Authorize(Roles = $"{Roles.EventOrganiser},{Roles.SuperAdmin}")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role)!;
        await _eventService.DeleteAsync(id, userId, role);
        return NoContent();
    }

    [Authorize(Roles = Roles.SuperAdmin)]
    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardSummaryResponse>> GetDashboard()
        => Ok(await _eventService.GetDashboardSummaryAsync());
}
using System.Security.Claims;
using Convene.Application.DTOs;
using Convene.Application.Interfaces;
using Convene.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Convene.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService) => _bookingService = bookingService;

    [HttpPost("event/{eventId:int}")]
    public async Task<ActionResult<BookingResponse>> Book(int eventId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        return Ok(await _bookingService.BookEventAsync(eventId, userId));
    }

    [HttpDelete("{bookingId:int}")]
    public async Task<IActionResult> Cancel(int bookingId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role)!;
        await _bookingService.CancelBookingAsync(bookingId, userId, role);
        return NoContent();
    }

    [HttpGet("my")]
    public async Task<ActionResult<IEnumerable<BookingResponse>>> GetMyBookings()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        return Ok(await _bookingService.GetMyBookingsAsync(userId));
    }

    [Authorize(Roles = $"{Roles.EventOrganiser},{Roles.SuperAdmin}")]
    [HttpGet("event/{eventId:int}")]
    public async Task<ActionResult<IEnumerable<BookingResponse>>> GetEventBookings(int eventId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role)!;
        return Ok(await _bookingService.GetEventBookingsAsync(eventId, userId, role));
    }

    [HttpGet("notifications")]
    public async Task<ActionResult<IEnumerable<NotificationResponse>>> GetMyNotifications()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        return Ok(await _bookingService.GetMyNotificationsAsync(userId));
    }

    [HttpPatch("notifications/{id:int}/read")]
    public async Task<IActionResult> MarkRead(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        await _bookingService.MarkNotificationReadAsync(id, userId);
        return NoContent();
    }
}
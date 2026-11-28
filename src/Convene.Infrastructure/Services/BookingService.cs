using Convene.Application.DTOs;
using Convene.Application.Interfaces;
using Convene.Domain.Constants;
using Convene.Domain.Entities;
using Convene.Domain.Enums;
using Convene.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Convene.Infrastructure.Services;

public class BookingService : IBookingService
{
    private readonly AppDbContext _db;

    public BookingService(AppDbContext db) => _db = db;

    public async Task<BookingResponse> BookEventAsync(int eventId, string participantId)
    {
        var ev = await _db.Events
            .Include(e => e.Bookings)
            .FirstOrDefaultAsync(e => e.Id == eventId)
            ?? throw new KeyNotFoundException("Event not found.");

        if (ev.Status != EventStatus.Published)
            throw new InvalidOperationException("Event is not open for bookings.");

        var alreadyBooked = ev.Bookings.Any(b =>
            b.ParticipantId == participantId && b.Status != BookingStatus.Cancelled);

        if (alreadyBooked)
            throw new InvalidOperationException("You already have an active booking for this event.");

        var confirmedCount = ev.Bookings.Count(b => b.Status == BookingStatus.Confirmed);
        var status = confirmedCount < ev.Capacity ? BookingStatus.Confirmed : BookingStatus.Waitlisted;

        var booking = new Booking
        {
            EventId = eventId,
            ParticipantId = participantId,
            Status = status
        };

        _db.Bookings.Add(booking);
        _db.Notifications.Add(new Notification
        {
            UserId = participantId,
            Type = NotificationType.Confirmation,
            Message = status == BookingStatus.Confirmed
                ? $"Booking confirmed for {ev.Title}."
                : $"Event is full. You have been waitlisted for {ev.Title}."
        });

        await _db.SaveChangesAsync();

        var saved = await _db.Bookings
            .Include(b => b.Event)
            .Include(b => b.Participant)
            .FirstAsync(b => b.Id == booking.Id);

        return MapToResponse(saved);
    }

    public async Task CancelBookingAsync(int bookingId, string userId, string userRole)
    {
        var booking = await _db.Bookings
            .Include(b => b.Event)
            .FirstOrDefaultAsync(b => b.Id == bookingId)
            ?? throw new KeyNotFoundException("Booking not found.");

        if (booking.ParticipantId != userId && booking.Event.OrganiserId != userId && userRole != Roles.SuperAdmin)
            throw new UnauthorizedAccessException("You do not have permission to cancel this booking.");

        if (booking.Status == BookingStatus.Cancelled)
            throw new InvalidOperationException("Booking is already cancelled.");

        var wasConfirmed = booking.Status == BookingStatus.Confirmed;
        booking.Status = BookingStatus.Cancelled;

        _db.Notifications.Add(new Notification
        {
            UserId = booking.ParticipantId,
            Type = NotificationType.Cancellation,
            Message = $"Your booking for {booking.Event.Title} was cancelled."
        });

        if (wasConfirmed)
        {
            var nextWaitlisted = await _db.Bookings
                .Where(b => b.EventId == booking.EventId && b.Status == BookingStatus.Waitlisted)
                .OrderBy(b => b.BookedAt)
                .FirstOrDefaultAsync();

            if (nextWaitlisted is not null)
            {
                nextWaitlisted.Status = BookingStatus.Confirmed;
                _db.Notifications.Add(new Notification
                {
                    UserId = nextWaitlisted.ParticipantId,
                    Type = NotificationType.Confirmation,
                    Message = $"A seat opened up! Your waitlisted booking for {booking.Event.Title} is now confirmed."
                });
            }
        }

        await _db.SaveChangesAsync();
    }

    public async Task<IEnumerable<BookingResponse>> GetMyBookingsAsync(string participantId)
    {
        var bookings = await _db.Bookings
            .Include(b => b.Event)
            .Include(b => b.Participant)
            .Where(b => b.ParticipantId == participantId)
            .OrderByDescending(b => b.BookedAt)
            .ToListAsync();

        return bookings.Select(MapToResponse);
    }

    public async Task<IEnumerable<BookingResponse>> GetEventBookingsAsync(int eventId, string userId, string userRole)
    {
        var ev = await _db.Events.FindAsync(eventId)
            ?? throw new KeyNotFoundException("Event not found.");

        if (ev.OrganiserId != userId && userRole != Roles.SuperAdmin)
            throw new UnauthorizedAccessException("You do not have permission to view these bookings.");

        var bookings = await _db.Bookings
            .Include(b => b.Event)
            .Include(b => b.Participant)
            .Where(b => b.EventId == eventId)
            .OrderBy(b => b.BookedAt)
            .ToListAsync();

        return bookings.Select(MapToResponse);
    }

    public async Task<IEnumerable<NotificationResponse>> GetMyNotificationsAsync(string userId)
    {
        return await _db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationResponse(n.Id, n.Message, n.Type, n.IsRead, n.CreatedAt))
            .ToListAsync();
    }

    public async Task MarkNotificationReadAsync(int notificationId, string userId)
    {
        var notification = await _db.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId)
            ?? throw new KeyNotFoundException("Notification not found.");

        notification.IsRead = true;
        await _db.SaveChangesAsync();
    }

    private static BookingResponse MapToResponse(Booking b) => new(
        b.Id,
        b.EventId,
        b.Event?.Title ?? string.Empty,
        b.ParticipantId,
        b.Participant?.FullName ?? string.Empty,
        b.Status,
        b.BookedAt);
}
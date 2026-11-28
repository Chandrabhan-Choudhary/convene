using Convene.Application.DTOs;
using Convene.Application.Interfaces;
using Convene.Domain.Constants;
using Convene.Domain.Entities;
using Convene.Domain.Enums;
using Convene.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Convene.Infrastructure.Services;

public class EventService : IEventService
{
    private readonly AppDbContext _db;

    public EventService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<EventResponse>> GetAllAsync(string? category = null, string? search = null)
    {
        var query = _db.Events
            .Include(e => e.Organiser)
            .Include(e => e.Bookings)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(e => e.Category.ToLower() == category.ToLower());

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(e => e.Title.Contains(search) || e.Location.Contains(search));

        var events = await query.OrderBy(e => e.StartDate).ToListAsync();
        return events.Select(MapToResponse);
    }

    public async Task<EventResponse> GetByIdAsync(int id)
    {
        var ev = await _db.Events
            .Include(e => e.Organiser)
            .Include(e => e.Bookings)
            .FirstOrDefaultAsync(e => e.Id == id)
            ?? throw new KeyNotFoundException("Event not found.");

        return MapToResponse(ev);
    }

    public async Task<EventResponse> CreateAsync(string organiserId, CreateEventRequest request)
    {
        if (request.EndDate <= request.StartDate)
            throw new InvalidOperationException("End date must be after start date.");

        if (request.Capacity <= 0)
            throw new InvalidOperationException("Capacity must be greater than zero.");

        var ev = new Event
        {
            Title = request.Title,
            Description = request.Description,
            Category = request.Category,
            Location = request.Location,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Capacity = request.Capacity,
            Status = EventStatus.Published,
            OrganiserId = organiserId
        };

        _db.Events.Add(ev);
        await _db.SaveChangesAsync();

        return await GetByIdAsync(ev.Id);
    }

    public async Task<EventResponse> UpdateAsync(int id, string userId, string userRole, UpdateEventRequest request)
    {
        var ev = await _db.Events.FindAsync(id)
            ?? throw new KeyNotFoundException("Event not found.");

        if (ev.OrganiserId != userId && userRole != Roles.SuperAdmin)
            throw new UnauthorizedAccessException("You do not have permission to update this event.");

        if (request.EndDate <= request.StartDate)
            throw new InvalidOperationException("End date must be after start date.");

        ev.Title = request.Title;
        ev.Description = request.Description;
        ev.Category = request.Category;
        ev.Location = request.Location;
        ev.StartDate = request.StartDate;
        ev.EndDate = request.EndDate;
        ev.Capacity = request.Capacity;
        ev.Status = request.Status;

        await _db.SaveChangesAsync();
        return await GetByIdAsync(ev.Id);
    }

    public async Task DeleteAsync(int id, string userId, string userRole)
    {
        var ev = await _db.Events.FindAsync(id)
            ?? throw new KeyNotFoundException("Event not found.");

        if (ev.OrganiserId != userId && userRole != Roles.SuperAdmin)
            throw new UnauthorizedAccessException("You do not have permission to delete this event.");

        _db.Events.Remove(ev);
        await _db.SaveChangesAsync();
    }

    public async Task<DashboardSummaryResponse> GetDashboardSummaryAsync()
    {
        var totalEvents = await _db.Events.CountAsync();
        var publishedEvents = await _db.Events.CountAsync(e => e.Status == EventStatus.Published);
        var confirmed = await _db.Bookings.CountAsync(b => b.Status == BookingStatus.Confirmed);
        var waitlisted = await _db.Bookings.CountAsync(b => b.Status == BookingStatus.Waitlisted);

        return new DashboardSummaryResponse(totalEvents, publishedEvents, confirmed, waitlisted);
    }

    private static EventResponse MapToResponse(Event ev) => new(
        ev.Id,
        ev.Title,
        ev.Description,
        ev.Category,
        ev.Location,
        ev.StartDate,
        ev.EndDate,
        ev.Capacity,
        ev.Bookings.Count(b => b.Status == BookingStatus.Confirmed),
        ev.Bookings.Count(b => b.Status == BookingStatus.Waitlisted),
        ev.Status,
        ev.OrganiserId,
        ev.Organiser?.FullName ?? string.Empty);
}
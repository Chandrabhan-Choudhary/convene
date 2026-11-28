using Convene.Application.DTOs;

namespace Convene.Application.Interfaces;

public interface IEventService
{
    Task<IEnumerable<EventResponse>> GetAllAsync(string? category = null, string? search = null);
    Task<EventResponse> GetByIdAsync(int id);
    Task<EventResponse> CreateAsync(string organiserId, CreateEventRequest request);
    Task<EventResponse> UpdateAsync(int id, string userId, string userRole, UpdateEventRequest request);
    Task DeleteAsync(int id, string userId, string userRole);
    Task<DashboardSummaryResponse> GetDashboardSummaryAsync();
}
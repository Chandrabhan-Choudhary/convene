using Convene.Application.DTOs;

namespace Convene.Application.Interfaces;

public interface IBookingService
{
    Task<BookingResponse> BookEventAsync(int eventId, string participantId);
    Task CancelBookingAsync(int bookingId, string userId, string userRole);
    Task<IEnumerable<BookingResponse>> GetMyBookingsAsync(string participantId);
    Task<IEnumerable<BookingResponse>> GetEventBookingsAsync(int eventId, string userId, string userRole);
    Task<IEnumerable<NotificationResponse>> GetMyNotificationsAsync(string userId);
    Task MarkNotificationReadAsync(int notificationId, string userId);
}
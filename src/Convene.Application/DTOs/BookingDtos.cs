using Convene.Domain.Enums;

namespace Convene.Application.DTOs;

public record BookingResponse(
    int Id,
    int EventId,
    string EventTitle,
    string ParticipantId,
    string ParticipantName,
    BookingStatus Status,
    DateTime BookedAt);

public record NotificationResponse(
    int Id,
    string Message,
    NotificationType Type,
    bool IsRead,
    DateTime CreatedAt);

public record DashboardSummaryResponse(
    int TotalEvents,
    int PublishedEvents,
    int TotalConfirmedBookings,
    int TotalWaitlistedBookings);
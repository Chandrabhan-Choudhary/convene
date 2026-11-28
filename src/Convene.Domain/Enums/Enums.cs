namespace Convene.Domain.Enums;

public enum EventStatus
{
    Draft = 0,
    Published = 1,
    Cancelled = 2,
    Completed = 3
}

public enum BookingStatus
{
    Confirmed = 0,
    Waitlisted = 1,
    Cancelled = 2
}

public enum NotificationType
{
    Confirmation = 0,
    Reminder = 1,
    Cancellation = 2
}
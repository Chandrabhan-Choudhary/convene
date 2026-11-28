using Convene.Domain.Enums;

namespace Convene.Domain.Entities;

public class Booking
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public Event Event { get; set; } = null!;
    public string ParticipantId { get; set; } = string.Empty;
    public ApplicationUser Participant { get; set; } = null!;
    public BookingStatus Status { get; set; }
    public DateTime BookedAt { get; set; } = DateTime.UtcNow;
}
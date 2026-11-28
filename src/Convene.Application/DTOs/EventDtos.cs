using Convene.Domain.Enums;

namespace Convene.Application.DTOs;

public record CreateEventRequest(
    string Title,
    string Description,
    string Category,
    string Location,
    DateTime StartDate,
    DateTime EndDate,
    int Capacity);

public record UpdateEventRequest(
    string Title,
    string Description,
    string Category,
    string Location,
    DateTime StartDate,
    DateTime EndDate,
    int Capacity,
    EventStatus Status);

public record EventResponse(
    int Id,
    string Title,
    string Description,
    string Category,
    string Location,
    DateTime StartDate,
    DateTime EndDate,
    int Capacity,
    int ConfirmedCount,
    int WaitlistedCount,
    EventStatus Status,
    string OrganiserId,
    string OrganiserName);
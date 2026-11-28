using Convene.Domain.Constants;
using Convene.Domain.Entities;
using Convene.Domain.Enums;
using Convene.Infrastructure.Data;
using Convene.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Convene.UnitTests;

public class BookingServiceTests
{
    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task BookEventAsync_WhenAtCapacity_PlacesParticipantOnWaitlist()
    {
        using var db = CreateDbContext();
        var user1 = new ApplicationUser { Id = "u1", FullName = "User One", Email = "u1@test.com" };
        var user2 = new ApplicationUser { Id = "u2", FullName = "User Two", Email = "u2@test.com" };
        var ev = new Event
        {
            Title = "Cloud Summit",
            Category = "Tech",
            Location = "Bhopal",
            StartDate = DateTime.UtcNow.AddDays(1),
            EndDate = DateTime.UtcNow.AddDays(2),
            Capacity = 1,
            Status = EventStatus.Published,
            OrganiserId = "org1"
        };

        db.Users.AddRange(user1, user2);
        db.Events.Add(ev);
        await db.SaveChangesAsync();

        var service = new BookingService(db);

        var first = await service.BookEventAsync(ev.Id, user1.Id);
        var second = await service.BookEventAsync(ev.Id, user2.Id);

        Assert.Equal(BookingStatus.Confirmed, first.Status);
        Assert.Equal(BookingStatus.Waitlisted, second.Status);
    }

    [Fact]
    public async Task CancelBookingAsync_WhenConfirmedCancelled_PromotesFirstWaitlisted()
    {
        using var db = CreateDbContext();
        var user1 = new ApplicationUser { Id = "u1", FullName = "User One", Email = "u1@test.com" };
        var user2 = new ApplicationUser { Id = "u2", FullName = "User Two", Email = "u2@test.com" };
        var ev = new Event
        {
            Title = "Hackathon",
            Category = "Tech",
            Location = "Online",
            StartDate = DateTime.UtcNow.AddDays(1),
            EndDate = DateTime.UtcNow.AddDays(2),
            Capacity = 1,
            Status = EventStatus.Published,
            OrganiserId = "org1"
        };

        db.Users.AddRange(user1, user2);
        db.Events.Add(ev);
        await db.SaveChangesAsync();

        var service = new BookingService(db);
        var first = await service.BookEventAsync(ev.Id, user1.Id);
        var second = await service.BookEventAsync(ev.Id, user2.Id);

        await service.CancelBookingAsync(first.Id, user1.Id, Roles.Participant);

        var updatedSecond = await db.Bookings.FindAsync(second.Id);
        Assert.Equal(BookingStatus.Confirmed, updatedSecond!.Status);
    }
}
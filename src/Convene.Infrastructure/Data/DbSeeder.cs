using Convene.Domain.Constants;
using Convene.Domain.Entities;
using Convene.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Convene.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var db = services.GetRequiredService<AppDbContext>();

        string[] roles = [Roles.SuperAdmin, Roles.EventOrganiser, Roles.Participant];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        const string adminEmail = "admin@convene.com";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "System Admin",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, "Admin@123");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, Roles.SuperAdmin);
        }

        if (!await db.Events.AnyAsync())
        {
            db.Events.AddRange(
                new Event
                {
                    Title = "XYZ Annual Tech Conference 2026",
                    Description = "Keynotes on cloud-native .NET 9, AI engineering, and distributed systems.",
                    Category = "Conference",
                    Location = "Main Auditorium, Bengaluru",
                    StartDate = DateTime.UtcNow.AddDays(10),
                    EndDate = DateTime.UtcNow.AddDays(10).AddHours(6),
                    Capacity = 100,
                    Status = EventStatus.Published,
                    OrganiserId = admin.Id
                },
                new Event
                {
                    Title = "Hands-on Clean Architecture with ASP.NET Core",
                    Description = "Deep-dive workshop on EF Core, JWT RBAC, and automated testing.",
                    Category = "Workshop",
                    Location = "Training Room B",
                    StartDate = DateTime.UtcNow.AddDays(5),
                    EndDate = DateTime.UtcNow.AddDays(5).AddHours(3),
                    Capacity = 2,
                    Status = EventStatus.Published,
                    OrganiserId = admin.Id
                },
                new Event
                {
                    Title = "Internal Cloud & DevOps Hackathon",
                    Description = "24-hour team sprint building CI/CD pipelines and Azure deployments.",
                    Category = "Hackathon",
                    Location = "Innovation Hub",
                    StartDate = DateTime.UtcNow.AddDays(14),
                    EndDate = DateTime.UtcNow.AddDays(15),
                    Capacity = 40,
                    Status = EventStatus.Published,
                    OrganiserId = admin.Id
                },
                new Event
                {
                    Title = "Enterprise Security & Zero Trust Webinar",
                    Description = "Live Q&A covering JWT best practices, CORS, and secret management.",
                    Category = "Webinar",
                    Location = "Microsoft Teams (Online)",
                    StartDate = DateTime.UtcNow.AddDays(3),
                    EndDate = DateTime.UtcNow.AddDays(3).AddHours(2),
                    Capacity = 200,
                    Status = EventStatus.Published,
                    OrganiserId = admin.Id
                }
            );

            await db.SaveChangesAsync();
        }
    }
}
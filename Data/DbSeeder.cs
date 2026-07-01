using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Models;

namespace MiniEventTicketing.Data;

/// <summary>
/// Seeder chạy lúc startup — chỉ thêm data nếu bảng còn trống.
/// Không dùng HasData trong migration vì Identity user phức tạp.
/// </summary>
public static class DbSeeder
{
    // ID cố định cho demo user (khớp với DemoUserId trong BookingsController)
    private static readonly Guid DemoUserId    = Guid.Parse("3BA43D62-5360-4A30-A29A-D3F2BB371CC2");
    private const string DemoUserName  = "demo@miniticketing.com";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope   = services.CreateScope();
        var context       = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Migrate DB đã được thực hiện ở Program.cs
        var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<ApplicationUser>>();

        // ── 1. Seed ApplicationUsers (Admin, Organizer, User) ──────────────────
        var usersToSeed = new List<(ApplicationUser User, string Role)>
        {
            (new ApplicationUser
            {
                Id = Guid.NewGuid(),
                FullName = "Demo Administrator",
                UserName = "admin@miniticketing.com",
                Email = "admin@miniticketing.com",
                EmailConfirmed = true
            }, RoleNames.Administrator),
            (new ApplicationUser
            {
                Id = DemoUserId, // Giữ ID này để không lỗi foreign key của Event (OrganizerId)
                FullName = "Demo Organizer",
                UserName = "organizer@miniticketing.com",
                Email = "organizer@miniticketing.com",
                EmailConfirmed = true
            }, RoleNames.Organizer),
            (new ApplicationUser
            {
                Id = Guid.NewGuid(),
                FullName = "Demo User",
                UserName = "user@miniticketing.com",
                Email = "user@miniticketing.com",
                EmailConfirmed = true
            }, RoleNames.User)
        };

        foreach (var (user, role) in usersToSeed)
        {
            if (await userManager.FindByEmailAsync(user.Email!) == null)
            {
                var result = await userManager.CreateAsync(user, "Password123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
        }

        // ── 2. Seed Venues ─────────────────────────────────────────────────
        if (!await context.Venues.AnyAsync())
        {
            var venues = new List<Venue>
            {
                new()
                {
                    Name        = "Nhà hát TP.HCM",
                    Address     = "7 Công Trường Lam Sơn, Bến Nghé",
                    City        = "TP.HCM",
                    Capacity    = 1800,
                    TotalSeats  = 1500,
                    Description = "Nhà hát opera lớn nhất miền Nam, kiến trúc Pháp cổ điển."
                },
                new()
                {
                    Name        = "SVĐ Mỹ Đình",
                    Address     = "Đường Lê Đức Thọ, Mỹ Đình",
                    City        = "Hà Nội",
                    Capacity    = 40000,
                    TotalSeats  = 36000,
                    Description = "Sân vận động quốc gia, tổ chức các sự kiện thể thao lớn."
                },
                new()
                {
                    Name        = "Trung tâm Hội nghị Quốc gia",
                    Address     = "Đường Phạm Hùng, Mỹ Đình",
                    City        = "Hà Nội",
                    Capacity    = 3000,
                    TotalSeats  = 2500,
                    Description = "Trung tâm hội nghị hiện đại, phù hợp hội thảo và concert."
                }
            };
            context.Venues.AddRange(venues);
            await context.SaveChangesAsync();
        }

        // ── 3. Seed Events + TicketTypes ───────────────────────────────────
        if (!await context.Events.AnyAsync())
        {
            var venueIds = await context.Venues
                .AsNoTracking()
                .Select(v => v.Id)
                .ToListAsync();

            var events = new List<Event>
            {
                new()
                {
                    EventCode    = "EVT-20260801-DEMO",
                    Title        = "Đêm nhạc hội Mùa Hè 2026",
                    Description  = "Đêm nhạc ngoài trời với sự tham gia của các nghệ sĩ nổi tiếng.",
                    VenueId      = venueIds[0],
                    OrganizerId  = DemoUserId,
                    StartDate    = new DateTime(2026, 8, 1, 19, 0, 0),
                    EndDate      = new DateTime(2026, 8, 1, 23, 0, 0),
                    Status       = EventStatus.Published,
                    TicketTypes  =
                    [
                        new TicketType
                        {
                            Name           = "VIP",
                            Description    = "Khu vực ghế ngồi hàng đầu, bao gồm bữa tiệc cocktail",
                            Price          = 2_500_000,
                            TotalSeats     = 100,
                            AvailableSeats = 100
                        },
                        new TicketType
                        {
                            Name           = "Standard",
                            Description    = "Khu vực ghế ngồi thông thường",
                            Price          = 800_000,
                            TotalSeats     = 500,
                            AvailableSeats = 500
                        }
                    ]
                },
                new()
                {
                    EventCode    = "EVT-20260915-DEMO",
                    Title        = "Tech Conference Vietnam 2026",
                    Description  = "Hội nghị công nghệ lớn nhất Việt Nam với hơn 50 diễn giả.",
                    VenueId      = venueIds[1 % venueIds.Count],
                    OrganizerId  = DemoUserId,
                    StartDate    = new DateTime(2026, 9, 15, 8, 0, 0),
                    EndDate      = new DateTime(2026, 9, 16, 18, 0, 0),
                    Status       = EventStatus.Published,
                    TicketTypes  =
                    [
                        new TicketType
                        {
                            Name           = "Early Bird",
                            Description    = "Vé ưu đãi sớm — 2 ngày toàn bộ hội nghị",
                            Price          = 1_200_000,
                            TotalSeats     = 200,
                            AvailableSeats = 200
                        },
                        new TicketType
                        {
                            Name           = "Regular",
                            Description    = "Vé thường — 2 ngày toàn bộ hội nghị",
                            Price          = 1_800_000,
                            TotalSeats     = 500,
                            AvailableSeats = 500
                        },
                        new TicketType
                        {
                            Name           = "1 Ngày",
                            Description    = "Vé 1 ngày tự chọn",
                            Price          = 600_000,
                            TotalSeats     = 300,
                            AvailableSeats = 300
                        }
                    ]
                },
                new()
                {
                    EventCode    = "EVT-20261010-DEMO",
                    Title        = "Lễ hội Ẩm thực Quốc tế Hà Nội",
                    Description  = "Trải nghiệm ẩm thực từ 30 quốc gia, kết hợp biểu diễn nghệ thuật.",
                    VenueId      = venueIds[2 % venueIds.Count],
                    OrganizerId  = DemoUserId,
                    StartDate    = new DateTime(2026, 10, 10, 10, 0, 0),
                    EndDate      = new DateTime(2026, 10, 12, 22, 0, 0),
                    Status       = EventStatus.Draft,
                    TicketTypes  =
                    [
                        new TicketType
                        {
                            Name           = "Ngày lẻ",
                            Description    = "Vé vào cửa 1 ngày",
                            Price          = 150_000,
                            TotalSeats     = 1000,
                            AvailableSeats = 1000
                        },
                        new TicketType
                        {
                            Name           = "Trọn gói 3 ngày",
                            Description    = "Vé vào cửa cả 3 ngày + welcome kit",
                            Price          = 350_000,
                            TotalSeats     = 300,
                            AvailableSeats = 5   // test trường hợp sắp hết chỗ
                        }
                    ]
                }
            };

            context.Events.AddRange(events);
            await context.SaveChangesAsync();
        }
    }
}

using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Models;
using Microsoft.AspNetCore.Identity;
using MiniEventTicketing.Common.Constants;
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
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // ── Tự động fix dữ liệu sự kiện tương thích enum mới ─────────────────
        try
        {
            await context.Database.ExecuteSqlRawAsync(
                @"UPDATE Events SET Status = 1 WHERE Status = 0;
                  UPDATE Events SET IsDeleted = 0, DeletedAt = NULL, DeletedBy = NULL 
                  WHERE Status = 1 AND EndDate > GETUTCDATE() AND IsDeleted = 1;");
        }
        catch { }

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

                    // Add claims for the administrator to test RequireClaim policies
                    if (role == RoleNames.Administrator)
                    {
                        await userManager.AddClaimAsync(user, new System.Security.Claims.Claim("Permission", "Event.Delete"));
                        await userManager.AddClaimAsync(user, new System.Security.Claims.Claim("Permission", "Dashboard.View"));
                    }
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
                },

                new()
                {
                    Name        = "Nhà hát Hòa Bình",
                    Address     = "240 Đường 3/2, Quận 10",
                    City        = "TP.HCM",
                    Capacity    = 2400,
                    TotalSeats  = 2200,
                    Description = "Địa điểm tổ chức liveshow, ca nhạc và sự kiện văn hóa."
                },
                new()
                {
                    Name        = "Cung Văn hóa Hữu nghị Việt Xô",
                    Address     = "91 Trần Hưng Đạo",
                    City        = "Hà Nội",
                    Capacity    = 1200,
                    TotalSeats  = 1100,
                    Description = "Trung tâm biểu diễn nghệ thuật và hội nghị."
                },
                new()
                {
                    Name        = "Trung tâm Hội chợ và Triển lãm Sài Gòn",
                    Address     = "799 Nguyễn Văn Linh, Quận 7",
                    City        = "TP.HCM",
                    Capacity    = 5000,
                    TotalSeats  = 4500,
                    Description = "Không gian triển lãm, hội nghị và sự kiện quy mô lớn."
                },
                new()
                {
                    Name        = "Cung Thể thao Tiên Sơn",
                    Address     = "Phan Đăng Lưu, Hải Châu",
                    City        = "Đà Nẵng",
                    Capacity    = 7500,
                    TotalSeats  = 7000,
                    Description = "Nhà thi đấu đa năng phục vụ thể thao và biểu diễn."
                },
                new()
                {
                    Name        = "Quảng trường 2 Tháng 4",
                    Address     = "Đường Trần Phú",
                    City        = "Nha Trang",
                    Capacity    = 12000,
                    TotalSeats  = 10000,
                    Description = "Địa điểm tổ chức lễ hội và sự kiện ngoài trời."
                },
                new()
                {
                    Name        = "Cung Quy hoạch Hội chợ và Triển lãm",
                    Address     = "Đường Trần Quốc Nghiễn",
                    City        = "Hạ Long",
                    Capacity    = 3500,
                    TotalSeats  = 3000,
                    Description = "Không gian hiện đại dành cho triển lãm và hội nghị."
                },
                new()
                {
                    Name        = "Nhà Văn hóa Thanh Niên",
                    Address     = "4 Phạm Ngọc Thạch, Quận 1",
                    City        = "TP.HCM",
                    Capacity    = 900,
                    TotalSeats  = 800,
                    Description = "Địa điểm tổ chức workshop, talkshow và sự kiện cộng đồng."
                },
                new()
                {
                    Name        = "Trung tâm Hội nghị Ariyana",
                    Address     = "107 Võ Nguyên Giáp",
                    City        = "Đà Nẵng",
                    Capacity    = 2500,
                    TotalSeats  = 2200,
                    Description = "Trung tâm hội nghị quốc tế từng phục vụ APEC."
                },
                new()
                {
                    Name        = "Nhà hát Lớn Hà Nội",
                    Address     = "1 Tràng Tiền, Hoàn Kiếm",
                    City        = "Hà Nội",
                    Capacity    = 900,
                    TotalSeats  = 850,
                    Description = "Nhà hát lịch sử với kiến trúc Pháp, biểu diễn nghệ thuật hàn lâm."
                },
                new()
                {
                    Name        = "Trung tâm Hội nghị White Palace",
                    Address     = "194 Hoàng Văn Thụ, Phú Nhuận",
                    City        = "TP.HCM",
                    Capacity    = 2000,
                    TotalSeats  = 1800,
                    Description = "Trung tâm hội nghị và tổ chức sự kiện cao cấp."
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
                    Status       = EventStatus.Published,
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
                },
                new()
                {
                    EventCode   = "EVT-20261105-DEMO",
                    Title       = "Rock Festival Vietnam 2026",
                    Description = "Lễ hội rock quy tụ nhiều ban nhạc nổi tiếng.",
                    VenueId     = venueIds[3 % venueIds.Count],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2026, 11, 5, 18, 0, 0),
                    EndDate     = new DateTime(2026, 11, 5, 23, 30, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "VIP", Price = 2200000, TotalSeats = 200, AvailableSeats = 180 },
                        new() { Name = "Standard", Price = 900000, TotalSeats = 1200, AvailableSeats = 900 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20261120-DEMO",
                    Title       = "Startup Expo 2026",
                    Description = "Triển lãm startup và gọi vốn.",
                    VenueId     = venueIds[4 % venueIds.Count],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2026, 11, 20, 8, 0, 0),
                    EndDate     = new DateTime(2026, 11, 21, 17, 0, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "Visitor", Price = 200000, TotalSeats = 2000, AvailableSeats = 1800 },
                        new() { Name = "Business", Price = 1200000, TotalSeats = 300, AvailableSeats = 250 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20261201-DEMO",
                    Title       = "Christmas Charity Concert",
                    Description = "Đêm nhạc gây quỹ từ thiện.",
                    VenueId     = venueIds[5 % venueIds.Count],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2026, 12, 1, 19, 0, 0),
                    EndDate     = new DateTime(2026, 12, 1, 22, 30, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "Donation", Price = 500000, TotalSeats = 800, AvailableSeats = 760 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20261210-DEMO",
                    Title       = "AI Summit Vietnam",
                    Description = "Hội nghị về AI và Machine Learning.",
                    VenueId     = venueIds[6 % venueIds.Count],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2026, 12, 10, 8, 30, 0),
                    EndDate     = new DateTime(2026, 12, 11, 17, 30, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "Standard", Price = 1500000, TotalSeats = 600, AvailableSeats = 500 },
                        new() { Name = "VIP", Price = 3200000, TotalSeats = 80, AvailableSeats = 40 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20261224-DEMO",
                    Title       = "Winter Music Night",
                    Description = "Đêm nhạc Giáng sinh.",
                    VenueId     = venueIds[7 % venueIds.Count],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2026, 12, 24, 19, 30, 0),
                    EndDate     = new DateTime(2026, 12, 24, 23, 0, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "General", Price = 700000, TotalSeats = 900, AvailableSeats = 900 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20270105-DEMO",
                    Title       = "New Year Marathon Expo",
                    Description = "Triển lãm dành cho người yêu chạy bộ.",
                    VenueId     = venueIds[8 % venueIds.Count],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2027, 1, 5, 9, 0, 0),
                    EndDate     = new DateTime(2027, 1, 5, 18, 0, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "Entry", Price = 100000, TotalSeats = 3000, AvailableSeats = 2800 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20270118-DEMO",
                    Title       = "GameFest Vietnam",
                    Description = "Sự kiện game và eSports.",
                    VenueId     = venueIds[9 % venueIds.Count],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2027, 1, 18, 9, 0, 0),
                    EndDate     = new DateTime(2027, 1, 19, 20, 0, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "1 Day", Price = 250000, TotalSeats = 2000, AvailableSeats = 1500 },
                        new() { Name = "2 Days", Price = 450000, TotalSeats = 1000, AvailableSeats = 850 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20270202-DEMO",
                    Title       = "Photography Workshop",
                    Description = "Workshop nhiếp ảnh chuyên nghiệp.",
                    VenueId     = venueIds[10 % venueIds.Count],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2027, 2, 2, 8, 0, 0),
                    EndDate     = new DateTime(2027, 2, 2, 17, 0, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "Workshop", Price = 900000, TotalSeats = 120, AvailableSeats = 45 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20270214-DEMO",
                    Title       = "Valentine Concert",
                    Description = "Đêm nhạc lãng mạn.",
                    VenueId     = venueIds[11 % venueIds.Count],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2027, 2, 14, 19, 0, 0),
                    EndDate     = new DateTime(2027, 2, 14, 22, 30, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "Couple", Price = 1800000, TotalSeats = 300, AvailableSeats = 25 },
                        new() { Name = "Single", Price = 950000, TotalSeats = 400, AvailableSeats = 180 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20270301-DEMO",
                    Title       = "Education Fair",
                    Description = "Triển lãm giáo dục quốc tế.",
                    VenueId     = venueIds[12 % venueIds.Count],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2027, 3, 1, 8, 0, 0),
                    EndDate     = new DateTime(2027, 3, 2, 17, 0, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "Visitor", Price = 50000, TotalSeats = 4000, AvailableSeats = 3500 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20270315-DEMO",
                    Title       = "Food & Coffee Festival",
                    Description = "Lễ hội cà phê và ẩm thực.",
                    VenueId     = venueIds[0],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2027, 3, 15, 9, 0, 0),
                    EndDate     = new DateTime(2027, 3, 17, 22, 0, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "Day Pass", Price = 120000, TotalSeats = 1500, AvailableSeats = 1500 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20270401-DEMO",
                    Title       = "April Tech Meetup",
                    Description = "Gặp gỡ cộng đồng lập trình viên.",
                    VenueId     = venueIds[1],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2027, 4, 1, 18, 30, 0),
                    EndDate     = new DateTime(2027, 4, 1, 21, 30, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "Free", Price = 0, TotalSeats = 300, AvailableSeats = 280 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20270418-DEMO",
                    Title       = "Yoga Day",
                    Description = "Ngày hội Yoga toàn quốc.",
                    VenueId     = venueIds[2],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2027, 4, 18, 6, 0, 0),
                    EndDate     = new DateTime(2027, 4, 18, 11, 0, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "Participant", Price = 200000, TotalSeats = 800, AvailableSeats = 700 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20270510-DEMO",
                    Title       = "Comic Con Vietnam",
                    Description = "Lễ hội cosplay và truyện tranh.",
                    VenueId     = venueIds[3],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2027, 5, 10, 9, 0, 0),
                    EndDate     = new DateTime(2027, 5, 11, 20, 0, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "General", Price = 300000, TotalSeats = 3000, AvailableSeats = 2400 },
                        new() { Name = "VIP", Price = 1000000, TotalSeats = 300, AvailableSeats = 200 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20270601-DEMO",
                    Title       = "Children Festival",
                    Description = "Ngày hội thiếu nhi.",
                    VenueId     = venueIds[4],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2027, 6, 1, 8, 0, 0),
                    EndDate     = new DateTime(2027, 6, 1, 18, 0, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "Entry", Price = 80000, TotalSeats = 5000, AvailableSeats = 4700 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20270620-DEMO",
                    Title       = "Blockchain Forum",
                    Description = "Diễn đàn blockchain Việt Nam.",
                    VenueId     = venueIds[5],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2027, 6, 20, 8, 30, 0),
                    EndDate     = new DateTime(2027, 6, 20, 17, 30, 0),
                    Status      = EventStatus.Cancelled,
                    TicketTypes =
                    [
                        new() { Name = "Standard", Price = 1200000, TotalSeats = 500, AvailableSeats = 500 }
                    ]
                },

                new()
                {
                    EventCode   = "EVT-20270715-DEMO",
                    Title       = "Summer EDM Festival",
                    Description = "Đại nhạc hội EDM mùa hè.",
                    VenueId     = venueIds[6],
                    OrganizerId = DemoUserId,
                    StartDate   = new DateTime(2027, 7, 15, 18, 0, 0),
                    EndDate     = new DateTime(2027, 7, 16, 0, 30, 0),
                    Status      = EventStatus.Published,
                    TicketTypes =
                    [
                        new() { Name = "VIP", Price = 3000000, TotalSeats = 150, AvailableSeats = 20 },
                        new() { Name = "GA", Price = 950000, TotalSeats = 2500, AvailableSeats = 1200 }
                    ]
                }
            };

            context.Events.AddRange(events);
            await context.SaveChangesAsync();
        }
    }
}

using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiniEventTicketing.Common.Constants;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Interfaces.Storage;
using MiniEventTicketing.Models;
using MiniEventTicketing.Options;
using MiniEventTicketing.Repositories;
using MiniEventTicketing.Services;
using MiniEventTicketing.Services.Storage;

namespace MiniEventTicketing.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // AppSettings configuration
        services.Configure<AppSettings>(configuration.GetSection("AppSettings"));

        // DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Repositories & Services
        services.AddScoped<IVenueRepository, VenueRepository>();
        services.AddScoped<IVenueService, VenueService>();
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<ITicketTypeRepository, TicketTypeRepository>();
        services.AddScoped<ITicketTypeService, TicketTypeService>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<ITrashRepository, TrashRepository>();
        services.AddScoped<ITrashService, TrashService>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<ISecurityLogRepository, SecurityLogRepository>();
        services.AddScoped<ISecurityLogService, SecurityLogService>();
        services.AddScoped<IDashboardRepository, DashboardRepository>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IStorageServices, LocalStorageServices>();
        services.AddScoped<ITicketingBackgroundService, TicketingBackgroundService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }

    public static IServiceCollection AddCustomIdentityAndAuth(this IServiceCollection services)
    {
        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Auth/Login";
            options.AccessDeniedPath = "/Auth/AccessDenied";
            options.LogoutPath = "/Auth/Logout";
        });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(PolicyNames.CanViewAuditLogs, policy =>
                policy.RequireRole(RoleNames.Administrator));

            options.AddPolicy(PolicyNames.CanManageEvents, policy =>
                policy.RequireRole(RoleNames.Administrator, RoleNames.Organizer));

            options.AddPolicy(PolicyNames.CanManageVenues, policy =>
                policy.RequireRole(RoleNames.Administrator));

            options.AddPolicy(PolicyNames.CanAdjustStock, policy =>
                policy.RequireRole(RoleNames.Administrator, RoleNames.Organizer));

            options.AddPolicy(PolicyNames.CanCreateEvents, policy =>
                policy.RequireRole(RoleNames.Administrator, RoleNames.Organizer));

            options.AddPolicy(PolicyNames.CanManageBanner, policy =>
                policy.RequireRole(RoleNames.Administrator, RoleNames.Organizer));

            options.AddPolicy(PolicyNames.CanViewBookingHistory, policy =>
                policy.RequireRole(RoleNames.Administrator, RoleNames.Organizer));

            options.AddPolicy(PolicyNames.CanDeleteEvents, policy =>
                policy.RequireAssertion(context =>
                    context.User.IsInRole(RoleNames.Administrator) ||
                    context.User.IsInRole(RoleNames.Organizer) ||
                    context.User.HasClaim("Permission", "Event.Delete")));

            options.AddPolicy(PolicyNames.CanAccessDashboard, policy =>
                policy.RequireAssertion(context => 
                    context.User.IsInRole(RoleNames.Administrator) || 
                    context.User.HasClaim(c => c.Type == "Permission")));
        });

        return services;
    }

    public static IServiceCollection AddCustomHangfire(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHangfire(hangfireConfig => hangfireConfig
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection"), new SqlServerStorageOptions
            {
                CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                QueuePollInterval = TimeSpan.Zero,
                UseRecommendedIsolationLevel = true,
                DisableGlobalLocks = true
            }));

        services.AddHangfireServer();

        return services;
    }
}

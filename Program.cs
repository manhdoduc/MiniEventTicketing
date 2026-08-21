using FluentValidation;
using FluentValidation.AspNetCore;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using MiniEventTicketing.Common.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Models;
using MiniEventTicketing.Options;
using MiniEventTicketing.Repositories;
using MiniEventTicketing.Services;
using MiniEventTicketing.Services.Storage;
using MiniEventTicketing.Interfaces.Storage;
using MiniEventTicketing.Validations;
using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/lab05-.txt", rollingInterval: RollingInterval.Day)
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting up the application...");
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
    );


    // Add services to the container.
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    // add configuration for AppSettings
    builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

    // Add services to the container.
    builder.Services.AddControllersWithViews(options =>
    {
        var policy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
        options.Filters.Add(new Microsoft.AspNetCore.Mvc.Authorization.AuthorizeFilter(policy));
    });
    builder.Services.AddFluentValidationAutoValidation()
                    .AddFluentValidationClientsideAdapters();
    builder.Services.AddValidatorsFromAssemblyContaining<VenueCreateValidator>();

    builder.Services.AddScoped<IVenueRepository, VenueRepository>();
    builder.Services.AddScoped<IVenueService, VenueService>();
    builder.Services.AddScoped<IEventRepository, EventRepository>();
    builder.Services.AddScoped<IEventService, EventService>();
    builder.Services.AddScoped<ITicketTypeRepository, TicketTypeRepository>();
    builder.Services.AddScoped<ITicketTypeService, TicketTypeService>();
    builder.Services.AddScoped<IBookingRepository, BookingRepository>();
    builder.Services.AddScoped<IBookingService, BookingService>();
    builder.Services.AddScoped<ITrashRepository, TrashRepository>();
    builder.Services.AddScoped<ITrashService, TrashService>();
    builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
    builder.Services.AddScoped<IAuditLogService, AuditLogService>();
    builder.Services.AddScoped<ISecurityLogRepository, SecurityLogRepository>();
    builder.Services.AddScoped<ISecurityLogService, SecurityLogService>();
    builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
    builder.Services.AddScoped<IDashboardService, DashboardService>();
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
    builder.Services.AddScoped<IStorageServices, LocalStorageServices>();
    builder.Services.AddScoped<ITicketingBackgroundService, TicketingBackgroundService>();

    // Configure Hangfire
    builder.Services.AddHangfire(configuration => configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection"), new SqlServerStorageOptions
        {
            CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
            SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
            QueuePollInterval = TimeSpan.Zero,
            UseRecommendedIsolationLevel = true,
            DisableGlobalLocks = true
        }));

    builder.Services.AddHangfireServer();

    // Configure Identity
    builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

    builder.Services.ConfigureApplicationCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.LogoutPath = "/Auth/Logout";
    });

    // Configure Authorization Policies
    builder.Services.AddAuthorization(options =>
    {
        // 1. RequireRole: Require user to have Administrator role
        options.AddPolicy(PolicyNames.CanViewAuditLogs, policy =>
            policy.RequireRole(RoleNames.Administrator));

        // 2. RequireRole: Require user to have Administrator or Organizer role
        options.AddPolicy(PolicyNames.CanManageEvents, policy =>
            policy.RequireRole(RoleNames.Administrator, RoleNames.Organizer));

        // 3. RequireRole: Require user to have Administrator role for Venues
        options.AddPolicy(PolicyNames.CanManageVenues, policy =>
            policy.RequireRole(RoleNames.Administrator));

        // 4. RequireRole: Require user to have Administrator or Organizer role for adjusting stock
        options.AddPolicy(PolicyNames.CanAdjustStock, policy =>
            policy.RequireRole(RoleNames.Administrator, RoleNames.Organizer));

        // Create Event: Cần cả Admin và Organizer
        options.AddPolicy(PolicyNames.CanCreateEvents, policy =>
            policy.RequireRole(RoleNames.Administrator, RoleNames.Organizer));

        // Manage Banner: Cả Admin và Organizer
        options.AddPolicy(PolicyNames.CanManageBanner, policy =>
            policy.RequireRole(RoleNames.Administrator, RoleNames.Organizer));

        // Booking History: Cả Admin và Organizer
        options.AddPolicy(PolicyNames.CanViewBookingHistory, policy =>
            policy.RequireRole(RoleNames.Administrator, RoleNames.Organizer));

        // 5. Admin luôn có quyền xóa event.
        //    Organizer/user khác cần claim "Permission" = "Event.Delete" (cấp quyền mịn hơn).
        options.AddPolicy(PolicyNames.CanDeleteEvents, policy =>
            policy.RequireAssertion(context =>
                context.User.IsInRole(RoleNames.Administrator) ||
                context.User.IsInRole(RoleNames.Organizer) ||
                context.User.HasClaim("Permission", "Event.Delete")));

        // 6. RequireClaim/Role: Administrator Role or any Permission claim
        options.AddPolicy(PolicyNames.CanAccessDashboard, policy =>
            policy.RequireAssertion(context => 
                context.User.IsInRole(RoleNames.Administrator) || 
                context.User.HasClaim(c => c.Type == "Permission")));
    });



    // Add HttpContextAccessor and Auth/User Services
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
    builder.Services.AddScoped<IAuthService, AuthService>();

    builder.Services.AddProblemDetails(options =>
    {
        options.CustomizeProblemDetails = context =>
        {
            context.ProblemDetails.Extensions["traceId"] =
                context.HttpContext.TraceIdentifier;
            context.ProblemDetails.Extensions["timestamp"] =
                DateTimeOffset.UtcNow;
        };
    });

    builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy("Application is running."), tags: new[] { "live" })
    .AddDbContextCheck<ApplicationDbContext>("database", tags: new[] { "ready" });

    var app = builder.Build();

    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";

        options.GetLevel = (httpContext, elapsed, ex) => ex != null
        ? LogEventLevel.Error
        : httpContext.Response.StatusCode >= 500
            ? LogEventLevel.Error
            : httpContext.Response.StatusCode >= 400
                ? LogEventLevel.Warning
                : LogEventLevel.Information;


        /*diagnosticContext → nơi bạn “gắn thêm field”
            httpContext → request hiện tại*/
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set("UserName", httpContext.User?.Identity?.Name ?? "anomynous");

            diagnosticContext.Set("RemoteIP", httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown");

            if (httpContext.User?.Identity?.IsAuthenticated == true)
            {
                diagnosticContext.Set("UserName", httpContext.User.FindFirst("sub")?.Value ?? "unknown");
            }
        };
    });


    // Shared custom ResponseWriter: serialize chi tiết từng check + overall status
    static Task WriteHealthResponse(HttpContext ctx, HealthReport report)
    {
        ctx.Response.ContentType = "application/json; charset=utf-8";

        var result = new
        {
            overallStatus = report.Status.ToString(),
            totalDuration = report.TotalDuration.TotalMilliseconds,
            timestamp     = DateTimeOffset.UtcNow,
            checks = report.Entries.Select(e => new
            {
                check       = e.Key,
                status      = e.Value.Status.ToString(),
                description = e.Value.Description ?? string.Empty,
                duration    = e.Value.Duration.TotalMilliseconds,
                exception   = e.Value.Exception?.Message,
                tags        = e.Value.Tags
            })
        };

        var json = System.Text.Json.JsonSerializer.Serialize(result, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        });

        return ctx.Response.WriteAsync(json);
    }

    app.MapHealthChecks("/health/live", new HealthCheckOptions
    {
        Predicate       = check => check.Tags.Contains("live"),
        ResponseWriter  = WriteHealthResponse
    });

    app.MapHealthChecks("/health/ready", new HealthCheckOptions
    {
        Predicate      = check => check.Tags.Contains("ready"),
        ResponseWriter = WriteHealthResponse
    });

    // Đảm bảo Database đã được migrate trước
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();
    }

    // ── Seed data mẫu khi khởi động (chỉ chạy nếu bảng còn trống) ──────────
    await DbSeeder.SeedAsync(app.Services);

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        // Development: hiện stack trace đầy đủ trực tiếp trên browser
        app.UseDeveloperExceptionPage();
    }
    else
    {
        // Production: chuyển đến trang lỗi thân thiện, không lộ stack trace
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    // Chỉ bắt lỗi status code cho MVC routes, không redirect /api/... sang trang HTML
    app.UseWhen(
        ctx => !ctx.Request.Path.StartsWithSegments("/api"),
        branch => branch.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}")
    );


    app.UseHttpsRedirection();
    app.UseStaticFiles();

    app.UseRouting();

    app.UseAuthentication();
    app.UseMiddleware<MiniEventTicketing.Middlewares.SecurityLoggingMiddleware>();
    app.UseAuthorization();

    // ── Hangfire Dashboard & Background Jobs ────────────────────────────────
    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        DashboardTitle = "Mini Ticketing - Background Jobs",
        Authorization  = new[] { new MiniEventTicketing.Common.Filters.HangfireAuthorizationFilter() }
    });

    // 1. Quét và tự động hủy đơn đặt vé quá hạn mỗi 1 phút
    RecurringJob.AddOrUpdate<ITicketingBackgroundService>(
        "cancel-expired-bookings",
        service => service.ProcessExpiredBookingsAsync(),
        Cron.Minutely());

    // 2. Quét và dọn dẹp các sự kiện hết hạn / đã hủy sau 1 ngày (chạy mỗi giờ)
    RecurringJob.AddOrUpdate<ITicketingBackgroundService>(
        "cleanup-expired-events",
        service => service.ProcessExpiredAndCancelledEventsAsync(),
        Cron.Hourly());

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application start-up failed");
}
finally
{
    Log.CloseAndFlush();
}
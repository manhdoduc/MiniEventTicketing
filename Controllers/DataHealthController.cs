using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data;
using MiniEventTicketing.ViewModels.DataHealth;
using System.Diagnostics;

namespace MiniEventTicketing.Controllers;

public class DataHealthController(ApplicationDbContext context) : Controller
{
    // GET: /DataHealth
    public async Task<IActionResult> Index()
    {
        var vm = new DataHealthViewModel();

        // ── 1. Migration check ────────────────────────────────────────────────
        var allMigrations = context.Database
            .GetMigrations()
            .ToList();

        var appliedMigrations = (await context.Database
            .GetAppliedMigrationsAsync())
            .ToList();

        var pendingMigrations = (await context.Database
            .GetPendingMigrationsAsync())
            .ToList();

        vm.AppliedMigrations = appliedMigrations;
        vm.PendingMigrations = pendingMigrations;

        // ── 2. Seed / row count check ─────────────────────────────────────────
        vm.VenueCount      = await context.Venues.CountAsync();
        vm.EventCount      = await context.Events.CountAsync();
        vm.TicketTypeCount = await context.TicketTypes.CountAsync();
        vm.BookingCount    = await context.Bookings.CountAsync();
        vm.RoleCount       = await context.Roles.CountAsync();

        // ── 3. Tracking vs No-Tracking demo ───────────────────────────────────

        // 3a. Tracking query (mặc định EF Core)
        var swTracking = Stopwatch.StartNew();
        var trackedVenues = await context.Venues.ToListAsync();
        swTracking.Stop();

        vm.TrackingDemo.TrackingQuery       = "context.Venues.ToListAsync()";
        vm.TrackingDemo.TrackingElapsedMs   = swTracking.ElapsedMilliseconds;
        vm.TrackingDemo.TrackingEntityCount = trackedVenues.Count;
        // Kiểm tra entity có đang được theo dõi không
        vm.TrackingDemo.IsTracked = trackedVenues.Count == 0 
            || context.ChangeTracker.Entries().Any();

        // Detach để không ảnh hưởng lẫn nhau
        context.ChangeTracker.Clear();

        // 3b. No-Tracking query
        var swNoTracking = Stopwatch.StartNew();
        var noTrackedVenues = await context.Venues.AsNoTracking().ToListAsync();
        swNoTracking.Stop();

        vm.TrackingDemo.NoTrackingQuery       = "context.Venues.AsNoTracking().ToListAsync()";
        vm.TrackingDemo.NoTrackingElapsedMs   = swNoTracking.ElapsedMilliseconds;
        vm.TrackingDemo.NoTrackingEntityCount = noTrackedVenues.Count;
        vm.TrackingDemo.IsNoTracked           = !context.ChangeTracker.Entries().Any();

        return View(vm);
    }
}

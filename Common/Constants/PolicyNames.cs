namespace MiniEventTicketing.Common.Constants;

public static class PolicyNames
{
    // Policies using Roles
    public const string CanViewAuditLogs = "CanViewAuditLogs";
    public const string CanManageVenues = "CanManageVenues";
    public const string CanManageEvents = "CanManageEvents";
    public const string CanAdjustStock = "CanAdjustStock";
    public const string CanCreateEvents = "CanCreateEvents";
    public const string CanManageBanner = "CanManageBanner";
    public const string CanViewBookingHistory = "CanViewBookingHistory";

    // Policies using Claims
    public const string CanDeleteEvents = "CanDeleteEvents";
    public const string CanAccessDashboard = "CanAccessDashboard";


}

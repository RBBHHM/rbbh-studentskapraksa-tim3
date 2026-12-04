using RBI.DesignSystem.Components.Icons;
using RBBH.CollateralAppraisal.Web.Api;

namespace RBBH.CollateralAppraisal.Web.Components.Layout;

public sealed record AppNavigationItem(string Path, string LabelKey, RbiIconName Icon, string? Permission = null)
{
    public string Href => Path.Length == 0 ? "/app" : $"/app/{Path}";

    public bool IsVisible(UserProfile? profile) => Permission is null ||
        profile?.Permissions.Contains(Permission, StringComparer.OrdinalIgnoreCase) == true;
}

internal static class AppNavigation
{
    public static IReadOnlyList<AppNavigationItem> Work { get; } =
    [
        new("", "navigation.home", RbiIconName.Gauge),
        new("orders", "navigation.orders", RbiIconName.FileText, "orders.view-own"),
        new("tasks", "navigation.tasks", RbiIconName.FileText, "orders.view-own"),
        new("notifications", "navigation.notifications", RbiIconName.Bell, "notifications.view"),
        new("protocol", "navigation.protocol", RbiIconName.FileText, "protocol.view"),
        new("appraisers", "navigation.appraisers", RbiIconName.Users, "appraisers.view"),
        new("reports", "navigation.reports", RbiIconName.FileText, "reports.generate"),
        new("documents", "navigation.documents", RbiIconName.Folder, "shared-documents.view"),
        new("branches", "navigation.branches", RbiIconName.Building2)
    ];

    public static IReadOnlyList<AppNavigationItem> Administration { get; } =
    [
        new("users", "navigation.users", RbiIconName.Users, "users.view"),
        new("roles", "navigation.roles", RbiIconName.UserRound, "roles.manage"),
        new("code-lists", "navigation.code-lists", RbiIconName.FileText, "codebooks.manage"),
        new("audit", "navigation.audit", RbiIconName.FileText, "audit.view-security"),
        new("health", "navigation.health", RbiIconName.Gauge, "audit.view-security")
    ];
}

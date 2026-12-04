namespace RBBH.CollateralAppraisal.Web.Components.Registry;

public static partial class Modules
{
    private static readonly HttpMethod Post = HttpMethod.Post;
    private static readonly HttpMethod Put = HttpMethod.Put;
    private static readonly HttpMethod Delete = HttpMethod.Delete;
    private static readonly HttpMethod Get = HttpMethod.Get;

    private const string AppraiserFields = "name:registry.name:text:required|city:registry.city|legalForm:registry.legal-form|contactEmail:registry.email:email|contactPhone:registry.phone|supportedPropertyTypes:registry.property-types|supportedCities:registry.supported-cities|clientScope:registry.client-scope|notes:registry.note";
    private const string RoleFields = "displayName:registry.name:text:required|description:registry.description";
    private const string CodebookFields = "name:registry.name:text:required|description:registry.description|category:registry.category";
    private const string ValueFields = "label:registry.name:text:required|description:registry.description|sortOrder:registry.sort-order:number:required";

    private static ModuleAction Action(string name, HttpMethod method, string path, string fields = "",
        bool edit = false, bool download = false, string? file = null) =>
        new(name, method, path, FormField.Parse(fields), edit, download, file);

    private static ModuleDefinition Table(string title, string path, string columns, string filters = "",
        ModuleAction[]? actions = null, ModuleAction[]? rows = null, bool paginated = true) =>
        new(title, path, FormField.Parse(columns), FormField.Parse(filters), actions ?? [], rows ?? [], paginated);

    public static IReadOnlyDictionary<string, ModuleDefinition[]> Pages { get; } =
        new Dictionary<string, ModuleDefinition[]>(StringComparer.Ordinal)
        {
            ["branches"] = [Table("registry.branches", "api/branches", "name:registry.name|cityName:registry.city|address:registry.address", "city:registry.city", paginated: false)],
            ["protocol"] = [Table("registry.protocol", "api/protocol/orders", "protocolNumber:registry.protocol-number|orderNumber:registry.order-number|clientName:registry.client|status:registry.status",
                rows: [Action("registry.details", Get, "api/protocol/orders/{orderId}")])],
            ["audit"] = [Table("registry.audit-trail", "api/audit", "timestampUtc:registry.time|actorUsername:registry.user|actorRole:registry.role|module:registry.module|action:registry.action|status:registry.status|severity:registry.priority",
                "search:registry.search|module:registry.module|actorUsername:registry.user|actorRole:registry.role|status:registry.status|severity:registry.priority|from:registry.from:date|to:registry.to:date")],
            ["reports"] = [
                Table("registry.order-report", "api/reports/orders?format=json", "orderNumber:registry.order-number|clientName:registry.client|status:registry.status|appraiserName:registry.appraiser", "endDate:registry.end-date:date",
                    actions: [Action("registry.download-excel", Get, "api/reports/orders?format=xlsx", "endDate:registry.end-date:date", download: true)], paginated: false),
                Table("registry.overdue-appraisals", "api/reports/appraiser-reminders", "orderId:registry.order|appraiserName:registry.appraiser|businessDaysOverdue:registry.working-days-overdue", "minBusinessDaysOverdue:registry.minimum-working-days:number",
                    rows: [Action("registry.send-reminder", Post, "api/reports/appraiser-reminders/{orderId}/send")])],
            ["appraisers"] = [Table("registry.appraisers", "api/appraisers", "name:registry.name|city:registry.city|contactEmail:registry.email|contactPhone:registry.phone|isActive:registry.active",
                "search:registry.search|city:registry.city|onLeave:registry.leave|blacklisted:registry.on-blocklist|active:registry.active",
                actions: [Action("registry.add-appraiser", Post, "api/appraisers", AppraiserFields),
                    Action("registry.preview-import", Post, "api/codebooks/import-export/preview?codebookType=vjestaci&mode=3", file: "file"),
                    Action("registry.confirm-import", Post, "api/codebooks/import-export/confirm", "previewToken:registry.preview-token:text:required"),
                    Action("registry.export", Get, "api/codebooks/import-export/export?codebookType=vjestaci&format=xlsx&includeInactive=false", download: true)],
                rows: [Action("registry.edit", Put, "api/appraisers/{id}", AppraiserFields, edit: true),
                    Action("registry.leave", Post, "api/appraisers/{id}/on-leave", "value:registry.on-leave:boolean"),
                    Action("registry.blocklist", Post, "api/appraisers/{id}/blacklist", "value:registry.on-blocklist:boolean"),
                    Action("registry.deactivate", Delete, "api/appraisers/{id}")])],
            ["documents"] = [Table("registry.shared-documents", "api/shared-documents", "title:registry.name|category:registry.category|originalFileName:registry.file|uploadedAt:registry.date",
                actions: [Action("registry.add-document", Post, "api/shared-documents", "title:registry.name:text:required|category:registry.category:text:required", file: "file")],
                rows: [Action("registry.download", Get, "api/shared-documents/{id}/download", download: true),
                    Action("registry.delete", Delete, "api/shared-documents/{id}")], paginated: false)],
            ["users"] = [Table("registry.users", "api/users", "username:registry.username|displayName:registry.full-name|email:registry.email|status:registry.status|roles:registry.roles", "search:registry.search",
                actions: [Action("registry.transfer-administrator-role", Post, "api/roles/transfer-admin", "sourceUserId:registry.current-user:text:required|targetUserId:registry.new-user:text:required|reason:registry.reason")],
                rows: [Action("registry.assign-role", Post, "api/roles/assign", "userId:registry.user:text:required|roleName:registry.role:text:required", edit: true),
                    Action("registry.remove-role", Post, "api/roles/remove", "userId:registry.user:text:required|roleName:registry.role:text:required", edit: true),
                    Action("registry.suspend", Post, "api/users/{userId}/suspend", "reason:registry.reason"),
                    Action("registry.reactivate", Post, "api/users/{userId}/reactivate")])],
            ["roles"] = [Table("registry.roles", "api/admin/roles", "name:registry.code|displayName:registry.name|description:registry.description|isActive:registry.active",
                actions: [Action("registry.add-role", Post, "api/admin/roles", "name:registry.code:text:required|" + RoleFields)],
                rows: [Action("registry.edit", Put, "api/admin/roles/{id}", RoleFields, edit: true),
                    Action("registry.activate", Post, "api/admin/roles/{id}/activate"),
                    Action("registry.deactivate", Post, "api/admin/roles/{id}/deactivate"),
                    Action("registry.delete", Delete, "api/admin/roles/{id}"),
                    Action("registry.grant-permission", Post, "api/admin/roles/{id}/permissions", "permissionDefinitionId:registry.permission-id:number:required"),
                    Action("registry.view-role-permissions", Get, "api/admin/roles/{id}"),
                    Action("registry.revoke-permission", Delete, "api/admin/roles/{id}/permissions/{permissionId}", "permissionId:registry.permission-id:number:required")]),
                Table("registry.permissions", "api/admin/permissions", "id:registry.id|code:registry.code|displayName:registry.name|module:registry.module", paginated: false)],
            ["code-lists"] = [Table("registry.code-lists", "api/admin/codebooks", "code:registry.code|name:registry.name|category:registry.category|isActive:registry.active",
                actions: [Action("registry.add-code-list", Post, "api/admin/codebooks", "code:registry.code:text:required|" + CodebookFields)],
                rows: [Action("registry.edit", Put, "api/admin/codebooks/{code}", CodebookFields, edit: true),
                    Action("registry.activate", Post, "api/admin/codebooks/{code}/activate"),
                    Action("registry.deactivate", Post, "api/admin/codebooks/{code}/deactivate"),
                    Action("registry.delete", Delete, "api/admin/codebooks/{code}")])],
            ["health"] = [
                Table("registry.system-health", "api/health", "status:registry.status", paginated: false)]
        };

    public static ModuleDefinition Values(string code) => Table("registry.code-list-values", $"api/codebooks/{code}/values",
        "code:registry.code|label:registry.name|description:registry.description|sortOrder:registry.sort-order|isActive:registry.active",
        actions: [Action("registry.add-value", Post, $"api/codebooks/{code}/values", "code:registry.code:text:required|" + ValueFields),
            Action("registry.preview-import", Post, $"api/codebooks/import-export/preview?codebookType={code}&mode=3", file: "file"),
            Action("registry.confirm-import", Post, "api/codebooks/import-export/confirm", "previewToken:registry.preview-token:text:required"),
            Action("registry.export", Get, $"api/codebooks/import-export/export?codebookType={code}&format=xlsx&includeInactive=false", download: true)],
        rows: [Action("registry.edit", Put, $"api/codebooks/{code}/values/{{id}}", ValueFields, edit: true),
            Action("registry.activate", Post, $"api/codebooks/{code}/values/{{id}}/activate"),
            Action("registry.deactivate", Post, $"api/codebooks/{code}/values/{{id}}/deactivate", "reason:registry.reason"),
            Action("registry.delete", Delete, $"api/codebooks/{code}/values/{{id}}")], paginated: false);
}

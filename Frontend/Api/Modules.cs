namespace RBBH.CollateralAppraisal.Web.Api;

public static partial class Modules
{
    private static readonly HttpMethod Post = HttpMethod.Post;
    private static readonly HttpMethod Put = HttpMethod.Put;
    private static readonly HttpMethod Delete = HttpMethod.Delete;
    private static readonly HttpMethod Get = HttpMethod.Get;

    private const string AppraiserFields = "name:Naziv:text:required|city:Grad|legalForm:Pravni oblik|contactEmail:E-mail:email|contactPhone:Telefon|supportedPropertyTypes:Tipovi nekretnina|supportedCities:Podržani gradovi|clientScope:Opseg klijenata|notes:Napomena";
    private const string RoleFields = "displayName:Naziv:text:required|description:Opis";
    private const string CodebookFields = "name:Naziv:text:required|description:Opis|category:Kategorija";
    private const string ValueFields = "label:Naziv:text:required|description:Opis|sortOrder:Redoslijed:number:required";

    private static ModuleAction Action(string name, HttpMethod method, string path, string fields = "",
        bool edit = false, bool download = false, string? file = null) =>
        new(name, method, path, FormField.Parse(fields), edit, download, file);

    private static ModuleDefinition Table(string title, string path, string columns, string filters = "",
        ModuleAction[]? actions = null, ModuleAction[]? rows = null, bool paginated = true) =>
        new(title, path, FormField.Parse(columns), FormField.Parse(filters), actions ?? [], rows ?? [], paginated);

    public static IReadOnlyDictionary<string, ModuleDefinition[]> Pages { get; } =
        new Dictionary<string, ModuleDefinition[]>(StringComparer.Ordinal)
        {
            ["branches"] = [Table("Poslovnice", "api/branches", "name:Naziv|cityName:Grad|address:Adresa", "city:Grad", paginated: false)],
            ["protocol"] = [Table("Protokol", "api/protocol/orders", "protocolNumber:Broj protokola|orderNumber:Broj narudžbe|clientName:Klijent|status:Status",
                rows: [Action("Detalji", Get, "api/protocol/orders/{orderId}")])],
            ["audit"] = [Table("Revizijski trag", "api/audit", "timestampUtc:Vrijeme|actorUsername:Korisnik|actorRole:Uloga|module:Modul|action:Radnja|status:Status|severity:Prioritet",
                "search:Pretraga|module:Modul|actorUsername:Korisnik|actorRole:Uloga|status:Status|severity:Prioritet|from:Od:date|to:Do:date")],
            ["reports"] = [
                Table("Izvještaj o narudžbama", "api/reports/orders?format=json", "orderNumber:Broj narudžbe|clientName:Klijent|status:Status|appraiserName:Vještak", "endDate:Datum do:date",
                    actions: [Action("Preuzmi Excel", Get, "api/reports/orders?format=xlsx", "endDate:Datum do:date", download: true)], paginated: false),
                Table("Zaostale procjene", "api/reports/appraiser-reminders", "orderId:Narudžba|appraiserName:Vještak|businessDaysOverdue:Radni dani kašnjenja", "minBusinessDaysOverdue:Minimalno radnih dana:number",
                    rows: [Action("Pošalji podsjetnik", Post, "api/reports/appraiser-reminders/{orderId}/send")])],
            ["appraisers"] = [Table("Vještaci", "api/appraisers", "name:Naziv|city:Grad|contactEmail:E-mail|contactPhone:Telefon|isActive:Aktivan",
                "search:Pretraga|city:Grad|onLeave:Odsustvo|blacklisted:Na crnoj listi|active:Aktivan",
                actions: [Action("Dodaj vještaka", Post, "api/appraisers", AppraiserFields),
                    Action("Pregled uvoza", Post, "api/codebooks/import-export/preview?codebookType=vjestaci&mode=0", file: "file"),
                    Action("Potvrdi uvoz", Post, "api/codebooks/import-export/confirm", "previewToken:Kod pregleda:text:required"),
                    Action("Izvezi", Get, "api/codebooks/import-export/export?codebookType=vjestaci&format=xlsx&includeInactive=false", download: true)],
                rows: [Action("Uredi", Put, "api/appraisers/{id}", AppraiserFields, edit: true),
                    Action("Odsustvo", Post, "api/appraisers/{id}/on-leave", "value:Na odsustvu:boolean"),
                    Action("Crna lista", Post, "api/appraisers/{id}/blacklist", "value:Na crnoj listi:boolean"),
                    Action("Deaktiviraj", Delete, "api/appraisers/{id}")])],
            ["documents"] = [Table("Zajednički dokumenti", "api/shared-documents", "title:Naziv|category:Kategorija|originalFileName:Datoteka|uploadedAt:Datum",
                actions: [Action("Dodaj dokument", Post, "api/shared-documents", "title:Naziv:text:required|category:Kategorija:text:required", file: "file")],
                rows: [Action("Preuzmi", Get, "api/shared-documents/{id}/download", download: true),
                    Action("Obriši", Delete, "api/shared-documents/{id}")], paginated: false)],
            ["users"] = [Table("Korisnici", "api/users", "username:Korisničko ime|displayName:Ime i prezime|email:E-mail|status:Status|roles:Uloge", "search:Pretraga",
                actions: [Action("Prenesi administratorsku ulogu", Post, "api/roles/transfer-admin", "sourceUserId:Trenutni korisnik:text:required|targetUserId:Novi korisnik:text:required|reason:Razlog")],
                rows: [Action("Dodijeli ulogu", Post, "api/roles/assign", "userId:Korisnik:text:required|roleName:Uloga:text:required", edit: true),
                    Action("Ukloni ulogu", Post, "api/roles/remove", "userId:Korisnik:text:required|roleName:Uloga:text:required", edit: true),
                    Action("Suspenduj", Post, "api/users/{userId}/suspend", "reason:Razlog"),
                    Action("Reaktiviraj", Post, "api/users/{userId}/reactivate")])],
            ["roles"] = [Table("Uloge", "api/admin/roles", "name:Šifra|displayName:Naziv|description:Opis|isActive:Aktivna",
                actions: [Action("Dodaj ulogu", Post, "api/admin/roles", "name:Šifra:text:required|" + RoleFields)],
                rows: [Action("Uredi", Put, "api/admin/roles/{id}", RoleFields, edit: true),
                    Action("Aktiviraj", Post, "api/admin/roles/{id}/activate"),
                    Action("Deaktiviraj", Post, "api/admin/roles/{id}/deactivate"),
                    Action("Obriši", Delete, "api/admin/roles/{id}"),
                    Action("Dodijeli dozvolu", Post, "api/admin/roles/{id}/permissions", "permissionDefinitionId:ID dozvole:number:required"),
                    Action("Pogledaj dozvole uloge", Get, "api/admin/roles/{id}"),
                    Action("Ukloni dozvolu", Delete, "api/admin/roles/{id}/permissions/{permissionId}", "permissionId:ID dozvole:number:required")]),
                Table("Dozvole", "api/admin/permissions", "id:ID|code:Šifra|displayName:Naziv|module:Modul", paginated: false)],
            ["code-lists"] = [Table("Šifarnici", "api/admin/codebooks", "code:Šifra|name:Naziv|category:Kategorija|isActive:Aktivan",
                actions: [Action("Dodaj šifarnik", Post, "api/admin/codebooks", "code:Šifra:text:required|" + CodebookFields)],
                rows: [Action("Uredi", Put, "api/admin/codebooks/{code}", CodebookFields, edit: true),
                    Action("Aktiviraj", Post, "api/admin/codebooks/{code}/activate"),
                    Action("Deaktiviraj", Post, "api/admin/codebooks/{code}/deactivate"),
                    Action("Obriši", Delete, "api/admin/codebooks/{code}")])],
            ["health"] = [
                Table("Zdravlje sistema", "api/health", "status:Status", paginated: false)]
        };

    public static ModuleDefinition Values(string code) => Table("Vrijednosti šifarnika", $"api/codebooks/{code}/values",
        "code:Šifra|label:Naziv|description:Opis|sortOrder:Redoslijed|isActive:Aktivna",
        actions: [Action("Dodaj vrijednost", Post, $"api/codebooks/{code}/values", "code:Šifra:text:required|" + ValueFields),
            Action("Pregled uvoza", Post, $"api/codebooks/import-export/preview?codebookType={code}&mode=0", file: "file"),
            Action("Potvrdi uvoz", Post, "api/codebooks/import-export/confirm", "previewToken:Kod pregleda:text:required"),
            Action("Izvezi", Get, $"api/codebooks/import-export/export?codebookType={code}&format=xlsx&includeInactive=false", download: true)],
        rows: [Action("Uredi", Put, $"api/codebooks/{code}/values/{{id}}", ValueFields, edit: true),
            Action("Aktiviraj", Post, $"api/codebooks/{code}/values/{{id}}/activate"),
            Action("Deaktiviraj", Post, $"api/codebooks/{code}/values/{{id}}/deactivate", "reason:Razlog"),
            Action("Obriši", Delete, $"api/codebooks/{code}/values/{{id}}")], paginated: false);
}

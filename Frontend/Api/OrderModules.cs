namespace RBBH.CollateralAppraisal.Web.Api;

public static partial class Modules
{
    public const string OrderFields = "clientName:Klijent:text:required|clientType:Tip klijenta (FL ili PL):text:required|clientIdentifier:JMBG ili ID|collateralTypeId:ID tipa kolaterala:number|combinedCollateralTypeId:ID kombinovanog tipa:number|city:Grad:text:required|propertyAddress:Adresa nekretnine:text:required|propertyCity:Grad nekretnine|branch:Poslovnica:text:required|branchAddress:Adresa poslovnice:text:required|contactName:Kontakt osoba:text:required|contactPhone:Telefon:text:required|contactEmail:E-mail:email|internalNote:Interna napomena|deliveryContactName:Osoba za dostavu:text:required|amRecipientName:Account manager:text:required|requestReceivedAt:Prijem zahtjeva:datetime-local:required|requestSentAt:Slanje zahtjeva:datetime-local|squareMetersCommercial:Poslovna površina:decimal|squareMetersResidential:Stambena površina:decimal";

    public static ModuleAction CreateOrder { get; } = Action("Nova narudžba", Post, "api/orders", OrderFields);
    public static ModuleAction EditOrder(int id) => Action("Uredi nacrt", Put, $"api/orders/{id}", OrderFields, edit: true);

    public static ModuleAction[] OrderActions(int id) =>
    [
        Action("Automatski odaberi vještaka", Post, $"api/orders/{id}/select-appraiser/auto", "") with { Condition = "canSelectAppraiser" },
        Action("Ručno odaberi vještaka", Post, $"api/orders/{id}/select-appraiser/manual", "appraiserId:ID vještaka:number:required") with { Condition = "canSelectAppraiser" },
        Action("Pošalji vještaku", Post, $"api/orders/{id}/send-to-appraiser", "") with { Condition = "canSendToAppraiser" },
        Action("Prihvati kao vještak", Post, $"api/orders/{id}/accept-by-appraiser", "") with { Condition = "appraiser-accept" },
        Action("Odbij kao vještak", Post, $"api/orders/{id}/reject-by-appraiser", "reason:Šifra razloga odbijanja:number:required|comment:Komentar:text") with { Condition = "appraiser-accept" },
        Action("Traži dodatnu uplatu", Post, $"api/orders/{id}/request-additional-payment", "") with { Condition = "canRequestAdditionalPayment" },
        Action("Potvrdi dodatnu uplatu", Post, $"api/orders/{id}/confirm-additional-payment", "") with { Condition = "canCompleteAdditionalPayment" },
        Action("Predaj procjenu", Post, $"api/orders/{id}/submit-appraisal", "visitDate:Datum posjete:datetime-local") with { Condition = "appraiser-work" },
        Action("Traži korekciju", Post, $"api/orders/{id}/request-correction", "reasonCodeId:Šifra razloga:number:required|comment:Komentar:text") with { Condition = "canRequestCorrection" },
        Action("Predaj korekciju", Post, $"api/orders/{id}/submit-correction", "comment:Komentar:text") with { Condition = "canSubmitCorrection" },
        Action("Završi pregled dokumentacije", Post, $"api/orders/{id}/complete-review", "") with { Condition = "canCompleteReview" },
        Action("Potvrdi uredan pristup", Post, $"api/orders/{id}/access-check/approve", "comment:Komentar:text") with { Condition = "canAccessCheck" },
        Action("Traži dopunu pristupa", Post, $"api/orders/{id}/access-check/reject", "comment:Obrazloženje:text:required") with { Condition = "canAccessCheck" },
        Action("Odobri finalnu procjenu", Post, $"api/orders/{id}/approve-final", "appraiserRating:Ocjena vještaka (1–5):number") with { Condition = "canApproveFinal" },
        Action("Vrati na doradu", Post, $"api/orders/{id}/return-for-rework", "category:Kategorija:text:required|comment:Komentar:text:required") with { Condition = "canReturnForRework" },
        Action("Potpiši saglasnost", Post, $"api/orders/{id}/sign-consent", "") with { Condition = "canSignConsent" },
        Action("Potvrdi original", Post, $"api/orders/{id}/confirm-original", "") with { Condition = "canConfirmOriginal" },
        Action("Evidentiraj dostavu originala", Post, $"api/orders/{id}/deliver-original", "") with { Condition = "appraiser-original" },
        Action("Završi potpisanu dokumentaciju", Post, $"api/orders/{id}/complete-signed-docs", "") with { Condition = "appraiser-work" },
        Action("Pošalji podsjetnik vještaku", Post, $"api/orders/{id}/remind-appraiser", "") with { Condition = "canRemindAppraiser" },
        Action("Pošalji zahtjeve za ponudu", Post, $"api/orders/{id}/quote-requests", "appraiserIds:ID-evi vještaka (odvojeni zarezom):number-list:required|deadline:Rok za ponudu:datetime-local:required") with { Condition = "canSendQuoteRequests" },
        Action("Pošalji zahvalnice", Post, $"api/orders/{id}/quote-requests/thank-you", "") with { Condition = "canSendThankYou" },
        Action("Poveži fakturu", Post, $"api/orders/{id}/invoice/upload", "documentId:ID uploadovanog dokumenta:number:required") with { Condition = "canUploadInvoice" },
        Action("Pošalji fakturu na plaćanje", Post, $"api/orders/{id}/invoice/send-for-payment", "") with { Condition = "canSendInvoiceForPayment" },
        Action("Potvrdi plaćanje fakture", Post, $"api/orders/{id}/invoice/confirm-paid", "") with { Condition = "canConfirmInvoicePaid" },
        Action("Zatraži mišljenja CO i Pravne", Post, $"api/orders/{id}/opinions/request", "") with { Condition = "opinions.request" },
        Action("Odbij narudžbu", Post, $"api/orders/{id}/reject-order", "reason:Razlog:text:required|comment:Komentar:text") with { Condition = "canRejectOrder" },
        Action("Status procjene", Get, $"api/orders/{id}/appraisal-status"),
        Action("Status fakture", Get, $"api/orders/{id}/invoice/status"),
        Action("Paket za vještaka", Get, $"api/orders/{id}/appraiser-package"),
        Action("Finalna procjena", Get, $"api/orders/{id}/final-appraisal") with { Condition = "canDownloadFinal", DownloadDocument = true }
    ];

    public static ModuleDefinition[] OrderTables(int id, bool canGenerate) =>
    [
        Table("Dokumenti narudžbe", $"api/orders/{id}/documents", "id:ID|fileName:Datoteka|documentTypeLabel:Tip|isActive:Aktivan",
            actions: canGenerate
                ? [UploadOrderDocument(id), Action("Generiši dokumente", Post, $"api/orders/{id}/documents/generate", "iznos:Iznos:decimal|zkOznaka:ZK oznaka")]
                : [UploadOrderDocument(id)],
            rows: [Action("Preuzmi", Get, "api/documents/{id}/download", download: true),
                Action("Zamijeni datoteku", Post, "api/documents/{id}/versions", file: "file"),
                Action("Deaktiviraj", Post, "api/documents/{id}/deactivate", "reason:Razlog:text:required"),
                Action("Aktiviraj", Post, "api/documents/{id}/reactivate"),
                Action("Obriši", Delete, "api/documents/{id}")], paginated: false),
        Table("Ponude vještaka", $"api/orders/{id}/quote-requests", "id:ID|appraiserName:Vještak|offeredPrice:Iznos|offeredDays:Rok (dani)|status:Status",
            rows: [Action("Odgovori", Post, $"api/orders/{id}/quote-requests/{{id}}/respond", "offeredPrice:Iznos:decimal:required|offeredDays:Rok (dani):number:required"),
                Action("Prihvati ponudu", Post, $"api/orders/{id}/quote-requests/{{id}}/accept")], paginated: false),
        Table("Mišljenja", $"api/orders/{id}/opinions", "type:Tip|status:Status|comment:Komentar|documentId:Dokument",
            actions: [Action("Predaj mišljenje CO", Post, $"api/orders/{id}/opinions/CO", "comment:Komentar", file: "file"),
                Action("Predaj mišljenje Pravne", Post, $"api/orders/{id}/opinions/Pravna", "comment:Komentar", file: "file")], paginated: false)
    ];

    private static ModuleAction UploadOrderDocument(int id) => Action("Dodaj dokument", Post,
        $"api/orders/{id}/documents", "documentTypeId:ID tipa dokumenta:number:required", file: "files") with { QueryField = "documentTypeId" };
}

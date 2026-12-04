namespace RBBH.CollateralAppraisal.Web.Components.Registry;

public static partial class Modules
{
    public const string OrderFields = "clientName:registry.client:text:required|clientType:registry.client-type-fl-or-pl:text:required|clientIdentifier:registry.personal-identification-number-or-id|collateralTypeId:registry.collateral-type-id:number|combinedCollateralTypeId:registry.combined-type-id:number|city:registry.city:text:required|propertyAddress:registry.property-address:text:required|propertyCity:registry.property-city|branch:registry.branch:text:required|branchAddress:registry.branch-address:text:required|contactName:registry.contact-person:text:required|contactPhone:registry.phone:text:required|contactEmail:registry.email:email|internalNote:registry.internal-note|deliveryContactName:registry.delivery-contact:text:required|amRecipientName:registry.account-manager:text:required|requestReceivedAt:registry.request-received:datetime-local:required|requestSentAt:registry.request-sent:datetime-local|squareMetersCommercial:registry.commercial-floor-area:decimal|squareMetersResidential:registry.residential-floor-area:decimal";

    public static ModuleAction CreateOrder { get; } = Action("registry.new-order", Post, "api/orders", OrderFields);
    public static ModuleAction EditOrder(int id) => Action("registry.edit-draft", Put, $"api/orders/{id}", OrderFields, edit: true);

    public static ModuleAction[] OrderActions(int id) =>
    [
        Action("registry.select-appraiser-automatically", Post, $"api/orders/{id}/select-appraiser/auto", "") with { Condition = "canSelectAppraiser" },
        Action("registry.select-appraiser-manually", Post, $"api/orders/{id}/select-appraiser/manual", "appraiserId:registry.appraiser-id:number:required") with { Condition = "canSelectAppraiser" },
        Action("registry.send-to-appraiser", Post, $"api/orders/{id}/send-to-appraiser", "") with { Condition = "canSendToAppraiser" },
        Action("registry.accept-as-appraiser", Post, $"api/orders/{id}/accept-by-appraiser", "") with { Condition = "appraiser-accept" },
        Action("registry.decline-as-appraiser", Post, $"api/orders/{id}/reject-by-appraiser", "reason:registry.rejection-reason-code:number:required|comment:registry.comment:text") with { Condition = "appraiser-accept" },
        Action("registry.request-additional-payment", Post, $"api/orders/{id}/request-additional-payment", "") with { Condition = "canRequestAdditionalPayment" },
        Action("registry.confirm-additional-payment", Post, $"api/orders/{id}/confirm-additional-payment", "") with { Condition = "canCompleteAdditionalPayment" },
        Action("registry.submit-appraisal", Post, $"api/orders/{id}/submit-appraisal", "visitDate:registry.visit-date:datetime-local") with { Condition = "appraiser-work" },
        Action("registry.request-correction", Post, $"api/orders/{id}/request-correction", "reasonCodeId:registry.reason-code:number:required|comment:registry.comment:text") with { Condition = "canRequestCorrection" },
        Action("registry.submit-correction", Post, $"api/orders/{id}/submit-correction", "comment:registry.comment:text") with { Condition = "canSubmitCorrection" },
        Action("registry.complete-document-review", Post, $"api/orders/{id}/complete-review", "") with { Condition = "canCompleteReview" },
        Action("registry.confirm-access", Post, $"api/orders/{id}/access-check/approve", "comment:registry.comment:text") with { Condition = "canAccessCheck" },
        Action("registry.request-access-details", Post, $"api/orders/{id}/access-check/reject", "comment:registry.explanation:text:required") with { Condition = "canAccessCheck" },
        Action("registry.approve-final-appraisal", Post, $"api/orders/{id}/approve-final", "appraiserRating:registry.appraiser-rating-1-5:number") with { Condition = "canApproveFinal" },
        Action("registry.return-for-revision", Post, $"api/orders/{id}/return-for-rework", "category:registry.category:text:required|comment:registry.comment:text:required") with { Condition = "canReturnForRework" },
        Action("registry.sign-consent", Post, $"api/orders/{id}/sign-consent", "") with { Condition = "canSignConsent" },
        Action("registry.confirm-original", Post, $"api/orders/{id}/confirm-original", "") with { Condition = "canConfirmOriginal" },
        Action("registry.record-original-delivery", Post, $"api/orders/{id}/deliver-original", "") with { Condition = "appraiser-original" },
        Action("registry.complete-signed-documentation", Post, $"api/orders/{id}/complete-signed-docs", "") with { Condition = "appraiser-work" },
        Action("registry.remind-appraiser", Post, $"api/orders/{id}/remind-appraiser", "") with { Condition = "canRemindAppraiser" },
        Action("registry.request-quotes", Post, $"api/orders/{id}/quote-requests", "appraiserIds:registry.appraiser-ids-comma-separated:number-list:required|deadline:registry.quote-deadline:datetime-local:required") with { Condition = "canSendQuoteRequests" },
        Action("registry.send-thank-you-notes", Post, $"api/orders/{id}/quote-requests/thank-you", "") with { Condition = "canSendThankYou" },
        Action("registry.link-invoice", Post, $"api/orders/{id}/invoice/upload", "documentId:registry.uploaded-document-id:number:required") with { Condition = "canUploadInvoice" },
        Action("registry.send-invoice-for-payment", Post, $"api/orders/{id}/invoice/send-for-payment", "") with { Condition = "canSendInvoiceForPayment" },
        Action("registry.confirm-invoice-payment", Post, $"api/orders/{id}/invoice/confirm-paid", "") with { Condition = "canConfirmInvoicePaid" },
        Action("registry.request-co-and-legal-opinions", Post, $"api/orders/{id}/opinions/request", "") with { Condition = "opinions.request" },
        Action("registry.reject-order", Post, $"api/orders/{id}/reject-order", "reason:registry.reason:text:required|comment:registry.comment:text") with { Condition = "canRejectOrder" },
        Action("registry.appraisal-status", Get, $"api/orders/{id}/appraisal-status"),
        Action("registry.invoice-status", Get, $"api/orders/{id}/invoice/status"),
        Action("registry.appraiser-package", Get, $"api/orders/{id}/appraiser-package"),
        Action("registry.final-appraisal", Get, $"api/orders/{id}/final-appraisal") with { Condition = "canDownloadFinal", DownloadDocument = true }
    ];

    public static ModuleDefinition[] OrderTables(int id, bool canGenerate) =>
    [
        Table("registry.order-documents", $"api/orders/{id}/documents", "id:registry.id|fileName:registry.file|documentTypeLabel:registry.type|isActive:registry.active",
            actions: canGenerate
                ? [UploadOrderDocument(id), Action("registry.generate-documents", Post, $"api/orders/{id}/documents/generate", "iznos:registry.amount:decimal|zkOznaka:registry.land-register-reference")]
                : [UploadOrderDocument(id)],
            rows: [Action("registry.download", Get, "api/documents/{id}/download", download: true),
                Action("registry.replace-file", Post, "api/documents/{id}/versions", file: "file"),
                Action("registry.deactivate", Post, "api/documents/{id}/deactivate", "reason:registry.reason:text:required"),
                Action("registry.activate", Post, "api/documents/{id}/reactivate"),
                Action("registry.delete", Delete, "api/documents/{id}")], paginated: false),
        Table("registry.appraiser-quotes", $"api/orders/{id}/quote-requests", "id:registry.id|appraiserName:registry.appraiser|offeredPrice:registry.amount|offeredDays:registry.deadline-days|status:registry.status",
            rows: [Action("registry.respond", Post, $"api/orders/{id}/quote-requests/{{id}}/respond", "offeredPrice:registry.amount:decimal:required|offeredDays:registry.deadline-days:number:required"),
                Action("registry.accept-quote", Post, $"api/orders/{id}/quote-requests/{{id}}/accept")], paginated: false),
        Table("registry.opinions", $"api/orders/{id}/opinions", "type:registry.type|status:registry.status|comment:registry.comment|documentId:registry.document",
            actions: [Action("registry.submit-co-opinion", Post, $"api/orders/{id}/opinions/CO", "comment:registry.comment", file: "file"),
                Action("registry.submit-legal-opinion", Post, $"api/orders/{id}/opinions/Pravna", "comment:registry.comment", file: "file")], paginated: false)
    ];

    private static ModuleAction UploadOrderDocument(int id) => Action("registry.add-document", Post,
        $"api/orders/{id}/documents", "documentTypeId:registry.document-type-id:number:required", file: "files") with { QueryField = "documentTypeId" };
}

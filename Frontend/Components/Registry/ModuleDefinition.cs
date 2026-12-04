using System.Globalization;
using System.Text.Json;

namespace RBBH.CollateralAppraisal.Web.Components.Registry;

public sealed record FormField(string Name, string LabelKey, string Type = "text", bool Required = false)
{
    public static FormField[] Parse(string fields) => fields.Split('|', StringSplitOptions.RemoveEmptyEntries)
        .Select(entry =>
        {
            var parts = entry.Split(':');
            return new FormField(parts[0], parts[1], parts.Length > 2 ? parts[2] : "text",
                parts.Length > 3 && parts[3] == "required");
        }).ToArray();

    public object? Convert(string value) => Type switch
    {
        "number" => string.IsNullOrWhiteSpace(value) ? null : int.Parse(value, CultureInfo.InvariantCulture),
        "decimal" => string.IsNullOrWhiteSpace(value) ? null : decimal.Parse(value, CultureInfo.InvariantCulture),
        "number-list" => value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(item => int.Parse(item, CultureInfo.InvariantCulture)).ToArray(),
        "boolean" => bool.Parse(value),
        "date" or "datetime-local" when value.Length == 0 => null,
        _ => value
    };
}

public sealed record ModuleAction(string LabelKey, HttpMethod Method, string Path, FormField[] Fields,
    bool Prefill = false, bool Download = false, string? FileField = null, string? Condition = null, string? QueryField = null, bool DownloadDocument = false)
{
    public string Resolve(JsonElement row) => Path
        .Replace("{id}", Uri.EscapeDataString(ModuleData.Text(row, "id")), StringComparison.Ordinal)
        .Replace("{orderId}", Uri.EscapeDataString(ModuleData.Text(row, "orderId")), StringComparison.Ordinal)
        .Replace("{code}", Uri.EscapeDataString(ModuleData.Text(row, "code")), StringComparison.Ordinal)
        .Replace("{userId}", Uri.EscapeDataString(ModuleData.Text(row, "userId") is { Length: > 0 } userId ? userId : ModuleData.Text(row, "id")), StringComparison.Ordinal);
}

public sealed record ModuleDefinition(string TitleKey, string Path, FormField[] Columns,
    FormField[] Filters, ModuleAction[] Actions, ModuleAction[] RowActions, bool Paginated = true);

public static class ModuleData
{
    public static JsonElement Get(JsonElement element, string name)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
                if (property.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return property.Value;
        }
        return default;
    }

    public static string Text(JsonElement element, string name) =>
        Get(element, name) is { ValueKind: not (JsonValueKind.Null or JsonValueKind.Undefined) } value
            ? value.ToString()
            : "";

    public static JsonElement Payload(JsonElement element) =>
        Get(element, "data") is { ValueKind: not (JsonValueKind.Null or JsonValueKind.Undefined) } data ? data : element;

    public static JsonElement[] Rows(JsonElement element)
    {
        var payload = Payload(element);
        if (payload.ValueKind == JsonValueKind.Array) return payload.EnumerateArray().ToArray();
        foreach (var property in new[] { "items", "rows", "orders", "documents", "users", "branches", "entries", "quoteRequests", "opinions", "candidates" })
            if (Get(payload, property) is { ValueKind: JsonValueKind.Array } list) return list.EnumerateArray().ToArray();
        return payload.ValueKind == JsonValueKind.Object ? [payload] : [];
    }
}

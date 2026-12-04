using System.Text.Json;
using RBI.ApiCore;

namespace RBBH.CollateralAppraisal.Web.Api;

public sealed record UserProfile(string? DisplayName, string? Username, string UserStatus,
    IReadOnlyList<string> Roles, IReadOnlyList<string> Permissions, IReadOnlyList<string> AvailableModules);
public sealed record PageResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize)
{
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
}
public sealed record OrderRow(int Id, string OrderNumber, string Title, string ClientName, string Status);
public sealed record OrderDetail(int Id, string OrderNumber, string Title, string ClientName,
    string Status, string? PropertyAddress, string? AppraiserName, OrderCapabilities Capabilities);
public sealed record OrderCapabilities(bool CanSubmit, bool CanCancel)
{
    [System.Text.Json.Serialization.JsonExtensionData]
    public Dictionary<string, JsonElement> Other { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}
public sealed record TaskRow(int Id, int OrderId, string OrderNumber, string Title, string Status, bool IsLocked);
public sealed record NotificationRow(int Id, string Subject, string Message, bool IsRead, DateTime CreatedAt);

public interface ICollateralApi
{
    Task<RbiApiResult<JsonElement>> ReadAsync(string path, CancellationToken cancellationToken);
    Task<RbiApiResult> WriteAsync(HttpMethod method, string path, object? body, CancellationToken cancellationToken);
    Task<RbiApiResult<JsonElement>> UploadAsync(string path, MultipartFormDataContent content, CancellationToken cancellationToken);
    Task<RbiApiResult<RbiApiFile>> DownloadAsync(string path, CancellationToken cancellationToken);
    Task<RbiApiResult<UserProfile>> ProfileAsync(CancellationToken cancellationToken);
    Task<RbiApiResult<PageResult<OrderRow>>> OrdersAsync(string search, int page, CancellationToken cancellationToken);
    Task<RbiApiResult<OrderDetail>> OrderAsync(int id, CancellationToken cancellationToken);
    Task<RbiApiResult> SubmitOrderAsync(int id, CancellationToken cancellationToken);
    Task<RbiApiResult> CancelOrderAsync(int id, CancellationToken cancellationToken);
    Task<RbiApiResult<PageResult<TaskRow>>> TasksAsync(int page, CancellationToken cancellationToken);
    Task<RbiApiResult> AcceptTaskAsync(int id, CancellationToken cancellationToken);
    Task<RbiApiResult<PageResult<NotificationRow>>> NotificationsAsync(int page, CancellationToken cancellationToken);
    Task<RbiApiResult> ReadNotificationAsync(int id, CancellationToken cancellationToken);
}

internal sealed class CollateralApi(IRbiApiFileTransport transport, ActiveRole role, ApiRouting routing) : ICollateralApi
{
    public Task<RbiApiResult<JsonElement>> ReadAsync(string path, CancellationToken cancellationToken) =>
        role.SendAsync(() => transport.GetAsync<JsonElement>(routing.RelativePath(path), cancellationToken));

    public Task<RbiApiResult> WriteAsync(HttpMethod method, string path, object? body, CancellationToken cancellationToken) =>
        role.SendAsync(() => transport.SendAsync(method, routing.RelativePath(path), body, cancellationToken));

    public Task<RbiApiResult<JsonElement>> UploadAsync(string path, MultipartFormDataContent content, CancellationToken cancellationToken) =>
        role.SendAsync(() => transport.PostMultipartAsync<JsonElement>(routing.RelativePath(path), content, cancellationToken));

    public Task<RbiApiResult<RbiApiFile>> DownloadAsync(string path, CancellationToken cancellationToken) =>
        role.SendAsync(() => transport.DownloadAsync(routing.RelativePath(path), cancellationToken: cancellationToken));
    public Task<RbiApiResult<UserProfile>> ProfileAsync(CancellationToken cancellationToken) =>
        role.SendAsync(() => transport.GetAsync<UserProfile>(routing.RelativePath("api/me"), cancellationToken));

    public Task<RbiApiResult<PageResult<OrderRow>>> OrdersAsync(string search, int page, CancellationToken cancellationToken) =>
        role.SendAsync(() => transport.GetAsync<PageResult<OrderRow>>(routing.RelativePath($"api/orders?page={page}&pageSize=20&search={Uri.EscapeDataString(search)}"), cancellationToken));

    public Task<RbiApiResult<OrderDetail>> OrderAsync(int id, CancellationToken cancellationToken) =>
        role.SendAsync(() => transport.GetAsync<OrderDetail>(routing.RelativePath($"api/orders/{id}/detail"), cancellationToken));

    public Task<RbiApiResult> SubmitOrderAsync(int id, CancellationToken cancellationToken) =>
        role.SendAsync(() => transport.SendAsync(HttpMethod.Post, routing.RelativePath($"api/orders/{id}/submit"), cancellationToken: cancellationToken));

    public Task<RbiApiResult> CancelOrderAsync(int id, CancellationToken cancellationToken) =>
        role.SendAsync(() => transport.SendAsync(HttpMethod.Delete, routing.RelativePath($"api/orders/{id}"), cancellationToken: cancellationToken));

    public Task<RbiApiResult<PageResult<TaskRow>>> TasksAsync(int page, CancellationToken cancellationToken) =>
        role.SendAsync(() => transport.GetAsync<PageResult<TaskRow>>(routing.RelativePath($"api/tasks/my?page={page}&pageSize=20"), cancellationToken));

    public Task<RbiApiResult> AcceptTaskAsync(int id, CancellationToken cancellationToken) =>
        role.SendAsync(() => transport.SendAsync(HttpMethod.Post, routing.RelativePath($"api/tasks/{id}/accept"), cancellationToken: cancellationToken));

    public Task<RbiApiResult<PageResult<NotificationRow>>> NotificationsAsync(int page, CancellationToken cancellationToken) =>
        role.SendAsync(() => transport.GetAsync<PageResult<NotificationRow>>(routing.RelativePath($"api/notifications/mine?page={page}&pageSize=20"), cancellationToken));

    public Task<RbiApiResult> ReadNotificationAsync(int id, CancellationToken cancellationToken) =>
        role.SendAsync(() => transport.SendAsync(HttpMethod.Post, routing.RelativePath($"api/notifications/{id}/read"), cancellationToken: cancellationToken));
}

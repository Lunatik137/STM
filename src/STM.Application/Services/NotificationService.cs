using ErrorOr;
using Microsoft.AspNetCore.SignalR;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.File;
using STM.Application.Contracts.Notification;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Services;

public interface INotificationService
{
    Task<ErrorOr<NotificationBroadcastPayload>> CreateForBroadcastToCustomersAsync(CreateAndBroadcastRequest request, Stream? imageStream, string? fileName, CancellationToken ct = default);
    Task<ErrorOr<NotificationBroadcastPayload>> CreateForBroadcastToCustomersAsync(CreateAndBroadcastRequest request);
    Task<ErrorOr<(List<NotificationVm> items, int total)>> GetInboxAsync(GetInboxRequest request);
    Task<ErrorOr<int>> GetUnreadCountAsync();
    Task<ErrorOr<Success>> MarkReadAsync(Guid notificationUserId);
}

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _repo;
    private readonly IUser _user;
    private readonly IFileService _fileService;

    private const string CustomerRoleId = "f47ac10b-58cc-4372-a567-0e02b2c3d479";

    public NotificationService(INotificationRepository repo, IUser user, IFileService fileService)
    {
        _repo = repo; _user = user;
        _fileService = fileService;
    }

    public async Task<ErrorOr<NotificationBroadcastPayload>> CreateForBroadcastToCustomersAsync(
    CreateAndBroadcastRequest request,
    Stream? imageStream,
    string? fileName,
    CancellationToken ct = default)
    {
        string? uploadedUrl = request.ImageUrl;
        if (imageStream is not null && !string.IsNullOrWhiteSpace(fileName))
        {
            uploadedUrl = await _fileService.UploadFileAsync(new UploadFileRequest(imageStream, fileName));
        }

        var forwarded = request with { ImageUrl = uploadedUrl };
        return await CreateForBroadcastToCustomersAsync(forwarded);
    }

    public async Task<ErrorOr<NotificationBroadcastPayload>> CreateForBroadcastToCustomersAsync(CreateAndBroadcastRequest request)
    {
        if (request.TypeId is not (1 or 2))
            return Error.Validation(description: "TypeId phải là 1 (Khuyến mãi) hoặc 2 (Hệ thống)");

        var now = DateTime.UtcNow;
        var n = new Notification
        {
            Id = Guid.CreateVersion7(),
            Title = request.Title,
            Message = request.Message,
            ImageUrl = request.ImageUrl,
            LinkUrl = request.LinkUrl,
            TypeId = request.TypeId,
            Priority = request.Priority ?? 0,
            CreatedBy = _user.Id,
            CreatedAt = now
        };

        await _repo.CreateAsync(n);

        await _repo.BroadcastToCustomersAsync(n.Id, CustomerRoleId);

        return new NotificationBroadcastPayload(
            n.Id, n.Title, n.Message, n.ImageUrl, n.LinkUrl, n.TypeId, n.Priority, now
        );
    }


    public async Task<ErrorOr<(List<NotificationVm> items, int total)>> GetInboxAsync(GetInboxRequest request)
    {
        var list = await _repo.GetInboxAsync(_user.Id!, request.PageNumber, request.PageSize);
        if (list.IsError) return list.Errors;

        return (list.Value, list.Value.Count);
    }

    public Task<ErrorOr<int>> GetUnreadCountAsync()
        => _repo.GetUnreadCountAsync(_user.Id!);

    public async Task<ErrorOr<Success>> MarkReadAsync(Guid notificationUserId)
    {
        await _repo.MarkReadAsync(notificationUserId, _user.Id!);
        return Result.Success;
    }
}

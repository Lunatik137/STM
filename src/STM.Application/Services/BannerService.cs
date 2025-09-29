using ErrorOr;
using STM.Application.Common.Contracts;             
using STM.Application.Common.Interfaces;           
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Banner;
using STM.Application.Contracts.File;
using STM.Domain.Entities;

namespace STM.Application.Services;

public interface IBannerService
{
    Task<ErrorOr<PaginatedList<BannerVm>>> GetAll(GetAllBannerRequest request);
    Task<ErrorOr<BannerDetailVm>> GetDetail(GetBannerDetailRequest request);
    Task<ErrorOr<Success>> Create(CreateBannerRequest create, Stream imageStream, string fileName, CancellationToken ct = default);
    Task<ErrorOr<Success>> Update(UpdateBannerRequest update, Stream? imageStream, string? fileName, CancellationToken ct = default);
    Task<ErrorOr<Success>> Delete(Guid id);
    Task<ErrorOr<List<BannerVm>>> GetActiveForClient(int? limit = 10);
}

public class BannerService : IBannerService
{
    private readonly IBannerRepository _repo;
    private readonly IUser _user;
    private readonly IFileService _fileService;

    public BannerService(IBannerRepository repo, IUser user, IFileService fileService)
    {
        _repo = repo;
        _user = user;
        _fileService = fileService;
    }

    public async Task<ErrorOr<PaginatedList<BannerVm>>> GetAll(GetAllBannerRequest request)
    {
        var items = await _repo.GetAll(request.PageNumber, request.PageSize, request.SearchText, request.IsActive);
        if (items.IsError) return items.Errors;

        var total = await _repo.CountAll(request.SearchText, request.IsActive);
        if (total.IsError) return total.Errors;

        var list = items.Value.Select(x => new BannerVm(
            x.Id, x.Title, x.Description, x.LinkUrl, x.ImageUrl, x.Priority, x.StartAt, x.EndAt, x.IsActive
        )).ToList();

        return new PaginatedList<BannerVm>(total.Value, list);
    }

    public async Task<ErrorOr<BannerDetailVm>> GetDetail(GetBannerDetailRequest request)
    {
        var got = await _repo.GetById(request.Id);
        if (got.IsError) return got.Errors;
        if (got.Value is null) return Error.NotFound(description: "Không tìm thấy banner");

        var e = got.Value;
        return new BannerDetailVm(
            e.Id, e.Title, e.Description, e.LinkUrl, e.ImageUrl, e.Priority,
            e.StartAt, e.EndAt, e.IsActive,
            e.CreatedAt, e.CreatedBy, e.LastUpdatedAt, e.LastUpdatedBy
        );
    }

    public async Task<ErrorOr<Success>> Create(CreateBannerRequest create, Stream imageStream, string fileName, CancellationToken ct = default)
    {
        var imageUrl = await _fileService.UploadFileAsync(new UploadFileRequest(imageStream, fileName));
        var entity = new Banner
        {
            Id = Guid.CreateVersion7(),
            Title = create.Title,
            Description = create.Description,
            LinkUrl = create.LinkUrl,
            ImageUrl = imageUrl,
            Priority = create.Priority ?? 0,
            StartAt = create.StartAt,
            EndAt = create.EndAt,
            IsActive = create.IsActive ?? true,
            IsDeleted = false,
            CreatedBy = _user.Id,
            LastUpdatedBy = _user.Id
        };

        await _repo.Create(entity);
        return Result.Success;
    }

    public async Task<ErrorOr<Success>> Update(UpdateBannerRequest update, Stream? imageStream, string? fileName, CancellationToken ct = default)
    {
        string? imageUrl = null;

        if (imageStream is not null && !string.IsNullOrWhiteSpace(fileName))
            imageUrl = await _fileService.UploadFileAsync(new UploadFileRequest(imageStream, fileName));

        var entity = new Banner
        {
            Id = update.Id,
            Title = update.Title,
            Description = update.Description,
            LinkUrl = update.LinkUrl,
            ImageUrl = imageUrl ?? update.ImageUrl,
            Priority = update.Priority ?? 0,
            StartAt = update.StartAt,
            EndAt = update.EndAt,
            IsActive = update.IsActive ?? true,
            LastUpdatedBy = _user.Id
        };

        await _repo.Update(entity);
        return Result.Success;
    }

    public async Task<ErrorOr<Success>> Delete(Guid id)
    {
        await _repo.Delete(id, _user.Id!);
        return Result.Success;
    }

    public async Task<ErrorOr<List<BannerVm>>> GetActiveForClient(int? limit = 10)
    {
        var rows = await _repo.GetActiveForClient(null, limit);
        if (rows.IsError) return rows.Errors;

        var list = rows.Value.Select(x => new BannerVm(
            x.Id, x.Title, x.Description, x.LinkUrl, x.ImageUrl, x.Priority, x.StartAt, x.EndAt, x.IsActive
        )).ToList();

        return list;
    }
}

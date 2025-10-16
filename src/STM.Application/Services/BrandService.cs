using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Brand;
using STM.Application.Contracts.File;
using STM.Domain.Entities;

namespace STM.Application.Services;

public interface IBrandService
{
    Task<ErrorOr<PaginatedList<BrandVm>>> GetAll(GetAllBrandRequest request);
    Task<ErrorOr<BrandDetailVm>> GetDetail(GetBrandDetailRequest request);
    Task<ErrorOr<Success>> Create(CreateBrandRequest create, Stream logoStream, string fileName, CancellationToken ct = default);
    Task<ErrorOr<Success>> Update(UpdateBrandRequest update, Stream? logoStream, string? fileName, CancellationToken ct = default);
    Task<ErrorOr<Success>> Delete(Guid id);
}

public class BrandService : IBrandService
{
    private readonly IBrandRepository _repo;
    private readonly IUser _user;
    private readonly IFileService _fileService;

    public BrandService(IBrandRepository repo, IUser user, IFileService fileService)
    { _repo = repo; _user = user; _fileService = fileService; }

    public async Task<ErrorOr<PaginatedList<BrandVm>>> GetAll(GetAllBrandRequest r)
    {
        var items = await _repo.GetAll(r.PageNumber, r.PageSize, r.SearchText, r.IsActive, r.FromDate, r.ToDate);
        if (items.IsError) return items.Errors;
        var total = await _repo.CountAll(r.SearchText, r.IsActive, r.FromDate, r.ToDate);
        if (total.IsError) return total.Errors;

        var list = items.Value.Select(x => new BrandVm(x.Id, x.Name, x.LogoUrl, x.CreatedAt, x.IsActive)).ToList();
        return new PaginatedList<BrandVm>(total.Value, list);
    }

    public async Task<ErrorOr<BrandDetailVm>> GetDetail(GetBrandDetailRequest r)
    {
        var got = await _repo.GetById(r.Id);
        if (got.IsError) return got.Errors;
        if (got.Value is null) return Error.NotFound(description: "Không tìm thấy thương hiệu");

        var e = got.Value;
        return new BrandDetailVm(e.Id, e.Name, e.LogoUrl, e.Description, e.CreatedAt, e.IsActive, e.CreatedBy, e.LastUpdatedAt, e.LastUpdatedBy);
    }

    public async Task<ErrorOr<Success>> Create(CreateBrandRequest create, Stream logoStream, string fileName, CancellationToken ct = default)
    {
        var logoUrl = await _fileService.UploadFileAsync(new UploadFileRequest(logoStream, fileName));
        var entity = new Brand
        {
            Id = Guid.CreateVersion7(),
            Name = create.Name,
            Description = create.Description,
            LogoUrl = logoUrl,
            IsActive = create.IsActive ?? true,
            IsDeleted = false,
            CreatedBy = _user.Id,
            LastUpdatedBy = _user.Id
        };
        await _repo.Create(entity);
        return Result.Success;
    }

    public async Task<ErrorOr<Success>> Update(UpdateBrandRequest update, Stream? logoStream, string? fileName, CancellationToken ct = default)
    {
        string? logoUrl = null;
        if (logoStream is not null && !string.IsNullOrWhiteSpace(fileName))
            logoUrl = await _fileService.UploadFileAsync(new UploadFileRequest(logoStream, fileName));

        var e = new Brand
        {
            Id = update.Id,
            Name = update.Name,
            Description = update.Description,
            LogoUrl = logoUrl ?? string.Empty,  
            IsActive = update.IsActive ?? true,
            LastUpdatedBy = _user.Id
        };
        await _repo.Update(e);
        return Result.Success;
    }

    public async Task<ErrorOr<Success>> Delete(Guid id)
    {
        await _repo.Delete(id, _user.Id!);
        return Result.Success;
    }
}

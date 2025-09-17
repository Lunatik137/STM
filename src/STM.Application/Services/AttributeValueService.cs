using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Common.Extensions;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.AttributeValue;   
using STM.Domain.Entities;
using STM.Domain.Constant;

namespace STM.Application.Services;

public interface IAttributeValueService
{
    Task<ErrorOr<PaginatedListWithPermissions<AttributeValueVm>>> GetAll(GetAllAttributeValueRequest request);
    Task<ErrorOr<(AttributeValueDetailVm, Dictionary<string, bool> ButtonShow)>> GetDetail(GetAttributeValueDetailRequest request);
    Task<ErrorOr<Success>> Create(CreateAttributeValueRequest request);
    Task<ErrorOr<Success>> Update(UpdateAttributeValueRequest request);
    Task<ErrorOr<Success>> Delete(Guid id);
    Task<ErrorOr<List<LookupVm>>> GetCombobox(Guid? attributeId = null);
}

public class AttributeValueService : IAttributeValueService
{
    private readonly IAttributeValueRepository _repo;
    private readonly IRoleService _roleService;
    private readonly IUser _user;

    public AttributeValueService(IAttributeValueRepository repo, IRoleService roleService, IUser user)
    {
        _repo = repo;
        _roleService = roleService;
        _user = user;
    }

    public async Task<ErrorOr<PaginatedListWithPermissions<AttributeValueVm>>> GetAll(GetAllAttributeValueRequest request)
    {
        var itemsResult = await _repo.GetAll(request.AttributeId, request.PageNumber, request.PageSize, request.SearchText);
        if (itemsResult.IsError) return itemsResult.Errors;

        var countResult = await _repo.CountAll(request.AttributeId, request.SearchText);
        if (countResult.IsError) return countResult.Errors;

        var buttonShow = new Dictionary<string, bool>
        {
            { ButtonShow.IsVisitTab, _roleService.HasFunction(_user.Id!, Category.AttributeValue, ButtonShow.IsVisitTab, out var v).Length <= 0 && v },
            { ButtonShow.IsCreate,   _roleService.HasFunction(_user.Id!, Category.AttributeValue, ButtonShow.IsCreate,   out var c).Length <= 0 && c },
            { ButtonShow.IsUpdate,   _roleService.HasFunction(_user.Id!, Category.AttributeValue, ButtonShow.IsUpdate,   out var u).Length <= 0 && u },
            { ButtonShow.IsDelete,   _roleService.HasFunction(_user.Id!, Category.AttributeValue, ButtonShow.IsDelete,   out var d).Length <= 0 && d },
            { ButtonShow.IsDetail,   _roleService.HasFunction(_user.Id!, Category.AttributeValue, ButtonShow.IsDetail,   out var t).Length <= 0 && t },
        };

        var listVm = itemsResult.Value
            .Select(x => new AttributeValueVm(x.Id, x.AttributeId, x.Val))
            .ToList();

        return new PaginatedListWithPermissions<AttributeValueVm>(countResult.Value, listVm, buttonShow);
    }

    public async Task<ErrorOr<(AttributeValueDetailVm, Dictionary<string, bool> ButtonShow)>> GetDetail(GetAttributeValueDetailRequest request)
    {
        var result = await _repo.GetById(request.Id);
        if (result.IsError) return result.Errors;
        if (result.Value is null) return Error.NotFound(description: "Không tìm thấy giá trị thuộc tính".ToUserError());

        var buttonShow = new Dictionary<string, bool>
        {
            { ButtonShow.IsDetail, _roleService.HasFunction(_user.Id!, Category.AttributeValue, ButtonShow.IsDetail, out var det).Length <= 0 && det },
            { ButtonShow.IsUpdate, _roleService.HasFunction(_user.Id!, Category.AttributeValue, ButtonShow.IsUpdate, out var upd).Length <= 0 && upd },
            { ButtonShow.IsDelete, _roleService.HasFunction(_user.Id!, Category.AttributeValue, ButtonShow.IsDelete, out var del).Length <= 0 && del }
        };

        var e = result.Value;
        var vm = new AttributeValueDetailVm(e.Id, e.AttributeId, e.Val);
        return (vm, buttonShow);
    }

    public async Task<ErrorOr<Success>> Create(CreateAttributeValueRequest request)
    {
        var entity = new AttributeValue
        {
            Id = Guid.CreateVersion7(),
            AttributeId = Guid.Parse(request.AttributeId!),
            Val = request.Val,
            CreatedBy = _user.Id
        };

        await _repo.Create(entity);
        return Result.Success;
    }

    public async Task<ErrorOr<Success>> Update(UpdateAttributeValueRequest request)
    {
        var entity = new AttributeValue
        {
            Id = Guid.Parse(request.Id!),
            AttributeId = Guid.Parse(request.AttributeId!),
            Val = request.Val,
            LastUpdatedBy = _user.Id
        };

        await _repo.Update(entity);
        return Result.Success;
    }

    public async Task<ErrorOr<Success>> Delete(Guid id)
    {
        await _repo.Delete(id, _user.Id);
        return Result.Success;
    }

    public Task<ErrorOr<List<LookupVm>>> GetCombobox(Guid? attributeId = null)
        => _repo.GetCombobox(attributeId);
}

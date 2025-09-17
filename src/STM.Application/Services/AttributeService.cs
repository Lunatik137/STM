using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Common.Extensions;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Attribute;
using STM.Domain.Constant;

namespace STM.Application.Services;

public interface IAttributeService
{
    Task<ErrorOr<PaginatedListWithPermissions<AttributeVm>>> GetAllAsync(GetAllAttributeRequest request);
    Task<ErrorOr<(AttributeDetailVm, Dictionary<string, bool> ButtonShow)>> GetDetailAsync(GetAttributeDetailRequest request);
    Task<ErrorOr<Success>> CreateAsync(CreateAttributeRequest request);
    Task<ErrorOr<Success>> UpdateAsync(UpdateAttributeRequest request);
    Task<ErrorOr<Success>> DeleteAsync(Guid id);
    Task<ErrorOr<List<LookupVm>>> GetComboboxAsync();
}

public class AttributeService : IAttributeService
{
    private readonly IAttributeRepository _attributeRepository;
    private readonly IRoleService _roleService;
    private readonly IUser _user;
    //private readonly IHttpContextAccessor _httpContextAccessor;
    public AttributeService(
        IAttributeRepository attributeRepository,
        IRoleService roleService,
        IUser user)
    {
        _attributeRepository = attributeRepository;
        _roleService = roleService;
        _user = user;
    }

    public async Task<ErrorOr<PaginatedListWithPermissions<AttributeVm>>> GetAllAsync(GetAllAttributeRequest request)
    {
        var attributesResult = await _attributeRepository.GetAllAsync(
        request.PageNumber,
        request.PageSize,
        request.SearchText,
        request.ProductCategoryId);

        if (attributesResult.IsError)
            return attributesResult.Errors;

        var countResult = await _attributeRepository.CountAllAsync(request.SearchText, request.ProductCategoryId);
        if (countResult.IsError)
            return countResult.Errors;


        var buttonShow = new Dictionary<string, bool>
        {
            {
                ButtonShow.IsVisitTab,
                _roleService.HasFunction(_user.Id!, Category.Attribute, ButtonShow.IsVisitTab, out var isVisitTab)
                    .Length <= 0 && isVisitTab
            },
            {
                ButtonShow.IsCreate,
                _roleService.HasFunction(_user.Id!, Category.Attribute, ButtonShow.IsCreate, out var isCreate)
                    .Length <= 0 && isCreate
            },
            {
                ButtonShow.IsUpdate,
                _roleService.HasFunction(_user.Id!, Category.Attribute, ButtonShow.IsUpdate, out var isUpdate)
                    .Length <= 0 && isUpdate
            },
            {
                ButtonShow.IsDelete,
                _roleService.HasFunction(_user.Id!, Category.Attribute, ButtonShow.IsDelete, out var isDelete)
                    .Length <= 0 && isDelete
            },
            {
                ButtonShow.IsDetail,
                _roleService.HasFunction(_user.Id!, Category.Attribute, ButtonShow.IsDetail, out var isDetail)
                    .Length <= 0 && isDetail
            }
        };


        var response = new PaginatedListWithPermissions<AttributeVm>(
            countResult.Value,
            attributesResult.Value.Select(x => new AttributeVm(
                x.Id,
                x.ProductCategoryId,
                x.Name,
                x.Description,
                x.CreatedAt,
                x.CreatedBy)).ToList(),
            buttonShow
        );
        return response;
    }

    public async Task<ErrorOr<(AttributeDetailVm, Dictionary<string, bool> ButtonShow)>> GetDetailAsync(GetAttributeDetailRequest request)
    {
        var result = await _attributeRepository.GetByIdAsync(request.Id);
        if (result.IsError)
            return result.Errors;

        if (result.Value is null)
            return Error.NotFound(description: "Không tìm thấy thuộc tính".ToUserError());

        var buttonShow = new Dictionary<string, bool>
        {
            {
                ButtonShow.IsDetail,
                _roleService.HasFunction(_user.Id!, Category.Attribute, ButtonShow.IsDetail, out var isDetail)
                    .Length <= 0 && isDetail
            },
            {
                ButtonShow.IsUpdate,
                _roleService.HasFunction(_user.Id!, Category.Attribute, ButtonShow.IsUpdate, out var isUpdate)
                    .Length <= 0 && isUpdate
            },
            {
                ButtonShow.IsDelete,
                _roleService.HasFunction(_user.Id!, Category.Attribute, ButtonShow.IsDelete, out var isDelete)
                    .Length <= 0 && isDelete
            }
        };

        var response = new AttributeDetailVm(
            result.Value.Id,
            result.Value.ProductCategoryId,
            result.Value.Name,
            result.Value.Description);

        return (response, buttonShow);
    }

    public async Task<ErrorOr<Success>> CreateAsync(CreateAttributeRequest request)
    {
        //var httpContext = httpContextAccessor.HttpContext;
        //Console.WriteLine($"HttpContext exists: {httpContext != null}");

        //if (httpContext != null)
        //{
        //    Console.WriteLine($"User.Identity.IsAuthenticated: {httpContext.User.Identity.IsAuthenticated}");

        //    // List all claims
        //    foreach (var claim in httpContext.User.Claims)
        //    {
        //        Console.WriteLine($"Claim: {claim.Type} = {claim.Value}");
        //    }
        //}

        //Console.WriteLine($"_user.Id: '{_user.Id}'");

        var attribute = new Domain.Entities.Attribute
        {
            Id = Guid.CreateVersion7(),
            ProductCategoryId = request.ProductCategoryId,
            Name = request.Name,
            Description = request.Description,
            CreatedBy = _user.Id ?? "system-test"
        };

        return await _attributeRepository.CreateAsync(attribute);
    }

    public async Task<ErrorOr<Success>> UpdateAsync(UpdateAttributeRequest request)
    {
        var attribute = new Domain.Entities.Attribute
        {
            Id = request.Id,
            ProductCategoryId = request.ProductCategoryId,
            Name = request.Name,
            Description = request.Description,
            LastUpdatedBy = _user.Id
        };

        return await _attributeRepository.UpdateAsync(attribute);
    }

    public async Task<ErrorOr<Success>> DeleteAsync(Guid id)
    {
        return await _attributeRepository.DeleteAsync(id, _user.Id!);
    }

    public Task<ErrorOr<List<LookupVm>>> GetComboboxAsync()
    {
        return _attributeRepository.GetComboboxAsync();
    }
}

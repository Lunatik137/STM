using BSS;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Common.Constant;
using STM.Application.Contracts.Attribute;
using STM.Application.Contracts.AttributeValue;
using STM.Application.Services;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/attributes")]
public class AttributeController : ControllerBase
{
    private readonly IAttributeService _attributeService;

    public AttributeController(IAttributeService attributeService)
    {
        _attributeService = attributeService;
        Console.WriteLine("AttributeController constructed successfully");
    }

    /// <summary>
    /// Lấy danh sách thuộc tính
    /// </summary>
    [HttpGet("getList")]

    public async Task<Result> GetListAsync(int pageNumber = 1, int pageSize = 10, string? searchText = null, Guid? productCategoryId = null)
    {
        return (await _attributeService.GetAllAsync(new GetAllAttributeRequest(pageNumber, pageSize, searchText, productCategoryId))).ToResult();
    }

    /// <summary>
    /// Lấy chi tiết thuộc tính/admin
    /// </summary>
    [HttpGet("getDetail")]
    public async Task<Result> GetDetailAsync(Guid id)
    {
        var result = await _attributeService.GetDetailAsync(new GetAttributeDetailRequest(id));
        return result.Match(
            value =>
            {
                var (response, buttonShow) = value;
                return new { Data = response, ButtonShow = buttonShow }.ToResultOk();
            },
            errors => errors.ToResultError());
    }

    /// <summary>
    /// Lấy combobox thuộc tính/admin
    /// </summary>
    [HttpGet("getComboBox")]
    [AllowAnonymous]
    public async Task<Result> GetComboBoxAsync()
    {
        return (await _attributeService.GetComboboxAsync()).ToResult();
    }

    /// <summary>
    /// Tạo mới thuộc tính/admin
    /// </summary>
    [HttpPost("create")]
    [Authorize(Policy = Policies.EndpointAccess)]

    public async Task<Result> CreateAsync([FromBody] CreateAttributeRequest request,
        [FromServices] IValidator<CreateAttributeRequest> validator,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.Errors.ToValidationErrorResult();
        var result = await _attributeService.CreateAsync(request);
        return result.Match(
            value => "Tạo thuộc tính thành công".ToResultOk(),
            errors => errors.ToResultError());
    }

    /// <summary>
    /// Cập nhật thuộc tính/admin
    /// </summary>
    [HttpPut("update")]
    [Authorize(Policy = Policies.EndpointAccess)]

    public async Task<Result> UpdateAsync([FromBody] UpdateAttributeRequest request,
        [FromServices] IValidator<UpdateAttributeRequest> validator,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.Errors.ToValidationErrorResult();
        var result = await _attributeService.UpdateAsync(request);
        return result.Match(
            value => "Cập nhật thuộc tính thành công".ToResultOk(),
            errors => errors.ToResultError());
    }

    /// <summary>
    /// Xóa thuộc tính/admin
    /// </summary>
    [HttpDelete("delete")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> DeleteAsync(Guid id)
    {
        var result = await _attributeService.DeleteAsync(id);
        return result.Match(
            value => "Xóa thuộc tính thành công".ToResultOk(),
            errors => errors.ToResultError());
    }
}

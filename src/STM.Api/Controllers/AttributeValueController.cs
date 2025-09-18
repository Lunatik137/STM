using BSS;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Common.Constant;
using STM.Application.Contracts.AttributeValue;
using STM.Application.Contracts.Position;
using STM.Application.Services;

namespace STM.Api.Controllers;
[ApiController]
[Route("api/attributevalues")]
public class AttributeValueController : ControllerBase
{
    private readonly IAttributeValueService _attributevalueService;

    public AttributeValueController(IAttributeValueService attributevalueService)
    {
        _attributevalueService = attributevalueService;
    }

    /// <summary>
    /// Lấy danh sách giá trị thuộc tính
    /// </summary>
    [HttpGet("getList")]
    public async Task<Result> GetListAsync([FromServices] IValidator<GetAllAttributeValueRequest> validator,
        CancellationToken ct, string? attributeId, int pageNumber = 1, int pageSize = 10, string? searchText = null)
    {
        GetAllAttributeValueRequest request = new GetAllAttributeValueRequest(pageNumber, pageSize, searchText, attributeId);
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.Errors.ToValidationErrorResult();
        return (await _attributevalueService.GetAll(new GetAllAttributeValueRequest(pageNumber, pageSize, searchText, attributeId))).ToResult();
    }
    /// <summary>
    /// Lấy chi tiết giá trị thuộc tính
    /// </summary>
    [HttpGet("getDetail")]
    public async Task<Result> GetDetail(Guid id)
    {
        var result = await _attributevalueService.GetDetail(new GetAttributeValueDetailRequest(id));
        return result.Match(
            value =>
            {
                var (response, buttonShow) = value;
                return new { Data = response, ButtonShow = buttonShow }.ToResultOk();
            },
            errors => errors.ToResultError());
    }

    /// <summary>
    /// Tạo giá trị thuộc tính
    /// </summary>
    [HttpPost("create")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> CreateAsync(
        [FromBody] CreateAttributeValueRequest request,
        [FromServices] IValidator<CreateAttributeValueRequest> validator,
        CancellationToken ct) 
    {
        var validationResult = await validator.ValidateAsync(request,ct);
        if (!validationResult.IsValid)
            return validationResult.Errors.ToValidationErrorResult();

        var result = await _attributevalueService.Create(request);
        return result.Match(
            value => "Tạo giá trị thuộc tính thành công".ToResultOk(),
            errors => errors.ToResultError());
    }

    /// <summary>
    /// Cập nhật giá trị thuộc tính
    /// </summary>
    [HttpPut("update")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> UpdateAsync(
        [FromBody] UpdateAttributeValueRequest request,
        [FromServices] IValidator<UpdateAttributeValueRequest> validator,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.Errors.ToValidationErrorResult();

        var result = await _attributevalueService.Update(request);
        return result.Match(
            _ => "Cập nhật giá trị thuộc tính thành công".ToResultOk(),
            errors => errors.ToResultError());
    }

    /// <summary>
    /// Xóa giá trị thuộc tính
    /// </summary>
    [HttpDelete("delete")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> DeleteAsync(Guid id)
    {
        var result = await _attributevalueService.Delete(id);
        return result.Match(
            _ => "Xóa giá trị thuộc tính thành công".ToResultOk(),
            errors => errors.ToResultError());
    }

    /// <summary>
    /// Lấy combobox AttributeValue
    /// </summary>
    [HttpGet("getComboBox")]
    [AllowAnonymous]
    public async Task<Result> GetComboBoxAsync()
    {
        return (await _attributevalueService.GetCombobox()).ToResult();
    }

    /// <summary>
    /// Bulk Insert AttributeValue (insert nhiều attributevalue cùng lúc)
    /// </summary>
    [HttpPost("bulk-insert")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> BulkInsertAsync(
    [FromBody] List<CreateAttributeValueRequest> body,
    CancellationToken ct)
    {
        var res = await _attributevalueService.BulkInsertAsync(body, ct);
        return res.Match(_ => "Bulk insert thành công".ToResultOk(), e => e.ToResultError());
    }

    /// <summary>
    /// Bulk Merge AttributeValue (upsert nhiều attributevalue cùng lúc)
    /// </summary>
    [HttpPut("bulk-merge")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> BulkMergeAsync(
    [FromBody] List<BulkMergeAttributeValueRequest> body,
    CancellationToken ct)
    {
        var res = await _attributevalueService.BulkMergeAsync(body, ct);
        return res.Match(_ => "Bulk merge thành công".ToResultOk(), e => e.ToResultError());
    }
}

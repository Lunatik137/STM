using BSS;

using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Common.Constant;
using STM.Application.Contracts.Product;
using STM.Application.Services;
using STM.Domain.Entities;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/products")]

public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    //[HttpPost("create")]
    //public async Task<Result> CreateAsync(
    //    [FromBody] Product product,
    //    CancellationToken cancellationToken)
    //{
    //    await _productService.CreateAsync(product, cancellationToken);
    //    return Result.GetResultOk();
    //}

    //[HttpPut("update")]
    //public async Task<Result> UpdateAsync(
    //    [FromBody] Product product,
    //    CancellationToken cancellationToken)
    //{
    //    await _productService.UpdateAsync(product, cancellationToken);
    //    return Result.GetResultOk();
    //}

    /// <summary>
    /// Create product 
    /// </summary>
    
    [HttpPost("createProduct")]

    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> CreateProductAsync(
        CreateProductRequest request, IValidator<CreateProductRequest> validator
        )
    {
        var result = validator.Validate(request);
        if (!result.IsValid) return result.Errors.ToValidationErrorResult();

        var msg = await _productService.CreateProductAsync(request);
        
        return msg.Match(
            value => value.Item2.ToResultOk(),
            errors => errors.ToResultError());
    }

    /// <summary>
    /// Update product 
    /// </summary>
    [HttpPut("updateProduct")]

    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> UpdateProductAsync(
        UpdateProductRequest request, IValidator<UpdateProductRequest> validator)
    {
        var result = validator.Validate(request);
        if (!result.IsValid) return result.Errors.ToValidationErrorResult();

        var msg = await _productService.Update(request);
        return msg.Match(
            value => "Cập nhập sản phẩm thành công".ToResultOk(),
            errors => errors.ToResultError());
    }

    /// <summary>
    /// Delete product 
    /// </summary>
    [HttpDelete("delete")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> DeleteProductAsync(
        Guid productId)
    {

        var msg = await _productService.DeleteProductAsync(productId);
        return msg.Match(
             value => "Xóa sản phẩm thành công".ToResultOk(),
             errors => errors.ToResultError());

    }

    /// <summary>
    /// Dùng chung cho người bán và guest
    /// </summary>
    [HttpGet("getList")]
    
    public async Task<Result> GetProductsAsync(
        int pageSize,
        int currentPage,
        string? textSearch, CancellationToken cancellationToken = default)
    {
        if (pageSize <= 0 || currentPage <= 0)
        {
            return "pageSize và currentPage phải lớn hơn 0".ToMessageForUser().ToResultError();
        }
        return (await _productService.GetAll(new GetListProductRequest(pageSize, currentPage, textSearch))).ToResult();
    }
    /// <summary>
    /// Dùng chung cho người bán và guest
    /// </summary>
    [HttpGet("getDetail")]

    public async Task<Result> GetDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
       var result = await _productService.GetDetails(id);
        return result.Match(
            value =>
            {
                var (response, buttonShow) = value;
                return new { Data = response, ButtonShow = buttonShow }.ToResultOk();
            },
            errors => errors.ToResultError());

    }

   
}

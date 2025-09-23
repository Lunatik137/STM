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

    /// <summary>
    /// Admin get all products (including non-active products)
    /// </summary>
    /// /// <param name="p">Trang hiện tại</param>
    /// <param name="textSearch">Tìm theo tên sản phẩm</param>
    /// <param name="sortBy">
    /// Các giá trị hợp lệ:
    /// - ctime: ngày tạo  
    /// - pop: độ phổ biến  
    /// - sales: số lượng bán
    /// </param>
    /// <param name="order">asc hoặc desc</param>
    ///<param name="status">1 = Active, 2 = Inactive, 3 = Pending, 4 = Draft, 5 = Violation, 6 = Hidden</param>
    [HttpGet("getAll")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> GetProductsAdmin(
        int p,
        ProductStatus status,
        //Guid? categoryId = null,
        //string? location = null,
        //int? minPrice = null,
        //int? maxPrice = null,
        string? textSearch = null,
        string? sortBy = null,
        string? order = null,

        CancellationToken cancellationToken = default)
    {

        int pageSize = 10;
        if (p <= 0) p = 1;

        // nếu sortBy truyền khác giá trị ctime, pop, sales thì gán về ctime
        if (sortBy != null && sortBy != "ctime" && sortBy != "price")
        {
            sortBy = "ctime";
        }

        return (await _productService.GetAll(new GetListProductRequest(p, pageSize, textSearch,
            //categoryId, location, minPrice, maxPrice,
            sortBy, order, status))).ToResult();
    }

    [HttpGet("getDetail")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> GetDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _productService.GetDetails(id);
        return result.Match(
            value =>
            {
                var response = value.Item1;
                return new { Data = response }.ToResultOk();
            },
            errors => errors.ToResultError()

            );

    }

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
            value => "Thêm sản phẩm thành công".ToResultOk(),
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
    /// Save draft product
    /// </summary>
    [HttpPost("saveDraft")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> SaveDraftAsync(
        CreateProductRequest request, IValidator<CreateProductRequest> validator
        )
    {
        var result = validator.Validate(request);
        if (!result.IsValid) return result.Errors.ToValidationErrorResult();
        var msg = await _productService.SaveDraftAsync(request);
        return msg.Match(
            value => value.Item2.ToResultOk(),
            errors => errors.ToResultError());
    }





    /// <summary>
    /// Lấy danh sách sản phẩm cho guest 
    /// </summary>
    /// <param name="p">Trang hiện tại</param>
    /// <param name="textSearch">Tìm theo tên sản phẩm</param>
    /// <param name="sortBy">
    /// Các giá trị hợp lệ:
    /// - ctime: ngày tạo  
    /// - pop: độ phổ biến  
    /// - sales: số lượng bán
    /// </param>
    /// <param name="order">asc hoặc desc</param>


    [HttpGet("getList")]

    public async Task<Result> GetProductsAsync(
        int p,

        //Guid? categoryId = null,
        //string? location = null,
        //int? minPrice = null,
        //int? maxPrice = null,
        string? textSearch = null,
        string? sortBy = null,
        string? order = null,

        CancellationToken cancellationToken = default)
    {
        ProductStatus status = ProductStatus.Active; //mặc định chỉ lấy sản phẩm active
        int pageSize = 10;
        if (p <= 0) p = 1;

        // nếu sortBy truyền khác giá trị ctime, pop, sales thì gán về ctime
        if (sortBy != null && sortBy != "ctime" && sortBy != "price")
        {
            sortBy = "ctime";
        }

        return (await _productService.GetAll(new GetListProductRequest(p, pageSize, textSearch,
            //categoryId, location, minPrice, maxPrice,
            sortBy, order, status))).ToResult();
    }
    /// <summary>
    /// Dùng guest 
    /// </summary>
    [HttpGet("detail")]

    public async Task<Result> GetDetail(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _productService.GetDetails(id);
        if(result.Value.Item1.Status != ProductStatus.Active) return "Sản phảm không tồn tại hoặc đã bị ẩn".ToMessageForUser() .AsResultError();
        return result.Match(
            value =>
            {
                var response = value.Item1;
                return new { Data = response }.ToResultOk();
            },
            errors => errors.ToResultError()

            );

    }

}

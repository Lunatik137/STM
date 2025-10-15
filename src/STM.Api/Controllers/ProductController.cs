using BSS;

using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Api.Infrastructure;
using STM.Application.Common.Constant;
using STM.Application.Contracts.Product;
using STM.Application.Contracts.ProductComment;
using STM.Application.Services;
using STM.Domain.Entities;
using System.Runtime.InteropServices;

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




    /// <summary>
    /// admin sử dụng
    /// </summary>
    /// /// <param name="p">Trang hiện tại</param>
    /// <param name="textSearch">Tìm theo tên sản phẩm, SKU sản phẩm, Mã Sản phẩm</param>
    /// <param name="sortBy">
    /// Các giá trị hợp lệ:
    /// - ctime: ngày tạo  
    /// - pop: độ phổ biến  
    /// - sales: số lượng bán
    /// </param>
    /// <param name="order">asc hoặc desc</param>
    ///<param name="status">1 = Active, 2 = Inactive, 3 = Pending, 4 = Draft, 5 = Violation, 6 = Hidden</param>
    ///<param name="stockFilter">null or 0 tất cả 1 hết hàng 2 sắp hết hàng</param>
    ///<param name="content_quality"> null or 0 tất cả 1 cần cải thiện, 2 là đạt chuẩn</param>
    ///<param name="issue"> null or 0 tất cả 1 sai thông tin sản phẩm, 2 hình ảnh, 3 thiếu thông tin quan trọng, 4 thông tin khác</param>

    [HttpGet("getAll")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> GetProductsAdmin(
        int p,
        ProductStatus status,
        ContentQualityType content_quality,
        IssueType issue,
        IsDeleted isDeleted,
        //Guid? categoryId = null,
        //string? location = null,
        //int? minPrice = null,
        //int? maxPrice = null,
        Guid? categoryId = null,
        string? textSearch = null,
        string? sortBy = null,
        string? order = null,
        int? stockFilter = null)
    {

        int pageSize = 10;
        if (p <= 0) p = 1;

        // nếu sortBy truyền khác giá trị ctime, pop, sales thì gán về ctime
        if (sortBy != null && sortBy != "ctime" && sortBy != "price")
        {
            sortBy = "ctime";
        }

        if (stockFilter != null && (stockFilter < 0 || stockFilter > 2))
        {
            stockFilter = 0;
        }

        return (await _productService.GetAll(new GetListProductRequest(p, pageSize, textSearch,
            categoryId.ToString(), //, location, minPrice, maxPrice,
            sortBy, order, status, stockFilter, (int?)content_quality, (int?)issue, (int?)isDeleted))).ToResult();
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
    /// 
    /// </summary>
    /// <param name="productId"></param>
    /// <param name="status">1 = duyệt , 2 = ngừng bán, 3 = pending, 4 = daft, 5 = vi phạm, 6 = ẩn đi</param>
    /// <param name="text"> lí do vi phạm điền khi chọn 5 </param>
    /// <returns></returns>
    [HttpPut("changeStatus")]
    [Authorize(Policy = Policies.EndpointAccess)]
    public async Task<Result> ChangeStatus(Guid productId, ProductStatus status, string? text)
    {
        var msg = await _productService.ChangeStatus(productId, (int)status, text);

        return msg.Match(
            value => "Đã thay đổi trạng thái sản phẩm".ToResultOk(),
            errors => errors.ToResultError()
            );
    }







    /// <summary>
    /// Lấy danh sách sản phẩm 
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

        Guid? categoryId = null,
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

        return (await _productService.GetAllForGuest(new GetListProductRequest(p, pageSize, textSearch,
            categoryId.ToString(), //location, minPrice, maxPrice,
            sortBy, order, status, 0))).ToResult();
    }
    /// <summary>
    /// có thêm jwt nếu cần check like, favorite
    /// </summary>
    [OptionalAuthorize]
    [HttpGet("detail")]

    public async Task<Result> GetDetail(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _productService.GetDetailsForGuest(id);
        if (result.Value.Item1 != null && result.Value.Item1.Status != ProductStatus.Active) return "Sản phảm không tồn tại hoặc đã bị ẩn".ToMessageForUser().AsResultError();
        return result.Match(
            value =>
            {
                var response = value.Item1;
                return new { Data = response }.ToResultOk();
            },
            errors => errors.ToResultError()

            );

    }


    [Authorize]
    [HttpPut("{id}/favorite")]
    public async Task<Result> FavoriteProductAsync(Guid id, int Type)
    {
        var msg = await _productService.FavoriteProductAsync(id.ToString(), Type);
        return msg.Match(
           value => "Thành công".ToResultOk(),
           errors => errors.ToResultError()
           );
    }

    /// <summary>
    /// lấy danh sách bình luận của sản phẩm
    /// </summary>
    /// <param name="ratingstar">lọc theo số sao</param>
    /// <param name="commentType">1 là bl có hình ảnh 2 là bl có bình luận</param>

    [OptionalAuthorize]
    [HttpGet("{id}/comments")]
    
    public async Task<Result> GetAllCommentOfProductAsync(Guid id, int p, int? ratingstar, int? commentType)
    {
        if (p <= 0) p = 1;
        int pageSize = 10;
        var result = await _productService.GetAllCommentOfProduct(id, p, pageSize, ratingstar, commentType);
        return result.Match(
           value => value.ToResultOk(),
           errors => errors.ToResultError()
           );
    }


    /// <summary>
    /// đăng comment cho sản phẩm
    /// </summary>
    
    [HttpPost("{id}/comments")]
    [Authorize]
    public async Task<Result> CreateCommentOfProductAsync(Guid id, CreateCommentRequest request)
    {
        var msg = await _productService.CreateCommentOfProduct(id.ToString(), request);
        return msg.Match(
           value => value.ToResultOk(),
           errors => errors.ToResultError()
           );
    }

    /// <summary>
    /// thích bình  luận
    /// </summary>

    /// <param name="Type">type = 1 thích type = 2 bỏ thích</param>
    /// <returns></returns>
    [HttpPost("comments/{id}/likeItemRating")]
    [Authorize]
    public async Task<Result> LikeItemRatingAsync(Guid id, int Type)
    {
        var msg = await _productService.LikeItemRatingAsync(id.ToString(), Type);
        return msg.Match(
           value => "Thành công".ToResultOk(),
           errors => errors.ToResultError()
           );
    }

}

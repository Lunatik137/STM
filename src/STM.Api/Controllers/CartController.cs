using BSS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Common.Constant;
using STM.Application.Contracts.Cart;
using STM.Application.Services;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/cart")]
//[Authorize(Policy = Policies.EndpointAccess)]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;
    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    /// <summary>
    /// Lấy giỏ hàng hiện tại - Dùng postman nếu test cả guest và user
    /// </summary>
    [HttpGet]
    public async Task<Result> GetCartAsync()
    {   
        return (await _cartService.GetCartAsync()).ToResult();
    }

    /// <summary>
    /// Thêm sản phẩm vào giỏ hàng - Dùng postman nếu test cả guest và user
    /// </summary>
    [HttpPost("add")]
    public async Task<Result> AddToCartAsync([FromBody] AddToCartRequest request)
    {
        var result = await _cartService.AddToCartAsync(request);
        return result.Match(
            value => "Đã thêm vào giỏ hàng".ToResultOk(),
            errors => errors.ToResultError());
    }

    /// <summary>
    /// Cập nhật số lượng sản phẩm trong giỏ - Dùng postman nếu test cả guest và user
    /// </summary>
    [HttpPut("update")]
    public async Task<Result> UpdateCartItemAsync([FromBody] UpdateCartItemRequest request)
    {
        var result = await _cartService.UpdateCartItemAsync(request);
        return result.Match(
            value => "Cập nhật thành công".ToResultOk(),
            errors => errors.ToResultError());
    }

    /// <summary>
    /// Xóa sản phẩm khỏi giỏ hàng - Dùng postman nếu test cả guest và user
    /// </summary>
    [HttpDelete("remove")]
    public async Task<Result> RemoveFromCartAsync([FromQuery] Guid cartItemId)
    {
        var result = await _cartService.RemoveFromCartAsync(new RemoveFromCartRequest(cartItemId));
        return result.Match(
            value => "Đã xóa khỏi giỏ hàng".ToResultOk(),
            errors => errors.ToResultError());
    }

    /// <summary>
    /// Xóa toàn bộ giỏ hàng - Dùng postman nếu test cả guest và user
    /// </summary>
    [HttpDelete("clear")]
    public async Task<Result> ClearCartAsync()
    {
        var result = await _cartService.ClearCartAsync();
        return result.Match(
            value => "Đã xóa toàn bộ giỏ hàng".ToResultOk(),
            errors => errors.ToResultError());
    }
}


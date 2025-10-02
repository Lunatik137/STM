using ErrorOr;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using STM.Application.Common.Extensions;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Cart;
using STM.Domain.Entities;
using System.Text;

namespace STM.Application.Services;

public interface ICartService
{
    Task<ErrorOr<CartVm>> GetCartAsync();
    Task<ErrorOr<Success>> AddToCartAsync(AddToCartRequest request);
    Task<ErrorOr<Success>> UpdateCartItemAsync(UpdateCartItemRequest request);
    Task<ErrorOr<Success>> RemoveFromCartAsync(RemoveFromCartRequest request);
    Task<ErrorOr<Success>> ClearCartAsync();
}

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUser _user;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CartService(
        ICartRepository cartRepository,
        IProductRepository productRepository,
        IUser user,
        IHttpContextAccessor httpContextAccessor)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _user = user;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<ErrorOr<CartVm>> GetCartAsync()
    {
        var cart = await GetOrCreateCartAsync();
        if (cart.IsError)
            return cart.Errors;

        var itemsResult = await _cartRepository.GetCartItemsAsync(cart.Value.Id);
        if (itemsResult.IsError)
            return itemsResult.Errors;

        var cartItems = itemsResult.Value;
        var totalAmount = cartItems.Sum(i => i.UnitPrice * i.Quantity);

        // TODO: Fetch product details for each item
        var cartItemVms = cartItems.Select(i => new CartItemVm(
            i.Id,
            i.ProductId,
            "Product Name", // TODO: Get from product
            null,
            i.UnitPrice,
            i.Quantity,
            i.UnitPrice * i.Quantity
        )).ToList();

        var response = new CartVm(
            cart.Value.Id,
            cartItems.Sum(i => i.Quantity),
            totalAmount,
            cartItemVms
        );

        return response;
    }

    public async Task<ErrorOr<Success>> AddToCartAsync(AddToCartRequest request)
    {
        // Validate product exists and get price
        var productResult = await _productRepository.FindById(request.ProductId.ToString());
        if (productResult.IsError)
            return productResult.Errors;

        if (productResult.Value == null)
            return Error.NotFound(description: "Sản phẩm không tồn tại".ToUserError());

        var product = productResult.Value;

        // Get or create cart
        var cartResult = await GetOrCreateCartAsync();
        if (cartResult.IsError)
            return cartResult.Errors;

        var cart = cartResult.Value;

        // Check if item already in cart
        var existingItemResult = await _cartRepository.GetCartItemAsync(cart.Id, request.ProductId);
        if (existingItemResult.IsError)
            return existingItemResult.Errors;

        if (existingItemResult.Value != null)
        {
            // Update quantity
            var existingItem = existingItemResult.Value;
            existingItem.Quantity += request.Quantity;
            existingItem.LastUpdatedAt = DateTime.UtcNow;
            existingItem.LastUpdatedBy = _user.Id;
            return await _cartRepository.UpdateCartItemAsync(existingItem);
        }
        else
        {
            // Add new item
            var newItem = new CartItem
            {
                CartId = cart.Id,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                UnitPrice = product.Price ?? 0,
                CreatedBy = _user.Id,        
                LastUpdatedBy = _user.Id     
            };
            return await _cartRepository.AddCartItemAsync(newItem);
        }
    }

    public async Task<ErrorOr<Success>> UpdateCartItemAsync(UpdateCartItemRequest request)
    {
        if (request.Quantity <= 0)
            return Error.Validation(description: "Số lượng phải lớn hơn 0".ToUserError());

        var cartResult = await GetOrCreateCartAsync();
        if (cartResult.IsError)
            return cartResult.Errors;

        var itemsResult = await _cartRepository.GetCartItemsAsync(cartResult.Value.Id);
        if (itemsResult.IsError)
            return itemsResult.Errors;

        var item = itemsResult.Value.FirstOrDefault(i => i.Id == request.CartItemId);
        if (item == null)
            return Error.NotFound(description: "Không tìm thấy sản phẩm trong giỏ hàng".ToUserError());

        item.Quantity = request.Quantity;
        item.LastUpdatedAt = DateTime.UtcNow;
        item.LastUpdatedBy = _user.Id;
        return await _cartRepository.UpdateCartItemAsync(item);
    }

    public async Task<ErrorOr<Success>> RemoveFromCartAsync(RemoveFromCartRequest request)
    {
        return await _cartRepository.DeleteCartItemAsync(request.CartItemId, _user.Id);
    }

    public async Task<ErrorOr<Success>> ClearCartAsync()
    {
        var cartResult = await GetOrCreateCartAsync();
        if (cartResult.IsError)
            return cartResult.Errors;

        return await _cartRepository.ClearCartAsync(cartResult.Value.Id, _user.Id);
    }

    private async Task<ErrorOr<Cart>> GetOrCreateCartAsync()
    {
        Cart? cart = null;

        // Try get by UserId if logged in
        if (!string.IsNullOrEmpty(_user.Id))
        {
            var cartResult = await _cartRepository.GetByUserIdAsync(Guid.Parse(_user.Id));
            if (cartResult.IsError)
                return cartResult.Errors;
            cart = cartResult.Value;
        }
        else
        {
            // Try get by SessionId for guest users
            var sessionId = GetOrCreateSessionId();
            var cartResult = await _cartRepository.GetBySessionIdAsync(sessionId);
            if (cartResult.IsError)
                return cartResult.Errors;
            cart = cartResult.Value;
        }

        // Create new cart if not exists
        if (cart == null)
        {
            cart = new Cart
            {
                UserId = string.IsNullOrEmpty(_user.Id) ? null : Guid.Parse(_user.Id),
                SessionId = string.IsNullOrEmpty(_user.Id) ? GetOrCreateSessionId() : null,
                CreatedBy = _user.Id,        
                LastUpdatedBy = _user.Id     
            };

            var createResult = await _cartRepository.CreateAsync(cart);
            if (createResult.IsError)
                return createResult.Errors;
        }

        return cart;
    }

    private string GetOrCreateSessionId()
    {
        const string sessionKey = "CartSessionId";
        var session = _httpContextAccessor.HttpContext?.Session;

        if (session == null)
            return Guid.NewGuid().ToString();

        byte[]? sessionBytes = null;
        session.TryGetValue(sessionKey, out sessionBytes);

        string? sessionId = sessionBytes != null
            ? System.Text.Encoding.UTF8.GetString(sessionBytes)
            : null;

        if (string.IsNullOrEmpty(sessionId))
        {
            sessionId = Guid.NewGuid().ToString();
            session.Set(sessionKey, System.Text.Encoding.UTF8.GetBytes(sessionId));
        }

        return sessionId;
    }
}


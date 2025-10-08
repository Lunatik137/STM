using ErrorOr;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Common.Repositories;
    public interface ICartRepository
    {
    Task<ErrorOr<Cart?>> GetByUserIdAsync(Guid userId);
    Task<ErrorOr<Cart?>> GetBySessionIdAsync(string sessionId);
    Task<ErrorOr<Success>> CreateAsync(Cart cart);
    Task<ErrorOr<Success>> UpdateAsync(Cart cart);
    Task<ErrorOr<Success>> DeleteAsync(Guid cartId);

    // Cart Items
    Task<ErrorOr<List<CartItemRespone>>> GetCartItemsAsync(Guid cartId);
    Task<ErrorOr<CartItemRespone?>> GetCartItemAsync(Guid cartId, Guid productId);
    Task<ErrorOr<Success>> AddCartItemAsync(CartItem item);
    Task<ErrorOr<Success>> UpdateCartItemAsync(CartItemRespone item);
    Task<ErrorOr<Success>> DeleteCartItemAsync(Guid cartItemId, string? deletedBy);
    Task<ErrorOr<Success>> ClearCartAsync(Guid cartId, string? deletedBy);
    }


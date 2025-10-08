using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Cart;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Infrastructure.Repositories;
public class CartRepository(DBMA dbm) : BaseRepository(dbm), ICartRepository
{
    public Task<ErrorOr<Cart?>> GetByUserIdAsync(Guid userId)
    {
        return DBMA.GetOneAsync<Cart>("usp_Cart_GetByUserId", new { _UserId = userId.ToString() });
    }

    public Task<ErrorOr<Cart?>> GetBySessionIdAsync(string sessionId)
    {
        return DBMA.GetOneAsync<Cart>("usp_Cart_GetBySessionId", new { _SessionId = sessionId });
    }

    public Task<ErrorOr<Success>> CreateAsync(Cart cart)
    {
        return DBMA.ExecStoreAsync("usp_Cart_Create", new
        {
            _Id = cart.Id.ToString(),
            _UserId = cart.UserId?.ToString(),
            _SessionId = cart.SessionId,
            _CreatedAt = cart.CreatedAt
        });
    }

    public Task<ErrorOr<Success>> UpdateAsync(Cart cart)
    {
        return DBMA.ExecStoreAsync("usp_Cart_Update", new
        {
            _Id = cart.Id.ToString(),
            _LastUpdatedAt = cart.LastUpdatedAt,
            _LastUpdatedBy = cart.LastUpdatedBy
        });
    }

    public Task<ErrorOr<Success>> DeleteAsync(Guid cartId)
    {
        return DBMA.ExecStoreAsync("usp_Cart_Delete", new { _Id = cartId.ToString() });
    }

    public Task<ErrorOr<List<CartItemRespone>>> GetCartItemsAsync(Guid cartId)
    {
        return DBMA.GetListAsync<CartItemRespone>("usp_CartItem_GetByCartId", new { _CartId = cartId.ToString() });
    }

    public Task<ErrorOr<CartItemRespone?>> GetCartItemAsync(Guid cartId, Guid productId)
    {
        return DBMA.GetOneAsync<CartItemRespone>("usp_CartItem_GetByCartAndProduct", new
        {
            _CartId = cartId.ToString(),
            _ProductId = productId.ToString()
        });
    }

    public Task<ErrorOr<Success>> AddCartItemAsync(CartItem item)
    {
        return DBMA.ExecStoreAsync("usp_CartItem_Add", new
        {
            _Id = item.Id.ToString(),
            _CartId = item.CartId.ToString(),
            _ProductId = item.ProductId.ToString(),
            _Quantity = item.Quantity,
            _UnitPrice = item.UnitPrice,
            _CreatedAt = item.CreatedAt,
            _CreatedBy = item.CreatedBy
        });
    }

    public Task<ErrorOr<Success>> UpdateCartItemAsync(CartItemRespone item)
    {
        return DBMA.ExecStoreAsync("usp_CartItem_Update", new
        {
            _Id = item.Id.ToString(),
            _Quantity = item.Quantity,
            _LastUpdatedAt = item.LastUpdatedAt,
            _LastUpdatedBy = item.LastUpdatedBy
        });
    }

    public Task<ErrorOr<Success>> DeleteCartItemAsync(Guid cartItemId, string? deletedBy)
    {
        return DBMA.ExecStoreAsync("usp_CartItem_Delete", new { _Id = cartItemId.ToString(), _DeletedBy =deletedBy});
    }

    public Task<ErrorOr<Success>> ClearCartAsync(Guid cartId, string? clearedBy)
    {
        return DBMA.ExecStoreAsync("usp_CartItem_ClearByCartId", new { _CartId = cartId.ToString(), _ClearedBy = clearedBy });
    }

}


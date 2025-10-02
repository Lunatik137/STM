using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Cart
{
    public record AddToCartRequest(
     Guid ProductId,
     int Quantity = 1
     );

    public record GetCartRequest();

    public record CartVm(
    Guid Id,
    int TotalItems,
    decimal TotalAmount,
    List<CartItemVm> Items
);

    public record CartItemVm(
        Guid Id,
        Guid ProductId,
        string ProductName,
        string? ProductImage,
        decimal UnitPrice,
        int Quantity,
        decimal TotalPrice
    );
}

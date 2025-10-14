using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Order
{
    public record CreateOrderRequest(
    Guid ShopId,

    Guid CustomerId,
    string? BuyerNote,

    Guid AddressId,

    // Payment
    int PaymentMethodId,

    // Shipping
    string? ShippingCarrier,
    string? ShippingServiceName,
    decimal ShippingFee,

    // Items
    List<CreateOrderItemRequest> Items,

    // Discounts
    decimal VoucherDiscount = 0,
    decimal PlatformVoucherDiscount = 0
);

    public record CreateOrderItemRequest(
    Guid ProductId,
    int Quantity,
    decimal UnitPrice,
    decimal DiscountAmount = 0
);

   

}

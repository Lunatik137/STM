using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Order
{
    public record CreateOrderRequest(
    Guid ShopId,
    Guid? CustomerId,

    // Buyer info
    string BuyerName,
    string BuyerPhone,
    string? BuyerEmail,
    string? BuyerNote,

    // Shipping info
    string ShippingName,
    string ShippingPhone,
    string ShippingAddress,
    string? ShippingWard,
    string? ShippingDistrict,
    string? ShippingProvince,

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


    public record OrderVm(
    Guid Id,
    string OrderCode,
    string BuyerName,
    string BuyerPhone,
    int OrderStatusId,
    string OrderStatusName,
    int PaymentMethodId,
    string PaymentMethodName,
    string PaymentStatus,
    decimal TotalAmount,
    DateTime OrderCreatedAt,
    int ItemCount
);

    public record OrderDetailVm(
        Guid Id,
        string OrderCode,
        Guid ShopId,

        // Customer
        Guid? CustomerId,
        string BuyerName,
        string BuyerPhone,
        string? BuyerEmail,
        string? BuyerNote,

        // Shipping
        string ShippingName,
        string ShippingPhone,
        string ShippingAddress,
        string? ShippingWard,
        string? ShippingDistrict,
        string? ShippingProvince,

        // Status
        int OrderStatusId,
        string OrderStatusName,    
        int PaymentMethodId,
        string PaymentMethodName,
        string PaymentStatus,

        // Shipping info
        string? ShippingCarrier,
        string? TrackingNumber,
        decimal ShippingFee,

        // Pricing
        decimal MerchandiseSubtotal,
        decimal ShippingSubtotal,
        decimal VoucherDiscount,
        decimal TotalAmount,

        // Dates
        DateTime OrderCreatedAt,
        DateTime? PaidAt,
        DateTime? ShippedAt,
        DateTime? DeliveredAt,

        // Items
        List<OrderItemVm> Items
    );

    public record OrderItemVm(
        Guid Id,
        Guid ProductId,
        string ProductName,
        decimal UnitPrice,
        int Quantity,
        decimal TotalPrice,
        decimal DiscountAmount
    );

}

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
    public record OrderDetailVm(
    Guid Id,
    string OrderCode,
    Guid ShopId,

    // Customer
    Guid? CustomerId,
    string? BuyerNote,

    // Shipping
    Guid? GuidAddressId,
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
    List<OrderItemCustomerVm> Items
);
    public record class OrderCustomerVm
    {
        public Guid Id { get; init; }
        public Guid ShopId { get; init; }
        public string ShopName { get; init; } = string.Empty;
        public string OrderStatusName { get; init; } = string.Empty;
        public string? ShippingStatus { get; init; }
        public decimal TotalAmount { get; init; }
        public int ItemCount { get; init; }
        public int UnitCount { get; init; }
        public List<OrderItemCustomerVm> Items { get; init; } = new();
    }



    public record class OrderSellerVm
    {
        public Guid Id { get; init; }
        public Guid CustomerId { get; init; }
        public string UserNameCustomer { get; init; } = string.Empty;
        public string OrderCode { get; init; } = string.Empty;
        public string ShippingStatus { get; init; } = string.Empty;
        public string DeliveryAddress { get; init; } = string.Empty;
        public string PaymentStatus { get; init; } = string.Empty;
        public int ItemCount { get; init; }
        public int UnitCount { get; init; }
        public decimal TotalAmount { get; init; }
        public string ShippingServiceName { get; init; } = string.Empty;
        public string CarrierName { get; init; } = string.Empty;
        public string TrackingNumber { get; init; } = string.Empty;
        public DateTime CreatedAt { get; init; }
        public List<OrderItemCustomerVm> Items { get; init; } = new();
    }



    public record OrderItemCustomerVm(
        Guid Id,
        Guid ProductId,
        string ProductName,
        string ProductImageUrl,
        decimal UnitPrice,
        int Quantity,
        decimal TotalPrice,
        decimal DiscountAmount,
        decimal FinalPrice
    );

}

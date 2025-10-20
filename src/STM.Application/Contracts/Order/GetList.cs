using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Order
{
    public record GetAllOrderRequest(
     int PageNumber = 1,
     int PageSize = 10,
     string? SearchText = null,
     Guid? CustomerId = null,
     Guid? ShopId = null,
     int? OrderStatusId = null,
     Guid? CarrierId = null,
     Guid? ServiceId = null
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

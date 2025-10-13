using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Order : AuditableEntity<Guid>
{
    public Order()
    {
        Id = Guid.CreateVersion7();
        OrderItems = new List<OrderItem>();
    }

    public string OrderCode { get; set; } = null!;

    // Liên Kết
    public Guid ShopId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid DeliveryAddressId { get; set; }
    public Guid PickupWarehouseId { get; set; }

    // Status
    public int OrderStatusId { get; set; }
    public int PaymentMethodId { get; set; }
    public string PaymentStatus { get; set; } = "UNPAID";
    [NotMapped]
    public PaymentStatusCode PaymentStatusEnum => PaymentStatus switch
    {
        "UNPAID" => PaymentStatusCode.Unpaid,
        "PAID" => PaymentStatusCode.Paid,
        "REFUNDED" => PaymentStatusCode.Refunded,
        _ => PaymentStatusCode.Unpaid
    };

    // Ghi chú
    public string? BuyerNote { get; set; }
    public string? SellerNote { get; set; }

    // Tiền hàng
    public decimal MerchandiseSubtotal { get; set; }
    public decimal VoucherDiscount { get; set; }
    public decimal PlatformVoucherDiscount { get; set; }

    // Phí vận chuyển
    public decimal? ShippingFee { get; set; }
    public decimal ShippingFeeDiscount { get; set; }
    public decimal ShippingFeeByBuyer { get; set; }

    // Phí khác
    public decimal InsuranceFee { get; set; }

    //Tổng kết
    public decimal TotalAmount { get; set; }
    public decimal? SellerRevenue { get; set; }
    public decimal? PlatformFee { get; set; }
    public decimal? TransactionFee { get; set; }

    // Important dates
    public DateTime OrderCreatedAt { get; set; }
    public DateTime? PaymentDeadline { get; set; }
    public DateTime? ShipByDate { get; set; }
    public DateTime? DeliveryDeadline { get; set; }
    // Actual dates
    public DateTime? PaidAt { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    // Notes
    public string? CancelReason { get; set; }
    public string? ReturnReason { get; set; }

    // Navigation
    [NotMapped]
    public List<OrderItem> OrderItems { get; set; }

    [NotMapped]
    public string ShopName { get; set; }
    [NotMapped]
    public string UserNameCustomer { get; set; }
    [NotMapped]
    public string DeliveryAddress { get; set; }


    [NotMapped]
    public string? OrderStatusName { get; set; }

    [NotMapped]
    public string? PaymentMethodName { get; set; }

    [NotMapped]
    public string? ShippingStatus { get; set; }
    [NotMapped]
    public string? CarrierName { get; set; }
    [NotMapped]
    public string? ShippingServiceName { get; set; }
    [NotMapped]
    public string? TrackingNumber { get; set; }

    [NotMapped]
    public int UnitCount { get; set; }

}

public class OrderItem : Entity<Guid>
{
    public OrderItem()
    {
        Id = Guid.CreateVersion7();
    }
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public string ProductName { get; set; } = null!;

    [NotMapped]
    public string ProductImageUrl { get; set; } = null!;
    [NotMapped]
    public decimal FinalPrice => TotalPrice - DiscountAmount;

}

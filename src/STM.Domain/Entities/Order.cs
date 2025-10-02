using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public  class Order :AuditableEntity<Guid>
{
    public Order()
    {
        Id = Guid.CreateVersion7();
        OrderItems = new List<OrderItem>();
    }

    public string OrderCode { get; set; } = null!;
    public Guid ShopId { get; set; }
    // Customer info
    public Guid? CustomerId { get; set; }
    public string BuyerName { get; set; } = null!;
    public string BuyerPhone { get; set; } = null!;
    public string? BuyerEmail { get; set; }
    public string? BuyerNote { get; set; }
    // Shipping address
    public string ShippingName { get; set; } = null!;
    public string ShippingPhone { get; set; } = null!;
    public string ShippingAddress { get; set; } = null!;
    public string? ShippingWard { get; set; }
    public string? ShippingDistrict { get; set; }
    public string? ShippingProvince { get; set; }
    public string ShippingCountry { get; set; } = "Vietnam";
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

    // Shipping info
    public string? ShippingCarrier { get; set; }
    public string? ShippingServiceName { get; set; }
    public string? TrackingNumber { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal ShippingFeeDiscount { get; set; }
    public decimal ShippingFeeByBuyer { get; set; }
    // Price calculation
    public decimal MerchandiseSubtotal { get; set; }
    public decimal ShippingSubtotal { get; set; }
    public decimal VoucherDiscount { get; set; }
    public decimal PlatformVoucherDiscount { get; set; }
    public decimal CreditCardPromotion { get; set; }
    public decimal TotalAmount { get; set; }
    // Seller revenue
    public decimal? SellerRevenue { get; set; }
    public decimal PlatformFee { get; set; }
    public decimal TransactionFee { get; set; }
    // Important dates
    public DateTime OrderCreatedAt { get; set; }
    public DateTime? PaymentDeadline { get; set; }
    public DateTime? ShipByDate { get; set; }
    public DateTime? DeliveryDeadline { get; set; }
    public DateTime? AutoCompleteDate { get; set; }
    // Actual dates
    public DateTime? PaidAt { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    // Notes
    public string? SellerNote { get; set; }
    public string? CancelReason { get; set; }
    public string? ReturnReason { get; set; }
    // Navigation
    public List<OrderItem> OrderItems { get; set; }

    [NotMapped]
    public string? OrderStatusName { get; set; }

    [NotMapped]
    public string? PaymentMethodName { get; set; }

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
}


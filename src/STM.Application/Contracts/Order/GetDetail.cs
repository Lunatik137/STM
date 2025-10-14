using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Order
{
    public record GetOrderDetailRequest(Guid Id);

    public record OrderDetailVm
    {
        public Guid OrderId { get; set; }
        public string OrderCode { get; set; } = null!;

        public Guid ShopId { get; set; }
        public string ShopName { get; set; }
        public Guid CustomerId { get; set; }
        public string UserNameCustomer { get; set; }

        public string DeliveryCustomerName { get; set; }
        public string DeliveryPhone { get; set; }
        public string DeliveryAddress { get; set; }

        // Status
        public string? OrderStatusCode { get; set; }
        public string? PaymentMethodCode { get; set; }
        public string PaymentStatus { get; set; } = "UNPAID";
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

        // Thuế
        public decimal TaxAmount { get; set; }
        //Tổng kết
        public decimal TotalAmount { get; set; }

        public decimal? SellerRevenue { get; set; }
        public decimal? PlatformFee { get; set; }
        public decimal? TransactionFee { get; set; }

        // TT shipper
        public string? ShipperName { get; set; } = "Shipper";
        public string? ShipperPhone { get; set; } = "0123456789";
        // Important dates
        public DateTime LastUpdatedAt { get; set; }     
        // Navigation
        public List<OrderItem> OrderItems { get; set; }

        public string? ShippingStatus { get; set; }
        public string? CarrierName { get; set; }
        public string? ShippingServiceName { get; set; }
        public string? TrackingNumber { get; set; }
    }

    public record BuyerOrderDetailVm
    {

        public string OrderCode { get; set; } = null!;

        public Guid ShopId { get; set; }
        public string ShopName { get; set; }

        public string DeliveryCustomerName { get; set; }
        public string DeliveryPhone { get; set; }
        public string DeliveryAddress { get; set; }

        // Status
        public string? OrderStatusCode { get; set; }
        public string? PaymentMethodCode { get; set; }
        public string PaymentStatus { get; set; } = "UNPAID";
        public PaymentStatusCode PaymentStatusEnum => PaymentStatus switch
        {
            "UNPAID" => PaymentStatusCode.Unpaid,
            "PAID" => PaymentStatusCode.Paid,
            "REFUNDED" => PaymentStatusCode.Refunded,
            _ => PaymentStatusCode.Unpaid
        };

        // Ghi chú
        public string? BuyerNote { get; set; }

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

        // Important dates
        public DateTime LastUpdatedAt { get; set; }     
        // Navigation
        public List<OrderItem> OrderItems { get; set; }

        public string? ShippingStatus { get; set; }
        public string? CarrierName { get; set; }
        public string? ShippingServiceName { get; set; }
        public string? TrackingNumber { get; set; }
    }


    public record SellerOrderDetailVm
    {
        public Guid OrderId { get; set; }
        public string OrderCode { get; set; } = null!;

        public Guid CustomerId { get; set; }
        public string UserNameCustomer { get; set; }

        public string DeliveryCustomerName { get; set; }
        public string DeliveryPhone { get; set; }
        public string DeliveryAddress { get; set; }

        // Status
        public string? OrderStatusCode { get; set; }
        public string? PaymentMethodCode { get; set; }
        public string PaymentStatus { get; set; } = "UNPAID";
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

        // Thuế
        public decimal TaxAmount { get; set; }
        //Tổng kết
        public decimal TotalAmount { get; set; }

        public decimal? SellerRevenue { get; set; }
        public decimal? PlatformFee { get; set; }
        public decimal? TransactionFee { get; set; }

        // TT shipper
        public string? ShipperName { get; set; } = "Shipper";
        public string? ShipperPhone { get; set; } = "0123456789";
        // Important dates
        public DateTime LastUpdatedAt { get; set; }
        // Navigation
        public List<OrderItem> OrderItems { get; set; }
        public string? ShippingStatus { get; set; }
        public string? CarrierName { get; set; }
        public string? ShippingServiceName { get; set; }
        public string? TrackingNumber { get; set; }
    }


}

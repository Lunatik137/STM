using STM.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Order
{

    public record CreateOrderRequest(
             // Liên Kết
    Guid ShopId,
    Guid DeliveryAddressId,
    //Guid CarrierId,
    // Status
    int PaymentMethodId,
    // Ghi chú
    string? BuyerNote = null,
    // Navigation
    List<CreateOrderItemRequest> OrderItems = null,
    // Add voucher_claim tables
    List<Guid>? VoucherId = null

    // Add payment_transaction tables

    );
   
    public record CreateOrderItemRequest(
    Guid ProductId,
    int Quantity
);

    public record OrderFinancialInfo
    {
        public decimal MerchandiseSubtotal { get; set; }
        public decimal VoucherDiscount { get; set; }
        public decimal PlatformVoucherDiscount { get; set; }
        public decimal? ShippingFee { get; set; } = 0;
        public decimal ShippingFeeDiscount { get; set; } = 0;
        public decimal ShippingFeeByBuyer { get; set; } = 0;
        public decimal InsuranceFee { get; set; } = 0;
        public decimal PlatformFee { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TransactionFee { get; set; } = 0;
        public decimal SellerRevenue { get; set; } = 0;
        public decimal CodAmount { get; set; } = 0;
        public decimal CodReleased { get; set; } = 0;
    }



}

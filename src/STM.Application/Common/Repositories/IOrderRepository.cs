using ErrorOr;
using STM.Application.Contracts.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Common.Repositories;
public interface IOrderRepository
{
    //Task<ErrorOr<List<Order>>> GetAllOrderAsync(
    //    int pageNumber,
    //    int pageSize,
    //    string? searchText = null,
    //    Guid? customerId = null,
    //    Guid? shopId = null,
    //    int? orderStatusId = null,
    //    Guid? carrierId = null,
    //    Guid? serviceId = null
    //);

    Task<ErrorOr<(List<Order>,List<OrderItem>)>> GetAllOrderWithItemsAsync(
    int pageNumber,
    int pageSize,
    string? searchText = null,
    Guid? customerId = null,
    Guid? shopId = null,
    int? orderStatusId = null,
    Guid? carrierId = null,
    Guid? serviceId = null);

    Task<ErrorOr<int>> CountAllOrderAsync(
        string? searchText = null,
        Guid? customerId = null,
        Guid? shopId = null,
        int? orderStatusId = null,
        Guid? carrierId = null,
        Guid? serviceId = null
    );

    Task<ErrorOr<(List<OrderDetailVm>, List<OrderItem>)>> GetByIdWithItemsAsync(Guid id);
    //Task<ErrorOr<OrderDetailVm?>> GetByIdAsync(Guid id);
    //Task<ErrorOr<Order?>> GetByOrderCodeAsync(string orderCode);
    //Task<ErrorOr<Success>> CreateAsync(Order order);
    //Task<ErrorOr<Success>> UpdateAsync(Order order);
    //Task<ErrorOr<Success>> UpdateStatusAsync(Guid orderId, int newStatusId);
    //Task<ErrorOr<Success>> UpdatePaymentStatusAsync(Guid orderId, string newStatus);
    //Task<ErrorOr<Success>> CancelAsync(Guid orderId, string cancelReason);
    public Task<ErrorOr<OrderCoreInfo?>> GetCoreInfoAsync(Guid orderId);
    //// Order items
    //Task<ErrorOr<List<OrderItem>>> GetOrderItemsAsync(Guid orderId);
    //Task<ErrorOr<Success>> AddOrderItemsAsync(List<OrderItem> items);
}
public sealed class OrderCoreInfo
{
    public string ShopId { get; set; } = default!;
    public string CustomerId { get; set; } = default!;
    public decimal MerchandiseSubtotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal TotalAmount { get; set; }
}

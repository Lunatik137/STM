using ErrorOr;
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

    Task<ErrorOr<(List<Order> Orders, List<OrderItem> Items)>> GetAllOrderWithItemsAsync(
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

    //Task<ErrorOr<Order?>> GetByIdAsync(Guid id);
    //Task<ErrorOr<Order?>> GetByOrderCodeAsync(string orderCode);
    //Task<ErrorOr<Success>> CreateAsync(Order order);
    //Task<ErrorOr<Success>> UpdateAsync(Order order);
    //Task<ErrorOr<Success>> UpdateStatusAsync(Guid orderId, int newStatusId);
    //Task<ErrorOr<Success>> UpdatePaymentStatusAsync(Guid orderId, string newStatus);
    //Task<ErrorOr<Success>> CancelAsync(Guid orderId, string cancelReason);

    //// Order items
    //Task<ErrorOr<List<OrderItem>>> GetOrderItemsAsync(Guid orderId);
    //Task<ErrorOr<Success>> AddOrderItemsAsync(List<OrderItem> items);
}

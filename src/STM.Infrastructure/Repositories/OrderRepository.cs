using BSS;
using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Extensions;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Order;
using STM.Infrastructure.Repositories.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class OrderRepository(DBMA dbm) : BaseRepository(dbm), IOrderRepository
{
    //public Task<ErrorOr<List<Order>>> GetAllOrderAsync(
    //    int pageNumber,
    //    int pageSize,
    //    string? searchText = null,
    //    Guid? customerId = null,
    //    Guid? shopId = null,
    //    int? orderStatusId = null,
    //    Guid? carrierId = null,
    //    Guid? serviceId = null)
    //{
    //    return DBMA.GetListAsync<Order>("usp_Order_GetAll", new
    //    {
    //        _PageNumber = pageNumber,
    //        _PageSize = pageSize,
    //        _SearchText = searchText,
    //        _CustomerId  = customerId?.ToString(),
    //        _ShopId = shopId?.ToString(),
    //        _OrderStatusId = orderStatusId,
    //        _CarrierId = carrierId,
    //        _ServiceId = serviceId,
    //    });
    //}

    public Task<ErrorOr<OrderCoreInfo?>> GetCoreInfoAsync(Guid orderId)
        => DBMA.GetOneAsync<OrderCoreInfo>("usp_Order_GetCoreInfo", new { Id = orderId });
    public Task<ErrorOr<List<Order>>> GetAllAsync(
        int pageNumber,
        int pageSize,
        string? searchText = null,
        Guid? customerId = null,
        Guid? shopId = null,
        int? orderStatusId = null,
        string? paymentStatus = null,
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        return DBMA.GetListAsync<Order>("usp_Order_GetAll", new
        {
            _PageNumber = pageNumber,
            _PageSize = pageSize,
            _SearchText = searchText,
            _CustomerId  = customerId?.ToString(),
            _ShopId = shopId?.ToString(),
            _OrderStatusId = orderStatusId,
            _PaymentStatus = paymentStatus,
            _FromDate = fromDate,
            _ToDate = toDate
        });
    }

    public Task<ErrorOr<int>> CountAllOrderAsync(
        string? searchText = null,
        Guid? customerId = null,
        Guid? shopId = null,
        int? orderStatusId = null,
        Guid? carrierId = null,
        Guid? serviceId = null)
    {
        return DBMA.ExecStoreScalarAsync<int>("usp_Order_CountAll", new
        {
            _SearchText = searchText,
            _CustomerId = customerId?.ToString(),
            _ShopId = shopId?.ToString(),
            _OrderStatusId = orderStatusId,
            _CarrierId = carrierId,
            _ServiceId = serviceId,
        });
    }


    public async Task<ErrorOr<(List<Order>, List<OrderItem>)>> GetAllOrderWithItemsAsync(
    int pageNumber,
    int pageSize,
    string? searchText = null,
    Guid? customerId = null,
    Guid? shopId = null,
    int? orderStatusId = null,
    Guid? carrierId = null,
    Guid? serviceId = null)
    {
        var result = await DBMAExtensions.GetMultiResultAsync<Order, OrderItem>(
            "usp_Order_GetAll_WithItems",
            new
            {
                _PageNumber = pageNumber,
                _PageSize = pageSize,
                _SearchText = searchText,
                _CustomerId = customerId?.ToString(),
                _ShopId = shopId?.ToString(),
                _OrderStatusId = orderStatusId,
                _CarrierId = carrierId,
                _ServiceId = serviceId
            });

        if (result.IsError) return result.Errors;

        var (orders, items) = result.Value;

        // Gán OrderItems cho từng Order
        foreach (var order in orders)
        {
            order.OrderItems = items
                .Where(i => i.OrderId == order.Id)
                .ToList();
        }

        return (orders, items);
    }

    public async Task<ErrorOr<(List<OrderDetailVm>, List<OrderItem>)>> GetByIdWithItemsAsync(Guid id)
    {
        return await DBMAExtensions.GetMultiResultAsync<OrderDetailVm, OrderItem>("usp_Order_GetById_WithItems", new { _Id = id.ToString() });
    }

    //public Task<ErrorOr<OrderRespone?>> GetByOrderCodeAsync(string orderCode)
    //{
    //    return DBMA.GetOneAsync<OrderRespone>("usp_Order_GetByOrderCode", new { OrderCode = orderCode });
    //}
    public async Task<ErrorOr<Success>> CreateAsync(object order)
    {
        // Chuẩn bị dữ liệu JSON
        var orderJson = System.Text.Json.JsonSerializer.Serialize(order, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
            WriteIndented = false
        });

        // Gọi stored procedure tổng
        return await DBMA.ExecStoreAsync("usp_Order_CreateFull", new
        {
            _OrderJson = orderJson
        });
    }

    //public Task<ErrorOr<Success>> CreateAsync(object order)
    //{
    //    return DBMA.ExecStoreAsync("usp_Order_CreateFull", new
    //    {
    //        _Id = order.Id.ToString(),
    //        _OrderCode = order.OrderCode,
    //        _ShopId = order.ShopId.ToString(),
    //        _CustomerId = order.CustomerId.ToString(),
    //        _BuyerNote = order.BuyerNote,
    //        _AddressId = order.AddressId.ToString(),
    //        _OrderStatusId = order.OrderStatusId,
    //        _PaymentMethodId = order.PaymentMethodId,
    //        _PaymentStatus = order.PaymentStatus,
    //        _ShippingCarrier = order.ShippingCarrier,
    //        _ShippingServiceName = order.ShippingServiceName,
    //        _ShippingFee = order.ShippingFee,
    //        _MerchandiseSubtotal = order.MerchandiseSubtotal,
    //        _ShippingSubtotal = order.ShippingSubtotal,
    //        _VoucherDiscount = order.VoucherDiscount,
    //        _PlatformVoucherDiscount = order.PlatformVoucherDiscount,
    //        _TotalAmount = order.TotalAmount,
    //        _OrderCreatedAt = order.OrderCreatedAt,
    //        _CreatedBy = order.CreatedBy
    //    });
    //}

    //public Task<ErrorOr<Success>> UpdateStatusAsync(Guid orderId, int newStatusId)
    //{
    //    return DBMA.ExecStoreAsync("usp_Order_UpdateStatus", new
    //    {
    //        _OrderId = orderId.ToString(),
    //        _NewStatus = newStatusId
    //    });
    //}

    //public Task<ErrorOr<Success>> UpdatePaymentStatusAsync(Guid orderId, string newStatus)
    //{
    //    return DBMA.ExecStoreAsync("usp_Order_UpdatePaymentStatus", new
    //    {
    //        _OrderId = orderId.ToString(),
    //        _NewStatus = newStatus
    //    });
    //}

    //public Task<ErrorOr<Success>> CancelAsync(Guid orderId, string cancelReason)
    //{
    //    return DBMA.ExecStoreAsync("usp_Order_Cancel", new
    //    {
    //        _OrderId = orderId.ToString(),
    //        _CancelReason = cancelReason
    //    });
    //}

    //public Task<ErrorOr<List<OrderItem>>> GetOrderItemsAsync(Guid orderId)
    //{
    //    return DBMA.GetListAsync<OrderItem>("usp_OrderItem_GetByOrderId", new { _OrderId = orderId.ToString() });
    //}

    //public Task<ErrorOr<Success>> AddOrderItemsAsync(List<OrderItem> items)
    //{
    //    return DBMA.ExecStoreAsync("usp_OrderItem_BulkInsert", new
    //    {
    //        _Items = System.Text.Json.JsonSerializer.Serialize(items.Select(i => new
    //        {
    //            Id = i.Id.ToString(),
    //            OrderId = i.OrderId.ToString(),
    //            ProductId = i.ProductId.ToString(),
    //            UnitPrice = i.UnitPrice,
    //            Quantity = i.Quantity,
    //            TotalPrice = i.TotalPrice,
    //            DiscountAmount = i.DiscountAmount
    //        }))
    //    });
    //}

    //public Task<ErrorOr<Success>> UpdateAsync(Order order)
    //{
    //    return DBMA.ExecStoreAsync("usp_Order_Update", new
    //    {
    //        _Id = order.Id.ToString(),
    //        _OrderStatusId = order.OrderStatusId,
    //        _PaymentStatus = order.PaymentStatus,
    //        _ShippingCarrier = order.ShippingCarrier,
    //        _ShippingServiceName = order.ShippingServiceName,
    //        _TrackingNumber = order.TrackingNumber,
    //        _ShippedAt = order.ShippedAt,
    //        _DeliveredAt = order.DeliveredAt,
    //        _CancelledAt = order.CancelledAt,
    //        _CancelReason = order.CancelReason,
    //        _SellerNote = order.SellerNote,
    //        _LastUpdatedBy = order.LastUpdatedBy
    //    });
    //}
}


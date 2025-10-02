using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Common.Extensions;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Order;
using STM.Domain.Constant;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Services;
public interface IOrderService
{
    Task<ErrorOr<PaginatedListWithPermissions<OrderVm>>> GetAllAsync(GetAllOrderRequest request);
    Task<ErrorOr<(OrderDetailVm, Dictionary<string, bool> ButtonShow)>> GetDetailAsync(GetOrderDetailRequest request);
    Task<ErrorOr<Guid>> CreateAsync(CreateOrderRequest request);
    Task<ErrorOr<Success>> UpdateStatusAsync(UpdateOrderStatusRequest request);
    Task<ErrorOr<Success>> UpdatePaymentStatusAsync(UpdatePaymentStatusRequest request);
    Task<ErrorOr<Success>> UpdateShippingInfoAsync(UpdateShippingInfoRequest request);
    Task<ErrorOr<Success>> CancelAsync(CancelOrderRequest request);
}
public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IRoleService _roleService;
    private readonly IUser _user;

    public OrderService(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IRoleService roleService,
        IUser user)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _roleService = roleService;
        _user = user;
    }

    public async Task<ErrorOr<PaginatedListWithPermissions<OrderVm>>> GetAllAsync(GetAllOrderRequest request)
    {
        var ordersResult = await _orderRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            request.SearchText,
            request.ShopId,
            request.OrderStatusId,
            request.PaymentStatus,
            request.FromDate,
            request.ToDate);

        if (ordersResult.IsError)
            return ordersResult.Errors;

        var countResult = await _orderRepository.CountAllAsync(
            request.SearchText,
            request.ShopId,
            request.OrderStatusId,
            request.PaymentStatus,
            request.FromDate,
            request.ToDate);

        if (countResult.IsError)
            return countResult.Errors;

        var buttonShow = GetButtonPermissions();

        var response = new PaginatedListWithPermissions<OrderVm>(
            countResult.Value,
            ordersResult.Value.Select(x => new OrderVm(
                x.Id,
                x.OrderCode,
                x.BuyerName,
                x.BuyerPhone,
                x.OrderStatusId,
                x.OrderStatusName ?? "Unknown",
                x.PaymentMethodId,
                x.PaymentMethodName ?? "Unknown",
                x.PaymentStatus,
                x.TotalAmount,
                x.OrderCreatedAt,
                x.OrderItems.Count)).ToList(),
            buttonShow
        );

        return response;
    }

    public async Task<ErrorOr<(OrderDetailVm, Dictionary<string, bool> ButtonShow)>> GetDetailAsync(GetOrderDetailRequest request)
    {
        var orderResult = await _orderRepository.GetByIdAsync(request.Id);
        if (orderResult.IsError)
            return orderResult.Errors;

        if (orderResult.Value is null)
            return Error.NotFound(description: "Không tìm thấy đơn hàng".ToUserError());

        var order = orderResult.Value;

        // Get order items
        var itemsResult = await _orderRepository.GetOrderItemsAsync(order.Id);
        if (itemsResult.IsError)
            return itemsResult.Errors;

        var buttonShow = GetDetailButtonPermissions(order);

        var response = new OrderDetailVm(
            order.Id,
            order.OrderCode,
            order.ShopId,
            order.CustomerId,
            order.BuyerName,
            order.BuyerPhone,
            order.BuyerEmail,
            order.BuyerNote,
            order.ShippingName,
            order.ShippingPhone,
            order.ShippingAddress,
            order.ShippingWard,
            order.ShippingDistrict,
            order.ShippingProvince,
            order.OrderStatusId,
            order.OrderStatusName ?? "Unknown",
            order.PaymentMethodId,
            order.PaymentMethodName ?? "Unknown",
            order.PaymentStatus,
            order.ShippingCarrier,
            order.TrackingNumber,
            order.ShippingFee,
            order.MerchandiseSubtotal,
            order.ShippingSubtotal,
            order.VoucherDiscount,
            order.TotalAmount,
            order.OrderCreatedAt,
            order.PaidAt,
            order.ShippedAt,
            order.DeliveredAt,
            itemsResult.Value.Select(i => new OrderItemVm(
                i.Id,
                i.ProductId,
                string.Empty, // Need to fetch product name separately
                i.UnitPrice,
                i.Quantity,
                i.TotalPrice,
                i.DiscountAmount)).ToList()
        );

        return (response, buttonShow);
    }

    public async Task<ErrorOr<Guid>> CreateAsync(CreateOrderRequest request)
    {
        // Generate order code
        var orderCode = GenerateOrderCode();

        // Calculate totals
        var merchandiseSubtotal = request.Items.Sum(i => i.UnitPrice * i.Quantity - i.DiscountAmount);
        var totalDiscount = request.VoucherDiscount + request.PlatformVoucherDiscount;
        var totalAmount = merchandiseSubtotal + request.ShippingFee - totalDiscount;

        const int pendingPaymentStatusId = 1;

        var order = new Order
        {
            Id = Guid.CreateVersion7(),
            OrderCode = orderCode,
            ShopId = request.ShopId,
            CustomerId = request.CustomerId,
            BuyerName = request.BuyerName,
            BuyerPhone = request.BuyerPhone,
            BuyerEmail = request.BuyerEmail,
            BuyerNote = request.BuyerNote,
            ShippingName = request.ShippingName,
            ShippingPhone = request.ShippingPhone,
            ShippingAddress = request.ShippingAddress,
            ShippingWard = request.ShippingWard,
            ShippingDistrict = request.ShippingDistrict,
            ShippingProvince = request.ShippingProvince,
            PaymentMethodId = request.PaymentMethodId,
            PaymentStatus = "UNPAID",
            OrderStatusId = pendingPaymentStatusId,
            ShippingCarrier = request.ShippingCarrier,
            ShippingServiceName = request.ShippingServiceName,
            ShippingFee = request.ShippingFee,
            ShippingSubtotal = request.ShippingFee,
            MerchandiseSubtotal = merchandiseSubtotal,
            VoucherDiscount = request.VoucherDiscount,
            PlatformVoucherDiscount = request.PlatformVoucherDiscount,
            TotalAmount = totalAmount,
            OrderCreatedAt = DateTime.UtcNow,
            PaymentDeadline = DateTime.UtcNow.AddDays(1),
            CreatedBy = _user.Id
        };

        var createResult = await _orderRepository.CreateAsync(order);
        if (createResult.IsError)
            return createResult.Errors;

        // Create order items
        var orderItems = request.Items.Select(i => new OrderItem
        {
            Id = Guid.CreateVersion7(),
            OrderId = order.Id,
            ProductId = i.ProductId,
            UnitPrice = i.UnitPrice,
            Quantity = i.Quantity,
            TotalPrice = i.UnitPrice * i.Quantity - i.DiscountAmount,
            DiscountAmount = i.DiscountAmount
        }).ToList();

        var itemsResult = await _orderRepository.AddOrderItemsAsync(orderItems);
        if (itemsResult.IsError)
            return itemsResult.Errors;

        return order.Id;
    }

    public async Task<ErrorOr<Success>> UpdateStatusAsync(UpdateOrderStatusRequest request)
    {
        var orderResult = await _orderRepository.GetByIdAsync(request.OrderId);
        if (orderResult.IsError)
            return orderResult.Errors;

        if (orderResult.Value is null)
            return Error.NotFound(description: "Không tìm thấy đơn hàng".ToUserError());

        var order = orderResult.Value;

        // Validate status transition
        if (!IsValidStatusTransition(order.OrderStatusId, request.NewStatusId))
            return Error.Validation(description: "Không thể chuyển trạng thái đơn hàng".ToUserError());

        // Update timestamps based on new status
        switch (request.NewStatusId)
        {
            case 4: // SHIPPED
                order.ShippedAt = DateTime.UtcNow;
                break;
            case 5: // DELIVERED
                order.DeliveredAt = DateTime.UtcNow;
                break;
            case 6: // CANCELLED
                order.CancelledAt = DateTime.UtcNow;
                order.CancelReason = request.Note;
                break;
        }

        order.OrderStatusId = request.NewStatusId;
        order.LastUpdatedBy = _user.Id;

        return await _orderRepository.UpdateAsync(order);
    }

    public async Task<ErrorOr<Success>> UpdatePaymentStatusAsync(UpdatePaymentStatusRequest request)
    {
        var result = await _orderRepository.UpdatePaymentStatusAsync(request.OrderId, request.NewStatus);
        return result;
    }

    public async Task<ErrorOr<Success>> UpdateShippingInfoAsync(UpdateShippingInfoRequest request)
    {
        var orderResult = await _orderRepository.GetByIdAsync(request.OrderId);
        if (orderResult.IsError)
            return orderResult.Errors;

        if (orderResult.Value is null)
            return Error.NotFound(description: "Không tìm thấy đơn hàng".ToUserError());

        var order = orderResult.Value;
        order.TrackingNumber = request.TrackingNumber ?? order.TrackingNumber;
        order.ShippingCarrier = request.ShippingCarrier ?? order.ShippingCarrier;
        order.ShippingServiceName = request.ShippingServiceName ?? order.ShippingServiceName;
        order.LastUpdatedBy = _user.Id;

        return await _orderRepository.UpdateAsync(order);
    }

    public async Task<ErrorOr<Success>> CancelAsync(CancelOrderRequest request)
    {
        var orderResult = await _orderRepository.GetByIdAsync(request.OrderId);
        if (orderResult.IsError)
            return orderResult.Errors;

        if (orderResult.Value is null)
            return Error.NotFound(description: "Không tìm thấy đơn hàng".ToUserError());

        var order = orderResult.Value;

        // Only allow cancellation for certain statuses
        if (order.OrderStatusId == 5 || order.OrderStatusId == 6)
            return Error.Validation(description: "Không thể hủy đơn hàng này".ToUserError());

        return await _orderRepository.CancelAsync(request.OrderId, request.CancelReason);
    }

    private Dictionary<string, bool> GetButtonPermissions()
    {
        return new Dictionary<string, bool>
        {
            {
                ButtonShow.IsVisitTab,
                _roleService.HasFunction(_user.Id!, Category.Order, ButtonShow.IsVisitTab, out var isVisitTab)
                    .Length <= 0 && isVisitTab
            },
            {
                ButtonShow.IsCreate,
                _roleService.HasFunction(_user.Id!, Category.Order, ButtonShow.IsCreate, out var isCreate)
                    .Length <= 0 && isCreate
            },
            {
                ButtonShow.IsDetail,
                _roleService.HasFunction(_user.Id!, Category.Order, ButtonShow.IsDetail, out var isDetail)
                    .Length <= 0 && isDetail
            }
        };
    }

    private Dictionary<string, bool> GetDetailButtonPermissions(Order order)
    {
        return new Dictionary<string, bool>
        {
            {
                ButtonShow.IsUpdate,
                _roleService.HasFunction(_user.Id!, Category.Order, ButtonShow.IsUpdate, out var isUpdate)
                    .Length <= 0 && isUpdate
            },
            {
                "CanCancel",
                order.OrderStatusId != 5 && order.OrderStatusId != 6
            },
            {
                "CanUpdateShipping",
                order.OrderStatusId == 3 || order.OrderStatusId ==4
            }
        };
    }

    private static string GenerateOrderCode()
    {
        // Format: YYMMDD + Random 8 chars (210125ABCDEFGH)
        var date = DateTime.Now.ToString("yyMMdd");
        var random = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
        return $"{date}{random}";
    }

    private static bool IsValidStatusTransition(int currentStatusId, int nextStatusId)
    {
        return (currentStatusId, nextStatusId) switch
        {
            (1, 2) => true,  // PENDING_PAYMENT -> PROCESSING
            (2, 3) => true,  // PROCESSING -> READY_TO_SHIP
            (3, 4) => true,  // READY_TO_SHIP -> SHIPPED
            (4, 5) => true,  // SHIPPED -> DELIVERED
            (_, 6) => true,  // Any -> CANCELLED
            _ => false
        };
    }
}

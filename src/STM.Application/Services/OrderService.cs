using AutoMapper;
using Azure.Core;
using ErrorOr;
using Microsoft.AspNetCore.Http.HttpResults;
using MiniSqlParser;
using STM.Application.Common.Contracts;
using STM.Application.Common.Extensions;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Order;
using STM.Domain.Constant;
using STM.Domain.Entities;


namespace STM.Application.Services;
public interface IOrderService
{
    Task<ErrorOr<PaginatedListWithPermissions<OrderCustomerVm>>> GetAllBuyerOrdersAsync(GetAllOrderRequest request);
    Task<ErrorOr<PaginatedListWithPermissions<OrderSellerVm>>> GetAllSellerOrdersAsync(GetAllOrderRequest request);
    Task<ErrorOr<PaginatedListWithPermissions<OrderSellerVm>>> GetAllAdminOrdersAsync(GetAllOrderRequest request);
    Task<ErrorOr<(BuyerOrderDetailVm, Dictionary<string, bool> ButtonShow)>> GetBuyerOrderDetailAsync(GetOrderDetailRequest request);
    Task<ErrorOr<(SellerOrderDetailVm, Dictionary<string, bool> ButtonShow)>> GetSellerOrderDetailAsync(GetOrderDetailRequest request);
    Task<ErrorOr<(OrderDetailVm, Dictionary<string, bool> ButtonShow)>> GetAdminOrderDetailAsync(GetOrderDetailRequest request);
    Task<ErrorOr<Guid>> CreateAsync(CreateOrderRequest request);
    //Task<ErrorOr<Success>> UpdateStatusAsync(UpdateOrderStatusRequest request);
    //Task<ErrorOr<Success>> UpdatePaymentStatusAsync(UpdatePaymentStatusRequest request);
    //Task<ErrorOr<Success>> UpdateShippingInfoAsync(UpdateShippingInfoRequest request);
    //Task<ErrorOr<Success>> CancelAsync(CancelOrderRequest request);
}
public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IRoleService _roleService;
    private readonly IShopRepository _shopRepository;
    private readonly IUser _user;
    private readonly IMapper _mapper;
    private readonly IVoucherRepository _voucherRepository;
    private readonly IProductRepository _productRepository;

    public OrderService(
        IOrderRepository orderRepository,
        IRoleService roleService,
        IShopRepository shopRepository,
        IUser user,
        IMapper mapper,
        IVoucherRepository voucherRepository,
        IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _roleService = roleService;
        _shopRepository = shopRepository;
        _user = user;
        _mapper = mapper;
        _voucherRepository = voucherRepository;
        _productRepository = productRepository;
    }

    public async Task<ErrorOr<PaginatedListWithPermissions<OrderCustomerVm>>> GetAllBuyerOrdersAsync(GetAllOrderRequest request)
    {
        request = request with { CustomerId = Guid.Parse(_user.Id!), ShopId = null };
        return await GetOrdersAsync(request, orders => _mapper.Map<List<OrderCustomerVm>>(orders));
    }
    public async Task<ErrorOr<PaginatedListWithPermissions<OrderSellerVm>>> GetAllSellerOrdersAsync(GetAllOrderRequest request)
    {
        //var shop = await _shopRepository.GetByUserId(Guid.Parse(_user.Id!));
        // đang fix cứng dhopId = userId, sửa token shopId sau
        request = request with { CustomerId = null, ShopId = Guid.Parse(_user.Id!) };
        return await GetOrdersAsync(request, orders => _mapper.Map<List<OrderSellerVm>>(orders));
    }
    public async Task<ErrorOr<PaginatedListWithPermissions<OrderSellerVm>>> GetAllAdminOrdersAsync(GetAllOrderRequest request)
    {
        request = request with { CustomerId = Guid.Parse(_user.Id!), ShopId = null };
        return await GetOrdersAsync(request, orders => _mapper.Map<List<OrderSellerVm>>(orders));
    }

    private async Task<ErrorOr<PaginatedListWithPermissions<T>>> GetOrdersAsync<T>(
    GetAllOrderRequest request,
    Func<List<Order>, List<T>> mapper)
    {
        // 🔹 Gọi procedure mới chỉ 1 lần (Orders + Items)
        var result = await _orderRepository.GetAllOrderWithItemsAsync(
            request.PageNumber,
            request.PageSize,
            request.SearchText,
            request.CustomerId,
            request.ShopId,
            request.OrderStatusId,
            request.CarrierId,
            request.ServiceId
        );

        if (result.IsError)
            return result.Errors;

        var (orders, items) = result.Value; 

        // 🔹 Tính tổng số record để phân trang
        var countResult = await _orderRepository.CountAllOrderAsync(
            request.SearchText,
            request.CustomerId,
            request.ShopId,
            request.OrderStatusId,
            request.CarrierId,
            request.ServiceId
        );

        if (countResult.IsError)
            return countResult.Errors;


       
        // 🔹 Áp dụng mapping sang VM (Customer hoặc Seller)
        var mapped = mapper(orders);

        // 🔹 Trả về kết quả có phân trang và permission
        var buttons = GetButtonPermissions();
        return new PaginatedListWithPermissions<T>(countResult.Value, mapped, buttons);
    }

    public async Task<ErrorOr<(BuyerOrderDetailVm, Dictionary<string, bool>)>> GetBuyerOrderDetailAsync(GetOrderDetailRequest request)
    {
        var result = await GetOrderDetailAsync(request.Id);
        if (result.IsError) return result.Errors;

        var (order, buttons) = result.Value;

        // Mapping sang BuyerOrderDetailVm
        var mapped = _mapper.Map<BuyerOrderDetailVm>(order);

        // Buyer không được cập nhật shipping
        buttons["CanUpdateShipping"] = false;

        return (mapped, buttons);
    }

    public async Task<ErrorOr<(SellerOrderDetailVm, Dictionary<string, bool>)>> GetSellerOrderDetailAsync(GetOrderDetailRequest request)
    {
        var result = await GetOrderDetailAsync(request.Id);
        if (result.IsError) return result.Errors;

        var (order, buttons) = result.Value;

        // Mapping sang SellerOrderDetailVm
        var mapped = _mapper.Map<SellerOrderDetailVm>(order);

        // Seller không được hủy đơn
        buttons["CanCancel"] = false;

        return (mapped, buttons);
    }

    public async Task<ErrorOr<(OrderDetailVm, Dictionary<string, bool>)>> GetAdminOrderDetailAsync(GetOrderDetailRequest request)
    {
        var result = await GetOrderDetailAsync(request.Id);
        if (result.IsError) return result.Errors;

        var (order, buttons) = result.Value;

        // Admin được full quyền
        buttons["IsUpdate"] = true;
        buttons["CanCancel"] = true;
        buttons["CanUpdateShipping"] = true;

        return (order, buttons);
    }


    public async Task<ErrorOr<(OrderDetailVm, Dictionary<string, bool>)>> GetOrderDetailAsync(Guid id)
    {
        var result = await _orderRepository.GetByIdWithItemsAsync(id);
        if (result.IsError) return result.Errors;
        var (orders, items) = result.Value;
        var order = orders.FirstOrDefault();
        order.OrderItems = items;
        var buttonShow = GetDetailButtonPermissions(order);
        return (order, buttonShow);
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

    private Dictionary<string, bool> GetDetailButtonPermissions(OrderDetailVm order)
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
                order.OrderStatusCode !="DELIVERED" && order.OrderStatusCode  != "COMPLETED" // chưa giao xong hoặc hủy
            },
            {
                "CanUpdateShipping",
                order.OrderStatusCode == "READY_TO_SHIP" || order.OrderStatusCode == "SHIPPED"// READY_TO_SHIP hoặc SHIPPED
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
            (5, 6) => true,  // DELIVERED -> COMPLETED
            (_, 7) => true,  // Any -> CANCELLED
            _ => false
        };
    }

    public async Task<OrderFinancialInfo> CalculateFeesAsync(List<Voucher> listVoucherId, List<CreateOrderItemRequest> productlist )
    {
        var result = new OrderFinancialInfo();
        decimal merchandiseSubtotal = 0;


        // Calculate totals
        foreach (var item in productlist)
        {
            var productResult = await _productRepository.FindById(item.ProductId.ToString(), null);
            merchandiseSubtotal += productResult.Value!.Price!.Value * item.Quantity;

        }


        foreach (var item in listVoucherId)
        {
            if(item.VoucherType == "SHOP")
            {
                if (item.DiscountType == "PERCENT") result.VoucherDiscount += (merchandiseSubtotal * item.DiscountValue / 100);
                else result.VoucherDiscount += item.DiscountValue;
            }
            else if(item.VoucherType == "SYSTEM")
            {
                if (item.DiscountType == "PERCENT") result.PlatformVoucherDiscount += (merchandiseSubtotal * item.DiscountValue / 100);
                else result.PlatformVoucherDiscount += item.DiscountValue;
            }
        }
        result.TaxAmount = Math.Round(merchandiseSubtotal * 0.015m, 2); // 1.5% thuế cho cá nhân
        //result.TaxAmount = Math.Round(merchandiseSubtotal * 0.10m, 2); // 1.5% thuế cho cá nhân

        result.PlatformFee = (merchandiseSubtotal - result.VoucherDiscount - result.PlatformVoucherDiscount) * (decimal)0.04;
        result.SellerRevenue = merchandiseSubtotal - result.ShippingFeeByBuyer - result.VoucherDiscount - result.PlatformFee -result.TaxAmount;
        result.MerchandiseSubtotal = merchandiseSubtotal;
        return result;
    }

    public async Task<ErrorOr<Guid>> CreateAsync(CreateOrderRequest request)
    {
        // Generate order code
        var orderCode = GenerateOrderCode();
        var voucherList = new List<Voucher>();

        foreach (var voucher in request.VoucherId)
        {
            var voucherResult = await _voucherRepository.GetById(voucher);
            if (voucherResult.IsError)
                return voucherResult.Errors;
            if (voucherResult.Value is null)
                return Error.NotFound(description: "Voucher không tồn tại".ToUserError());

            voucherList.Add(voucherResult.Value);
        }

        var financialInfo = await CalculateFeesAsync(voucherList, request.OrderItems);
        var totalAmount = financialInfo.MerchandiseSubtotal - financialInfo.VoucherDiscount - financialInfo.PlatformVoucherDiscount 
             + financialInfo.ShippingFeeByBuyer + financialInfo.InsuranceFee;
                        
        var order = new
        {
            Id = Guid.CreateVersion7(),
            OrderCode = orderCode,
            ShopId = request.ShopId,
            CustomerId = _user.Id,
            BuyerNote = request.BuyerNote,
            DeliveryAddressId = request.DeliveryAddressId,
            PaymentMethodId = request.PaymentMethodId,
            //CarrierId = request.CarrierId,
            PaymentDeadline = DateTime.UtcNow.AddDays(1),
            TotalAmount = totalAmount,
            CreatedBy = _user.Id,
            LastUpdatedBy = _user.Id,

            // 🔹 order_financials
            MerchandiseSubtotal = financialInfo.MerchandiseSubtotal,
            VoucherDiscount = financialInfo.VoucherDiscount,
            PlatformVoucherDiscount = financialInfo.PlatformVoucherDiscount,
            ShippingFee = financialInfo.ShippingFee,
            ShippingFeeByBuyer = financialInfo.ShippingFeeByBuyer,
            InsuranceFee = financialInfo.InsuranceFee,
            PlatformFee = financialInfo.PlatformFee,
            TransactionFee = financialInfo.TransactionFee,
            TaxAmount = financialInfo.TaxAmount,
            SellerRevenue = financialInfo.SellerRevenue,
            CodAmount = financialInfo.CodAmount,
            CodReleased = financialInfo.CodReleased,

            OrderItem = await Task.WhenAll(
        request.OrderItems.Select(async oi =>
        {
            var product = await _productRepository.FindById(oi.ProductId.ToString(), null);
            var price = product.Value!.Price!.Value;
            var total = price * oi.Quantity;

            return new OrderItem
            {
                Id = Guid.CreateVersion7(),
                ProductId = oi.ProductId,
                UnitPrice = price,
                Quantity = oi.Quantity,
                TotalPrice = total,
                DiscountAmount = 0, // tạm thời = 0, sau có thể trừ nếu có voucher theo sản phẩm
                CreatedAt = DateTime.UtcNow
            };
        })
    ),

            VoucherClaims = voucherList.Select(v => new
            {
                Id = Guid.CreateVersion7(),
                VoucherId = v.Id,
            }).ToList()

        };

        var createResult = await _orderRepository.CreateAsync(order);
        if (createResult.IsError)
            return createResult.Errors;

        return order.Id;
    }

    //public async Task<ErrorOr<Success>> UpdateStatusAsync(UpdateOrderStatusRequest request)
    //{
    //    var orderResult = await _orderRepository.GetByIdAsync(request.OrderId);
    //    if (orderResult.IsError)
    //        return orderResult.Errors;

    //    if (orderResult.Value is null)
    //        return Error.NotFound(description: "Không tìm thấy đơn hàng".ToUserError());

    //    var order = orderResult.Value;

    //    // Validate status transition
    //    if (!IsValidStatusTransition(order.OrderStatusId, request.NewStatusId))
    //        return Error.Validation(description: "Không thể chuyển trạng thái đơn hàng".ToUserError());

    //    // Update timestamps based on new status
    //    switch (request.NewStatusId)
    //    {
    //        case 4: // SHIPPED
    //            order.ShippedAt = DateTime.UtcNow;
    //            break;
    //        case 5: // DELIVERED
    //            order.DeliveredAt = DateTime.UtcNow;
    //            break;
    //        case 6: // CANCELLED
    //            order.CancelledAt = DateTime.UtcNow;
    //            order.CancelReason = request.Note;
    //            break;
    //    }

    //    order.OrderStatusId = request.NewStatusId;
    //    order.LastUpdatedBy = _user.Id;

    //    return await _orderRepository.UpdateAsync(order);
    //}

    //public async Task<ErrorOr<Success>> UpdatePaymentStatusAsync(UpdatePaymentStatusRequest request)
    //{
    //    var result = await _orderRepository.UpdatePaymentStatusAsync(request.OrderId, request.NewStatus);
    //    return result;
    //}

    //public async Task<ErrorOr<Success>> UpdateShippingInfoAsync(UpdateShippingInfoRequest request)
    //{
    //    var orderResult = await _orderRepository.GetByIdAsync(request.OrderId);
    //    if (orderResult.IsError)
    //        return orderResult.Errors;

    //    if (orderResult.Value is null)
    //        return Error.NotFound(description: "Không tìm thấy đơn hàng".ToUserError());

    //    var order = orderResult.Value;
    //    order.TrackingNumber = request.TrackingNumber ?? order.TrackingNumber;
    //    order.ShippingCarrier = request.ShippingCarrier ?? order.ShippingCarrier;
    //    order.ShippingServiceName = request.ShippingServiceName ?? order.ShippingServiceName;
    //    order.LastUpdatedBy = _user.Id;

    //    return await _orderRepository.UpdateAsync(order);
    //}

    //public async Task<ErrorOr<Success>> CancelAsync(CancelOrderRequest request)
    //{
    //    var orderResult = await _orderRepository.GetByIdAsync(request.OrderId);
    //    if (orderResult.IsError)
    //        return orderResult.Errors;

    //    if (orderResult.Value is null)
    //        return Error.NotFound(description: "Không tìm thấy đơn hàng".ToUserError());

    //    var order = orderResult.Value;

    //    // Only allow cancellation for certain statuses
    //    if (order.OrderStatusId == 5 || order.OrderStatusId == 6)
    //        return Error.Validation(description: "Không thể hủy đơn hàng này".ToUserError());

    //    return await _orderRepository.CancelAsync(request.OrderId, request.CancelReason);
    //}

}

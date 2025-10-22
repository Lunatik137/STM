using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Order
{
    public record UpdateOrderStatusRequest(
    Guid OrderId,
    OrderStatusCode OrderStatusCode,
    string? Note = null
    );

    public record UpdatePaymentStatusRequest(
        Guid OrderId,
        string NewStatus
    );

    public record UpdateShippingInfoRequest(
        Guid OrderId,
        string? TrackingNumber,
        string? ShippingCarrier,
        string? ShippingServiceName
    );
}

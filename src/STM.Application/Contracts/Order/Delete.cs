using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Order
{
    public record CancelOrderRequest(
    Guid OrderId,
    string CancelReason
    );
}

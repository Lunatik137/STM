using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Order
{
    public record GetAllOrderRequest(
     int PageNumber = 1,
     int PageSize = 10,
     string? SearchText = null,
     Guid? CustomerId = null,
     Guid? ShopId = null,
     int? OrderStatusId = null,
     string? PaymentStatus = null,
     DateTime? FromDate = null,
     DateTime? ToDate = null
    );
}

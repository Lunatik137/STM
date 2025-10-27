using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public enum PaymentStatusCode
{
    Unpaid = 1,
    Paid = 2,
    Refunded = 3
}

public enum OrderStatusCode
{
    PENDING_PAYMENT = 1,
    PROCESSING = 2,
    READY_TO_SHIP = 3,
    SHIPPED = 4,
    DELIVERED = 5,
    COMPLETED = 6,
    CANCELLED = 7,
    RETURN_REFUND = 8
}

public enum PaymentMethodCode
{
    ZALOPAY = 2,
    MOMO = 3,

}

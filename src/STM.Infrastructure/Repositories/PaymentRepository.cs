using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        public Task<ErrorOr<Success>> CreatePaymentTransactionAsync(Guid orderId, string appTransId, string paymentUrl, string requestPayload)
        {
            return DBMA.ExecStoreAsync("usp_PaymentTransaction_Create", new
            {
                _OrderId = orderId.ToString(),
                _AppTransId = appTransId,
                _PaymentUrl = paymentUrl,
                _RequestPayload = requestPayload
            });
        }

        public Task<ErrorOr<Success>> UpdatePaymentTransactionStatusOnCallbackAndQuery(string appTransId, string gatewayTransId, string newStatus, string responsePayload, string responseMessage)
        {
            return DBMA.ExecStoreAsync("usp_PaymentTransaction_UpdateStatus", new
            {
                _AppTransId = appTransId,
                _GatewayTransactionId = gatewayTransId ?? "0",
                _NewStatus = newStatus,
                _ResponsePayload = responsePayload,
                _ResponseMessage = responseMessage
            });
        }
        public Task<ErrorOr<Order?>> GetByAppTransId(string appTransId)
        {
            return DBMA.GetOneAsync<Order>("usp_Order_GetByAppTransId", new { _AppTransId = appTransId });
        }

        public Task<ErrorOr<List<PaymentTransaction>>> GetPendingTransactionsAsync(int olderThanMinutes)
        {
            return DBMA.GetListAsync<PaymentTransaction>("usp_PaymentTransaction_GetPending", new
            {
                _Minutes = olderThanMinutes
            });
        }
    }
}

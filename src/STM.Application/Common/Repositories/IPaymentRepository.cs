using ErrorOr;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Common.Repositories
{
    public interface IPaymentRepository
    {
        public Task<ErrorOr<Success>> CreatePaymentTransactionAsync(
            Guid orderId,
            string appTransId,
            string paymentUrl,
            string requestPayload);

        public Task<ErrorOr<Success>> UpdatePaymentTransactionStatusOnCallbackAndQuery(
            string appTransId,
            string gatewayTransId,
            string newStatus,
            string responsePayload,
            string responseMessage);

        public Task<ErrorOr<Order?>> GetByAppTransId(string appTransId);
        public Task<ErrorOr<List<PaymentTransaction>>> GetPendingTransactionsAsync(int olderThanMinutes, int methodId);
        public Task<ErrorOr<List<RefundTransaction>>> GetPendingRefundsAsync(int maxAgegMinutes);

        Task<ErrorOr<PaymentTransaction?>> GetPaymentTransactionByIdAsync(Guid id);

        Task<ErrorOr<Success>> CreateRefundAsync(Guid paymentTransactionId, string refundTransactionId, decimal amount, string reason, string requestPayload);

        Task<ErrorOr<Success>> UpdateRefundStatusAsync(string refundTransactionId, string newStatus, string responsePayload, string responseMessage);

    }
}

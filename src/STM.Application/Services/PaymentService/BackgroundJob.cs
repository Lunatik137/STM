using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using STM.Application.Common.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Services.PaymentService
{
    public class ZaloPaySyncService : BackgroundService
    {
        private readonly ILogger<ZaloPaySyncService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public ZaloPaySyncService(
            ILogger<ZaloPaySyncService> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var paymentRepo = scope.ServiceProvider.GetRequiredService<IPaymentRepository>();
                    var zaloPayService = scope.ServiceProvider.GetRequiredService<IZaloPayService>();

                    var pendingPayments = await paymentRepo.GetPendingTransactionsAsync(15); // >15 phút
                    foreach (var payment in pendingPayments.Value)
                    {
                        var result = await zaloPayService.QueryOrderAsync(payment.AppTransId);
                        if (result.IsError)
                        {
                            continue;
                        }
                        var zaloRes = result.Value;
                    }

                    var pendingRefunds = await paymentRepo.GetPendingRefundsAsync(10);
                    foreach (var refund in pendingRefunds.Value)
                    {
                        var queryRefundResult = await zaloPayService.QueryRefundAsync(refund.RefundTransactionId);
                        if (queryRefundResult.IsError)
                        {
                            _logger.LogWarning($"Query Refund thất bại [{refund.RefundTransactionId}]: {queryRefundResult.FirstError.Description}");
                            continue;
                        }

                        var zaloRefundRes = queryRefundResult.Value;
                        _logger.LogInformation($"[REFUND] {refund.RefundTransactionId} → {zaloRefundRes.ReturnCode} - {zaloRefundRes.ReturnMessage}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in ZaloPaySyncService");
                }

                await Task.Delay(TimeSpan.FromMinutes(15), stoppingToken);
            }

        }
    }
}

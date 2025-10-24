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

                    var pendingPayments = await paymentRepo.GetPendingTransactionsAsync(15,(int)PaymentMethodCode.ZALOPAY); // >15 phút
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
    public class MomoSyncService : BackgroundService
    {

        private readonly ILogger<MomoSyncService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public MomoSyncService(
            ILogger<MomoSyncService> logger,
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
                    var momoService = scope.ServiceProvider.GetRequiredService<IMomoService>();
                    var pendingPayments = await paymentRepo.GetPendingTransactionsAsync(15,(int)PaymentMethodCode.MOMO); // >15 phút
                    if(pendingPayments.IsError)
                    {
                        _logger.LogWarning("Lấy danh sách thanh toán MOMO pending thất bại: {Errors}", string.Join(", ", pendingPayments.Errors.Select(e => e.Description)));
                        continue;
                    }
                    else
                    {
                        foreach (var payment in pendingPayments.Value)
                        {
                            var result = await momoService.QueryPaymentAsync(payment.AppTransId);
                            if (result.IsError)
                            {
                                continue;
                            }
                            var zaloRes = result.Value;
                        }
                    }

                    var pendingRefunds = await paymentRepo.GetPendingRefundsAsync(10);
                    foreach (var refund in pendingRefunds.Value)
                    {
                        var queryRefundResult = await momoService.QueryRefundAsync(refund.RefundTransactionId);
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

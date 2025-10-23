using ErrorOr;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Payment;
using STM.Application.Services.PaymentService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Services.PaymentService
{

    public interface IZaloPayService
    {
        Task<ErrorOr<string>> CreatePaymentAsync(Guid orderId);
        Task<ErrorOr<Success>> CallbackPaymentAsync(string data, string mac);
        Task<ErrorOr<ZaloPayQueryResponse>> QueryOrderAsync(string appTransId);
        Task<ErrorOr<Success>> RefundAsync(Guid paymentTransactionId, string reason);
        Task<ErrorOr<ZaloPayRefundQueryResponse>> QueryRefundAsync(string mRefundId);
    }
}
    public class ZaloPayService : IZaloPayService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;
        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentRepository _paymentRepository;
        public ZaloPayService(IConfiguration config, IOrderRepository orderRepository, IPaymentRepository paymentRepository)
        {
            _config = config;
            _httpClient = new HttpClient();
            _orderRepository = orderRepository;
            _paymentRepository = paymentRepository;
        }

        public async Task<ErrorOr<string>> CreatePaymentAsync(Guid orderId)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(_config["ZaloPay:AppId"])) return Error.Validation(description: "AppId bị rỗng hoặc không được cấu hình");

                var appId = int.Parse(_config["ZaloPay:AppId"]);
                string appIdStr = _config["ZaloPay:AppId"];
                string appUser = _config["ZaloPay:AppUser"];
                string key1 = _config["ZaloPay:Key1"];
                string paymentUrl = _config["ZaloPay:PaymentUrl"];
                string redirectUrl = _config["ZaloPay:RedirectUrl"];

                // Tạo dữ liệu request
                string appTransId = $"{DateTime.Now:yyMMdd}_{Guid.NewGuid().ToString("N").Substring(0, 6)}";
                long appTime = DateTimeOffset.Now.ToUnixTimeMilliseconds();

                var order = _orderRepository.GetOrderById(orderId);
                if (order.Result.IsError || order.Result.Value == null) return order.Result.Errors;
                var amountLong = (long)Math.Ceiling(order.Result.Value.TotalAmount);
                var request = new CreateZaloPayRequest
                {
                    AppId = appId,
                    AppUser = appUser,
                    AppTime = appTime,
                    Amount = amountLong,
                    AppTransId = appTransId,
                    Description = "Thanh toán đơn hàng",
                    BankCode = "zalopayapp",
                    CallbackUrl = $"{redirectUrl}/api/payment/zalopay/callback",
                    EmbedData = "{}",
                    Item = "[]"
                };

                request.MakeSignature(key1);

                // Gửi request đến API ZaloPay
                var content = new FormUrlEncodedContent(request.GetContent());
                var response = await _httpClient.PostAsync(paymentUrl, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode) return Error.Failure(description: $"HTTP {response.StatusCode}: {responseContent}");

                var zaloResponse = JsonConvert.DeserializeObject<CreateZaloPayResponse>(responseContent);
                if (zaloResponse == null) return Error.Failure(description: "Không đọc được phản hồi từ ZaloPay");

                if (zaloResponse.ReturnCode != 1) return Error.Failure(description: $"ZaloPay lỗi: {zaloResponse.ReturnMessage}");

                var createResult = await _paymentRepository.CreatePaymentTransactionAsync(
                 orderId,
                 appTransId,
                 zaloResponse.OrderUrl,
                 JsonConvert.SerializeObject(request));

                if (createResult.IsError) return createResult.Errors;

                return zaloResponse.OrderUrl;
            }
            catch (Exception ex)
            {
                return Error.Failure(description: ex.Message);
            }
        }

        public async Task<ErrorOr<Success>> CallbackPaymentAsync(string data, string mac)
        {
            try
            {
                string key2 = _config["ZaloPay:Key2"];
                using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key2));
                string calculatedMac = BitConverter
                    .ToString(hmac.ComputeHash(Encoding.UTF8.GetBytes(data)))
                    .Replace("-", "")
                    .ToLower();

                var callbackData = JsonConvert.DeserializeObject<ZaloPayCallbackData>(data);
                // Cập nhật payment_transaction thông qua stored procedure
                await _paymentRepository.UpdatePaymentTransactionStatusOnCallbackAndQuery(
                   callbackData.AppTransId,
                   callbackData.ZpTransId.ToString(),
                   "SUCCESS",
                   data,
                   callbackData.ReturnMessage
                );

                return Result.Success;
            }
            catch (Exception ex)
            {
                return Error.Failure(description: ex.Message);
            }
        }

        public async Task<ErrorOr<ZaloPayQueryResponse>> QueryOrderAsync(string appTransId)
        {
            try
            {
                int appId = int.Parse(_config["ZaloPay:AppId"]);
                string key1 = _config["ZaloPay:Key1"];
                string queryUrl = _config["ZaloPay:QueryUrl"];

                // 🔐 Tạo MAC theo chuẩn: HMAC_SHA256(key1, app_id|app_trans_id|key1)
                string dataToSign = $"{appId}|{appTransId}|{key1}";
                using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key1));
                string mac = BitConverter.ToString(hmac.ComputeHash(Encoding.UTF8.GetBytes(dataToSign)))
                                            .Replace("-", "")
                                            .ToLower();
                var payload = new
                {
                    app_id = appId,
                    app_trans_id = appTransId,
                    mac
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(queryUrl, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                var zaloResponse = JsonConvert.DeserializeObject<ZaloPayQueryResponse>(responseContent);            

                // 🧠 Phân tích trạng thái dựa trên sub_return_code
                string newStatus;
                if (zaloResponse.ReturnCode == 1)
                {
                    newStatus = "SUCCESS";
                }
                else if (zaloResponse.ReturnCode == 3 || zaloResponse.IsProcessing)
                {
                    newStatus = "PENDING";
                }
                else
                {
                    switch (zaloResponse.SubReturnCode)
                    {
                        case -54:
                            newStatus = "EXPIRED";
                            break;

                        default:
                            newStatus = "FAILED";
                            break;
                    }
                }
                await _paymentRepository.UpdatePaymentTransactionStatusOnCallbackAndQuery(
                    appTransId,
                    zaloResponse.ZpTransId.ToString(),
                    newStatus,
                    responseContent,
                    zaloResponse.ReturnMessage ?? zaloResponse.SubReturnMessage ?? "Thanh toán thành công"
            );
                return zaloResponse;
            }
            catch (Exception ex)
            {
                return Error.Failure(description: ex.Message);
            }
        }

    public async Task<ErrorOr<Success>> RefundAsync(Guid paymentTransactionId, string description)
    {
        try
        {
            // Lấy thông tin config
            int appId = int.Parse(_config["ZaloPay:AppId"]);
            string key1 = _config["ZaloPay:Key1"];
            string refundUrl = _config["ZaloPay:RefundUrl"];

            // Lấy payment transaction trong DB
            var paymentResult = await _paymentRepository.GetPaymentTransactionByIdAsync(paymentTransactionId);
            if (paymentResult.IsError || paymentResult.Value is null) return paymentResult.Errors;


            var payment = paymentResult.Value;

            // Chuẩn bị dữ liệu
            long timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();
            string mRefundId = $"{DateTime.Now:yyMMdd}_{appId}_refund_{Guid.NewGuid().ToString("N")[..6]}";

            // Tạo MAC: HMAC_SHA256(key1, app_id|zp_trans_id|amount|description|timestamp)
            string dataToSign = $"{appId}|{payment.GatewayTransactionId}|{payment.Amount}|{description}|{timestamp}";
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key1));
            string mac = BitConverter.ToString(hmac.ComputeHash(Encoding.UTF8.GetBytes(dataToSign)))
                                    .Replace("-", "").ToLower();

            // Tạo payload request
            var request = new
            {
                app_id = appId,
                m_refund_id = mRefundId,
                zp_trans_id = payment.GatewayTransactionId,
                amount = payment.Amount,
                description = description,
                timestamp,
                mac
            };

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(refundUrl, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            var zaloResponse = JsonConvert.DeserializeObject<ZaloPayRefundResponse>(responseContent);
      
            // Lưu lịch sử refund vào DB
            var createRefund = await _paymentRepository.CreateRefundAsync(
                paymentTransactionId,
                mRefundId,
                payment.Amount,
                description,
                JsonConvert.SerializeObject(request)
            );

            if (createRefund.IsError) return createRefund.Errors;

            // Nếu refund thành công ngay
            if (zaloResponse.ReturnCode == 1)
            {
                await _paymentRepository.UpdateRefundStatusAsync(
                    mRefundId,
                    "SUCCESS",
                    JsonConvert.SerializeObject(zaloResponse),
                    zaloResponse.ReturnMessage
                );
            }

                return Result.Success;
        }
        catch (Exception ex)
        {
            return Error.Failure(description: ex.Message);
        }
    }

    public async Task<ErrorOr<ZaloPayRefundQueryResponse>> QueryRefundAsync(string mRefundId)
    {
        try
        {
            int appId = int.Parse(_config["ZaloPay:AppId"]);
            string key1 = _config["ZaloPay:Key1"];
            string queryRefundUrl = _config["ZaloPay:QueryRefundUrl"];

            long timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();

            // 🔐 MAC = app_id|m_refund_id|timestamp
            string dataToSign = $"{appId}|{mRefundId}|{timestamp}";
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key1));
            string mac = BitConverter.ToString(hmac.ComputeHash(Encoding.UTF8.GetBytes(dataToSign)))
                                   .Replace("-", "")
                                   .ToLower();

            var payload = new
            {
                app_id = appId,
                m_refund_id = mRefundId,
                timestamp,
                mac
            };

            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(queryRefundUrl, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            var zaloResponse = JsonConvert.DeserializeObject<ZaloPayRefundQueryResponse>(responseContent);           

            if (zaloResponse.ReturnCode == 1)
            {
                await _paymentRepository.UpdateRefundStatusAsync(
                    mRefundId,
                    "SUCCESS",
                    responseContent,
                    zaloResponse.ReturnMessage
                );
            }

            return zaloResponse;
        }
        catch (Exception ex)
        {
            return Error.Failure(description: ex.Message);
        }
    }

}



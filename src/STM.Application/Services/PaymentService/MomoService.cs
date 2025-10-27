using ErrorOr;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace STM.Application.Services.PaymentService
{
    public interface IMomoService
    {
        Task<ErrorOr<string>> CreatePaymentAsync(Guid orderId, string description);
        Task<ErrorOr<Success>> HandleIpnAsync(MomoIpnRequest request);
        Task<ErrorOr<MomoQueryResponse>> QueryPaymentAsync(string orderId);
        Task<ErrorOr<Success>> ConfirmPaymentAsync(string orderId, long amount, bool isSuccess);
        Task<ErrorOr<Success>> RefundPaymentAsync(Guid paymentTransactionId, long amount, string description);
    }
    public class MomoService : IMomoService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;
        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentRepository _paymentRepository;
        public MomoService(IConfiguration config, IOrderRepository orderRepository, IPaymentRepository paymentRepository)
        {
            _config = config;
            _httpClient = new HttpClient();
            _orderRepository = orderRepository;
            _paymentRepository = paymentRepository;
        }

        public async Task<ErrorOr<string>> CreatePaymentAsync(Guid orderId, string description)
        {
            var partnerCode = _config["Momo:PartnerCode"];
            var accessKey = _config["Momo:AccessKey"];
            var secretKey = _config["Momo:SecretKey"];
            var redirectUrl = _config["Momo:RedirectUrl"];
            var ipnUrl = _config["Momo:IpnUrl"];
            var endpoint = _config["Momo:Endpoint"];

            string externalOrderId = $"MOMO_{DateTime.Now:yyMMddHHmmss}_{orderId.ToString("N").Substring(0, 6)}";
            string requestId = $"{DateTime.Now:yyMMdd}_{Guid.NewGuid().ToString("N").Substring(0, 6)}";

            string requestType = "captureWallet";
            string extraData = ""; // base64 JSON nếu cần (vd: {"username":"momo"}), hiện để trống

            var order = _orderRepository.GetOrderById(orderId);
            if (order.Result.IsError || order.Result.Value == null) return order.Result.Errors;
            var amountLong = (long)Math.Ceiling(order.Result.Value.TotalAmount);

            var rawSignature = $"accessKey={accessKey}&amount={amountLong}&extraData={extraData}&ipnUrl={ipnUrl}&orderId={externalOrderId}&orderInfo={description}&partnerCode={partnerCode}&redirectUrl={redirectUrl}&requestId={requestId}&requestType={requestType}";

            var signature = HmacSHA256(rawSignature, secretKey);

            var payload = new
            {
                partnerCode,
                partnerName = "STM Marketplace",
                storeId = "STM",
                requestId,
                amount = amountLong,
                orderId = externalOrderId,
                orderInfo = description,
                redirectUrl,
                ipnUrl,
                lang = "vi",
                requestType = "captureWallet",
                extraData = "",
                signature
            };

            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(endpoint, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            var json = JsonConvert.DeserializeObject<dynamic>(responseBody);
            string payUrl = json["payUrl"];

            if (string.IsNullOrEmpty(payUrl))   return "Không tạo được link thanh toán MoMo";

            // Lưu payment log
            // requestId == appTransId zalopay
            var paymentTrans = await _paymentRepository.CreatePaymentTransactionAsync(orderId, externalOrderId, payUrl, JsonConvert.SerializeObject(payload));
            if (paymentTrans.IsError) return paymentTrans.Errors;

            return payUrl;
        }

        public async Task<ErrorOr<Success>> HandleIpnAsync(MomoIpnRequest req)
        {
            var secretKey = _config["Momo:SecretKey"];
            var accessKey = _config["Momo:AccessKey"];
            var partnerCode = _config["Momo:PartnerCode"];

            var rawSignature = $"accessKey={accessKey}&amount={req.amount}&extraData={req.extraData}&message={req.message}&orderId={req.orderId}&orderInfo={req.orderInfo}&orderType={req.orderType}&partnerCode={req.partnerCode}&payType={req.payType}&requestId={req.requestId}&responseTime={req.responseTime}&resultCode={req.resultCode}&transId={req.transId}";
            var calculatedSignature = HmacSHA256(rawSignature, secretKey);

            if (!string.Equals(calculatedSignature, req.signature, StringComparison.OrdinalIgnoreCase))
                return Error.Failure("INVALID_SIGNATURE", "Chữ ký không hợp lệ — có thể bị giả mạo.");

            // ✅ 2. Gọi API Query MoMo để xác minh trạng thái thật
            var queryResult = await QueryPaymentAsync(req.orderId);
            if (queryResult.IsError)
            {
                await _paymentRepository.UpdatePaymentTransactionStatusOnCallbackAndQuery(
             req.orderId,
             req.transId.ToString(),
             "FAILED",
             JsonConvert.SerializeObject(req),
             queryResult.FirstError.Description
         );
                return queryResult.Errors;
            }

            var momoData = queryResult.Value;

            // 3️⃣ Phân loại trạng thái MoMo
            string newStatus = momoData.resultCode switch
            {
                0 => "SUCCESS",   
                1000 or 1001 or 8000 or 7000 => "PENDING",
                _ => "FAILED"
            };

            // 4️⃣ Cập nhật DB
            await _paymentRepository.UpdatePaymentTransactionStatusOnCallbackAndQuery(
                req.orderId,
                momoData.transId.ToString(),
                newStatus,
                JsonConvert.SerializeObject(momoData),
                momoData.message
            );

            return Result.Success;
        }

        #region QUERY
        public async Task<ErrorOr<MomoQueryResponse>> QueryPaymentAsync(string externalOrderId)
        {
            var endpoint = _config["Momo:QueryEndpoint"];
            var partnerCode = _config["Momo:PartnerCode"];
            var accessKey = _config["Momo:AccessKey"];
            var secretKey = _config["Momo:SecretKey"];

            string requestId = Guid.NewGuid().ToString("N");

            // 🔹 Theo tài liệu: signature = HMAC_SHA256("accessKey=$accessKey&orderId=$orderId&partnerCode=$partnerCode&requestId=$requestId", secretKey)
            string rawSignature = $"accessKey={accessKey}&orderId={externalOrderId}&partnerCode={partnerCode}&requestId={requestId}";
            string signature = HmacSHA256(rawSignature, secretKey);

            var payload = new
            {
                partnerCode,
                requestId,
                orderId = externalOrderId,
                signature,
                lang = "vi"
            };

            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(endpoint, content);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return Error.Failure("MOMO_HTTP_ERROR", $"Query API lỗi HTTP {response.StatusCode}: {body}");
            }

            var result = JsonConvert.DeserializeObject<MomoQueryResponse>(body);

            if (result == null)
                return Error.Failure("MOMO_PARSE_FAIL", "Không đọc được dữ liệu trả về từ MoMo.");

            string newStatus = result.resultCode switch
            {
                0 => "SUCCESS",
                1000 or 9000 => "PENDING",
                _ => "FAILED"
            };

            await _paymentRepository.UpdatePaymentTransactionStatusOnCallbackAndQuery(externalOrderId, result.transId.ToString(), newStatus, body, result.message);

            if (result.resultCode != 0)
            {
                return Error.Failure(result.message);
            }

            return result;
        }
        #endregion

        public async Task<ErrorOr<Success>> ConfirmPaymentAsync(string orderId, long amount, bool isSuccess)
        {
            var partnerCode = _config["Momo:PartnerCode"];
            var accessKey = _config["Momo:AccessKey"];
            var secretKey = _config["Momo:SecretKey"];
            var endpoint = _config["Momo:ConfirmEndpoint"];

            string requestId = Guid.NewGuid().ToString("N");
            string requestType = isSuccess ? "capture" : "cancel";
            string description = isSuccess ? "Xác nhận giao dịch thành công" : "Hủy giao dịch thất bại";

            // Tạo signature 
            string rawSignature =
                $"accessKey={accessKey}&amount={amount}&description={description}&orderId={orderId}" +
                $"&partnerCode={partnerCode}&requestId={requestId}&requestType={requestType}";

            string signature = HmacSHA256(rawSignature, secretKey);

            var payload = new
            {
                partnerCode,
                requestId,
                orderId,
                amount,
                description,
                requestType,
                lang = "vi",
                signature
            };

            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(endpoint, content);
            var body = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<MomoConfirmResponse>(body);

            if (result.resultCode == 0)   return Result.Success;

            return Error.Failure($"MOMO_CONFIRM_FAIL", result.message);
        }


        #region REFUND
        public async Task<ErrorOr<Success>> RefundPaymentAsync(Guid paymentTransactionId, long amount, string description)
        {
            try
            {
                var endpoint = _config["Momo:RefundEndpoint"];
                var partnerCode = _config["Momo:PartnerCode"];
                var accessKey = _config["Momo:AccessKey"];
                var secretKey = _config["Momo:SecretKey"];

                // Lấy thông tin payment transaction
                var paymentResult = await _paymentRepository.GetPaymentTransactionByIdAsync(paymentTransactionId);
                if (paymentResult.IsError || paymentResult.Value is null) return paymentResult.Errors;
                var payment = paymentResult.Value;

                // Tạo mã đơn refund riêng
                string refundOrderId = $"MOMO_RF_{DateTime.Now:yyMMddHHmmss}_{Guid.NewGuid().ToString("N").Substring(0, 6)}";
                string requestId = $"MOMO_RF_{Guid.NewGuid().ToString("N").Substring(0, 6)}";

                // Chuỗi ký hash
                string rawSignature =
                    $"accessKey={accessKey}&amount={amount}&description={description}&orderId={refundOrderId}&partnerCode={partnerCode}&requestId={requestId}&transId={payment.GatewayTransactionId}";
                string signature = HmacSHA256(rawSignature, secretKey);

                var payload = new
                {
                    partnerCode,
                    orderId = refundOrderId,
                    requestId,
                    amount,
                    transId = payment.GatewayTransactionId,
                    lang = "vi",
                    description,
                    signature
                };

                // Gửi request
                var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(endpoint, content);
                var body = await response.Content.ReadAsStringAsync();

                var result = JsonConvert.DeserializeObject<MomoRefundResponse>(body);

                // Ghi log refund
                await _paymentRepository.CreateRefundAsync(paymentTransactionId, refundOrderId, amount, description, JsonConvert.SerializeObject(payload));

                // Nếu refund thành công
                var newStatus = result.resultCode == 0 ? "SUCCESS" : "FAILED";
                await _paymentRepository.UpdateRefundStatusAsync(refundOrderId, newStatus, body, result.message);

                return Result.Success;
            }
            catch (Exception ex)
            {
                return Error.Failure(description: ex.Message);
            }
        }

        #endregion    

        private static string HmacSHA256(string message, string secret)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(message));
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }
    }
}

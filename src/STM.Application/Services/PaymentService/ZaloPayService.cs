using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Payment;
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
        Task<(bool isSuccess, string messageOrUrl)> CreatePaymentAsync(long amount, string description);
        Task<(int returnCode, string returnMessage)> CallbackPaymentAsync(string data, string mac);
    }

    public class ZaloPayService : IZaloPayService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;
        private readonly IOrderRepository _orderRepository;
        public ZaloPayService(IConfiguration config, IOrderRepository orderRepository)
        {
            _config = config;
            _httpClient = new HttpClient();
            _orderRepository = orderRepository;
            Console.WriteLine("Loaded config: " + JsonConvert.SerializeObject(_config));    
        }

        public async Task<(bool isSuccess, string messageOrUrl)> CreatePaymentAsync(long amount, string description)
        {
            try
            {
                // 1️⃣ Tạo dữ liệu request
                string appTransId = $"{DateTime.Now:yyMMdd}_{new Random().Next(100000, 999999)}";
                long appTime = DateTimeOffset.Now.ToUnixTimeMilliseconds();
                if (string.IsNullOrWhiteSpace(_config["ZaloPay:AppId"]))
                    return (false, "AppId bị rỗng hoặc không được cấu hình");

                if (!int.TryParse(_config["ZaloPay:AppId"], out var appId))
                    return (false, $"AppId không hợp lệ: '{_config["ZaloPay:AppId"]}'");

                string appIdStr = _config["ZaloPay:AppId"];
                string appUser = _config["ZaloPay:AppUser"];
                string key1 = _config["ZaloPay:Key1"];
                
                string paymentUrl = _config["ZaloPay:PaymentUrl"];
                string redirectUrl = _config["ZaloPay:RedirectUrl"];

                var request = new CreateZaloPayRequest
                {
                    AppId = appId,
                    AppUser = appUser,
                    AppTime = appTime,
                    Amount = amount,
                    AppTransId = appTransId,
                    Description = description,
                    BankCode = "zalopayapp",
                    CallbackUrl = $"{redirectUrl}/api/payment/zalopay/callback",
                    EmbedData = "{}",
                    Item = "[]"
                };

                // 2️⃣ Tạo chữ ký
                request.MakeSignature(key1);

                // 3️⃣ Gửi request đến API ZaloPay
                var content = new FormUrlEncodedContent(request.GetContent());
                var response = await _httpClient.PostAsync(paymentUrl, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return (false, $"Lỗi HTTP: {response.StatusCode}");

                var zaloResponse = JsonConvert.DeserializeObject<CreateZaloPayResponse>(responseContent);

                if (zaloResponse != null && zaloResponse.ReturnCode == 1)
                    return (true, zaloResponse.OrderUrl);

                return (false, zaloResponse?.ReturnMessage ?? "Không rõ lỗi từ ZaloPay");
            }
            catch (Exception ex)
            {
                return (false, $"Exception: {ex.Message}");
            }
        }

        public async Task<(int returnCode, string returnMessage)> CallbackPaymentAsync(string data, string mac)
        {
            try
            {
                string key2 = _config["ZaloPay:Key2"];
                // 1️⃣ Kiểm tra MAC
                using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key2));
                string calculatedMac = BitConverter
                    .ToString(hmac.ComputeHash(Encoding.UTF8.GetBytes(data)))
                    .Replace("-", "").ToLower();

                if (mac != calculatedMac)
                    return (-1, "mac not equal");

                // 2️⃣ Parse dữ liệu callback
                var callbackData = JsonConvert.DeserializeObject<ZaloPayCallbackData>(data);
                if (callbackData == null)
                    return (0, "invalid data");

                // 3️⃣ Cập nhật đơn hàng (demo)
                Console.WriteLine($"✅ Đơn hàng {callbackData.AppTransId} đã thanh toán thành công (Số tiền: {callbackData.Amount}).");

                // 👉 TODO: Gọi repository để update order status (Paid)
                // await _orderRepository.MarkAsPaidAsync(callbackData.AppTransId);

                return (1, "OK");
            }
            catch (Exception ex)
            {
                return (0, $"Exception: {ex.Message}");
            }
        }
    }

}

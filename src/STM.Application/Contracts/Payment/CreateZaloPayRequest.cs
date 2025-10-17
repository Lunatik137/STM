using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
namespace STM.Application.Contracts.Payment
{
    public class CreateZaloPayRequest
    {
        public int AppId { get; set; }
        public string AppUser { get; set; } = string.Empty;
        public long AppTime { get; set; }
        public long Amount { get; set; }
        public long ExpireDurationSeconds { get; set; } = 0;
        public string AppTransId { get; set; } = string.Empty;
        public string SubAppId { get; set; } = string.Empty;
        public string CallbackUrl { get; set; } = string.Empty;
        public string EmbedData { get; set; } = "{}";
        public string Item { get; set; } = "[]";
        public string Mac { get; set; } = string.Empty;
        public string BankCode { get; set; } = "zalopayapp";
        public string Description { get; set; } = string.Empty;

        public void MakeSignature(string key1)
        {
            var data = $"{AppId}|{AppTransId}|{AppUser}|{Amount}|{AppTime}|{EmbedData}|[]";
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key1));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            Mac = BitConverter.ToString(hash).Replace("-", "").ToLower();
        }

        public Dictionary<string, string> GetContent()
        {
            var dict = new Dictionary<string, string>
    {
        { "app_id", AppId.ToString() },
        { "app_user", AppUser },
        { "app_trans_id", AppTransId },
        { "app_time", AppTime.ToString() },
        { "expire_duration_seconds", ExpireDurationSeconds.ToString() },
        { "amount", Amount.ToString() },
        { "description", Description },
        { "callback_url", CallbackUrl },
        { "sub_app_id", SubAppId },
        { "item", string.IsNullOrEmpty(Item) ? "[]" : Item },
        { "embed_data", string.IsNullOrEmpty(EmbedData) ? "{}" : EmbedData },
        { "mac", Mac },
        { "bank_code", BankCode }
    };
            return dict;
        }


        public (bool, string) GetLink(string paymentUrl)
        {
            using var client = new System.Net.Http.HttpClient();
            var content = new System.Net.Http.FormUrlEncodedContent(GetContent());
            var response = client.PostAsync(paymentUrl, content).Result;

            if (response.IsSuccessStatusCode)
            {
                var responseContent = response.Content.ReadAsStringAsync().Result;
                var responeData = JsonConvert
                    .DeserializeObject<CreateZaloPayResponse>(responseContent);
                if (responeData.ReturnCode == 1)
                {
                    return(true, responeData.OrderUrl);
                }
                else { return(false, responeData.ReturnMessage); }
            }
            else
            {
                return(false, "Error: " + response.StatusCode);
            }
        }
    }

    public class ConfigZaloPay
    {
        public static string ConfigName => "ZaloPay";
        public string AppUser { get; set; } = string.Empty;
        public string PaymentUrl { get; set; } = string.Empty;
        public string RedirectUrl { get; set; } = string.Empty;
        public string InpUrl { get; set; } = string.Empty;
        public string AppId { get; set; } = string.Empty;
        public string Key1 { get; set; } = string.Empty;
        public string key2 { get; set; } = string.Empty;
    }


    public class CreatePaymentRequest
    {
        public long Amount { get; set; }
        public string Description { get; set; } = "Thanh toán đơn hàng";
    }
}

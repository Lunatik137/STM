using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Payment
{
    public class ZaloPayCallbackData
    {
        [JsonProperty("app_id")]
        public int AppId { get; set; }

        [JsonProperty("app_trans_id")]
        public string AppTransId { get; set; } = string.Empty;

        [JsonProperty("zp_trans_id")]
        public long ZpTransId { get; set; }

        [JsonProperty("server_time")]
        public long ServerTime { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("return_code")]
        public int ReturnCode { get; set; }

        [JsonProperty("return_message")]
        public string ReturnMessage { get; set; } = string.Empty;
    }
}

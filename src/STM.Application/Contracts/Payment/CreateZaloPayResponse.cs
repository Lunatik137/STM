using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Newtonsoft.Json;

namespace STM.Application.Contracts.Payment
{
    public class CreateZaloPayResponse
    {
        [JsonProperty("return_code")]
        public int ReturnCode { get; set; }

        [JsonProperty("return_message")]
        public string ReturnMessage { get; set; } = string.Empty;

        [JsonProperty("sub_return_code")]
        public int SubReturnCode { get; set; }

        [JsonProperty("sub_return_message")]
        public string SubReturnMessage { get; set; } = string.Empty;

        [JsonProperty("zp_trans_token")]
        public string ZpTransToken { get; set; } = string.Empty;

        [JsonProperty("order_token")]
        public string OrderToken { get; set; } = string.Empty;

        [JsonProperty("order_url")]
        public string OrderUrl { get; set; } = string.Empty;

        [JsonProperty("qr_code")]
        public string QrCode { get; set; } = string.Empty;
    }
}


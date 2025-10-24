using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Payment
{
     public class CreateMoMoPaymentRequest
    {
        public Guid OrderId { get; set; }
    }

    public class MomoIpnRequest
    {
        public string partnerCode { get; set; }
        public string orderId { get; set; }
        public string requestId { get; set; }
        public long amount { get; set; }
        public string orderInfo { get; set; }
        public string orderType { get; set; }
        public long transId { get; set; }
        public int resultCode { get; set; }
        public string message { get; set; }
        public long responseTime { get; set; }
        public string extraData { get; set; }
        public string payType { get; set; }
        public string signature { get; set; }
    }

    public class QueryMoMoRequest
    {
        public string partnerCode { get; set; }
        public string requestId { get; set; }
        public string orderId { get; set; }
        public string signature { get; set; }
        public string lang { get; set; }
    }

    public class ConfirmMoMoRequest
    {
        public string partnerCode { get; set; }
        public string requestId { get; set; }
        public string orderId { get; set; }
        public string requestType { get; set; }
        public string lang { get; set; }
        public long amount { get; set; }
        public string description { get; set; }
        public string signature { get; set; }
    }


}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Payment
{
    public class MomoQueryResponse
    {
        public string partnerCode { get; set; }
        public string requestId { get; set; }
        public string orderId { get; set; }
        public string extraData { get; set; }
        public long amount { get; set; }
        public long transId { get; set; }
        public string payType { get; set; }
        public int resultCode { get; set; }
        public List<MomoRefundTrans> refundTrans { get; set; } = new();
        public string message { get; set; }
        public long responseTime { get; set; }
    }

    public class MomoRefundTrans
    {
        public string orderId { get; set; }
        public long amount { get; set; }
        public int resultCode { get; set; }
        public long transId { get; set; }
        public long createdTime { get; set; }
    }

    public class MomoConfirmResponse
    {
        public string partnerCode { get; set; }
        public string requestId { get; set; }
        public long amount { get; set; }
        public long transId { get; set; }

        public int resultCode { get; set; }
        public string message { get; set; }
        public string requestType { get; set; }
        public long responseTime { get; set; }
    }

    public class MomoRefundResponse
    {
        public string partnerCode { get; set; }
        public string orderId { get; set; }
        public string requestId { get; set; }
        public long amount { get; set; }
        public long transId { get; set; }
        public int resultCode { get; set; }
        public string message { get; set; }
        public long responseTime { get; set; }
    }

}

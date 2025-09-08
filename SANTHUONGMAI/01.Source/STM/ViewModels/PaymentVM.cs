using System;

namespace STM.ViewModels
{
    public class PaymentVM
    {
        public string client_id { get; set; }        //Mã đối tác mà Keypay đã cung cấp
        public string transaction_id { get; set; }   //Mã giao dịch duy nhất bên phía đối tác
        public string transaction_code { get; set; } //Mã giao dịch duy nhất được tạo bên phía keypay
        public int trans_amount { get; set; }        //Số tiền
        public int payment_fee { get; set; }        //Phí thanh toán
        public int addition_fee { get; set; }       //Phí khác như phí vận chuyển,.. (nếu có)
        public string command { get; set; }         //mã lệnh, giá trị để mặc định là PAY
        public string version { get; set; }         //phiên bản, mặc định để là 3.0
        public string description { get; set; }     //Thông tin mô tả giao dịch thanh toán
        public string locale { get; set; }          //Mã ngôn ngữ, mặc định là vi
        public string country_code { get; set; }    //Mã quốc gia, mặc định là vi-VN
        public string currency_code { get; set; }   //Mã tiền tệ, mặc định là VND
        public string environment { get; set; }     //Môi trường thanh toán 1- Web; 2- App
        public string bill_info { get; set; }       //Thông tin chi tiết về đơn hàng, kiểu JSON, nếu không có để rỗng
        public int status { get; set; }             //Trạng thái của giao dịch 0: thanh toán thanh công, -1: thanh toán không thành công
        public string check_sum { get; set; }       //Chuỗi mã hóa tạo ra dựa trên các trường dữ liệu (xem phần tạo mã xác thực)
    }
    public class ResultToKeyPay
    {
        /// <summary>
        /// Mã trạng thái trả về từ đối tác -1: thất bại, 0: thành công
        /// Lưu ý: nếu keypay nhận mã trạng thái = -1 sẽ thực hiện callback lại(không quá 3 lần )
        /// </summary>
        public int return_code { get; set; }
        /// <summary>
        /// Nội dung thông báo
        /// </summary>
        public string return_msg { get; set; }
    }

    public class PayMent
    {
        public string TransactionID { get; set; }
        public string DossierID { get; set; }
        public string CusName { get; set; }
        public string UserID { get; set; }
        public string PayCode { get; set; }
        public int PaymentStatus { get; set; }
        public string ReceiptUrl { get; set; }
        public int Status { get; set; }
        public string CheckSumDecode { get; set; }
        public string DataSend { get; set; }
        public string DataReceived { get; set; }
        public bool IsGroup { get; set; }
        public string GroupID { get; set; }
    }

    public class ExportPaymentInfoVM
    {
        public string DossierID {  set; get; }
        public string PayCode { get; set; } = "";
        public string ProfileCode { get; set; } = "";
        public string FullName { get; set; } = "";
        public string RepresentName { get; set; }
        public long TotalFee { get; set; }
        public string Email { get; set; }
        public string EmailAD { get; set; }
        public DateTime? ReceptionDate { get; set; }
        public int? IndependentProtectionPoint { get; set; }
        public DateTime? ApplicationDateNo { get; set; }
        public string NameFacility { get; set; }
        public string NameMission { get; set; }
        public string CodeMission { get; set; }
        public string IsPaperVersion { get; set; }
        public string ProfileOrigin { get; set; }
        public DateTime? SingleSeparationNoDate { get; set; }
        public DateTime? DigitalConversionUnitDate { get; set; }
        public string NumberCCCD { get; set; }
        public decimal? NumberPage { get; set; }
        public bool IsRequestContentAppraisal { get; set; }
    }
}

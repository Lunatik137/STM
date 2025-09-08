using MathNet.Numerics.Distributions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace STM.ViewModels
{
    public class PayOsVM
    {
        [Required]
        public int orderCode { get; set; }          //Mã đơn hàng
        [Required]
        public int amount { get; set; }             //Số tiền thanh toán
        [Required]
        public string description { get; set; }     //Mô tả thanh toán
        public string buyerName { get; set; }       //Tên của người mua hàng
        public string buyerEmail { get; set; }      //Email của người mua hàng 
        public string buyerPhone { get; set; }       //Số điện thoại của người mua hàng
        public string buyerAddress { get; set; }     //Địa chỉ của người mua hàng
        public List<DossierPayOs> items {  get; set; }// Danh sách đơn thanh toán
        [Required]
        public string cancelUrl { get; set; }       // URL nhận dữ liệu khi người dùng chọn Huỷ đơn hàng.
        [Required]
        public string returnUrl { get; set; }       //URL nhận dữ liệu khi đơn hàng thanh toán thành công
        public int expiredAt { get; set; }          //Thời gian hết hạn của link thanh toán, là Unix Timestamp và kiểu Int32
        [Required]
        public string signature { get; set; }       //Chữ ký kiểm tra thông tin.
                                                    //Được sort theo alphabet: amount=$amount&cancelUrl=$cancelUrl&description=$description&orderCode=$orderCode&returnUrl=$returnUrl

    }
    public class DossierPayOs
    {
        public string name { get; set; }           // ProfileCode 
        public int quantity {  get; set; }          // số lượng
        public int price { get; set; }              //giá
    }
    public class PayOsInforVM
    {
        public string code { get; set; }        // Mã lỗi 00: Thành công, 01: Invalid Params
        public string id { get; set; }          //paymentLinkId
        public string orderCode { get; set; }
        public string status { get; set; }  
        public string cancel { get; set; }

    }
    public class  ResultToPayOs
    {
        public long amount {  get; set; }
        public string return_code { get; set; }
        public string return_msg { get; set; }
        public string DossierID { get;set; }

    }
    public class ReceiveWebhookVM
    {
        public string code { get; set; }    //Mã lỗi
        public string desc { get; set; }    //Thông tin lỗi
        public bool success { get; set; } //Trạng thái thành công
        public WebHookData data {  get; set; }
        public string signature { get; set; }   //Chữ kí để kiểm tra thông tin
    }
    public class WebHookData 
    {
        [Required]
        public string orderCode { get; set; }
        [Required]
        public int amount { get; set; }             //Số tiền thanh toán
        [Required]
        public string description { get; set; }     //Mô tả thanh toán
        [Required]
        public string accountNumber { get; set; }   //Số tài khoản của cửa hàng   
        [Required]
        public string reference { get; set; }       //Mã tham chiếu giao dịch, dùng để tra soát với ngân hàng 
        [Required]
        public string transactionDateTime { get; set; }  //Ngày giờ giao dịch thực hiện thành công      
        [Required]
        public string currency { get; set; }        //Đơn vị tiền tệ
        [Required]
        public string paymentLinkId { get; set; }   //Mã link thanh toán     
        [Required]
        public string code { get; set; }        //Mã lỗi của giao dịch
        [Required]
        public string desc { get; set; }        //Thông tin lỗi của giao dịch
        public string counterAccountBankId { get; set; }        //Mã ngân hàng của khách hàng dùng chuyển khoản
        public string counterAccountBankName { get; set; }     //Tên ngân hàng của khách hàng dùng chuyển khoản
        public string counterAccountName { get; set; }     //Tên tài khoản của khách hàng
        public string virtualAccountName { get; set; }     //Số tài khoản của khách hàng
        public string counterAccountNumber { get; set; }     //Tên tài khoản ảo
        public string virtualAccountNumber { get; set; }    //Số tài khoản ảo


    }
    public class PayOsOutputVM
    {
        public string code { get; set; }
        public string desc { get; set; }

        public PayOsOutputData data {  get; set; }
        public string signature { get; set; }
    }
    public class PayOsOutputData
    {
        public string id {  get; set; }
        public int orderCode {  get; set; }
        public int amount { get; set; }
        public int amountPaid { get; set; }
        public int amountRemaining {  get; set; }
        public string status {  get; set; }
        public DateTime createdAt { get; set; }
        public PayOsDataTransactions transactions {  get; set; }
        public DateTime canceledAt { get; set; }
        public string cancellationReason {  get; set; }
    }
    public class PayOsDataTransactions
    {
        public string accountNumber { get; set; }
        public int amount { get; set; }
        public string counterAccountBankId { get; set; }        //Mã ngân hàng của khách hàng dùng chuyển khoản
        public string counterAccountBankName { get; set; }     //Tên ngân hàng của khách hàng dùng chuyển khoản
        public string counterAccountName { get; set; }     //Tên tài khoản của khách hàng
        public string counterAccountNumber { get; set; }     //Tên tài khoản ảo
        public string description {  get; set; }
        public string reference { get; set; }
        public DateTime transactionDateTime {  get; set; }
        public string virtualAccountName { get; set; }     //Số tài khoản của khách hàng
        public string virtualAccountNumber { get; set; }    //Số tài khoản ảo

    }
}

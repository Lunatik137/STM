using System;

namespace STM.Model
{
    public class CheckRegisterModel
    {
        public Guid CheckRegisterID { get; set; }
        public Guid UserID { get; set; }
        public int AccountType { get; set; }
        public int IsDelete { get; set; }
    }
    public class ConfigSystemService
    {
        public static dynamic Common = new
        {
            //Cái URL này trc  đnag cấu hình nội bộ test, còn public thì phải xin cấp để còn xác thực CKS, nên nãy k kết nối đc nên trả về lỗi trong smg
            Verify_URL = "https://222.254.35.171/EAServer/services/EAService?wsdl",
            Verify_SSL_File = "D:\\eGov - 2022\\Tích hợp Signer_Plugin\\SSL_Bkav_Test\\SSL_Bkav_Test.p12",
            Verify_SSL_Pass = "123456a@A",
            Verify_PartnerName = "BkavCA",
            Verify_Username = "VERIFY"
        };
    }
}

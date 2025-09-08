using System;
using System.ComponentModel.DataAnnotations;

namespace STM.Model
{
    public class ConfigSignatureModel
    {
        public int ID { get; set; }
        public Guid? UserID { get; set; }
        public string Phone { get; set; } = "";
        public string ConfigName { get; set; } = "";
        public string KeySearch { get; set; } = "";
        public bool IsSearchMatchCase { get; set; }   // Tìm kiếm theo Match case: 
        public int CoordinatesX { get; set; }   // Toạ độ X    
        public int CoordinatesY { get; set; }   // Toạ độ Y    
        public int Width { get; set; }
        public int Height { get; set; }
        public int TypeSearch { get; set; } //Loại tìm kiếm: 1.Tìm từ đầu, 2. Tìm từ cuối
        public bool IsOverwrite { get; set; }
        //[Range(1, 4, ErrorMessage = "{0} không hợp lệ: 1.Bên trên 2.Bên phải, 3.Bên dưới, 4.Bên trái")]
        public int Direction { get; set; }          //Hướng 1: bên trên 2 : bên phải 3 : bên dưới 4 : bên trái 
        public int TypeSignature { get; set; }      // Loại chữ ký lấy trong bảng systemkey - TYPE_SIGNATURE
        public bool IsShowInfo { get; set; }        //  Hiển thị thông tin của chứng thư số
        public bool IsShowOpinion { get; set; }    // Có show ý kiến
        public bool IsVerifyTSA { get; set; }      //Xác thực dấu thời gian TSA
        public bool IsSignCopyTrue { get; set; }
        public string UrlFile { get; set; } = "";
        public string TSA { get; set; } = "";              //
        public string CopyTrueName { get; set; } = "";      // Tên ký sao y
        public DateTime? CreateAt { get; set; }
        public dynamic ButtonShow { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace STM.ViewModels
{
    public class SendContactVM
    {
        public Guid ContactID { get; set; } = Guid.NewGuid();
        [Required(ErrorMessage = "Bạn chưa nhập Email!")]
        [RegularExpression(@"^([a-zA-Z0-9_\-\.]+)@([a-zA-Z0-9_\-\.]+)\.([a-zA-Z]{2,5})$", ErrorMessage = "Email sai định dạng!")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập số điện thoại liên hệ")]
        [RegularExpression(@"^([0-9]{8,15})\b$", ErrorMessage = "Số điện thoại sai định dạng!")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập địa chỉ")]
        public string Address { get; set; }
        [Required(ErrorMessage = "Bạn chưa nhập nội dung yêu cầu hỗ trợ")]
        public string Content { get; set; }
        [Required(ErrorMessage = "Bạn chưa nhập tên")]
        [StringLength(255, ErrorMessage = "Tên lớn hơn 255 kí tự")]
        public string FullName { get; set; }



    }
    public class UpdateContactVM
    {
        public string ContactID { get; set; }
        [Required(ErrorMessage = "Bạn chưa nhập Email!")]
        [RegularExpression(@"^([a-zA-Z0-9_\-\.]+)@([a-zA-Z0-9_\-\.]+)\.([a-zA-Z]{2,5})$", ErrorMessage = "Email sai định dạng!")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập số điện thoại liên hệ")]
        [RegularExpression(@"^([0-9]{8,15})\b$", ErrorMessage = "Số điện thoại sai định dạng!")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập địa chỉ")]
        public string Address { get; set; }
        [Required(ErrorMessage = "Bạn chưa nhập nội dung yêu cầu hỗ trợ")]
        public string Content { get; set; }
        [Required(ErrorMessage = "Bạn chưa nhập tên")]
        [StringLength(255, ErrorMessage = "Tên lớn hơn 255 kí tự")]
        public string FullName { get; set; }
        public string SupportContent { get; set; }
        public int Status { get; set; }


    }
    public class GetSupportListRequet
    {
        public Guid ContactID { get; set; }
        public string RequestCode { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }
        public string Content { get; set; }
        public string SupportContent { get; set; }
        public int Status { get; set; }
        public bool IsAccept { get; set; }
        public bool IsRefuse { get; set; }
        public bool IsRecall { get; set; }
        [JsonIgnore]
        public Guid CreateUser { get; set; }
        [JsonIgnore]
        public Guid UpdateUser { get; set; }
        public List<FileUrlTypeLinkVM> UrlImage { get; set; }
        public dynamic ButtonShow { get; set; }


    }
    public class SearchGetSupportListRequet : SearchRequestVM
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        [DefaultValue(0)]
        public int Status { get; set; }

    }
    public class StatusSupport
    {
        public List<Guid> lstContactID { get; set; }
        public string? SupportContent { get; set; } = "";
        public int Status { get; set; }

    }
    public class ForwardSupportRequest
    {
        public List<Guid> ListContactID { get; set; }
        public List<Guid> ListDepartmentID { get; set; }
        public string ContentRequest { get; set; }

        //public List<Guid> ListUserID { get; set; }
    }
    public class EmailForContact
    {
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string RequestCode { get; set; }
        public DateTime CreateDate { get; set; }
    }
    public class DetailContact
    {
        public Guid ContactID { get; set; }
        public string RequestCode { get; set; }
        public int Status { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpdateTime { get; set; }
        public string SupportContent { get; set; }
        public string Content { get; set; }
        public List<String> UrlImage { get; set; }
    }

}
public class StatusSupport_
{
    public int ID { get; set; }
    public string Name { get; set; }

}
public class StatusSupport__
{
    public List<StatusSupport_> statusSupports = new List<StatusSupport_>()
    {
         new StatusSupport_() { ID = 1, Name = "Chờ tiếp nhận" },
         new StatusSupport_() { ID = 2, Name = "Đã hộ trợ" },
         new StatusSupport_() { ID = 3, Name = "Đã từ chối" },
         new StatusSupport_() { ID = 4, Name = "Thu hồi" },

    };
}


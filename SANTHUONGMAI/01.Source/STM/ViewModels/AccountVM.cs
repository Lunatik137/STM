using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace STM.ViewModels
{
    public class BusinessRegister
    {
        public int AccountType { get; set; }


        [Required(ErrorMessage = "Tên đơn vị không được rỗng")]
        [StringLength(250, ErrorMessage = "Tên đơn vị lớn hơn 250 kí tự")]
        public string AccountName { get; set; }

        [Required(ErrorMessage = "Tên người đại diện không được rỗng")]
        [StringLength(50, ErrorMessage = "Tên người đại diện lớn hơn 50 kí tự")]
        public string Representative { get; set; }

        [Required(ErrorMessage = "Chức vụ của người đại diện không được rỗng")]
        [StringLength(50, ErrorMessage = "Chức vụ của người đại diện lớn hơn 50 kí tự")]
        public string Position { get; set; }

        [Required(ErrorMessage = "Mã só thuế không được rỗng")]
        [RegularExpression(@"^[0-9,a-z,A-Z,-]{10,14}\b", ErrorMessage = "Mã số thuế phải từ 10-14 kí tự!")]
        public string TaxCode { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập địa chỉ Email")]
        [RegularExpression(@"^([a-zA-Z0-9_\-\.]+)@([a-zA-Z0-9_\-\.]+)\.([a-zA-Z]{2,5})$", ErrorMessage = "Email sai định dạng!")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập số điện thoại liên hệ")]
        [RegularExpression(@"^([0-9]{8,15})\b", ErrorMessage = "Số điện thoại sai định dạng!")]
        public string PhoneNumber { get; set; }

        [StringLength(20, ErrorMessage = "Số Fax lớn hơn 20 kí tự")]
        public string FaxNumber { get; set; }

        [Required(ErrorMessage = "Tỉnh/Thành phố không được rỗng")]
        public int ProvinceID { get; set; }

        [Required(ErrorMessage = "Quận/Huyện không được rỗng")]
        public int DistrictID { get; set; }

        [Required(ErrorMessage = "Xã/Phường không được rỗng")]
        public int WardID { get; set; }

        [Required(ErrorMessage = "Số nhà/tổ/thôn/xóm... không được rỗng")]
        public string Address { get; set; }
        public string AreaInCharge { get; set; } // QUản lí khu vực 
        public List<IFormFile> LicenseFileList { get; set; } = new();
        //public List<Guid> DeleteFileList { get; set; } // xóa các file được add vào list này 

    }
    public class UpdateAccountRequest
    {
        public Guid AccountID { get; set; }
        public Guid GroupID { get; set; }
        public Guid ParentID { get; set; }
        public string AccountName { get; set; }
        public int AccountType { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Path { get; set; }
        public int ProvinceID { get; set; }
        public int DistrictID { get; set; }
        public int WardID { get; set; }
        public string Address { get; set; }
        [JsonIgnore]
        public DateTime UpdateTime { get; set; }
        [JsonIgnore]
        public Guid UpdateUser { get; set; }
        public int Status { get; set; }
        public int SortOrder { get; set; }
        public int Details { get; set; }
        public int Mobile { get; set; }

    }
    public class CreateAccountRequest
    {
        [JsonIgnore]
        public Guid AccountID { get; set; }
        public Guid GroupID { get; set; }
        public Guid ParentID { get; set; }
        public string AccountName { get; set; }
        public int AccountType { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Path { get; set; }
        public int ProvinceID { get; set; }
        public int DistrictID { get; set; }
        public int WardID { get; set; }
        public string Address { get; set; }
        [JsonIgnore]
        public DateTime CreateDate { get; set; }
        [JsonIgnore]
        public Guid CreaterUser { get; set; }
        public int Status { get; set; }
        public int SortOrder { get; set; }
        public int Details { get; set; }
        public int Mobile { get; set; }

    }

    public class AccountVM
    {
        public Guid AccountID { get; set; }
        public string AccountName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int ProvinceID { get; set; }
        public int DistrictID { get; set; }
        public int WardID { get; set; }
        public string Address { get; set; }
        public string FullAddress { get; set; }
        public string Path { get; set; }
        public DateTime UpdateTime { get; set; }
        public DateTime CreateDate { get; set; }
        public Guid CreaterUser { get; set; }
        public Guid? ParentID { get; set; }
        public Guid GroupID { get; set; }
        public string GroupName { get; set; }
        public int STT { get; set; }
        public int Status { get; set; }
        public int AccountType { get; set; }
        public string StatusName { get; set; }
        public int SortOrder { get; set; }

    }
    public class AccountFatherVM
    {
        public Guid AccountID { get; set; }
        public string AccountName { get; set; }
    }
    public class AccountFatherSearchVM
    {
        public string TextSearch { get; set; }
        public int AccountType { get; set; }
    }
    public class AccountSearch : SearchRequestVM
    {
        public Guid GroupID { get; set; }
        public int AccountType { get; set; }
        public int Status { get; set; }
        public int ID { get; set; }
    }
    public class AccountGroupSearch : SearchRequestVM
    {
        public int Status { get; set; }
        public int Type { get; set; }
    }
    public class Temp
    {
        public string Name { get; set; }
        public string Img { get; set; }
    }
    public class FileeVM
    {
        public Guid ObjectFileID { get; set; }
        [Newtonsoft.Json.JsonIgnore]
        public Guid ObjectID { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public int FileType { get; set; }
        public int? NumberPageFile { get; set; }
        public int NumberPage { get; set; }
    }
    public class AccountGroupVM
    {
        public string GroupID { get; set; }
        public string GroupName { get; set; }
        public int SortOrder { get; set; }
        public int Type { get; set; }
        public int Status { get; set; }
    }
    public class InsertGroupVM
    {
        [JsonIgnore]
        public Guid GroupID { get; set; }
        public string GroupName { get; set; }
        public int SortOrder { get; set; }
        public int Status { get; set; }
        public int Type { get; set; }
    }
    public class UpdateGroupVM
    {
        public Guid GroupID { get; set; }
        public string GroupName { get; set; }
        public int SortOrder { get; set; }
        public int Status { get; set; }
        public int Type { get; set; }
    }
    public class MemberSearch : SearchRequestVM
    {
        public int Status { get; set; }
        public Guid AccountID { get; set; }
    }
    public class ExportMember
    {
        public int Status { get; set; }
        public Guid AccountID { get; set; }
        public string TextSearch { get; set; }
    }
    public class MemberVM
    {
        public Guid UserID { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string PositionName { get; set; }
        public Guid? PositionID { get; set; }
        public Guid AccountID { get; set; }
        public string AccountName { get; set; }
        public string FullAddress { get; set; }
        public string Address { get; set; }
        public int WardID { get; set; }
        public int DistrictID { get; set; }
        public int ProvinceID { get; set; }
        public int Status { get; set; }
    }
    public class MemberInsertVM
    {
        [JsonIgnore]
        public Guid UserID { get; set; }
        public Guid AccountID { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập username!")]
        [StringLength(30, MinimumLength = 6, ErrorMessage = "Tên đăng nhập tối thiểu 6 ký tự và không vượt quá 30 ký tự!")]
        [RegularExpression(@"^[a-zA-Z0-9._]+$", ErrorMessage = "UserName chứa ký tự không hợp lệ!")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập mật khẩu")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$", ErrorMessage = "Mật khẩu phải tối thiểu tám ký tự, ít nhất một chữ cái viết hoa, một chữ cái viết thường, một số và một ký tự đặc biệt:")]
        public string Password { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public Guid PositionID { get; set; }
        public string Address { get; set; }
        public int WardID { get; set; }
        public int DistrictID { get; set; }
        public int ProvinceID { get; set; }
        public int Status { get; set; }
    }
    public class MemberUpdateVM
    {
        public Guid UserID { get; set; }
        public Guid AccountID { get; set; }

        [StringLength(30, MinimumLength = 6, ErrorMessage = "Tên đăng nhập tối thiểu 6 ký tự và không vượt quá 30 ký tự!")]
        [RegularExpression(@"^[a-zA-Z0-9._]+$", ErrorMessage = "UserName chứa ký tự không hợp lệ!")]
        public string UserName { get; set; }

        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$", ErrorMessage = "Mật khẩu phải tối thiểu tám ký tự, ít nhất một chữ cái viết hoa, một chữ cái viết thường, một số và một ký tự đặc biệt:")]
        public string Password { get; set; }
        public string FullName { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập số điện thoại")]
        [RegularExpression(@"^([0-9]{8,15})\b", ErrorMessage = "Số điện thoại sai định dạng!")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập email")]
        [RegularExpression(@"^([a-zA-Z0-9_\-\.]+)@([a-zA-Z0-9_\-\.]+)\.([a-zA-Z]{2,5})$", ErrorMessage = "Email sai định dạng!")]
        public string Email { get; set; }
        public Guid? PositionID { get; set; }
        public string Address { get; set; }
        public int WardID { get; set; }
        public int DistrictID { get; set; }
        public int ProvinceID { get; set; }
        public int Status { get; set; }
    }
    //public class AddMemberToGroup
    //{
    //    public Guid AccountID { get; set; }
    //    public string AccountName { get; set; }
    //    public List<ListUser> ListUser { get; set; }
    //    public List<ListUser> ListUserInGroup { get; set; }
    //}
    public class ListUser
    {
        public Guid GroupID { get; set; }
        public string GroupName { get; set; }
        public Guid UserID { get; set; }
        public string UserName { get; set; }
        public Guid PositionID { get; set; }
        public string PositionName { get; set; }
        public int IsInGroup { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public Guid AccountID { get; set; }
        public string AccountName { get; set; }
        public string FullAddress { get; set; }
        public string Address { get; set; }
        public int WardID { get; set; }
        public int DistrictID { get; set; }
        public int ProvinceID { get; set; }
        public int Status { get; set; }
    }
    public class GroupMemberInput
    {
        public List<Guid> UserID { get; set; }
        public Guid GroupID { get; set; }
    }
    public class AddMemberToGroupSearch
    {
        public string TextSearch { get; set; }
        public Guid GroupID { get; set; }
    }
    public class UpdateSortOrderAccount
    {
        public int Type { get; set; }
        public List<ListUpdateSortOrder> lstListUpdateSortOrder { get; set; }
    }
    public class ListUpdateSortOrder
    {
        public Guid ID { get; set; }
        public int SortOrder { get; set; }
    }
    public class Export
    {
        public Guid GroupID { get; set; }
        public int AccountType { get; set; }
        public int Status { get; set; }
        public int ID { get; set; }
        public string AccountID { get; set; }
        public string TextSearch { get; set; }
    }
    public class CheckName
    {
        public Guid ID { get; set; }
        public string Name { get; set; }
    }
}

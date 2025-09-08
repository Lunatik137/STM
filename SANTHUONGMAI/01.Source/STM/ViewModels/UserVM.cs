using ExpressiveAnnotations.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace STM.ViewModels
{
    public class Information
    {
        public int RepresentID { get; set; }
        public string FullName { get; set; }
        public string Organize { get; set; }
        public string Career { get; set; }
        public string CertificateNumber { get; set; }
        public DateTime Birthday { get; set; }
        public string Address { get; set; }
        public string TradingName { get; set; }
        public string AbbreviatedName { get; set; }
        public string PhoneNumber { get; set; }
        public string Fax { get; set; }
        public string Website { get; set; }
        public string Email { get; set; }
        public string TaxCode { get; set; }
        public string LegalRepresentative { get; set; }
        public string OrganizationalRepresentative { get; set; }
        public int RepresentativeNumber { get; set; }
        public string AuthorizedRepresentative { get; set; }
        public string AddressBranch { get; set; }
        public string AddressOffice { get; set; }
        public string BusinessLocation { get; set; }
        public string Certificate { get; set; }
        public int Type { get; set; }
        public bool IsDelete { get; set; }
    }

    public class UserInputGetListVm
    {
        public string SearchText { get; set; } = string.Empty;
        [Range(0, 2, ErrorMessage = "Trạng thái hoạt động không hợp lệ")]
        public int Status { get; set; } = 0;
    }

    public class UserVM
    {
        [JsonIgnore]
        public Guid UserID { get; set; }
        public string FullName { get; set; }
        public string UserCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string WaterPriceTitle { get; set; }
        public int NumberHouseholdUse { get; set; }
        public string TaxID { get; set; }
    }

    public class UserInfoVm
    {
        public Guid UserID { get; set; }
        public Guid PositionID { get; set; }
        public Guid DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public string PositionName { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Avatar { get; set; }
        public int Sex { get; set; }
        public string SexName { get; set; }
        public DateTime? Birthday { get; set; }
    }
    public class UserGet
    {
        public string Email { get; set; }
        public string RepresentativeEmail { get; set; }
        public Guid CreateUser { get; set; }
        public int? ApplicationOwnerRepresentativeType { get; set; }
        public string FullName { get; set; }
        public string RepresentativeName { get; set; }
        public int Type { get; set; }
    }
    public class UserGetTuChoi
    {
        public string Email { get; set; }
        public Guid CreateUser { get; set; }
        public string FullName { get; set; }
    }
    public class UserGet1
    {
        public string Email { get; set; }
        public Guid CreateUser { get; set; }
        public string ProfileCode { get; set; }
    }
    public class ListUserID
    {
        public Guid UserID { get; set; }
    }
    public class UserRepresentative
    {
        public string FullName { get; set; }
        public DateTime? Birthday { get; set; }
        public string Identification { get; set; }                                       // CMT / CCCD
        public string CertificateField { get; set; }   // Lĩnh vực ngành nghề theo chứng chỉ
        public string RightToSignFiled { get; set; }  //  Lĩnh vực ngành nghề đc quyền ký đơn
        public int Sex { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int ProvinceID { get; set; }
        public int DistrictID { get; set; }
        public int WardID { get; set; }
        public int AccountType { get; set; }
        [JsonIgnore]
        public int Code { get; set; }
        public Guid DepartmentID { get; set; }
        public string Certificate { get; set; }
        public string OrganCode { get; set; }
        public string OrganName { get; set; }
        public string UserCode { get; set; }
        [JsonIgnore]
        public string Name { get; set; } // tên tổ chức
        public string Token { get; set; }
        public Guid UserID { get; set; }
        public int Status { get; set; }
        public string? Base64Content { get; set; } = "PEluZm9Mb2dpbj48Q3JlYXRlRGF0ZT4yMDIzLTA4LTI4VDE1OjU1OjM4KzA3OjAwPC9DcmVhdGVEYXRlPjxDS3lEVHU+PFNpZ25hdHVyZSB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC8wOS94bWxkc2lnIyI+PFNpZ25lZEluZm8+PENhbm9uaWNhbGl6YXRpb25NZXRob2QgQWxnb3JpdGhtPSJodHRwOi8vd3d3LnczLm9yZy9UUi8yMDAxL1JFQy14bWwtYzE0bi0yMDAxMDMxNSIgLz48U2lnbmF0dXJlTWV0aG9kIEFsZ29yaXRobT0iaHR0cDovL3d3dy53My5vcmcvMjAwMC8wOS94bWxkc2lnI3JzYS1zaGExIiAvPjxSZWZlcmVuY2UgVVJJPSIiPjxUcmFuc2Zvcm1zPjxUcmFuc2Zvcm0gQWxnb3JpdGhtPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwLzA5L3htbGRzaWcjZW52ZWxvcGVkLXNpZ25hdHVyZSIgLz48VHJhbnNmb3JtIEFsZ29yaXRobT0iaHR0cDovL3d3dy53My5vcmcvVFIvMjAwMS9SRUMteG1sLWMxNG4tMjAwMTAzMTUiIC8+PC9UcmFuc2Zvcm1zPjxEaWdlc3RNZXRob2QgQWxnb3JpdGhtPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwLzA5L3htbGRzaWcjc2hhMSIgLz48RGlnZXN0VmFsdWU+WUNpNzJmM1JsSHJROXg3Q2dqVExqVnQyQ3VNPTwvRGlnZXN0VmFsdWU+PC9SZWZlcmVuY2U+PC9TaWduZWRJbmZvPjxTaWduYXR1cmVWYWx1ZT5rNTlncXpIdUxqS1lxaEE0Y3pnUU5WbGxoMG96L1QwTkhNcGJtUlJXMVIyemRYQnU3R0c4aGZSVWRFc2NvekFJT2FyTE1BUW9iSWVaeXBVeVhvbWtleGNtZ2l5aXFtNlA3YnZqaGh6KzQ2MUl3eEQzYmZOSXFJaUk1R2RZaWhIRSszL2xxMDBEaUVFTG94ajMwQ2cxMWpCQ1d5VEFJd0RRSTY1a0NteXE1ajQ9PC9TaWduYXR1cmVWYWx1ZT48S2V5SW5mbz48S2V5TmFtZT5QdWJsaWMga2V5IG9mIGNlcnRpZmljYXRlPC9LZXlOYW1lPjxLZXlWYWx1ZT48UlNBS2V5VmFsdWU+PE1vZHVsdXM+cVpJdDJpUXFZendpN2dFWVpwOURKbkxoRjdGd0hMeG83QVM5RGhwOHNGNW11c3p0ZFIrcWJCSkxSWHU4RGFMY1RsZUtNZEdpU2wxSTlkalJFbmM5Q0VUNWxKbjhOYjAxVi9ybUtXaWsyRFRQaFJpY1g1c0dtQWhFaHdzY1M1VHZtK2w0b1Mxbzc5VHdkTEtQa1hsbk0zK3RkeXNDU2xsZlplTjUrSFQwT1pzPTwvTW9kdWx1cz48RXhwb25lbnQ+QVFBQjwvRXhwb25lbnQ+PC9SU0FLZXlWYWx1ZT48L0tleVZhbHVlPjxYNTA5RGF0YT48WDUwOUNlcnRpZmljYXRlPk1JSUQvVENDQXVXZ0F3SUJBZ0lRVkFFQkQwL210ZU0weHFjZllpenpTREFOQmdrcWhraUc5dzBCQVFzRkFEQlVNUkl3RUFZRFZRUUREQWxNUTFNdFEwRWdSekV4RlRBVEJnTlZCQW9NREV3dVF5NVRJRU5QTGt4VVJERWFNQmdHQTFVRUNBd1JWRkF1U09HN2t5QkRhTU90SUUxcGJtZ3hDekFKQmdOVkJBWVRBbFpPTUI0WERUSXhNRE13TkRFM01EQXdNRm9YRFRJME1ETXdOVEUyTlRrd01Gb3dUREVxTUNnR0ExVUVBd3doUThPVVRrY2dWRmtnUStHN2xDQlFTT0c2cGs0Z1NESlJJRk5QVEZWVVNVOU9NUjR3SEFZS0NaSW1pWlB5TEdRQkFRd09UVk5VT2pJMU1EQTJOakV4TVRRd2daOHdEUVlKS29aSWh2Y05BUUVCQlFBRGdZMEFNSUdKQW9HQkFLbVNMZG9rS21NOEl1NEJHR2FmUXlaeTRSZXhjQnk4YU93RXZRNGFmTEJlWnJyTTdYVWZxbXdTUzBWN3ZBMmkzRTVYaWpIUm9rcGRTUFhZMFJKM1BRaEUrWlNaL0RXOU5WZjY1aWxvcE5nMHo0VVluRitiQnBnSVJJY0xIRXVVNzV2cGVLRXRhTy9VOEhTeWo1RjVaek4vclhjckFrcFpYMlhqZWZoMDlEbWJBZ01CQUFHamdnRlZNSUlCVVRBTUJnTlZIUk1CQWY4RUFqQUFNQjhHQTFVZEl3UVlNQmFBRkYyQUE2eGlhSkZWVGdxUlFPRlJ5M3FjNHRlSU1GNEdDQ3NHQVFVRkJ3RUJCRkl3VURBckJnZ3JCZ0VGQlFjd0FvWWZhSFIwY0RvdkwyTnliQzVzWTNNdFkyRXVkbTR2YkdOekxXTmhMbU55ZERBaEJnZ3JCZ0VGQlFjd0FZWVZhSFIwY0RvdkwyOWpjM0F1YkdOekxXTmhMblp1TUIwR0ExVWRFUVFXTUJTQkVtaHZZVzVuYUc1blFHZHRZV2xzTG1OdmJUQkFCZ05WSFNVRU9UQTNCZ2dyQmdFRkJRY0RBZ1lJS3dZQkJRVUhBd1FHQ2lzR0FRUUJnamNLQXd3R0Npc0dBUVFCZ2pjVUFnSUdDU3FHU0liM0x3RUJCVEF3QmdOVkhSOEVLVEFuTUNXZ0k2QWhoaDlvZEhSd09pOHZZM0pzTG14amN5MWpZUzUyYmk5c1kzTXRZMkV1WTNKc01CMEdBMVVkRGdRV0JCUlp0dWVuNUVzQVRQQ2xRcmFwUFE1UUpXeFg5VEFPQmdOVkhROEJBZjhFQkFNQ0JlQXdEUVlKS29aSWh2Y05BUUVMQlFBRGdnRUJBR0hwcm1aU2hrQU4zMHpWVDFrV0ZXNmJDdVdOVTR2YW0yaGY4RUhCdzVwWjE0MG04TWJpRU8wU3VBTmdqUnhpRDFQR0YxeUwzU0dncHhRNzJCM3hkaEV3SjZ1NGFTNDYzTUROVldnU1dSbWFDL0JmYjJrMkJKMlE3bTdsUk05NmtRMWFLbTV3TDlETUIyYk9aL0VCekYrM2VpQjNScFJMRlhETHRRcG5qQWpRa2tYWEFaRHgrTkhYYnFhTXIxNVUyUi9PcWoyYmZScUUyTGZDQll3Mkprcmx3b1g4T0FnZmhrcWVoQ0pERVZLTlJmZm9RZC81UDlsSVF2aTZZaGN6TkgrQzNQUlQxV1BuQmg4TW50RWczM2ZkUTI0ZzhPZG5CcjNCaGc1ZzVmUDdaL1pwQWt1c2NTZlJoZTNaMHRNWmdUOWRyUmdaVFpaSkdvV1dJSkZOSHhZPTwvWDUwOUNlcnRpZmljYXRlPjwvWDUwOURhdGE+PC9LZXlJbmZvPjwvU2lnbmF0dXJlPjwvQ0t5RFR1PjwvSW5mb0xvZ2luPg==";
    }
    public class EmailAcceptRepresentative
    {
        public int ID { get; set; }
        public Guid UserID { get; set; }
        public Guid DepartmentID { get; set; }
        public string OrganCode { get; set; }
        public string Certificate { get; set; }
        public string RightToSignFiled { get; set; }  //  Lĩnh vực ngành nghề đc quyền ký đơn
        public string UserCode { get; set; }
    }
    public class AddUserRepresentative
    {
        public Guid DepartmentID { get; set; }
        public string Certificate { get; set; }
        public int Code { get; set; }
        public string RightToSignFiled { get; set; }  //  Lĩnh vực ngành nghề đc quyền ký đơn
        public string UserCode { get; set; }
    }
    public class UpdateUserRepresentative
    {
        public Guid UserID { get; set; }
        public Guid DepartmentID { get; set; }
        public string RightToSignFiled { get; set; }  //  Lĩnh vực ngành nghề đc quyền ký đơn
        public string UserCode { get; set; }
        public int Status { get; set; }
    }
    public class UserInsertInputVm
    {
        public Guid UserID { get; set; }
        [AssertThat("!(ListUserManager == null || ListUserManager.Count == 0)", ErrorMessage = "Vui lòng chọn ít nhất 1 phòng ban, chức vụ!")]
        public List<UserManagerInputVm> ListUserManager { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn nhóm quyền!")]
        public List<int> ListRoleID { get; set; } = new();
        //public List<int> ListFunctionID { get; set; }
        [Required(ErrorMessage = "Bạn chưa nhập username!")]
        [StringLength(30, MinimumLength = 6, ErrorMessage = "Tên đăng nhập tối thiểu 6 ký tự và không vượt quá 30 ký tự!")]
        [RegularExpression(@"^[a-zA-Z0-9._]+$", ErrorMessage = "UserName chứa ký tự không hợp lệ!")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập mật khẩu")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$", ErrorMessage = "Mật khẩu phải tối thiểu tám ký tự, ít nhất một chữ cái viết hoa, một chữ cái viết thường, một số và một ký tự đặc biệt:")]
        public string Password { get; set; }
        public string Avatar { get; set; }
        public string FullName { get; set; }
        //[Range(1, 3, ErrorMessage = "Giới tính không hợp lệ!")]
        public int Sex { get; set; }
        public DateTime? Birthday { get; set; }

        //[Required(ErrorMessage = "Bạn chưa nhập số điện thoại")]
        //[RegularExpression(@"^([0-9]{8,15})\b", ErrorMessage = "Số điện thoại sai định dạng!")]
        public string PhoneNumber { get; set; }

        //[Required(ErrorMessage = "Bạn chưa nhập email")]
        //[RegularExpression(@"^([a-zA-Z0-9_\-\.]+)@([a-zA-Z0-9_\-\.]+)\.([a-zA-Z]{2,5})$", ErrorMessage = "Email sai định dạng!")]
        public string Email { get; set; }
        public Guid? TitleID { get; set; }
        public Guid PositionID { get; set; }
        public string Address { get; set; }
        [Range(1, 2, ErrorMessage = "Loại tài khoản không hợp lệ!")]
        public int AccountType { get; set; }
        public int GuestType { get; set; }
        public string Identification { get; set; }
        public DateTime? IdentificationDateRange { get; set; }
        public string IdentificationIssuedBy { get; set; }
        public int WardID { get; set; }
        public int DistrictID { get; set; }
        public int ProvinceID { get; set; }
        public int Status { get; set; }
        public string Token { get; set; }
        public string TokenName { get; set; }
        public string StateCode { get; set; }
    }
    public class GuestInsertVm
    {
        //[AssertThat("!(ListUserManager == null || ListUserManager.Count == 0)", ErrorMessage = "Vui lòng chọn ít nhất 1 phòng ban, chức vụ!")]
        //public List<UserManagerInputVm> ListUserManager { get; set; }
        //[Required(ErrorMessage = "Vui lòng chọn nhóm quyền!")]
        //public List<int> ListRoleID { get; set; } = new();
        //public List<int> ListFunctionID { get; set; }

        [JsonIgnore]
        public string UserName { get; set; }
        [JsonIgnore]
        public string Password { get; set; }
        public string FullName { get; set; }
        [Range(1, 3, ErrorMessage = "Giới tính không hợp lệ!")]
        public int Sex { get; set; }
        public DateTime? Birthday { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập số điện thoại")]
        [RegularExpression(@"^([0-9]{8,15})\b", ErrorMessage = "Số điện thoại sai định dạng!")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập email")]
        [RegularExpression(@"^([a-zA-Z0-9_\-\.]+)@([a-zA-Z0-9_\-\.]+)\.([a-zA-Z]{2,5})$", ErrorMessage = "Email sai định dạng!")]
        public string Email { get; set; }
        //public Guid? TitleID { get; set; }
        //public Guid PositionID { get; set; }
        public string Address { get; set; }
        //[Range(1, 2, ErrorMessage = "Loại tài khoản không hợp lệ!")]
        public string Identification { get; set; }
        public DateTime? IdentificationDateRange { get; set; }
        public string IdentificationIssuedBy { get; set; }
        public int WardID { get; set; }
        public int DistrictID { get; set; }
        public int ProvinceID { get; set; }
        public int Status { get; set; }
        public bool IsCheckRegister { get; set; }
    }
    public class CompanyInsertVm
    {
        [JsonIgnore]
        public string UserName { get; set; }
        [JsonIgnore]
        public string Password { get; set; }
        public string FullName { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập số điện thoại")]
        [RegularExpression(@"^([0-9]{8,15})\b", ErrorMessage = "Số điện thoại sai định dạng!")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập email")]
        [RegularExpression(@"^([a-zA-Z0-9_\-\.]+)@([a-zA-Z0-9_\-\.]+)\.([a-zA-Z]{2,5})$", ErrorMessage = "Email sai định dạng!")]
        public string Email { get; set; }
        public string Address { get; set; }
        public string TaxCode { get; set; }
        public int WardID { get; set; }
        public int DistrictID { get; set; }
        public int ProvinceID { get; set; }
        public int Status { get; set; }
        public bool IsCheckRegister { get; set; }
    }

    public class UserUpdateInputVm
    {
        public Guid UserID { get; set; }
        [AssertThat("!(ListUserManager == null || ListUserManager.Count == 0)", ErrorMessage = "Vui lòng chọn ít nhất 1 phòng ban, chức vụ!")]
        public List<UserManagerInputVm> ListUserManager { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn nhóm quyền!")]
        public List<int> ListRoleID { get; set; }
        public List<int> ListFunctionID { get; set; }
        [Required(ErrorMessage = "Bạn chưa nhập username!")]
        [StringLength(30, MinimumLength = 6, ErrorMessage = "Tên đăng nhập tối thiểu 6 ký tự và không vượt quá 30 ký tự!")]
        [RegularExpression(@"^[a-zA-Z0-9._]+$", ErrorMessage = "UserName chứa ký tự không hợp lệ!")]
        public string UserName { get; set; }
        [StringLength(30, MinimumLength = 6, ErrorMessage = "Mã nhân viên tối thiểu 6 ký tự và không vượt quá 30 ký tự!")]
        public string UserCode { get; set; }
        public string Avatar { get; set; }
        public string FullName { get; set; }
        //[Range(0, 2, ErrorMessage = "Giới tính không hợp lệ!")]
        public int Sex { get; set; }
        public DateTime? Birthday { get; set; }

        //[Required(ErrorMessage = "Bạn chưa nhập số điện thoại")]
        //[RegularExpression(@"^([0-9]{8,15})\b", ErrorMessage = "Số điện thoại sai định dạng!")]
        public string PhoneNumber { get; set; }

        //[Required(ErrorMessage = "Bạn chưa nhập email")]
        //[RegularExpression(@"^([a-zA-Z0-9_\-\.]+)@([a-zA-Z0-9_\-\.]+)\.([a-zA-Z]{2,5})$", ErrorMessage = "Email sai định dạng!")]
        public string Email { get; set; }
        public string Address { get; set; }
        public int GuestType { get; set; }
        public string Identification { get; set; }
        public DateTime? IdentificationDateRange { get; set; }
        public string IdentificationIssuedBy { get; set; }
        public int WardID { get; set; }
        public int DistrictID { get; set; }
        public int ProvinceID { get; set; }
        public int Status { get; set; }
        public string StateCode { get; set; }
    }

    public class UserManagerInputVm
    {
        public Guid UserID { get; set; }
        public Guid? PositionID { get; set; }
        public Guid? TitleID { get; set; }
        public Guid DepartmentID { get; set; }
    }
    public class ReplacePassword
    {
        [Required(ErrorMessage = "Bạn chưa nhập mật khẩu")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Bạn chưa nhập mật khẩu")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@#$%^&+=!]).{8,}$",
      ErrorMessage = "Mật khẩu phải tối thiểu tám ký tự, ít nhất một chữ cái viết hoa, một chữ cái viết thường, một số và một ký tự đặc biệt:")]
        public string NewPassword { get; set; }
        [Required(ErrorMessage = "Bạn chưa nhập lại mật khẩu")]
        public string ReNewPassword { get; set; }
    }
    public class UserNamePassword
    {
        public Guid UserID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
    public class SearchUpdateRequest : PagingVM
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int Status { get; set; } = 0;
    }
    public class ChangeInfor : PagingVM
    {
        [JsonIgnore]
        public string UserID { get; set; } = string.Empty;
        public string AccountID { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string CertificateField { get; set; } = string.Empty;  // Lĩnh vực ngành nghề theo chứng chỉ
        public string RightToSignFiled { get; set; } = string.Empty; //  Lĩnh vực ngành nghề đc quyền ký đơn
        public string PhoneNumber { get; set; } = string.Empty;
        public int BusinessAreas { get; set; } //Lĩnh vực kinh doanh
        public string FieldRepresentative { get; set; } = string.Empty;//Người đại diện ủy quyền theo lĩnh vực
        public string Landline { get; set; } = string.Empty;
        [JsonIgnore]
        public string Avatar { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        [JsonIgnore]
        public string FullAddress { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime? Birthday { get; set; }
        public int Sex { get; set; }
        public int Status { get; set; }
        public string Position { get; set; } = string.Empty;
        public string Identification { get; set; } = string.Empty;
        public int Nationality { get; set; }
        public string National { get; set; } = string.Empty;
        public string TaxCode { get; set; } = string.Empty;
        public DateTime FoundedYear { get; set; }
        public int WardID { get; set; }
        public int DistrictID { get; set; }
        public int ProvinceID { get; set; }
        public string Fax { get; set; } = string.Empty;
        [Newtonsoft.Json.JsonIgnore]
        [JsonIgnore]
        public int ExternalLoginType { get; set; }
        [JsonIgnore]
        public bool IsLoginFb { get; set; }
        [JsonIgnore]
        public bool IsLoginGg { get; set; }
        public string OrganCode { get; set; } = string.Empty;
        public string OrganName { get; set; } = string.Empty;
        public bool IsDelete { get; set; }
        public string BName { get; set; } = string.Empty;
        public string ForeignName { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        //public string OfficeAddress { get; set; }
        public string BranchAdress { get; set; } = string.Empty;
        public string LegalRepresentative { get; set; } = string.Empty;
        public string Certificate { get; set; } = string.Empty;
        public int BankName { get; set; }                         // tên ngân hàng
        public int BankId { get; set; }                         // id ngân hàng
        public string BankBranch { get; set; } = string.Empty;                // Tên chi nhánh
        public string BankAccountNumber { get; set; } = string.Empty;         // số tài khoản ngân hàng
        public string BankAccountOwner { get; set; } = string.Empty;        // Chủ tài khoản cá nhân
        //public string Token { get; set; } = string.Empty;
        //public string TokenName { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; } = DateTime.Now;
        public DateTime? SolveDate { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public List<Token_VM> Tokens { get; set; }

    }
    public class DetailInfo
    {
        public int AccountType { get; set; }
        public string AccountID { get; set; }
        public string UserID { get; set; }

        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Identification { get; set; }
        public DateTime? Birthday { get; set; }
        public int Sex { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int BankName { get; set; }                         // tên ngân hàng
        public string NameOfBank { get; set; }                         // tên ngân hàng
        public int BankId { get; set; }                         // id ngân hàng

        public string BankBranch { get; set; }                   // Tên chi nhánh
        public string BankAccountNumber { get; set; }           // số tài khoản ngân hàng
        public string BankAccountOwner { get; set; }
        //public string Token { get; set; }
        //public string TokenName { get; set; }
        public string Certificate { get; set; }
        public string OrganCode { get; set; }
        public string OrganName { get; set; }
        public string CertificateField { get; set; }   // Lĩnh vực ngành nghề theo chứng chỉ
        public string RightToSignFiled { get; set; }  //  Lĩnh vực ngành nghề đc quyền ký đơn
        public string TaxCode { get; set; }
        public string ForeignName { get; set; }
        public string ShortName { get; set; }
        public string OfficeAddress { get; set; }
        public string BranchAdress { get; set; }
        public int BusinessAreas { get; set; } //Lĩnh vực kinh doanh
        public string FieldRepresentative { get; set; } //Người đại diện ủy quyền theo lĩnh vực
        public int WardID { get; set; }
        public int DistrictID { get; set; }
        public int ProvinceID { get; set; }
        public string LegalRepresentative { get; set; }
        public string Fax { get; set; }
        public string UrlFile { get; set; }
        public DateTime SolveDate { get; set; }
        public List<Token_VM> Tokens { get; set; }
        public int Status { get; set; }

    }
    public class testVM
    {
        public string Address { get; set; } = "";
        public int WardID { get; set; }
        public int DistricID { get; set; }
        public int ProvinceID { get; set; }
        public int Country { get; set; }
    }

    public class UserExportVM
    {
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string PositionName { get; set; }
        public string Department { get; set; }
        public string Address { get; set; }
        public string StatusName { get; set; }
    }

    public class SearchUserExportVM
    {

    }

    public class UserInforDossier
    {
        public Guid UserID { get; set; }
        public string FullName { get; set; }
        public string Identification { get; set; }
        public DateTime? Birthday { get; set; }
        public int? Sex { get; set; }
        public string Position { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Fax { get; set; }
        public string Address { get; set; }
        public string UserCode { get; set; }
    }
    public class UserRegisterBase
    {
        public string FullName { get; set; }
        public string Identification { get; set; }
        public string PhoneNumber { get; set; }
        public string Fax { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
    }
    public class GetAllUserDirectoryVM : SearchRequestVM
    {
        public int Status { get; set; }
        public int RegionID { get; set; }
        public int AccountType { get; set; }
    }
    public class DirectoryGetAllUserVM
    {
        public Guid UserID { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string FullAddress { get; set; }
        public int WardID { get; set; }
        public int ProvinceID { get; set; }
        public int DistrictID { get; set; }
        public int Status { get; set; }
        public DateTime? Birthday { get; set; }
        public int? Sex { get; set; }
        public string Identification { get; set; }
        public DateTime? IdentificationDateRange { get; set; }
        public string IdentificationIssuedBy { get; set; }
        public bool IsActive { get; set; }
        public string TaxCode { get; set; }
    }
    public class GuestUpdateVm
    {
        public Guid UserID { get; set; }
        public string UserCode { get; set; }
        public string Avatar { get; set; }
        public string FullName { get; set; }
        //[Range(1, 3, ErrorMessage = "Giới tính không hợp lệ!")]
        public int Sex { get; set; }
        public DateTime? Birthday { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập số điện thoại")]
        [RegularExpression(@"^([0-9]{8,15})\b", ErrorMessage = "Số điện thoại sai định dạng!")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập email")]
        [RegularExpression(@"^([a-zA-Z0-9_\-\.]+)@([a-zA-Z0-9_\-\.]+)\.([a-zA-Z]{2,5})$", ErrorMessage = "Email sai định dạng!")]
        public string Email { get; set; }
        public string Address { get; set; }
        [Range(2, 3, ErrorMessage = "Loại tài khoản không hợp lệ!")]
        public int AccountType { get; set; }
        public string Identification { get; set; }
        public DateTime? IdentificationDateRange { get; set; }
        public string IdentificationIssuedBy { get; set; }
        public int WardID { get; set; }
        public int DistrictID { get; set; }
        public int ProvinceID { get; set; }
        public int Status { get; set; }
    }
    public class DuyetDangKy
    {
        public string UserName { get; set; }
        public string PassWord { get; set; }
        public string FullName { get; set; }
    }
    public class CountListNumber
    {
        public string Name { get; set; }
        public int Number { get; set; }
        public int Type { get; set; }
    }
    public class ForgotPassword
    {
        public string Url {  get; set; }

    }
}

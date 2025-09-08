using STM.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class UserLogin
{
    [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
    [StringLength(32, ErrorMessage = "Tên đăng nhập quá dài")]
    public string Username { get; set; }
    [Required(ErrorMessage = "Mật khẩu không được để trống")]
    public string Password { get; set; }
}
public class UserRegister
{
    [Required(ErrorMessage = "Họ và tên không được để trống")]
    //[StringLength( 50,MinimumLength =10, ErrorMessage = "Họ và tên phải từ 10 - 50 kí tự ")]
    public string FullName { get; set; }
    public List<string> ImgCccd { get; set; } // ảnh căn cước công dân
    public DateTime? Birthday { get; set; }
    public string Identification { get; set; }                                       // CMT / CCCD
    public string CertificateField { get; set; }   // Lĩnh vực ngành nghề theo chứng chỉ
    public string RightToSignFiled { get; set; }  //  Lĩnh vực ngành nghề đc quyền ký đơn
    public int Sex { get; set; }

    [Required(ErrorMessage = "Số điện thoại không được để trống")]
    [RegularExpression(@"^[0-9]{8,15}$", ErrorMessage = "số điện thoại không hợp lệ.")]
    public string PhoneNumber { get; set; }

    [Required(ErrorMessage = "Chưa nhập {0}")]
    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "{0} không hợp lệ")]
    public string Email { get; set; }
    public string Address { get; set; }
    public int ProvinceID { get; set; }
    public int DistrictID { get; set; }
    public int WardID { get; set; }
    public int AccountType { get; set; }
    public string Certificate { get; set; }
    public string OrganCode { get; set; }
    public string OrganName { get; set; }
    public string Token { get; set; }
    public string TokenName { get; set; }
    public string? Base64Content { get; set; } = "PEluZm9Mb2dpbj48Q3JlYXRlRGF0ZT4yMDIzLTA4LTI4VDE1OjU1OjM4KzA3OjAwPC9DcmVhdGVEYXRlPjxDS3lEVHU+PFNpZ25hdHVyZSB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC8wOS94bWxkc2lnIyI+PFNpZ25lZEluZm8+PENhbm9uaWNhbGl6YXRpb25NZXRob2QgQWxnb3JpdGhtPSJodHRwOi8vd3d3LnczLm9yZy9UUi8yMDAxL1JFQy14bWwtYzE0bi0yMDAxMDMxNSIgLz48U2lnbmF0dXJlTWV0aG9kIEFsZ29yaXRobT0iaHR0cDovL3d3dy53My5vcmcvMjAwMC8wOS94bWxkc2lnI3JzYS1zaGExIiAvPjxSZWZlcmVuY2UgVVJJPSIiPjxUcmFuc2Zvcm1zPjxUcmFuc2Zvcm0gQWxnb3JpdGhtPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwLzA5L3htbGRzaWcjZW52ZWxvcGVkLXNpZ25hdHVyZSIgLz48VHJhbnNmb3JtIEFsZ29yaXRobT0iaHR0cDovL3d3dy53My5vcmcvVFIvMjAwMS9SRUMteG1sLWMxNG4tMjAwMTAzMTUiIC8+PC9UcmFuc2Zvcm1zPjxEaWdlc3RNZXRob2QgQWxnb3JpdGhtPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwLzA5L3htbGRzaWcjc2hhMSIgLz48RGlnZXN0VmFsdWU+WUNpNzJmM1JsSHJROXg3Q2dqVExqVnQyQ3VNPTwvRGlnZXN0VmFsdWU+PC9SZWZlcmVuY2U+PC9TaWduZWRJbmZvPjxTaWduYXR1cmVWYWx1ZT5rNTlncXpIdUxqS1lxaEE0Y3pnUU5WbGxoMG96L1QwTkhNcGJtUlJXMVIyemRYQnU3R0c4aGZSVWRFc2NvekFJT2FyTE1BUW9iSWVaeXBVeVhvbWtleGNtZ2l5aXFtNlA3YnZqaGh6KzQ2MUl3eEQzYmZOSXFJaUk1R2RZaWhIRSszL2xxMDBEaUVFTG94ajMwQ2cxMWpCQ1d5VEFJd0RRSTY1a0NteXE1ajQ9PC9TaWduYXR1cmVWYWx1ZT48S2V5SW5mbz48S2V5TmFtZT5QdWJsaWMga2V5IG9mIGNlcnRpZmljYXRlPC9LZXlOYW1lPjxLZXlWYWx1ZT48UlNBS2V5VmFsdWU+PE1vZHVsdXM+cVpJdDJpUXFZendpN2dFWVpwOURKbkxoRjdGd0hMeG83QVM5RGhwOHNGNW11c3p0ZFIrcWJCSkxSWHU4RGFMY1RsZUtNZEdpU2wxSTlkalJFbmM5Q0VUNWxKbjhOYjAxVi9ybUtXaWsyRFRQaFJpY1g1c0dtQWhFaHdzY1M1VHZtK2w0b1Mxbzc5VHdkTEtQa1hsbk0zK3RkeXNDU2xsZlplTjUrSFQwT1pzPTwvTW9kdWx1cz48RXhwb25lbnQ+QVFBQjwvRXhwb25lbnQ+PC9SU0FLZXlWYWx1ZT48L0tleVZhbHVlPjxYNTA5RGF0YT48WDUwOUNlcnRpZmljYXRlPk1JSUQvVENDQXVXZ0F3SUJBZ0lRVkFFQkQwL210ZU0weHFjZllpenpTREFOQmdrcWhraUc5dzBCQVFzRkFEQlVNUkl3RUFZRFZRUUREQWxNUTFNdFEwRWdSekV4RlRBVEJnTlZCQW9NREV3dVF5NVRJRU5QTGt4VVJERWFNQmdHQTFVRUNBd1JWRkF1U09HN2t5QkRhTU90SUUxcGJtZ3hDekFKQmdOVkJBWVRBbFpPTUI0WERUSXhNRE13TkRFM01EQXdNRm9YRFRJME1ETXdOVEUyTlRrd01Gb3dUREVxTUNnR0ExVUVBd3doUThPVVRrY2dWRmtnUStHN2xDQlFTT0c2cGs0Z1NESlJJRk5QVEZWVVNVOU9NUjR3SEFZS0NaSW1pWlB5TEdRQkFRd09UVk5VT2pJMU1EQTJOakV4TVRRd2daOHdEUVlKS29aSWh2Y05BUUVCQlFBRGdZMEFNSUdKQW9HQkFLbVNMZG9rS21NOEl1NEJHR2FmUXlaeTRSZXhjQnk4YU93RXZRNGFmTEJlWnJyTTdYVWZxbXdTUzBWN3ZBMmkzRTVYaWpIUm9rcGRTUFhZMFJKM1BRaEUrWlNaL0RXOU5WZjY1aWxvcE5nMHo0VVluRitiQnBnSVJJY0xIRXVVNzV2cGVLRXRhTy9VOEhTeWo1RjVaek4vclhjckFrcFpYMlhqZWZoMDlEbWJBZ01CQUFHamdnRlZNSUlCVVRBTUJnTlZIUk1CQWY4RUFqQUFNQjhHQTFVZEl3UVlNQmFBRkYyQUE2eGlhSkZWVGdxUlFPRlJ5M3FjNHRlSU1GNEdDQ3NHQVFVRkJ3RUJCRkl3VURBckJnZ3JCZ0VGQlFjd0FvWWZhSFIwY0RvdkwyTnliQzVzWTNNdFkyRXVkbTR2YkdOekxXTmhMbU55ZERBaEJnZ3JCZ0VGQlFjd0FZWVZhSFIwY0RvdkwyOWpjM0F1YkdOekxXTmhMblp1TUIwR0ExVWRFUVFXTUJTQkVtaHZZVzVuYUc1blFHZHRZV2xzTG1OdmJUQkFCZ05WSFNVRU9UQTNCZ2dyQmdFRkJRY0RBZ1lJS3dZQkJRVUhBd1FHQ2lzR0FRUUJnamNLQXd3R0Npc0dBUVFCZ2pjVUFnSUdDU3FHU0liM0x3RUJCVEF3QmdOVkhSOEVLVEFuTUNXZ0k2QWhoaDlvZEhSd09pOHZZM0pzTG14amN5MWpZUzUyYmk5c1kzTXRZMkV1WTNKc01CMEdBMVVkRGdRV0JCUlp0dWVuNUVzQVRQQ2xRcmFwUFE1UUpXeFg5VEFPQmdOVkhROEJBZjhFQkFNQ0JlQXdEUVlKS29aSWh2Y05BUUVMQlFBRGdnRUJBR0hwcm1aU2hrQU4zMHpWVDFrV0ZXNmJDdVdOVTR2YW0yaGY4RUhCdzVwWjE0MG04TWJpRU8wU3VBTmdqUnhpRDFQR0YxeUwzU0dncHhRNzJCM3hkaEV3SjZ1NGFTNDYzTUROVldnU1dSbWFDL0JmYjJrMkJKMlE3bTdsUk05NmtRMWFLbTV3TDlETUIyYk9aL0VCekYrM2VpQjNScFJMRlhETHRRcG5qQWpRa2tYWEFaRHgrTkhYYnFhTXIxNVUyUi9PcWoyYmZScUUyTGZDQll3Mkprcmx3b1g4T0FnZmhrcWVoQ0pERVZLTlJmZm9RZC81UDlsSVF2aTZZaGN6TkgrQzNQUlQxV1BuQmg4TW50RWczM2ZkUTI0ZzhPZG5CcjNCaGc1ZzVmUDdaL1pwQWt1c2NTZlJoZTNaMHRNWmdUOWRyUmdaVFpaSkdvV1dJSkZOSHhZPTwvWDUwOUNlcnRpZmljYXRlPjwvWDUwOURhdGE+PC9LZXlJbmZvPjwvU2lnbmF0dXJlPjwvQ0t5RFR1PjwvSW5mb0xvZ2luPg==";
    public List<Token_VM> Tokens { get; set; }
}
public class BussinessRegister
{
    [Required(ErrorMessage = "Tên tổ chức không được để trống")]
    [StringLength(250, MinimumLength = 6, ErrorMessage = "Tên doanh nghiệp phải từ {2} - {1} kí tự ")]
    public string AccountName { get; set; }
    public List<string> ImgReBusiness { get; set; } // ảnh đăng ký kinh doanh

    public string PhoneNumber { get; set; }
    //[Required(ErrorMessage = "{0} không được để trống")]
    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "{0} không hợp lệ")]
    public string Email { get; set; }
    public string TaxCode { get; set; }
    public string Address { get; set; }
    public int ProvinceID { get; set; }
    public int DistrictID { get; set; }
    public int WardID { get; set; }
    public string OrganCode { get; set; }
    public string OrganName { get; set; }
    public string ForeignName { get; set; }
    public string ShortName { get; set; }
    //public string OfficeAddress { get; set; }
    public string BranchAddress { get; set; }
    public int BusinessAreas { get; set; } //lĩnh vực kinh doanh
    public string FieldRepresentative { get; set; } //Người đại diện đc ủy quyền theo lĩnh vực
    public string LegalRepresentative { get; set; }
    public string Fax { get; set; }
    public int AccountType { get; set; }
    public string Position { get; set; }
    public string SecondEmail { get; set; }
    public string Landline { get; set; }
    public DateTime FoundedYear { get; set; }
    public string Token { get; set; }
    public string TokenName { get; set; }
    public List<Token_VM> Tokens { get; set; }

}

public class ForgotPasswordRequest
{
    public string CodeVerify { get; set; }

}
public class CheckEmail
{
    [RegularExpression(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$",
    ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; }
    public string Username { get; set; }

}
public class TimeOutMessage
{
    public string Message { get; set; }
    public int TimeOut { get; set; }
}
public class ChangePassword
{
    public string CodeVerify { get; set; }
    [Required(ErrorMessage = "Bạn chưa nhập mật khẩu")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
   ErrorMessage = "Mật khẩu phải tối thiểu tám ký tự, ít nhất một chữ cái viết hoa, một chữ cái viết thường, một số và một ký tự đặc biệt:")]
    public string Password { get; set; }

    [Required(ErrorMessage = "Bạn chưa nhập lại mật khẩu")]
    [Compare("Password", ErrorMessage = "Mật khẩu không trùng khớp")]
    public string RePassword { get; set; }
}
public class UserIDExpiredDate
{
    public Guid UserID { get; set; }
    public DateTime ExpiredDate { get; set; }
}
public class ImgDefault
{
    public string FileUrl { get; set; }
    public string AccountName { get; set; }
}
public class AccountRegisterVM
{
    public string Address { get; set; }
    public int DistrictID { get; set; }
    public int WardID { get; set; }
    public int ProvinceID { get; set; }
    public DateTime IssueDate { get; set; }
    public string IssuedBy { get; set; }
    public string BusinessLicenseCode { get; set; }
    public string Website { get; set; }
    public string Fax { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string CompanyName { get; set; }
    [JsonIgnore]
    public string AccountID { get; set; }
    //Người đại diện
    public string FullNameRepresent { get; set; }
    public string PositionName { get; set; }
    public DateTime IssueDateRepresent { get; set; }
    public string IssuedByRepresent { get; set; }
    public string CitizenID { get; set; }
    public string AddressRepresent { get; set; }
    public string CaptCha { get; set; }
    public string Organ { get; set; }
}
public class CaptchaVM
{
    [JsonIgnore]
    public Guid CaptchaID { get; set; }
    [Newtonsoft.Json.JsonIgnore]
    public string CodeCaptcha { get; set; }
    public string Img { get; set; }
    [Newtonsoft.Json.JsonIgnore]
    public DateTime Duration { get; set; }
}
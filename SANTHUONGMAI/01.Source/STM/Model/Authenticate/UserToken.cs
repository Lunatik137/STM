using System;

public class UserToken
{
    public Guid ID { get; set; }

    public Guid UserID { get; set; }

    public Guid AccountID { get; set; }
    public Guid? DepartmentID { get; set; }

    public string Avatar { get; set; }
    public string Username { get; set; }
    public string FullName { get; set; }
    public string Position { get; set; }
    public DateTime? Birthday { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public int WardID { get; set; }
    public int Sex { get; set; }
    public int DistrictID { get; set; }
    public int ProvinceID { get; set; }
    public string Address { get; set; }
    public string Identification { get; set; }
    public string Fax { get; set; }
    public bool IsRememberPassword { get; set; }
    public string Token { get; set; }
    public DateTime ExpiredDate { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime TimeUpdateExpiredDateToDB { get; set; }

    //public string Language { get; set; }
    public string IpAddress { get; set; }
    public string Certificate { get; set; }
    public int AccountType { get; set; }

    //public string FileUrl { get; set; }
    public string AccountName { get; set; }
    public int RoleType { get; set; }
    public string FullAddress { get; set; }
    public bool IsFirstLogin { get; set; }
    public string OrganCode { get; set; }
    public string RightToSignFiled { get; set; }
    public string CertificateField { get; set; }
    public string RoleName { get; set; }
    public string StateCode { get; set; }
    public string SystemDate { get; set; }
}

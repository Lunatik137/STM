using Newtonsoft.Json;
using System;

public class Users
{
    [JsonIgnore]
    public Guid UserID { get; set; }
    public Guid AccountID { get; set; }
    public Guid? DepartmentID { get; set; }
    public string UserName { get; set; }
    public string FullName { get; set; }
    public string Avatar { get; set; }
    public string PhoneNumber { get; set; }
    public int WardID { get; set; }
    public int DistrictID { get; set; }
    public int ProvinceID { get; set; }
    public int Sex { get; set; }
    public string Identification { get; set; }
    public string Address { get; set; }
    public string Position { get; set; }
    public string Email { get; set; }
    public DateTime? Birthday { get; set; }
    public string Fax { get; set; }
    public string Mobile { get; set; }
    [JsonIgnore]
    public string Password { get; set; }
    public bool IsDelete { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime LastUpdate { get; set; }
    public long ParentId { get; set; }
    public int AccountType { get; set; }
    public int RoleType { get; set; }
    public string FileUrl { get; set; }
    public string AccountName { get; set; }
    public string FullAddress { get; set; }
    public bool IsFirstLogin { get; set; }
    public int IsStatus { get; set; }
    public int Status { get;set; }
    public string OrganCode { get; set; }
    public string RightToSignFiled { get; set; }
    public string CertificateField { get; set; }
    public int IsCheckRegister { get; set; }
    public string RoleName { get; set; }
    public string StateCode { get; set; }
}

public class ThongTinXuatHoaDon
{
    public string CustomerName { get; set; }
    public string CustomerTaxcode { get; set; }
    public string CustomerAddress { get; set; }
    public string CustomerEmail { get; set; }
}


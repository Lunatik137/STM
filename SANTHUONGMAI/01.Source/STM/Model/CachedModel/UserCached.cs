using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace STM.Model.CachedModel
{
    public class UserCached
    {
        public Guid UserID { get; set; }
        public int AccountType { get; set; }
        public string UserName { get; set; }
        public string UserCode { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string OrganCode { get; set; }
        public string FullNameNoMark { get; set; }
        public int Sex { get; set; }
        public string SexName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Avatar { get; set; }
        public DateTime? Birthday { get; set; }
        public string Address { get; set; }
        public string Identification { get; set; }
        public DateTime? IdentificationDateRange { get; set; }
        public string IdentificationIssuedBy { get; set; }
        public int VillageID { get; set; }
        public int WardID { get; set; }
        public int DistrictID { get; set; }
        public int ProvinceID { get; set; }
        public int Type { get; set; }
        public int Status { get; set; }
        public string Certificate { get; set; }
        public bool IsActive { get; set; }
        public int GuestType { get; set; }
        public string CertificateField { get; set; }   // Lĩnh vực ngành nghề theo chứng chỉ
        public string RightToSignFiled { get; set; }  //  Lĩnh vực ngành nghề đc quyền ký đơn
        public string GuestTypeName { get; set; }
        public List<UserRoleCached> ListRole { get; set; }
        public List<UserManagerCached> ListUserManager { get; set; }

        // Lưu cache -> nhưng lúc lấy ra gộp lại
        public Guid PositionID { get; set; }
        public Guid DepartmentID { get; set; }
        public Guid DepartmentParentID { get; set; }
        public Guid? TitleID { get; set; }
        public string PositionName { get; set; }
        public string DepartmentName { get; set; }
        [JsonIgnore]
        public string RoleID { get; set; }
        public List<string> ListRoleID { get; set; }
        public List<string> RoleName { get; set; }
        public string TitleName { get; set; }
    }

    public class UserRoleCached
    {
        public string RoleID { get; set; }
        public string RoleName { get; set; }
        public int Type { get; set; }
    }

    public class UserManagerCached
    {
        public Guid DepartmentID { get; set; }
        public Guid DepartmentParentID { get; set; }
        public Guid PositionID { get; set; }
        public Guid? TitleID { get; set; }
        public string PositionName { get; set; }
        public string DepartmentName { get; set; }
        public string TitleName { get; set; }
    }
}

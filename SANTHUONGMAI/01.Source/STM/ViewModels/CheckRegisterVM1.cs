using System;
using System.Collections.Generic;

namespace STM.ViewModels
{
    public class CheckRegisterVM1
    {
    }
    public class SearchRegister : SearchRequestVM
    {
        public int AccountType { get; set; }
        public int Type { get; set; }
    }
    public class CheckUserVM
    {
        public Guid UserID { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public DateTime? Birthday { get; set; }
        public string Identification { get; set; }
        public int Sex { get; set; }
        public string PhoneNumber { get; set; }
        public string CertificateField { get; set; }   // Lĩnh vực ngành nghề theo chứng chỉ
        public string RightToSignFiled { get; set; }  //  Lĩnh vực ngành nghề đc quyền ký đơn
        public string Email { get; set; }
        public int ProvinceID { get; set; }
        public int DistrictID { get; set; }
        public int WardID { get; set; }
        public int Nationality { get; set; }
        public string National { get; set; }
        public string Address { get; set; }
        public string FullAddress { get; set; }
        public DateTime CreateDate { get; set; }
        public bool IsCheckRegister { get; set; }
        public int Status { get; set; }
        public string Certificate { get; set; }
        public string OrganCode { get; set; }
        public string OrganName { get; set; }
        public string ImgCccds { get; set; }
        public string[] ImgCccd { get; set; }

    }
    public class CancelUser
    {
        public List<Guid> UserID { get; set; }
        public int Type { get; set; }
        public string Reason { get; set; }
    }
    public class CheckOrganVM
    {
        public Guid AccountID { get; set; }
        public string AccountName { get; set; }
        public string TaxCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public int ProvinceID { get; set; }
        public int DistrictID { get; set; }
        public int WardID { get; set; }
        public int Nationality { get; set; }
        public string National { get; set; }
        public string Address { get; set; }
        public int BusinessAreas { get; set; } // lĩnh vự kinh doanh
        public string FieldRepresentative { get; set; }// người đại diện đc ủy quyền the lĩnh vực
        public string FullAddress { get; set; }
        public Guid UserID { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public DateTime CreateDate { get; set; }
        public bool IsCheckRegister { get; set; }
        public int Status { get; set; }
        public string OrganCode { get; set; }
        public string OrganName { get; set; }
        public string ForeignName { get; set; }
        public string ShortName { get; set; }
        //public string OfficeAddress { get; set; }
        public string BranchAdress { get; set; }
        public string LegalRepresentative { get; set; }
        public string Fax { get; set; }
        public string Position { get; set; }
        public string SecondEmail { get; set; }
        public string Landline { get; set; }
        public DateTime FoundedYear { get; set; }
        public string ImgReBusinesses { get; set; }
        public string[] ImgReBusiness { get; set; }
    }
    public class ApproveUser
    {
        public Guid UserID { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public bool IsCheckRegister { get; set; }
        public string OrganCode { get; set; }
        public string Identification { get; set; }
        public int AccountType { get; set; }
        public string TaxCode { get; set; }
        public int RegistedTaxCode { get; set; }
    }
}

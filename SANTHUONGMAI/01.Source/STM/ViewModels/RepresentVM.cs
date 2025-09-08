using System;
using System.Collections.Generic;
using System.Dynamic;

namespace STM.ViewModels
{
    public class RepresentVM
    {
        public int RepresentID { get; set; }
        public string FullName { get; set; }
    }

    public class RepresentListVM
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public string TextSearch { get; set; }
        public int Status { get; set; }
    }
    public class RepresentPersonListVM
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public string TextSearch { get; set; }
        public string Organize { get; set; }
        public int IsNull { get; set; }

    }

    public class InsertRepresentOrganVM
    {
        public int RepresentID { get; set; }
        public string Organize { get; set; }
        public string FullName { get; set; }
        public string TradingName { get; set; }
        public string AbbreviatedName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string LegalRepresentative { get; set; }
        public string AddressBranch { get; set; }
        public string AddressOffice { get; set; }
        public string BusiNessLocation { get; set; }
        public int AuthorizedUserField { get; set; }
        public int BusinessAreas { get; set; }
        public string TaxCode { get; set; }
        public string OrganizationalRepresentative { get; set; }
        public string AuthorizedRepresentative { get; set; }
        public int RepresentativeNumber { get; set; }
    }

    public class RepresentOrganVM
    {
        public int RepresentID { get; set; }
        public string Organize { get; set; }
        public string FullName { get; set; }
        public string TradingName { get; set; }
        public string AbbreviatedName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string LegalRepresentative { get; set; }
        public string OrganizationalRepresentative { get; set; }
        public int RepresentativeNumber { get; set; }
        public string AuthorizedRepresentative { get; set; }
        public string AddressBranch { get; set; }
        public string AddressOffice { get; set; }
        public string BusiNessLocation { get; set; }
        public int AuthorizedUserField { get; set; }
        public int BusinessAreas { get; set; }
        public int Status { get; set; }
        public string TaxCode { get; set; }
        public int IsDelete { get; set; }
    }
    public class RepresentOrganFilterVM
    {
        public string Organize { get; set; }
        public string FullName { get; set; }
    }
    public class UpdateRepresentOrganVM
    {
        public int RepresentID { get; set; }
        public string Organize { get; set; }
        public string FullName { get; set; }
        public string TradingName { get; set; }
        public string AbbreviatedName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string LegalRepresentative { get; set; }
        public string AddressBranch { get; set; }
        public string AddressOffice { get; set; }
        public string BusiNessLocation { get; set; }
        public int AuthorizedUserField { get; set; }
        public int BusinessAreas { get; set; }
        public string TaxCode { get; set; }
        public string OrganizationalRepresentative { get; set; }
        public string AuthorizedRepresentative { get; set; }
        public int RepresentativeNumber { get; set; }
        public int IsDelete { get; set; }
    }

    public class InsertUpdate_RepresentPersonVM
    {
        public int ID { get; set; }
        public int RepresentID { get; set; }        //Mã đại diện
        public string Organize { get; set; }        //Mã tổ chức
        public string FullName { get; set; }        
        public string Career { get; set; }
        public string CertificateNumber { get; set; }   // số chứng chỉ
        public DateTime Birthday { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public int AuthorizedUserField { get; set; }    //Lĩnh vực cá nhân được ủy quyền
        public int BusinessAreas { get; set; }          //Lĩnh vực hành nghề/ kinh doanh tổ chức
        public bool IsDelete { get; set; }
        public bool Status { get; set; }
    }
    public class Represent_VM
    {
        public int RepresentID { get; set; }
        public string Taxcode { get; set; }
    }
    public class Token_VM
    {
        public string ID { get; set; }
        public string UserID { get; set; }
        public string FullName { get; set; }
        public string RepresentID { get; set;}
        public string SubjectDN { get; set; }        // Chủ thể CTS
        public string SerialNumber { get; set; }    // Số serial
        public string ca_name { get; set; }    // Tổ chức cấp
        public string cert_data { get; set; }       // chữ kí số
        public string TokenName { get; set; }   // tên chữ kí số
        public DateTime EffDate { get; set; }   // Ngày bắt đầu có hiệu lực
        public DateTime ExpDate { get; set; }    //Ngày hết hạn
        public int Type { get; set; }       //Loại chữ ký số 1.USB Token 2. Remote
        public string user_id { get;set; }
        public int Status { get; set; }
        public string ca_cert { get; set; }
        public string root_cert { get; set; }
        public string Email { get; set; }
        public string IssuerDN { get; set; }
        public dynamic ButtonShow { get; set; } = new ExpandoObject();
        public string DocUrl { get; set; }
    }
    public class RepresentOrganize 
    {
        public int ID { get; set; }
        public string FullName { get; set; }
        public int RepresentID { get;set; }     //Mã đại diện
        public string Organize { get; set; }    //Mã tổ chức
        public bool Status { get; set; }        // Trạng thái
        public bool IsDelete { get; set; }
    }
    public class GetDossierRepresent
    {
        public int ID { get;set; }
        public string DossierID { get; set; }
        public int RepresentID { get; set; }     //Mã đại diện
    }

    public class GetlistPerson_GuestVM
    {
        public string Organize { get; set; } 
    }
    public class DeleteRepresent
    {
        public int RepresentID { get; set; }
    }
    public class GetListSignUser
    {
        public string DossierCateID { get; set; }
    }
    public class ConfirmToken
    {
        public List<string> ID { get; set; }
        public int Status { get; set; }
        public string Reason { get; set; }
    }
    public class GetListCertificate : PagingVM
    {
        public int AccountType { get; set; }
        public int Status { get; set; }
    }
}

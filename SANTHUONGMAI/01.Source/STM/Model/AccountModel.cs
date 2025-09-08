using System;

namespace STM.Model
{
    public class AccountModel
    {
        public Guid AccountID { get; set; }
        public Guid FileAvatar { get; set; }
        public string AccountName { get; set; }
        public string Representative { get; set; }
        public string Position { get; set; }
        public string TaxCode { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string FaxNumber { get; set; }
        public int ProvinceID { get; set; }
        public int DistrictID { get; set; }
        public int WardID { get; set; }
        public string Address { get; set; }
        public bool IsDelete { get; set; }
        public DateTime UpdateTime { get; set; }
        public DateTime CreateDate { get; set; }
        public Guid CreaterUser { get; set; }
        public string WTNote { get; set; }
        public string WTAnalysisDepartment { get; set; }
        public string WTSignerPowers { get; set; }
        public string WTSignerPosition { get; set; }
        public string EMNote { get; set; }
        public string EMAnalysisDepartment { get; set; }
        public string EMSignerPowers { get; set; }
        public string EMSignerPosition { get; set; }
        public Guid FileLicense { get; set; }
        public Guid FileWTCertification { get; set; }
        public Guid FileEMCertification { get; set; }
        public string FileADWTSignature { get; set; }
        public Guid FileWTSignature { get; set; }
        public string FileEMADSignature { get; set; }
        public Guid FileEMSignature { get; set; }
        public string UserID { get; set; }
    }
}

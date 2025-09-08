using System;
using System.ComponentModel;

namespace STM.ViewModels
{
    public class SearchRequestVM
    {
        [DefaultValue(50)]
        public int PageSize { get; set; } = 50;

        [DefaultValue(1)]
        public int CurrentPage { get; set; } = 1;

        [DefaultValue("")]
        public string TextSearch { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class TraCuuDonVM : SearchRequestVM
    {
        [DefaultValue("")]
        public string ProfileCode { get; set; } = string.Empty;
        [DefaultValue("")]
        public string OwnerName { get; set; } = string.Empty;
        [DefaultValue("")]
        public string VBBHLQ { get; set; } = string.Empty;
        [DefaultValue("")]
        public string DossierRelative { get; set; } = string.Empty;
        public int RepresentID { get; set; } = 0;
        [DefaultValue("")]
        public string DonVi { get; set; } = string.Empty;
        [DefaultValue("")]
        public string DossierCateID { get; set; } = string.Empty;
        public int TypeGet { get; set; } = 0;
        public int HinhThucNop { get; set; } = 0;
        public int PaymentStatus { get; set; } = 0;
    }

    public class PagingVM
    {
        public int PageSize { get; set; } = 20;
        public int CurrentPage { get; set; } = 1;
        public int Start => CurrentPage <= 1 ? 0 : (CurrentPage - 1) * PageSize;
        [DefaultValue("")]
        public string TextSearch { get; set; } = string.Empty;
    }
}

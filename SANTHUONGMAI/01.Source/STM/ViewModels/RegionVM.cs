using System.ComponentModel.DataAnnotations;

namespace STM.ViewModels
{
    public class RegionVm
    {
        public int RegionID { get; set; }
        public int ParentID { get; set; }
        public string RegionName { get; set; }
        public int RegionLevel { get; set; }
        public int Order { get; set; }
    }

    public class RegionInputVm
    {
        public int RegionID { get; set; }
        public int ParentID { get; set; }
        [Required(ErrorMessage = "Yêu cầu nhập tên khu vực")]
        public string RegionName { get; set; } = string.Empty;
    }

}

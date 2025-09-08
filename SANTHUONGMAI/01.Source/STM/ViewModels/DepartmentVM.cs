using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace STM.ViewModels
{
    public class DepartmentInputVm
    {
        public Guid DepartmentID { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Tên DepartmentParentId không cho phép NULL/Empty")]
        public Guid DepartmentParentID { get; set; }

        [Required(ErrorMessage = "Tên đơn vị không được để trống")]
        public string DepartmentName { get; set; }
        public bool IsRepresent { get; set; } // nếu là true và isdelete = 1 thì là phòng ban của người đại diện
        public string StateCode { get; set; }
    }

    public class DepartmentInputGetListUserVm
    {
        public Guid DeptID { get; set; } = Guid.Empty;
        public Guid PositionID { get; set; } = Guid.Empty;
        public string SearchText { get; set; } = string.Empty;
        [DefaultValue(20)]
        public int PageSize { get; set; }
        [DefaultValue(1)]
        public int CurrentPage { get; set; }
        public bool IsActive { get; set; } = true;
    }
}

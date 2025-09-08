using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace STM.ViewModels
{
    public class RoleVM
    {
        public long RoleId { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public bool IsDelete { get; set; }
        public string LastUpdate { get; set; }
        public string RoleType { get; set; }
        public int Type { get; set; }

        [JsonIgnore]
        public string ListFunctionId { set { ListFunction = value.Split(',').Select(long.Parse).ToList(); ListFunction ??= new(); } }

        public List<long> ListFunction { get; set; }
    }

    public class CreateUpdateRole
    {
        [Range(0, int.MaxValue, ErrorMessage = "ID nhóm quyền không hợp lệ")]
        public int RoleID { get; set; }
        [Required(ErrorMessage = "Bạn chưa nhập tên nhóm quyền")]
        [MaxLength(250, ErrorMessage = "Tên nhóm quyền lớn hơn 250 kí tự")]
        public string RoleName { get; set; }
        [Required(ErrorMessage = "Bạn chưa chọn loại nhóm quyền")]
        [Range(1, int.MaxValue, ErrorMessage = "Loại nhóm quyền không hợp lệ")]
        public int RoleType { get; set; }
        [MaxLength(250, ErrorMessage = "Mô tả lớn hơn 250 kí tự")]
        public string Description { get; set; }
        public List<long> ListFuntionID { get; set; }
        public List<Guid> ListUserID { get; set; } = new();
        public bool IsActive { get; set; }

        public List<Guid> ListCategoryPost { get; set; }
    }

    public class RoleGetListVM : SearchRequestVM
    {
        public bool IsActive { get; set; }
    }
}

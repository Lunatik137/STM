using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace STM.ViewModels
{
    public class RoleGetListVm : SearchRequestVM
    {
        public bool IsActive { get; set; }
    }
    public class RoleModel
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public int RoleType { get; set; }
        public string Description { get; set; }
        public bool IsDelete { get; set; }
        public string AccountId { get; set; }
        public int CategoryId { get; set; }
        public string Identity { get; set; }
        public int Type { get; set; }
        public string FunctionCategoryName { get; set; }
        public int FunctionId { get; set; }
        public string FunctionName { get; set; }
        public string ApiUrl { get; set; }
        public string ButtonShow { get; set; }
        public bool IsChecked { get; set; }
        public int Order { get; set; }
    }

    public class RoleVm
    {
        public long RoleID { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public bool IsDelete { get; set; }
        public string LastUpdate { get; set; }
        public string RoleType { get; set; }
        public int Type { get; set; }

        [JsonIgnore]
        public string ListFunctionId { set { ListFunction = value.Split(',').Select(long.Parse).ToList(); ListFunction ??= new(); } }

        public List<long> ListFunction { get; set; } = new();
    }

    public class RoleTypeVM
    {
        public long RoleID { get; set; }
        public string RoleName { get; set; }
    }
}

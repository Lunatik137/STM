using System;

namespace STM.Model.CachedModel
{
    public class RoleCached
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public int Type { get; set; }
        public string RoleType { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}

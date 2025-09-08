using System;

namespace STM.Model.CachedModel
{
    public class DepartmentCached
    {
        public Guid DepartmentID { get; set; }
        public Guid DepartmentParentID { get; set; }
        public string DepartmentName { get; set; }
        public string StateCode { get; set; }
        public int Level { get; set; }
        public Guid CreateUser { get; set; }
    }
}

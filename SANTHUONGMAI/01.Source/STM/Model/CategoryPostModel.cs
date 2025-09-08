using System;

namespace STM.Model
{
    public class CategoryPostModel
    {
        public Guid CategoryPostID { get; set; }
        public string CategoryPostName { get; set; }
        public string Description { get; set; }
        public Guid ParentID { get; set; }
        public int Level { get; set; }
        public Guid CreateUser { get; set; }
        public DateTime? CreateDate { get; set; }
        public long CreateDate_Tick { get; set; }
        public Guid UpdateUser { get; set; }
        public DateTime? LastUpdate { get; set; }
        public long LastUpdate_Tick { get; set; }
        public bool IsDelete { get; set; }
    }
}

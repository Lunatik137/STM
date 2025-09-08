using System;

namespace STM.Model
{
    public class PostCommentModel
    {
        public Guid PostCommentID { get; set; }
        public Guid CreateUser { get; set; }
        public int NumberLike { get; set; }
        public Guid ParentID { get; set; }
        public int Level { get; set; }
        public string Content { get; set; }
        public DateTime CreateDate { get; set; }
        public long CreateDate_Tick { get; set; }
        public DateTime LastUpdate { get; set; }
        public long LastUpdate_Tick { get; set; }
        public bool IsDelete { get; set; }

    }
}

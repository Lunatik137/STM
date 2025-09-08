using System;

namespace STM.Model
{
    public class Notify
    {
        public string NotifyId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Reason { get; set; }
        public Guid ReferenceId { get; set; }
        public int Type { get; set; }
        public string AccountId { get; set; }
        public DateTime? CreateDate { get; set; }
        public long CreateDate_Tick { get; set; }
        public DateTime? LastUpdate { get; set; }
        public long LastUpdate_Tick { get; set; }
        public string CreateUser { get; set; }
        public string UpdateUser { get; set; }
        public bool IsDelete { get; set; }
    }
}

using System;

namespace Recruit.Model
{
    public class FieldModel
    {
        public Guid FieldID { get; set; }
        public string FieldName { get; set; }
        public string Note { get; set; }
        public DateTime CreateDate { get; set; }
        public long CreateDate_Tick { get; set; }
        public DateTime LastUpdate { get; set; }
        public long LastUpdate_Tick { get; set; }
        public Guid CreateUser { get; set; }
        public Guid UpdateUser { get; set; }
        public bool IsDelete { get; set; }
    }
}

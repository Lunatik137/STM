using System;

namespace STM.Model
{
    public class PositionModel
    {
        public Guid PositionID { get; set; }
        public string PositionName { get; set; }
        public int Level { get; set; }
        public string Note { get; set; }
        public Guid CreateUser { get; set; }
        public DateTime? CreateDate { get; set; }
        public long CreateDate_Tick { get; set; }
        public Guid UpdateUser { get; set; }
        public DateTime? LastUpdate { get; set; }
        public long LastUpdate_Tick { get; set; }
        public bool IsDelete { get; set; }
        public int Type { get; set; }
    }
}

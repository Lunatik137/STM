using System;

namespace STM.Model.CachedModel
{
    public class PositionCached
    {
        public Guid PositionID { get; set; }
        public string PositionName { get; set; }
        public int Level { get; set; }
        public string Note { get; set; }
        public int Type { get; set; }
        public Guid CreateUser { get; set; }
    }
}

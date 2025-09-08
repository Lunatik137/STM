namespace STM.Model.CachedModel
{
    public class RegionCached
    {
        public int RegionID { get; set; }
        public int ParentID { get; set; }
        public string RegionName { get; set; }
        public string RegionNameNotMark { get; set; }
        public int RegionLevel { get; set; }
        public string RegionCodeVHD { get; set; }
        public bool IsActice { get; set; }
        public int Order { get; set; }
    }
}

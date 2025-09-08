namespace STM.Model.CachedModel
{
    public class SystemKeyCached
    {
        public int ID { get; set; }
        public int ParentID { get; set; }
        public string CodeKey { get; set; }
        public int CodeValue { get; set; }
        public string Description { get; set; }
        public int SortOrder { get; set; }
        public bool IsDelete { get; set; }
        public string DossierCateID { get; set; }
    }
}

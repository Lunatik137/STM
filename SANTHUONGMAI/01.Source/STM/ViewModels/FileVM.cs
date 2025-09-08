using System;

namespace STM.ViewModels
{
    public class ObjectFileVM
    {
        public Guid ObjectFileID { get; set; }
        public Guid ObjectID { get; set; }
    }

    public class FileUrlTypeLinkVM
    {
        public string ObjectFileID { get; set; }
        public string FileUrl { get; set; }
        public string TypeLink { get; set; }
        public int Sort { get; set; }
        public string FileName { get; set; }
    }

    public class UrlTypeNameFileVM
    {
        public string FileUrl { get; set; }
        public string FileName { get; set; }
        public string TypeLink { get; set; }
    }

    public class UrlNameFileVM
    {
        public string FileUrl { get; set; }
        public string FileName { get; set; }
        public string TypeLink { get; set; }
    }
    public class FileDossierVM
    {
        public Guid? ObjectFileID { get; set; }
        public int DocumentType { get; set; }
    }
    public class InsertFile
    {
        public string DossierID { get; set; }
        public string Text { get; set; }
        public string FileUrl { get; set; }
    }
}

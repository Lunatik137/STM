using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace STM.Model
{
    public class FileModel
    {
        public string ObjectFileID { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public int TypeLink { get; set; }
        public int Order { get; set; }
    }

    public class UploadListFileSeaWeedModel
    {
        public List<IFormFile> InsertFileList { get; set; } = new();
        public Guid GuidID { get; set; }
        public List<Guid> DeleteFileList { get; set; } = new();
    }

    public class TusFileModel
    {
        public string FileID { get; set; }
        public string FileName { get; set; }
        public int NumberPage { get; set; }
    }
    public class UploadListFileTusSeaWeedModel
    {
        public List<TusFileModel> FileIDList { get; set; } = new();
        public Guid GuidID { get; set; }
    }

    public class UploadListFileDossierSeaWeedModel
    {
        public List<IFormFile> InsertFileList { get; set; } = new();
        public Guid GuidID { get; set; }
        public List<Guid> DeleteFileList { get; set; } = new();
    }


    public class ObjectFile
    {
        public string ObjectFileID { get; set; }
        public string ObjectID { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public int TypeLink { get; set; }
        public int SortOrder { get; set; }
        public int FileType { get; set; }
        public int? NumberPage { get; set; }
    }





    public class ObjectFileDossier
    {
        public string ObjectFileID { get; set; }
        public string ObjectID { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public int TypeLink { get; set; }
        public int SortOrder { get; set; }
        public int FileType { get; set; }
        public int DocumentType { get; set; }
    }


    public class ObjectFileDossierCertificate
    {
        public string ObjectFileID { get; set; }
        public string ObjectID { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public int TypeLink { get; set; }
        public int SortOrder { get; set; }
        public int FileType { get; set; }
        public int DocumentType { get; set; }
        public bool IsDelete { get; set; }
    }

    public class UploadListFileDossier
    {
        public List<IFormFile> InsertFileList1 { get; set; } = new();
        public List<IFormFile> InsertFileList2 { get; set; } = new();
        public List<IFormFile> InsertFileList3 { get; set; } = new();

        public List<Guid> DeleteFileList { get; set; } = new();


        public List<Guid> DossierID { get; set; }


    }

}

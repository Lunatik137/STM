using BSS;
using DocumentFormat.OpenXml.InkML;
using STM.Model;
using STM.Ultilities;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Http;
using MoreLinq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using tusdotnet.Interfaces;
using tusdotnet.Stores;
using Document = iTextSharp.text.Document;
using Rectangle = iTextSharp.text.Rectangle;

namespace STM.Services
{
    public interface IFileService
    {
        public string UploadFileSeaWeed(IFormFile file, out string url, int Expritime = 0, int Count = 1);
        public string UploadListFileTusSeaWeed(Guid UserID, UploadListFileTusSeaWeedModel input, out dynamic result);
        public string DownloadImage(string url, out MemoryStream result);
        public string UploadFileSeaWeedByStream(Stream stream, string extens, out string url, int Expritime = 0, int Count = 1);
    }
    public class FileService : IFileService
    {
        public string UploadFileSeaWeedForTest(IFormFile file, out string url, int Expritime = 0, int Count = 1)
        {
            return UploadFileSeaWeed(file, out url, 60 * 60 * 24, Count);
        }

        public string UploadFileSeaWeed(IFormFile file, out string url, int Expritime = 0, int Count = 1)
        {
            url = null;
            try
            {
                string msg = ""; /* ValidateFile(file, 10);*/
                if (msg.Length > 0) return msg;

                // lấy url 
                msg = CreateSeaweedUrl(out Seaweed sea, Expritime, Count);
                if (msg.Length > 0) return msg;

                // upload file  
                msg = UploadFileSeaWeed(file, $"{sea.url}/{sea.fid}");
                if (msg.Length > 0) return msg;

                url = sea.publicUrl + "/" + sea.fid;
                if (!url.StartsWith("https")) url = "https://" + url;
            }
            catch (Exception ex)
            {
                return ex.Message + ". Stacktrace: " + ex.StackTrace;
            }

            return "";
        }
        public string UploadFileSeaWeedByStream(Stream stream, string extens, out string url, int Expritime = 0, int Count = 1)
        {
            url = null;
            try
            {
                string msg = ""; /* ValidateFile(file, 10);*/
                if (msg.Length > 0) return msg;

                // lấy url 
                msg = CreateSeaweedUrl(out Seaweed sea, Expritime, Count);
                if (msg.Length > 0) return msg;

                // upload file  
                msg = UploadFileSeaWeedByStream(stream, extens, $"{sea.url}/{sea.fid}");
                if (msg.Length > 0) return msg;

                url = sea.publicUrl + "/" + sea.fid;
                if (!url.StartsWith("https")) url = "https://" + url;
            }
            catch (Exception ex)
            {
                return ex.Message + ". Stacktrace: " + ex.StackTrace;
            }
            return "";
        }
        public string CreateSeaweedUrl(out Seaweed sea, int Expritime = 0, int Count = 1)
        {
            sea = null;
            // Lấy link để upload file từ seaweed
            string msg = Ultility.NewSeaweedAssign(Constant.SEAWEED_SEVER, out sea, Constant.COLLECTION, Count, Expritime);
            if (msg.Length > 0) return msg;
            return "";
        }
        public string UploadFileSeaWeed(IFormFile file, string SeaweedUrl)
        {
            string fileName = DateTime.Now.ToString("yyyyMMdd") + "_" + file.FileName;
            string msg = Ultility.UploadFileSeaweed(file.OpenReadStream(), fileName, SeaweedUrl, out dynamic _);
            if (msg.Length > 0) return msg;

            return "";
        }
        public string UploadFileSeaWeedByStream(Stream stream, string extens, string SeaweedUrl)
        {
            string fileName = DateTime.Now.ToString("yyyyMMdd") + "_file" + extens;
            string msg = Ultility.UploadFileSeaweed(stream, fileName, SeaweedUrl, out dynamic _);
            if (msg.Length > 0) return msg;

            return "";
        }
        public int CheckTypeFile(string fileName)
        {

            if (fileName.ToLower() == "pdf")
            {
                return 1;
            }

            return 0;
        }

        public string UploadListFileTusSeaWeed(Guid UserID, UploadListFileTusSeaWeedModel input, out dynamic result)
        {
            string msg = ""; result = null;
            List<ObjectFile> ltObjectFile = new();
            DateTime date = DateTime.Now;

            try
            {
                int i = 1;
                //Lấy danh sách file thêm mới
                foreach (var item in input.FileIDList)
                {
                    if (!CacheObject.lstFile.TryGetValue(item.FileID, out ObjectFile objectFile)) return $"{item.FileName} tải lên thất bại.".ToMessageForUser();
                    objectFile.ObjectID = input.GuidID.ObjToString();
                    objectFile.FileName = item.FileName;
                    objectFile.SortOrder = i++;
                    if (item.FileName.ToLower().EndsWith(".pdf")) objectFile.NumberPage = item.NumberPage;

                    ltObjectFile.Add(objectFile);
                }
                // Lấy ra loại file
                if (ltObjectFile.Count > 0)
                {
                    msg = SetTypeLink(ltObjectFile);
                    if (msg.Length > 0) return msg;
                }

                // Thêm mới danh sách file
                msg = DBM.BulkCopy(ltObjectFile.ToDataTable(), "object_file");
                if (msg.Length > 0) return msg;

                // Cập nhật lại thứ tự ảnh
                msg = DBM.ExecStore("usp_ObjectFile_UpdateOrder", new { ObjectID = input.GuidID });
                if (msg.Length > 0) return msg;

                result = ltObjectFile;
                //xóa key
                foreach (var item in input.FileIDList) CacheObject.lstFile.Remove(item.FileID);
            }
            catch (Exception ex)
            {
                return ex.Message + ". Stacktrace: " + ex.StackTrace;
            }

            return "";
        }

        private string SetTypeLink(List<ObjectFile> ListFile)
        {
            try
            {
                foreach (var item in ListFile)
                {
                    if (Constant.IMAGE_EXTENDS.Any(x => item.FileName.ObjToString().ToLower().EndsWith(x)))
                        item.TypeLink = TypeLink.IMAGE_LINK;
                    else if (Constant.VIDEO_EXTENDS.Any(x => item.FileName.ObjToString().ToLower().EndsWith(x)))
                        item.TypeLink = TypeLink.VIDEO_LINK;
                    else if (Constant.DOCUMENT_EXTENDS.Any(x => item.FileName.ObjToString().ToLower().EndsWith(x)))
                        item.TypeLink = TypeLink.DOCUMENT_LINK;
                    else if (Constant.COMPRESSION_EXTENDS.Any(x => item.FileName.ObjToString().ToLower().EndsWith(x)))
                        item.TypeLink = TypeLink.COMPRESSION_LINK;
                    else return $"FileeVM: {item.FileName} không hợp lệ".ToMessageForUser();
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "";
        }

        public string UploadFileCertificatDossier(List<ObjectFileDossierCertificate> ltobjectFile, DBM dbm = null)
        {
            string msg = SetTypeLink(ltobjectFile.Select(objectFile => new ObjectFile
            {
                FileName = objectFile.FileName,
                FileType = objectFile.FileType,
                FileUrl = objectFile.FileUrl,
                ObjectFileID = objectFile.ObjectFileID,
                ObjectID = objectFile.ObjectID,
                TypeLink = objectFile.TypeLink
            }).ToList());
            if (msg.Length > 0) return msg;


            msg = DBM.ZBulkMerge(dbm, ltobjectFile.Select(objectFile => new ObjectFileDossierCertificate
            {
                FileName = objectFile.FileName,
                FileType = objectFile.FileType,
                FileUrl = objectFile.FileUrl,
                ObjectFileID = objectFile.ObjectFileID,
                ObjectID = objectFile.ObjectID,
                TypeLink = objectFile.TypeLink,
                DocumentType = objectFile.DocumentType,
                IsDelete = objectFile.IsDelete
            }).ToDataTable(), "object_file");
            if (msg.Length > 0) return msg;
            return msg;
        }

        public string UploadListFileDossier(UploadListFileDossier input, out dynamic result)
        {
            result = null;

            string msg = "";
            List<ObjectFileDossier> ltObjectFile = new();
            DateTime date = DateTime.Now;

            int i = 1;
            //Lấy danh sách file thêm mới
            foreach (var item in input.InsertFileList1)
            {
                msg = UploadFileSeaWeed(item, out string FileUrl);
                if (msg.Length > 0) return msg;
                foreach (Guid DossierID in input.DossierID)
                {
                    ObjectFileDossier objectFile = new()
                    {
                        ObjectFileID = Guid.NewGuid().ToString(),
                        ObjectID = DossierID.ToString(),
                        FileName = item.FileName,
                        FileUrl = FileUrl,
                        DocumentType = DocumentTypeFile.GCN,
                        SortOrder = i++
                    };
                    ltObjectFile.Add(objectFile);
                }
            }
            foreach (var item in input.InsertFileList2)
            {
                msg = UploadFileSeaWeed(item, out string FileUrl);
                if (msg.Length > 0) return msg;
                foreach (Guid DossierID in input.DossierID)
                {
                    ObjectFileDossier objectFile = new()
                    {
                        ObjectFileID = Guid.NewGuid().ToString(),
                        ObjectID = DossierID.ToString(),
                        FileName = item.FileName,
                        FileUrl = FileUrl,
                        DocumentType = DocumentTypeFile.SPDV,
                        SortOrder = i++
                    };
                    ltObjectFile.Add(objectFile);
                }
            }
            foreach (var item in input.InsertFileList3)
            {
                msg = UploadFileSeaWeed(item, out string FileUrl);
                if (msg.Length > 0) return msg;
                foreach (Guid DossierID in input.DossierID)
                {
                    ObjectFileDossier objectFile = new()
                    {
                        ObjectFileID = Guid.NewGuid().ToString(),
                        ObjectID = DossierID.ToString(),
                        FileName = item.FileName,
                        FileUrl = FileUrl,
                        DocumentType = DocumentTypeFile.Khac,
                        SortOrder = i++
                    };
                    ltObjectFile.Add(objectFile);
                }
            }


            // Lấy ra loại file
            if (ltObjectFile.Count > 0)
            {
                msg = SetTypeLink(ltObjectFile.Select(x => new ObjectFile()
                {
                    FileName = x.FileName,
                    FileType = x.FileType,
                    FileUrl = x.FileUrl,
                    ObjectFileID = x.ObjectFileID,
                    ObjectID = x.ObjectID,
                    SortOrder = i++,
                    TypeLink = x.TypeLink
                }).ToList());
                if (msg.Length > 0) return msg;
            }

            DBM dbm = new();
            dbm.BeginTransac();

            // Xóa danh sách file
            msg = DBM.ZBulkMerge(dbm, input.DeleteFileList.Select(x => new { ObjectFileID = x, IsDelete = true }).ToList().ToDataTable(), "object_file");
            if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }

            // Thêm mới danh sách file
            msg = DBM.ZBulkCopy(dbm, ltObjectFile.ToDataTable(), "object_file");
            if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }


            dbm.CommitTransac();
            result = ltObjectFile;
            return "";
        }
        public string MergeFiles(IFormFile[] files, out MemoryStream mergedStream)
        {
            mergedStream = new MemoryStream();

            if (files == null)
            {
                return "File tải lên không được để trống".ToMessageForUser();
            }

            try
            {
                using (Document document = new Document())
                {
                    PdfCopy copy = new PdfCopy(document, mergedStream);
                    document.Open();

                    PdfOutline root = copy.DirectContent.RootOutline;

                    foreach (var file in files)
                    {
                        if (file.Length > 0)
                        {
                            if (Path.GetExtension(file.FileName).ToLower() != ".pdf")
                            {
                                return "Định dạng file phải là PDF".ToMessageForUser();
                            }
                            using (var stream = new MemoryStream())
                            {
                                file.CopyTo(stream);
                                stream.Seek(0, SeekOrigin.Begin);
                                PdfReader reader = new PdfReader(stream);

                                string fileName = Path.GetFileNameWithoutExtension(file.FileName);
                                PdfOutline fileOutline = new PdfOutline(root, new PdfDestination(PdfDestination.FIT), fileName);

                                for (int page = 1; page <= reader.NumberOfPages; page++)
                                {
                                    copy.AddPage(copy.GetImportedPage(reader, page));
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return "Lỗi khi gộp tệp PDF: " + ex.Message;
            }

            return "";
        }

        public string MergeStream(List<MemoryStream> fileStreams, out MemoryStream mergedStream)
        {
            mergedStream = new MemoryStream();

            try
            {
                using (Document document = new Document())
                {
                    PdfCopy copy = new PdfCopy(document, mergedStream);
                    document.Open();
                    foreach (var fileStream in fileStreams)
                    {
                        fileStream.Seek(0, SeekOrigin.Begin);
                        PdfReader reader = new PdfReader(fileStream);

                        for (int page = 1; page <= reader.NumberOfPages; page++)
                        {
                            copy.AddPage(copy.GetImportedPage(reader, page));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return "Lỗi khi gộp tệp PDF: " + ex.Message;
            }

            return "";
        }

        public string InsertStringPDF(string Text, string FileUrl, out MemoryStream insertedFile)
        {
            insertedFile = new MemoryStream();
            try
            {
                // Tải tệp PDF từ URL
                using (WebClient client = new WebClient())
                {
                    byte[] fileBytes = client.DownloadData(FileUrl);

                    // Kiểm tra xem tệp đã được tải thành công
                    if (fileBytes != null && fileBytes.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream(fileBytes))
                        {
                            var pdfReader = new PdfReader(memoryStream);
                            using (var output = new MemoryStream())
                            {
                                var stamper = new PdfStamper(pdfReader, output);
                                var pdfContentByte = stamper.GetOverContent(1);
                                var baseFont = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                                pdfContentByte.BeginText();
                                pdfContentByte.SetRGBColorFill(0, 0, 0);
                                pdfContentByte.SetFontAndSize(baseFont, 15);
                                pdfContentByte.SetTextMatrix(390, 700);
                                pdfContentByte.ShowText(Text);
                                pdfContentByte.EndText();
                                stamper.Close();
                                var result = output.ToArray();
                                insertedFile = new MemoryStream(result);
                            }
                        }
                    }
                    else
                    {
                        return "Lỗi: Không thể tải tệp từ URL.";
                    }
                }
            }
            catch (Exception ex)
            {
                return "Lỗi: " + ex.Message;
            }
            return "";
        }

        public string CutPdf(string inputFileUrl, out MemoryStream result)
        {
            using (var client = new WebClient())
            {
                byte[] data = client.DownloadData(inputFileUrl);
                using (var inputPdfStream = new MemoryStream(data))
                {
                    using (PdfReader reader = new PdfReader(inputPdfStream))
                    {
                        using (var outputPdfStream = new MemoryStream())
                        {
                            using (Document document = new Document())
                            {
                                PdfCopy copy = new PdfCopy(document, outputPdfStream);
                                document.Open();
                                PdfImportedPage importedPage = copy.GetImportedPage(reader, 1);
                                PdfDictionary pageDict = reader.GetPageN(1);
                                Rectangle pageSize = reader.GetPageSize(1);
                                // Define the coordinates for cutting the PDF, modify as needed
                                float startX = (pageSize.Width - 500) / 2;
                                float startY = (pageSize.Height - 500) / 2;
                                float endX = startX + 500;
                                float endY = startY + 500;
                                pageDict.Put(PdfName.CROPBOX, new PdfArray(new float[] { startX, startY, endX, endY }));
                                copy.AddPage(importedPage);
                                document.Close();
                                copy.Close();
                                result = new MemoryStream(outputPdfStream.ToArray());
                            }
                        }
                    }
                }
            }
            return "";
        }
        public string DownloadImage(string url, out MemoryStream result)
        {
            result = new MemoryStream();
            try
            {
                WebClient webClient = new WebClient();
                byte[] imageBytes = webClient.DownloadData(url);
                result = new MemoryStream(imageBytes);
                return "";
            }
            catch (Exception e)
            {
                return "Lỗi khi tải xuống ảnh: " + e.Message;
            }

        }

        public async void UploadFileSeaWeedByStreamAsync(Stream stream, string extens, Seaweed sea)
        {
            try
            {
                string fileName = DateTime.Now.ToString("yyyyMMdd") + "_file" + extens;
                // upload file  
                string msg = Ultility.UploadFileSeaweed(stream, fileName, $"{sea.url}/{sea.fid}", out dynamic _);
                if (msg.Length > 0) Ultils.AddErrorLog(msg);
            }
            catch (Exception ex)
            {
                Ultils.AddErrorLog(ex.Message + ". Stacktrace: " + ex.StackTrace);
            }
        }
    }
}

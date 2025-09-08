using BSS;
using STM.Services;
using STM.ViewModels;
using iText.Html2pdf;
using iText.Html2pdf.Attach.Impl;
using iText.Html2pdf.Css.Apply.Impl;
using iText.Html2pdf.Resolver.Font;
using iText.StyledXmlParser.Css.Media;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using SharpCompress.Archives;
using SharpCompress.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;

namespace STM.Service
{
    public interface IActivityLogService
    {
        public string GetList(UserToken userToken, ActivityLogInputVM input, out dynamic result);
        public string GetListByUser(UserToken userToken, ActivityLogUserVM input, out dynamic result);
        public string Export(ActivityLogInputVM input, out MemoryStream memoryStream, out string fileName, int Type);
        public string Printf(string html, out string _path, out MemoryStream memoryStream);
        public string ReadFileSendMail(IFormFile excel);
    }
    public class ActivityLogService : IActivityLogService
    {
        private ITemplateService _templateService;
        private readonly IRoleService _iRoleService;
        public ActivityLogService(ITemplateService templateService, IRoleService iRoleService)
        {
            _templateService = templateService;
            _iRoleService = iRoleService;
        }

        public string ReadFileSendMail(IFormFile file)
        {
            string msg = string.Empty;
            List<FileUrlTypeLinkVM> fileRar = new();
            //msg = ReadExcel(file, out List<ReadExcelVM> readExcel);
            //if (msg.Length > 0) return msg;
            msg = ExtractFiles(file);
            if (msg.Length > 0) return msg;
            return "";
        }
        public string ExtractFiles(IFormFile file)
        {
            string fileExtension = Path.GetExtension(file.FileName);
            if (fileExtension != ".rar") return "Chỉ được chọn rar".ToMessageForUser();
            var stream = new MemoryStream();
            file.CopyTo(stream);
            // Tạo một thư mục tạm thời để giải nén tệp tin
            string tempDirectory = Path.Combine(Path.GetTempPath(), "RarExtractTemp_" + Guid.NewGuid().ToString());
            // Đảm bảo rằng thư mục tạm thời tồn tại
            Directory.CreateDirectory(tempDirectory);
            try
            {
                using (var archive = ArchiveFactory.Open((Stream)file))
                {
                    foreach (var entry in archive.Entries.Where(entry => !entry.IsDirectory))
                    {
                        entry.WriteToDirectory(tempDirectory, new ExtractionOptions()
                        {
                            ExtractFullPath = true,
                            Overwrite = true
                        });
                    }
                }
                return "";
            }
            catch (Exception ex)
            {
                Log.WriteErrorLog(ex.Message + ". " + ex.StackTrace);
                return $"Lỗi định dạng".ToMessageForUser();
            }
            finally
            {
                // Xóa thư mục tạm thời sau khi giải nén
                Directory.Delete(tempDirectory, true);
            }
        }
        private string ReadExcel(IFormFile file, out List<ReadExcelVM> readExcel)
        {
            readExcel = new();
            string fileExtension = Path.GetExtension(file.FileName);
            if (fileExtension != ".xls" && fileExtension != ".xlsx") return "Chỉ được chọn file excel".ToMessageForUser();
            var stream = new MemoryStream();
            file.CopyTo(stream);
            string msg = BSS.Common.GetDataTableFromExcelFileWithHeader(file.OpenReadStream(), out DataTable dt);
            if (msg.Length > 0) return msg;
            if (dt.Columns.Count != 7 || dt.Columns[0].ColumnName.ObjToString().StringRemoveMarkVietnameseToLower().Replace(" ", "").ToString() != "danhsach")
                return $"Bạn đang không dùng đúng file template import, Hãy tải lại file template và thử lại".ToMessageForUser();

            if (dt.Rows.Count <= 3) return "File không có dữ liệu".ToMessageForUser();
            dt.Rows[0].Delete();
            dt.Rows[0].Delete();
            dt.Rows[0].Delete();
            dt = dt.Rows
                .Cast<DataRow>()
                .Where(row => !row.ItemArray.All(field => field is DBNull || string.IsNullOrWhiteSpace(field as string)))
                .CopyToDataTable();
            DataTable dtHeader = new();
            try
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i].ItemArray[0].ObjToString().Length > 0 && dt.Rows[i].ItemArray[1].ObjToString().Length > 0)
                    {
                        readExcel.Add(new ReadExcelVM()
                        {
                            Email = dt.Rows[i].ItemArray[4].ObjToString(),
                            Title = dt.Rows[i].ItemArray[1].ObjToString(),
                            Content = dt.Rows[i].ItemArray[2].ObjToString(),
                            ID = dt.Rows[i].ItemArray[3].ObjToString(),
                        });
                    }
                    else
                    {
                        return $"Lỗi ".ToMessageForUser();
                    }
                }
            }
            catch (Exception ex)
            {
                Log.WriteErrorLog(ex.Message + ". " + ex.StackTrace);
                return $"Lỗi định dạng".ToMessageForUser();
            }
            return msg;
        }
        public string GetListByUser(UserToken userToken, ActivityLogUserVM input, out dynamic result)
        {
            result = null;
            string msg = Paging.ExecByStoreMySQL("usp_ActivityLog_GetListByUser", "lp.ProgressID", new
            {
                //CurrentPage = input.PageSize * ( input.CurrentPage - 1 ),
                input.CurrentPage,
                input.PageSize,
                UserID = userToken.UserID.ObjToString(),
                input.FromDate,
                input.ToDate
            }, out List<Activity> data, out int total);
            if (msg.Length > 0) return msg;

            msg = CheckPermission(userToken, out dynamic buttonShow);
            if (msg.Length > 0) return msg;

            result = new
            {
                Data = data,
                Total = total,
                ButtonShow = new { IsExport = buttonShow.IsExcel }
            };
            return msg;
        }
        public string GetList(UserToken userToken, ActivityLogInputVM input, out dynamic result)
        {
            result = null;
            string msg = Paging.ExecByStoreMySQL("usp_ActivityLog_GetList", "la.ID", new
            {
                input.CurrentPage,
                input.PageSize,
                UserName = input.UserName.ObjToString(),
                input.FromDate,
                input.ToDate,
                DepartmentID = input.DepartmentID.ToString()
            }, out List<ActivityLogVM> data, out int total);
            if (msg.Length > 0) return msg;

            msg = CheckPermission(userToken, out dynamic buttonShow);
            if (msg.Length > 0) return msg;
            result = new
            {
                Data = data,
                Total = total,
                ButtonShow = buttonShow
            };
            return msg;
        }
        private string CheckPermission(UserToken userToken, out dynamic buttonShow)
        {
            buttonShow = null;
            string msg = _iRoleService.Check(userToken.UserID, TabMenu.Activity, ButtonShow.IsExcel, out bool IsExcel);
            if (msg.Length > 0) return msg;
            msg = _iRoleService.Check(userToken.UserID, TabMenu.Activity, ButtonShow.IsWord, out bool IsWord);
            if (msg.Length > 0) return msg;
            msg = _iRoleService.Check(userToken.UserID, TabMenu.Activity, ButtonShow.IsPDF, out bool IsPDF);
            if (msg.Length > 0) return msg;
            bool IsExport = true;
            buttonShow = new { IsExcel, IsWord, IsPDF, IsExport };
            return "";
        }
        public string Export(ActivityLogInputVM input, out MemoryStream memoryStream, out string fileName, int Type)
        {
            memoryStream = new();
            fileName = "";
            string msg = DBM_RO.GetList("usp_ActivityLog_GetList", new
            {
                UserName = input.UserName.ObjToString(),
                input.FromDate,
                input.ToDate,
                input.DepartmentID
            }, out List<ActivityLogVM> data);
            if (msg.Length > 0) return msg;

            if (Type == ExportType.Excel)
            {
                msg = ExportExcel(data, out memoryStream, out fileName);
                if (msg.Length > 0) return msg;
            }
            if (Type == ExportType.Word)
            {
                //msg = ExportWord(data, out memoryStream, out fileName);
                //if (msg.Length > 0) return msg;
            }
            if (Type == ExportType.PDF)
            {
                //msg = ExportPDF(data, input, out ActivityLogExprortPDFVM result);
                //if(msg.Length > 0) return msg;

            }

            return msg;
        }
        public string ExportPDF(List<ActivityLogVM> data, ActivityLogInputVM input, out ActivityLogExprortPDFVM result)
        {
            result = null;
            string msg = string.Empty;
            if (data == null) return "Dữ liệu rỗng".ToMessageForUser();
            result = new ActivityLogExprortPDFVM()
            {
                FromDate = (DateTime)input.FromDate,
                ToDate = (DateTime)input.ToDate,
                ListExprort = data.ToList()
            };
            return msg;
        }
        public string ExportWord(List<ActivityLogVM> data, out MemoryStream memoryStream, out string fileName)
        {
            memoryStream = new();
            fileName = "";
            string msg = string.Empty;
            return msg;
        }
        public string ExportExcel(List<ActivityLogVM> data, out MemoryStream memoryStream, out string fileName)
        {
            memoryStream = new();
            fileName = "";
            //string msg = CacheSystemKey.GetDescriptionByCodeKey(Constant.TEMPLATE_FILE_EXPORT_ACTIVITY_LOG, out string templateUrl); // Lấy từ systemkey ra
            //if (msg.Length > 0) return msg;

            //if (string.IsNullOrEmpty(templateUrl)) return "Chức năng này chưa có file template".ToMessageForUser();

            //msg = ExportFileBL.DowLoadFileFromUrl(templateUrl, out MemoryStream memori);
            //if (msg.Length > 0) return msg;

            //using var package = new ExcelPackage(memori);
            //var workbook = package.Workbook;
            using (var package = new ExcelPackage())
            {
                var workbook = package.Workbook;
                var ltHeader = new[] { "STT", "Người dùng", "Thao tác", "Thời gian", "Chi tiết", "IP" }.ToList();

                try
                {
                    // Sheet 1
                    ExcelWorksheet worksheet = workbook.Worksheets.Add("Sheet1");

                    worksheet.Row(1).Height = 40;
                    worksheet.Column(2).Width = 18;
                    worksheet.Column(3).Width = 28;
                    worksheet.Column(4).Width = 18;
                    worksheet.Column(5).Width = 60;
                    //worksheet.Column(5).Style.WrapText = true;

                    worksheet.Cells[1, 1, 1, ltHeader.Count].Merge = true;
                    worksheet.Cells[1, 1].Value = "LỊCH SỬ HOẠT ĐỘNG";
                    worksheet.Cells[1, 1].Style.Font.Bold = true;
                    worksheet.Cells[1, 1].Style.Font.Size = 20;
                    worksheet.Cells[1, 1].Style.HorizontalAlignment = worksheet.Column(1).Style.HorizontalAlignment = worksheet.Column(2).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[1, 1].Style.VerticalAlignment = worksheet.Column(1).Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                    for (int i = 0; i < ltHeader.Count; i++)
                    {
                        int colIndex = i + 1;
                        worksheet.Cells[2, colIndex].Value = ltHeader[i];
                        worksheet.Cells[2, colIndex].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Cells[2, colIndex].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        worksheet.Cells[2, colIndex].Style.Font.Bold = true;

                        //style border cell
                        worksheet.Cells[2, colIndex].Style.Border.Top.Style =
                            worksheet.Cells[2, colIndex].Style.Border.Bottom.Style =
                            worksheet.Cells[2, colIndex].Style.Border.Left.Style =
                            worksheet.Cells[2, colIndex].Style.Border.Right.Style = ExcelBorderStyle.Thin;

                        //style color
                        var backgroundColor = worksheet.Cells[2, colIndex].Style.Fill;
                        backgroundColor.PatternType = ExcelFillStyle.Solid;
                        backgroundColor.BackgroundColor.SetColor(Color.LightBlue);
                    }

                    int indx = 3;

                    data.ForEach(p =>
                    {
                        worksheet.Cells[$"A{indx}"].Value = indx - 2;
                        worksheet.Cells[$"B{indx}"].Value = p.UserName;
                        worksheet.Cells[$"C{indx}"].Value = p.Content;
                        worksheet.Cells[$"D{indx}"].Value = p.CreateDate.ToString("hh:mm:ss dd/MM/yyyy");
                        worksheet.Cells[$"E{indx}"].Value = p.InOutput;
                        worksheet.Cells[$"F{indx}"].Value = p.IP;
                        indx++;
                    });
                    MemoryStream memory = new MemoryStream();
                    package.SaveAs(memory);
                    memory.Position = 0;
                    memoryStream = memory;
                    fileName = $"{DateTime.Now:ddMMyy}LichSuNguoiDung.xlsx";
                }
                catch (Exception e)
                {
                    Log.WriteErrorLog(e.Message + ". " + e.StackTrace);
                    return e.ToString().ToMessageForUser();
                }
            }

            return "";
        }
        public string Printf(string html, out string _path, out MemoryStream memoryStream)
        {
            _path = null;
            memoryStream = null;
            try
            {
                byte[] bytes;

                MediaDeviceDescription deviceDescription = new MediaDeviceDescription(MediaType.PRINT)
                    .SetWidth(1024).SetHeight(1024);
                var properties = new ConverterProperties()
                //.SetBaseUri(".")
                .SetCreateAcroForm(false)
                .SetCssApplierFactory(new DefaultCssApplierFactory())
                .SetFontProvider(new DefaultFontProvider())
                .SetMediaDeviceDescription(deviceDescription)
                .SetOutlineHandler(new OutlineHandler())
                .SetTagWorkerFactory(new DefaultTagWorkerFactory());

                var stream = new MemoryStream();
                HtmlConverter.ConvertToPdf(html.ToString(), stream, properties);
                bytes = stream.ToArray();

                memoryStream = new MemoryStream(bytes);
                memoryStream.Position = 0;
                // string msg = ExportFileBL.UpLoadFileToSeaWeed(memoryStream, "XNYT.pdf", out _path);

                // if (msg.Length > 0) return msg;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            finally
            {

            }
            return "";
        }
    }
}

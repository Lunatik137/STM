using BSS;
using STM.Attributes;
using STM.Service;
using STM.Services;
using STM.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace STM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AuthenPermission]
    
    public class ActivityController : Authentication
    {
        private readonly IActivityLogService _activityLogService;
        private readonly ITemplateService _iTemplateService;
        public ActivityController(
            IActivityLogService activityLogService,
            ITemplateService iTemplateService,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _activityLogService = activityLogService;
            _iTemplateService = iTemplateService;
        }
        [HttpPost("ReadFileSendMail")]
        [RequestSizeLimit(Constant.MaxFileSize)]
        public Result ReadFileSendMail(IFormFile excel)
        {
            string msg = _activityLogService.ReadFileSendMail(excel);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return "OK".ToResultOk();
        }
        /// <summary>
        ///  Xem nhật ký hoạt động của người dùng
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("GetByUser")]
        public Result GetByUser([FromBody] ActivityLogUserVM input)
        {
            string msg = _activityLogService.GetListByUser(userToken, input, out object result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return result.ToResultOk();
        }
        /// <summary>
        ///  Xem nhật ký hoạt động
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("GetList")]
        public Result GetList([FromBody] ActivityLogInputVM input)
        {
            string msg = _activityLogService.GetList(userToken, input, out object result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return result.ToResultOk("Xem nhật ký hoạt động", input, userToken);
        }
        /// <summary>
        ///  Xuất file Excel
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("ExportExcel")]
        public IActionResult ExportExcel([FromBody] ActivityLogInputVM input)
        {
            string msg = _activityLogService.Export(input, out MemoryStream file, out string fileName, ExportType.Excel);
            if (msg.Length > 0) return StatusCode(500, Log.ProcessError(msg).ToResultError());

            return File(file, "application/force-download", fileName);
        }
        
#pragma warning disable CS1587 // XML comment is not placed on a valid language element
/// <summary>
        ///  Xuất file Word
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        //[HttpPost("ExportWord")]
        //public IActionResult ExportWord([FromBody] ActivityLogInputVM input)
        //{
        //    string msg = string.Empty;
        //    msg = DBM_RO.GetList("usp_ActivityLog_GetList", new
        //    {
        //        UserName = input.UserName.ObjToString(),
        //        input.FromDate,
        //        input.ToDate,
        //        input.DepartmentID
        //    }, out List<ActivityLogVM> data);
        //    if (msg.Length > 0) return StatusCode(500, Log.ProcessError(msg).ToResultError());

        //    string fileName = $"Nhat_Ky_Hoat_Dong_{DateTime.Now:ddMMyy}.docx";

        //    DocX doc = DocX.Create(new MemoryStream(), DocumentTypes.Document);
        //    doc.SetDefaultFont(new Font("Times New Roman"), 12);

        //    string Text = @"Nhật ký hoạt động";
        //    var header = doc.InsertParagraph(Text, false);
        //    header.Alignment = Alignment.center;
        //    header.FontSize(16);
        //    header.Bold(true);
        //    doc.InsertParagraph(" ");

        //    Table table = doc.AddTable(1, 4);
        //    table.Alignment = Alignment.center;

        //    table.Rows[0].MinHeight = 24;
        //    table.Rows[0].Cells[0].Width = 10;
        //    table.Rows[0].Cells[0].VerticalAlignment = VerticalAlignment.Center;
        //    table.Rows[0].Cells[0].Paragraphs.First().Append("STT").Bold(true).Alignment = Alignment.center;
        //    table.Rows[0].Cells[1].VerticalAlignment = VerticalAlignment.Center;
        //    table.Rows[0].Cells[1].Paragraphs.First().Append("Người dùng").Bold(true).Alignment = Alignment.center;
        //    table.Rows[0].Cells[2].VerticalAlignment = VerticalAlignment.Center;
        //    table.Rows[0].Cells[2].Paragraphs.First().Append("Thao tác").Bold(true).Alignment = Alignment.center;
        //    table.Rows[0].Cells[3].VerticalAlignment = VerticalAlignment.Center;
        //    table.Rows[0].Cells[3].Paragraphs.First().Append("Thời gian").Bold(true).Alignment = Alignment.center;
        //    table.Rows[0].Cells[4].VerticalAlignment = VerticalAlignment.Center;
        //    table.Rows[0].Cells[4].Paragraphs.First().Append("Chi tiết").Bold(true).Alignment = Alignment.center;
        //    table.Rows[0].Cells[4].VerticalAlignment = VerticalAlignment.Center;
        //    table.Rows[0].Cells[4].Paragraphs.First().Append("IP").Bold(true).Alignment = Alignment.center;
        //    int index = 1;
        //    data.ForEach(item =>
        //    {
        //        table.InsertRow();
        //        table.Rows[index].MinHeight = 24;
        //        table.Rows[index].Cells[0].VerticalAlignment = VerticalAlignment.Center;
        //        table.Rows[index].Cells[0].Width = 10;
        //        table.Rows[index].Cells[0].Paragraphs.First().Append($"{index}").Alignment = Alignment.center;
        //        table.Rows[index].Cells[1].VerticalAlignment = VerticalAlignment.Center;
        //        table.Rows[index].Cells[1].Width = 60;
        //        table.Rows[index].Cells[1].Paragraphs.First().Append(item.UserName);
        //        table.Rows[index].Cells[2].VerticalAlignment = VerticalAlignment.Center;
        //        table.Rows[index].Cells[2].Width = 200;
        //        table.Rows[index].Cells[2].Paragraphs.First().Append($"{item.Content}").Alignment = Alignment.center;
        //        table.Rows[index].Cells[3].VerticalAlignment = VerticalAlignment.Center;
        //        table.Rows[index].Cells[3].Width = 60;
        //        table.Rows[index].Cells[3].Paragraphs.First().Append($"{item.CreateDate.ToString("dd/MM/yyyy, HH:mm:ss")}").Alignment = Alignment.center;
        //        table.Rows[index].Cells[4].VerticalAlignment = VerticalAlignment.Center;
        //        table.Rows[index].Cells[4].Width = 300;
        //        table.Rows[index].Cells[4].Paragraphs.First().Append($"{item.InOutput}").Alignment = Alignment.center;
        //        table.Rows[index].Cells[5].VerticalAlignment = VerticalAlignment.Center;
        //        table.Rows[index].Cells[5].Width = 60;
        //        table.Rows[index].Cells[5].Paragraphs.First().Append($"{item.IP}").Alignment = Alignment.center;
        //        index++;
        //    });

        //    doc.InsertTable(table);
        //    doc.Save();


        //    MemoryStream ms = new MemoryStream();
        //    doc.SaveAs(ms);
        //    byte[] byteArray = ms.ToArray();
        //    ms.Flush();
        //    ms.Close();
        //    ms.Dispose();

        //    return File(byteArray, "application/msword", fileName);
        //}
        /// <summary>
        ///  Xuất file PDF
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("ExportPDF")]
#pragma warning restore CS1587 // XML comment is not placed on a valid language element
        public async Task<IActionResult> ExportPDF([FromBody] ActivityLogInputVM input)
        {
            //string msg = _activityLogService.Export(input, out MemoryStream file, out string fileName, ExportType.PDF);
            //if (msg.Length > 0) return Content(msg);
            ActivityLogExprortPDFVM result = null;
            string msg = string.Empty;
            msg = DBM_RO.GetList("usp_ActivityLog_GetList", new
            {
                UserName = input.UserName.ObjToString(),
                input.FromDate,
                input.ToDate,
                input.DepartmentID
            }, out List<ActivityLogVM> data);
            if (data == null) return StatusCode(500, Log.ProcessError("Không có dữ liệu".ToMessageForUser()).ToResultError());

            result = new ActivityLogExprortPDFVM()
            {
                FromDate = input.FromDate,
                ToDate = input.ToDate,
                ListExprort = data.ToList()
            };
            var html = await _iTemplateService.RenderAsync($"NhatKy", result);
            if (string.IsNullOrEmpty(html)) return StatusCode(500, Log.ProcessError("Có lỗi trong quá trình đọc dữ liệu".ToMessageForUser()).ToResultError());
            msg = _activityLogService.Printf(html, out string _path, out MemoryStream memoryStream);
            if (msg.Length > 0) return StatusCode(500, Log.ProcessError(msg).ToResultError());
            string fileName = $"Nhat_Ky_He_Thong_{DateTime.Now.ToString("dd_MM_yyyy")}.pdf";
            return File(memoryStream, "application/force-download", fileName);
        }
    }
}

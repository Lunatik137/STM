using BSS;
using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using DVC.Services;
using DVC.Ultilities;
using DVC.ViewModels;
using DVC.ViewModels.SyncWipoIpas;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using static MimeDetective.Definitions.Default.FileTypes;
using System.Xml.Linq;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using Microsoft.VisualBasic;

namespace DVC.Service.CronJob
{
    public class SyncPdfWorker : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (BSS.Common.GetSettingWithDefault("IS_RUN_WORKER", "") != "1") return;
            if (BSS.Common.GetSettingWithDefault("IS_PRODUCT", "") != "1") return;
            await Task.Run(async () =>
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    HandleSyncPdfAsync();
                    await Task.Delay(30000, stoppingToken);
                }
            });
        }

        private void HandleSyncPdfAsync()
        {
            string msg = DBM.GetList("usp_Cronjob_SyncPdfWipo", out List<CronjobSyncWipo> list);
            if (msg.Length > 0) Ultils.AddErrorLog($"Error - [CronJobWipo_GetList]: {msg}");
            if (list.IsEmpty()) return;
            Parallel.ForEach(list, new ParallelOptions { MaxDegreeOfParallelism = 1 }, job =>
            {
                string msg2 = "";
                msg2 = SyncPdf(job);
                if (msg2.Length > 0) Ultils.AddErrorLog($"Sync Wipo.ProfileType: {job.ProfileType}. DossierID: {job.DossierID}. {msg2}");
            });
        }
        private string SyncPdf(CronjobSyncWipo job)
        {
            string msg = "";
            EDocVM result = new();
            msg = DailyLogInsertOrUpdate(job, job.SendDate, 1);
            if (msg.Length > 0) return msg;
            string docNbr = GetDocNbr(job);
            if (job.DossierType == 1)
            {
                string DocSeqNbr = GetDocSeqNbr(job);
                msg = UserdocReceive(job, docNbr, DocSeqNbr);
                if (msg.Length > 0) return msg;
                result.EDocSeq = "998";
                result.EDocSer = "2024";
                result.EDocNbr = DocSeqNbr;
            }
            if (job.DossierType == 6)
            {
                msg = GetEdocID(job, out result);
                if (msg.Length > 0) return msg;
            }
            msg = DongBoPdf(job, result);
            if (msg.Length > 0) return msg;
            Ultils.AddActivityLog($"SyncPdf: {job.DossierID}");

            msg = DBM.BulkMerge(new[] { new { job.DossierID, IsSyncPDF = 1 } }.ToDataTable(), "cron_job_wipo");
            if (msg.Length > 0) return msg;
            return msg;
        }
        private string GetEdocID(CronjobSyncWipo job, out EDocVM result)
        {
            result = new();
            WipoHelper.RenderEdocID(job, out string xmlString);
            string msg = APIHelper.CallApiRaw(Constant.URL_SYNC_WIPOIPAS, "POST", "", xmlString, out string responseBody, "text/xml", 60000);
            if (msg.Length > 0) return msg;
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(responseBody);

            XmlNamespaceManager nsManager = new XmlNamespaceManager(doc.NameTable);
            nsManager.AddNamespace("ns2", "http://ipas.wipo.int/IpasServices");
            nsManager.AddNamespace("S", "http://schemas.xmlsoap.org/soap/envelope/");

            var sqlColumnList = doc.SelectNodes("//ns2:SqlFetchAllResponse/return/sqlColumnList", nsManager);
            foreach (XmlNode column in sqlColumnList)
            {
                double columnNum = Convert.ToDouble(column.SelectSingleNode("columnNum/doubleValue").InnerText);

                if (columnNum == 1.0)
                {
                    result.EDocSeq = column.SelectSingleNode("sqlColumnValue").InnerText;
                }
                else if (columnNum == 2.0)
                {
                    result.EDocSer = column.SelectSingleNode("sqlColumnValue").InnerText;
                }
                else if (columnNum == 3.0)
                {
                    result.EDocNbr = column.SelectSingleNode("sqlColumnValue").InnerText;
                }
                else if (columnNum == 4.0)
                {
                    result.EdocID = column.SelectSingleNode("sqlColumnValue").InnerText;
                }
            }
            return msg;
        }
        public string DongBoPdf(CronjobSyncWipo job, EDocVM edocVM)
        {
            string msg = "";
            try
            {
                msg = ExportFileBL.DowLoadFileFromUrl(job.ReceiptUrl.Replace("https://media-dichvucong.ipvietnam.gov.vn/", "http://192.168.200.123:8080/"), out MemoryStream memori);
                if (msg.Length > 0) return msg;
                byte[] byteArray = memori.ToArray();
                ByteArrayContent byteContent = new(byteArray);
                using var httpClient = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Post, $"{Constant.URL_SYNC_WIPOIPAS_EDMS}/updateEdmsDocumentContent?contentSequence=1&contentDescription=&docSequence={edocVM.EDocSeq}&docSeries={edocVM.EDocSer}&contentType=PDF&docNumber={edocVM.EDocNbr}");
                request.Content = byteContent;
                var response = httpClient.SendAsync(request).Result;
                if (response.IsSuccessStatusCode) 
                return "";
            }
            catch (Exception ex)
            {
                msg = $"Lỗi: {ex.Message}. Stacktrace: {ex.StackTrace}";
            }
            return msg;
        }
        public string UserdocReceive(CronjobSyncWipo job, string docNbr, string DocSeqNbr)
        {
            string msg = "";
            try
            {
                string DocOrigin = "";
                string DocSeqTyp = "";
                if (job.DonVi == "HNI") DocOrigin = "HNA";
                else if (job.DonVi == "HCM") DocOrigin = "HCA";
                else if (job.DonVi == "ĐNG") DocOrigin = "ĐNA";
                string ProfileCode = "";
                string UserdocType = "";
                GetApplicationTypeAndSubType(job.ProfileType, out string ApplicationType, out string ApplicationSubType);
                DocSeqTyp = "TLBS";
                UserdocType = "998";
                UserdocReceiveVM userdocReceiveVM = new()
                {
                    docNbr = docNbr,
                    docSeries = DateTime.Now.ToString("yyyy"),
                    docOrigin = DocOrigin,
                    docSeqNbr =  DocSeqNbr,
                    docSeqName = "",
                    docSeqSeries = DateTime.Now.ToString("yyyy"),
                    docSeqType = "TLBS",
                    fileNbr = job.ProfileCode.Split("-")[2],
                    fileSeq = "VN",
                    fileSeries = job.ProfileCode.Split("-")[1],
                    fileType = job.ProfileCode.Split("-")[0],
                    SendDate = job.SendDate,
                    userdocType = UserdocType
                };
                WipoHelper.RenderUserdocReceive(userdocReceiveVM, out string xmlString);
                msg = APIHelper.CallApiWipo(Constant.URL_SYNC_WIPOIPAS, "POST", "", xmlString, out string responseBody, "text/xml", 60000);
                if (responseBody.Contains("already exists")) return "";
                else return msg;
            }
            catch (Exception ex)
            {
                return msg = $"Lỗi: {ex.Message}. Stacktrace: {ex.StackTrace}";
            }
        }
        private string GetDocNbr(CronjobSyncWipo job)
        {
            try
            {
                WipoHelper.RenderDocNbr(job, out string xmlString);
                string msg = APIHelper.CallApiWipo(Constant.URL_SYNC_WIPOIPAS, "POST", "", xmlString, out string responseBody, "text/xml", 60000);
                if (msg.Length > 0) return msg;
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(responseBody);
                string docNbr = xmlDoc.SelectSingleNode("//sqlColumnValue").InnerText;
                return docNbr; // Trả về giá trị của DocNbr
            }
            catch (Exception ex)
            {
                return $"Lỗi: {ex.Message}. Stacktrace: {ex.StackTrace}";
            }
        }
        private string GetDocSeqNbr(CronjobSyncWipo job)
        {
            try
            {
                WipoHelper.RenderDocSeqNbr(job, out string xmlString);
                string msg = APIHelper.CallApiWipo(Constant.URL_SYNC_WIPOIPAS, "POST", "", xmlString, out string responseBody, "text/xml", 60000);
                if (msg.Length > 0) return msg;
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(responseBody);
                string docSeqNbr = xmlDoc.SelectSingleNode("//sqlColumnValue").InnerText;
                return docSeqNbr; // Trả về giá trị của DocSeqNbr
            }
            catch (Exception ex)
            {
                return $"Lỗi: {ex.Message}. Stacktrace: {ex.StackTrace}".ToMessageForUser();
            }
        }
        private void GetApplicationTypeAndSubType(string profileType, out string ApplicationType, out string ApplicationSubType)
        {
            switch (profileType)
            {
                case "1": // sáng chế
                    ApplicationType = "1";
                    ApplicationSubType = "1";
                    break;
                case "2":          //GPHI

                    ApplicationType = "2";
                    ApplicationSubType = "2";
                    break;
                case "3": // kiểu dáng
                    ApplicationType = "3";
                    ApplicationSubType = "3";
                    break;
                case "4": // nhãn hiệu
                    ApplicationType = "4";
                    ApplicationSubType = "4";
                    break;
                case "6":  //chỉ dẫn địa lý
                    ApplicationType = "6";
                    ApplicationSubType = "6";
                    break;
                case "7":   //thiết kế bố trí
                    ApplicationType = "7";
                    ApplicationSubType = "7";
                    break;
                default:
                    ApplicationType = "";
                    ApplicationSubType = "";
                    break;
            }
        }
        private string DailyLogInsertOrUpdate(CronjobSyncWipo job, DateTime date, int Type = 1)
        {
            string DocOrigin = "";
            if (job.DonVi == "HNI") DocOrigin = "HNA";
            else if (job.DonVi == "HCM") DocOrigin = "HCA";
            else if (job.DonVi == "ĐNG") DocOrigin = "ĐNA";
            var model = new DailyLogInsertUpdate()
            {
                ServiceName = Type == 1 ? "DailyLogUpdate" : "DailyLogInsert",
                Date = date,
                DocOrigin = DocOrigin,
                DocLog = "E"
            };
            WipoHelper.RenderDailylogInsert(model, out string xmlString);
            string msg = APIHelper.CallApiWipo(Constant.URL_SYNC_WIPOIPAS, "POST", "", xmlString, out string responseBody, "text/xml", 60000);
            if (msg.Length > 0) return msg;
            return msg;
        }
    }
}

using BSS;
using DVC.Services;
using DVC.Ultilities;
using DVC.ViewModels;
using DVC.ViewModels.SyncWipoIpas;
using Microsoft.Extensions.Hosting;
using MiniSqlParser;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace DVC.Service.CronJob
{
    public class SyncWipoWorker : BackgroundService
    {
        private readonly ITemplateSingleTonService _iTemplateSerivce;
        public SyncWipoWorker(ITemplateSingleTonService iTemplateService)
        {
            _iTemplateSerivce = iTemplateService;
        }
        static int waitTime = 2000;
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (BSS.Common.GetSettingWithDefault("IS_RUN_WORKER", "") != "1") return;
            if (BSS.Common.GetSettingWithDefault("IS_PRODUCT", "") != "1") return;
            await Task.Run(async () =>
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    HandleSyncWipoAsync();
                    await Task.Delay(waitTime, stoppingToken);
                    if (waitTime > 300000) waitTime = 300000;
                }
            });
        }
        private void HandleSyncWipoAsync()
         {
            string msg = DBM.GetList("usp_CronJobSyncWipo_GetList", out List<CronjobSyncWipo> list);
            if (msg.Length > 0) Ultils.AddErrorLog($"Error - [CronJobWipo_GetList]: {msg}");
            if (list.IsEmpty()) { waitTime += 20000; return; }
                                waitTime = 2000;

            Parallel.ForEach(list, new ParallelOptions { MaxDegreeOfParallelism = 1 }, job =>
            {
                string msg2 = "";
                try
                {
                    msg2 = SyncDossier(job);
                }
                catch (Exception ex)
                {
                    msg2 = ex.Message;
                }
                
                if (msg2.Length > 0) Ultils.AddErrorLog($"Sync Wipo.ProfileType: {job.ProfileType}. DossierID: {job.DossierID}. {msg2}");
                
            });
        }
        private string UpdateStatus(Guid DossierID, int Status, int CountError = 0, string Message = "")
        {
            if (Status == QueueStatus.XuLyLoi) return DBM.BulkMerge( new[] { new { DossierID, Status, CountError, Message } }.ToDataTable(), "cron_job_wipo");
            return DBM.BulkMerge( new[] { new { DossierID, Status } }.ToDataTable(), "cron_job_wipo");
        }
        private string SyncDossier(CronjobSyncWipo job)
        {
            string msg = "";
            //msg = DailyLogOpenOrClose(job, job.SendDate, 1);
            //if (msg.Length > 0 && !msg.Contains("Log already open"))
            //{
            //    if (msg.Contains("Not Found"))
            //    {
            //        msg = DailyLogInsertOrUpdate(job, job.SendDate, 1);
            //        if (msg.Length > 0) msg += msg;
            //    }
            //    else if (msg.Contains("is open, close it and then retry"))
            //    {
            //        string pattern = @"\b\d{1,2}/\d{1,2}/\d{4}\b";
            //        Match match = Regex.Match(msg, pattern);
            //        if (match.Success)
            //        {
            //            string date = match.Value;
            //            msg = DailyLogOpenOrClose(job, DateTime.ParseExact(date, "dd/MM/yyyy", null), 0);
            //            if (msg.Length > 0) msg += msg;
            //            msg = DailyLogOpenOrClose(job, job.SendDate, 1);
            //            if (msg.Length > 0) msg += msg;
            //        }
            //        else msg += msg;
            //    }
            //    else
            //    {
            //        msg += msg;
            //    }
            //}
            msg = DailyLogInsertOrUpdate(job, job.SendDate, 1);
            if (msg.Length > 0) return msg;
            EDocVM result = new();
            string docNbr = GetDocNbr(job);
            if (job.ProfileType == "1" || job.ProfileType == "2" || job.ProfileType == "3" || job.ProfileType == "7")
            {
                msg = FileReceive(job, docNbr);
                if (msg.Length > 0) msg += msg;
                msg = PatentInsert(job);
                if (msg.Length > 0) msg += msg;
            }
            else if (job.ProfileType == "4" || job.ProfileType == "6")
            {
                msg = FileReceive(job, docNbr);
                if (msg.Length > 0) msg += msg;
                msg = MarkInsert(job);
                if (msg.Length > 0) msg += msg;
            }
            else
            {
                string DocSeqNbr = GetDocSeqNbr(job);
                msg = UserdocReceive(job, docNbr, DocSeqNbr);
                if (msg.Length > 0) msg += msg;
                msg = UserdocInsert(job, docNbr, DocSeqNbr);
                if (msg.Length > 0) msg += msg;
            }
            Ultils.AddActivityLog($"SyncDossier: {job.DossierID}");
            if (msg.Length > 0)
            {
                msg = UpdateStatus(job.DossierID, QueueStatus.XuLyLoi, job.CountError + 1, msg);
            }
            else
            {
                msg = UpdateStatus(job.DossierID, QueueStatus.DaXuLy);
            }
            return msg;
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
        private void GetUserdocTypeBS(string ProfileCode, out string UserdocType)
        {
            UserdocType = "";
            if (ProfileCode.StartsWith("1")) UserdocType = "1151";
            else if (ProfileCode.StartsWith("2")) UserdocType = "2151";
            else if (ProfileCode.StartsWith("3")) UserdocType = "3151";
            else if (ProfileCode.StartsWith("4")) UserdocType = "4151";
            else if (ProfileCode.StartsWith("6")) UserdocType = "6151";
            else if (ProfileCode.StartsWith("7")) UserdocType = "7151";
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
        private string FileReceive(CronjobSyncWipo job, string docNbr)
        {
            //Body của FileReceive
            string DocOri = "";
            if (job.DonVi == "HNI") DocOri = "HNA";
            else if (job.DonVi == "HCM") DocOri = "HCA";
            else if (job.DonVi == "ĐNG") DocOri = "ĐNA";
            GetApplicationTypeAndSubType(job.ProfileType, out string ApplicationType, out string ApplicationSubType);
            var jsonObject = JsonDocument.Parse(job.InfoFee).RootElement;
            if (job.ProfileType == "4") ApplicationSubType = jsonObject.GetProperty("NH_Type").ObjToString();
            FileReceiveVM fileReceiveVM = new()
            {
                DocNbr = docNbr,
                DocSeries = job.SendDate.ToString("yyyy"),
                DocOrigin = DocOri,
                ApplicationSubType = ApplicationSubType,
                ApplicationType = ApplicationType,
                DocLog = "E",
                FileNbr = job.ProfileCode.Substring(job.ProfileCode.Length - 5),
                FileSeq = "VN",
                FileSeries = job.SendDate.ToString("yyyy"),
                FileType = job.ProfileType,
                ReceiptDate = job.SendDate,
                totalFee = job.TotalFee
            };
            //Chạy api FileReceive
            try
            {
                WipoHelper.RenderFileReceive(fileReceiveVM, out string xmlString);
                string msg = APIHelper.CallApiWipo(Constant.URL_SYNC_WIPOIPAS, "POST", "", xmlString, out string responseBody, "text/xml", 60000);
                if (responseBody.Contains("already exists")) return "";
                else return msg;
            }
            catch (Exception ex)
            {
                return $"Lỗi: {ex.Message}. Stacktrace: {ex.StackTrace}";
            }
        }
        private string PatentInsert(CronjobSyncWipo job)
        {
            string msg = "";
            try
            {
                //Body của PatentInsert
                GetApplicationTypeAndSubType(job.ProfileType, out string ApplicationType, out string ApplicationSubType);
                BodyPatent patentInserVM = new BodyPatent()
                {
                    FileNbr = job.ProfileCode[^5..],
                    FileSeq = "VN",
                    fileSeries = job.ProfileCode.Split('-')[1],
                    fileType = job.ProfileType,
                    applicationSubtype = ApplicationSubType,
                    applicationType = ApplicationType,
                    filingDate = job.SendDate,
                    lawCode = "3",
                    title = job.ObjectName,
                    englishTitle = job.ObjectName.StringRemoveMarkVietnamese(),
                    nationalityCountryCode = "VN",
                    personName = job.OwnerName,
                    residenceCountryCode = "VN",
                    stateCode = job.DonVi,
                    addressStreet = job.Address,
                    representNationalityCountryCode = "VN",
                    representName = job.Represent,
                    representResidenceCountryCode = "VN",
                    representStateCode = job.DonVi,
                    representAddressStreet = job.RepresentAddress,
                    telephone = job.RepresentPhoneNumber,
                    email = job.RepresentEmail,
                    Organize = job.Organize
                };
                WipoHelper.RenderPatentInsert(patentInserVM, out string xmlString);
                xmlString = xmlString.Replace("&", "&amp;");
                msg = APIHelper.CallApiWipo(Constant.URL_SYNC_WIPOIPAS, "POST", "", xmlString, out string responseBody, "text/xml", 60000);
                if (msg.Length > 0)
                {
                    xmlString = xmlString.Replace("PatentInsert", "PatentUpdate");
                    msg = APIHelper.CallApiWipo(Constant.URL_SYNC_WIPOIPAS, "POST", "", xmlString, out responseBody, "text/xml", 60000);
                    if (msg.Length > 0) return msg;
                }
                return msg;
            }
            catch (Exception ex)
            {
                return msg = $"Lỗi: {ex.Message}. Stacktrace: {ex.StackTrace}";
            }
        }
        private string MarkInsert(CronjobSyncWipo job)
        {
            string msg = "";
            try
            {
                string DocOri = "";
                if (job.DonVi == "HNI") DocOri = "HNA";
                else if (job.DonVi == "HCM") DocOri = "HCA";
                else if (job.DonVi == "ĐNG") DocOri = "ĐNA";
                //Body của PatentInsert
                GetApplicationTypeAndSubType(job.ProfileType, out string ApplicationType, out string ApplicationSubType);
                var jsonObject = JsonDocument.Parse(job.InfoFee).RootElement;
                if (job.ProfileType == "4") ApplicationSubType = jsonObject.GetProperty("NH_Type").ObjToString();
                BodyPatent markInserVM = new()
                {
                    FileNbr = job.ProfileCode[^5..],
                    FileSeq = "VN",
                    fileSeries = job.ProfileCode.Split('-')[1],
                    fileType = job.ProfileType,
                    applicationSubtype = ApplicationSubType,
                    applicationType = ApplicationType,
                    filingDate = job.SendDate,
                    lawCode = "3",
                    title = job.ObjectName,
                    englishTitle = job.ObjectName.StringRemoveMarkVietnamese(),
                    nationalityCountryCode = "VN",
                    personName = job.OwnerName,
                    residenceCountryCode = "VN",
                    stateCode = job.DonVi,
                    addressStreet = job.Address,
                    representNationalityCountryCode = "VN",
                    representName = job.Represent,
                    representResidenceCountryCode = "VN",
                    representStateCode = job.DonVi,
                    representAddressStreet = job.RepresentAddress,
                    telephone = job.RepresentPhoneNumber,
                    email = job.RepresentEmail,
                    Organize = job.Organize
                };
                WipoHelper.RenderMarkInsert(markInserVM, out string xmlString);
                xmlString = xmlString.Replace("&", "&amp;");
                msg = APIHelper.CallApiWipo(Constant.URL_SYNC_WIPOIPAS, "POST", "", xmlString, out string responseBody, "text/xml", 60000);
                if (msg.Length > 0)
                {
                    xmlString = xmlString.Replace("MarkInsert", "MarkUpdate");
                    msg = APIHelper.CallApiWipo(Constant.URL_SYNC_WIPOIPAS, "POST", "", xmlString, out responseBody, "text/xml", 60000);
                    if (msg.Length > 0) return msg;
                }
                return msg;

            }
            catch (Exception ex)
            {
                return msg = $"Lỗi: {ex.Message}. Stacktrace: {ex.StackTrace}";
            }
        }
        private string GetUserdocType(CronjobSyncWipo job, out string UserdocType)
        {
            UserdocType = "";
            string msg = DBM_RO.GetOne("usp_Userdoc_GetType", new { job.ProfileType }, out UserdocType);
            if (msg.Length > 0) return msg;
            if (job.ProfileType.StartsWith("DT"))
            {
                var jsonObject = JsonDocument.Parse(job.InfoFee).RootElement;
                UserdocType = "1511" + jsonObject.GetProperty("SoNam").ObjToString();
            }
            return UserdocType;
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
                if (job.DossierType == 4)
                {
                    msg = DBM_RO.GetOne("usp_Wipo_GetinforDossier", new
                    { Registerid = job.VBBH_Relative.Replace("-", "") }, out ProfileCode);
                    if (msg.Length > 0) return msg;
                    if (job.VBBH_Relative.StartsWith("5-")) ProfileCode = "5-0" + job.VBBH_Relative.Split("-")[1];
                    GetUserdocType(job, out UserdocType);
                }
                //GetApplicationTypeAndSubType(job.ProfileType, out string ApplicationType, out string ApplicationSubType);
                else if (job.ProfileCode.EndsWith("CVB"))
                {
                    GetUserdocTypeBS(job.ProfileCode, out UserdocType);
                    if (job.ProfileCode.StartsWith("1")) DocSeqTyp = "TLBS1";
                    else if (job.ProfileCode.StartsWith("2")) DocSeqTyp = "TLBS2";
                    else if (job.ProfileCode.StartsWith("3")) DocSeqTyp = "TLBS3";
                    else if (job.ProfileCode.StartsWith("4")) DocSeqTyp = "TLBS4";
                    else if (job.ProfileCode.StartsWith("6")) DocSeqTyp = "TLBS6";
                }
                else if (job.DossierType != 6 && job.DossierType != 4)
                {
                    GetUserdocType(job, out UserdocType);
                }
                else if (job.DossierType == 6 && !Regex.IsMatch(job.ProfileCode, @"^[123467]"))
                {
                    DocSeqTyp = "TLBSU";
                    UserdocType = "997";
                }
                else
                {
                    DocSeqTyp = "TLBS";
                    UserdocType = "998";
                }
                UserdocReceiveVM userdocReceiveVM = new()
                {
                    docNbr = docNbr,
                    docSeries = DateTime.Now.ToString("yyyy"),
                    docOrigin = DocOrigin,
                    docSeqNbr = job.DossierType == 6 ? DocSeqNbr : job.ProfileCode.Split("-")[2],
                    docSeqName = "",
                    docSeqSeries = DateTime.Now.ToString("yyyy"),
                    docSeqType = job.DossierType == 6 ? DocSeqTyp : job.ProfileType,
                    fileNbr = string.IsNullOrEmpty(job.DossierRelative) ?
                    (string.IsNullOrEmpty(job.DossierOrigin) ? ProfileCode.Split('-')[2] : job.DossierOrigin.Split('-')[2]) : job.DossierRelative.Split('-')[2],
                    fileSeq = "VN",
                    fileSeries = string.IsNullOrEmpty(job.DossierRelative) ?
                    (string.IsNullOrEmpty(job.DossierOrigin) ? ProfileCode.Split('-')[1] : job.DossierOrigin.Split('-')[1]) : job.DossierRelative.Split('-')[1],
                    fileType = string.IsNullOrEmpty(job.DossierRelative) ?
                    (string.IsNullOrEmpty(job.DossierOrigin) ? ProfileCode.Split('-')[0] : job.DossierOrigin.Split('-')[0]) : job.DossierRelative.Split('-')[0],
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
        private string UserdocInsert(CronjobSyncWipo job, string docNbr, string DocSeqNbr)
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
                if (job.DossierType == 4)
                {
                    msg = DBM_RO.GetOne("usp_Wipo_GetinforDossier", new
                    { Registerid = job.VBBH_Relative.Replace("-", "") }, out ProfileCode);
                    if (msg.Length > 0) return msg;
                    GetUserdocType(job, out UserdocType);
                }
                if (job.ProfileCode.EndsWith("CVB"))
                {
                    GetUserdocTypeBS(job.ProfileCode, out UserdocType);
                    if (job.ProfileCode.StartsWith("1")) DocSeqTyp = "TLBS1";
                    else if (job.ProfileCode.StartsWith("2")) DocSeqTyp = "TLBS2";
                    else if (job.ProfileCode.StartsWith("3")) DocSeqTyp = "TLBS3";
                    else if (job.ProfileCode.StartsWith("4")) DocSeqTyp = "TLBS4";
                    else if (job.ProfileCode.StartsWith("6")) DocSeqTyp = "TLBS6";
                }
                else if (job.DossierType != 6 && job.DossierType != 4)
                {
                    GetUserdocType(job, out UserdocType);
                }
                else
                {
                    if (DocSeqTyp == "") DocSeqTyp = "TLBS";
                    if (UserdocType == "") UserdocType = "998";
                }
                affectedFile file = new()
                {
                    fileNbr = string.IsNullOrEmpty(job.DossierRelative) ?
                    (string.IsNullOrEmpty(job.DossierOrigin) ? ProfileCode.Split('-')[2] : job.DossierOrigin.Split('-')[2]) : job.DossierRelative.Split('-')[2],
                    fileSeq = "VN",
                    fileSeries = string.IsNullOrEmpty(job.DossierRelative) ?
                    (string.IsNullOrEmpty(job.DossierOrigin) ? ProfileCode.Split('-')[1] : job.DossierOrigin.Split('-')[1]) : job.DossierRelative.Split('-')[1],
                    fileType = string.IsNullOrEmpty(job.DossierRelative) ?
                    (string.IsNullOrEmpty(job.DossierOrigin) ? ProfileCode.Split('-')[0] : job.DossierOrigin.Split('-')[0]) : job.DossierRelative.Split('-')[0],
                };
                GetApplicationTypeAndSubType(file.fileType, out string ApplicationType, out string ApplicationSubType);
                if (file.fileType == "4") ApplicationSubType = "1";
                BodyUserdoc userdoc = new()
                {
                    FileNbr = string.IsNullOrEmpty(job.DossierRelative) ?
                    (string.IsNullOrEmpty(job.DossierOrigin) ? ProfileCode.Split('-')[2] : job.DossierOrigin.Split('-')[2]) : job.DossierRelative.Split('-')[2],
                    FileSeq = "VN",
                    fileSeries = string.IsNullOrEmpty(job.DossierRelative) ?
                    (string.IsNullOrEmpty(job.DossierOrigin) ? ProfileCode.Split('-')[1] : job.DossierOrigin.Split('-')[1]) : job.DossierRelative.Split('-')[1],
                    fileType = string.IsNullOrEmpty(job.DossierRelative) ?
                    (string.IsNullOrEmpty(job.DossierOrigin) ? ProfileCode.Split('-')[0] : job.DossierOrigin.Split('-')[0]) : job.DossierRelative.Split('-')[0],
                    applicationSubtype = ApplicationSubType,
                    applicationType = ApplicationType,
                    filingDate = job.SendDate,
                    userdocType = UserdocType,
                    userdocName = "",
                    docNbr = docNbr,
                    docOrigin = DocOrigin,
                    docSeries = DateTime.Now.ToString("yyyy"),
                    docSeqName = "",
                    docSeqSeries = DateTime.Now.ToString("yyyy"),
                    docSeqType = job.DossierType == 6 ? DocSeqTyp : job.ProfileType,
                    docSeqNbr = job.DossierType == 6 ? DocSeqNbr : job.ProfileCode.Split("-")[2],
                    TotalFee = job.TotalFee,
                    nationalityCountryCode = "VN",
                    personName = job.OwnerName,
                    residenceCountryCode = "VN",
                    stateCode = job.DonVi,
                    addressStreet = job.Address,
                    representNationalityCountryCode = "VN",
                    representName = job.Represent,
                    representResidenceCountryCode = "VN",
                    representStateCode = job.DonVi,
                    representAddressStreet = job.RepresentAddress,
                    telephone = job.RepresentPhoneNumber,
                    email = job.RepresentEmail,
                    Organize = job.Organize
                };
                WipoHelper.RenderUserdocInsert(userdoc, out string xmlString);
                xmlString = xmlString.Replace("&", "&amp;");
                msg = APIHelper.CallApiWipo(Constant.URL_SYNC_WIPOIPAS, "POST", "", xmlString, out string responseBody, "text/xml", 60000);
                if (msg.Length > 0) return msg;
                return msg;
            }
            catch (Exception ex)
            {
                return msg = $"Lỗi: {ex.Message}. Stacktrace: {ex.StackTrace}";
            }
        }
        private string DailyLogOpenOrClose(CronjobSyncWipo job, DateTime date, int Type = 1)
        {
            string DocOrigin = "";
            if (job.DonVi == "HNI") DocOrigin = "HNA";
            else if (job.DonVi == "HCM") DocOrigin = "HCA";
            else if (job.DonVi == "ĐNG") DocOrigin = "ĐNA";
            var model = new SyncWipoVM()
            {
                ServiceName = Type == 1 ? "DailyLogOpen" : "DailyLogClose",
                DailyLogDate = date,
                DocOrigin = DocOrigin,
                DocLog = "E"
            };
            WipoHelper.RenderDailylogOpen(model, out string xmlString);
            string msg = APIHelper.CallApiWipo(Constant.URL_SYNC_WIPOIPAS, "GET", "", xmlString, out string responseBody, "text/xml", 60000);
            //if (msg.Length > 0) return msg;
            if (string.IsNullOrEmpty(responseBody)) return msg = "Dữ liệu trả về rỗng";
            return responseBody;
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

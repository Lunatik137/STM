using BSS;
using DVC.ViewModels;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DVC.Service.CronJob
{
    public class UploadFileReceiptWorker : BackgroundService
    {
        static int waitTime = 2000;
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (BSS.Common.GetSettingWithDefault("IS_RUN_WORKER", "") != "1") return;
            await Task.Run(async () =>
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    HandleReceiptAsync();
                    await Task.Delay(waitTime, stoppingToken);
                    if (waitTime > 300000) waitTime = 300000;
                }
            });
        }
        private void HandleReceiptAsync()
        {
            string msg = DBM_RO.GetList("usp_Receipt_GetListDownloadReceipt", out List<Receipt> list);
            if (msg.Length > 0) Log.ProcessError($"Error - [usp_Receipt_GetListDownloadReceipt]: {msg}");
            if (list.IsEmpty()) { waitTime += 20000; return; }
            waitTime = 2000;

            Parallel.ForEach(list, new ParallelOptions { MaxDegreeOfParallelism = 4 }, job =>
            {
                string msg2 = "";
                try
                {
                    msg2 = UploadFileReceipt(job);
                }
                catch (System.Exception ex)
                {
                    msg2 = ex.Message;
                }
                if (msg2.Length > 0) Log.ProcessError($"DoExexuteJob.Download ReceiptID: {job.Id}. {msg2}");
                else Ultils.AddActivityLog($"UploadFileReceiptWorker: {job.Id}");
            });
        }
        private string UploadFileReceipt(Receipt job)
        {
            job.ReponseVNPT = job.ReponseVNPT.Substring(job.ReponseVNPT.LastIndexOf("-") + 1, job.ReponseVNPT.IndexOf("_") - job.ReponseVNPT.LastIndexOf("-") - 1);
            string msg = VnptHelper.GetVntpPattern(job.DonVi, out AccountInfoVNPT accountInfoVNPT);
            if (msg.Length > 0) return msg;
            string ReceiptFile = "";
            msg = VnptHelper.TaiXuongBienLai(job, new DownloadInvPDFFkeyNoPay()
            {
                fkey = job.ReponseVNPT,
                AccountInfoVNPT = accountInfoVNPT,
            }, out ReceiptFile);
            if (msg.Length > 0) Ultils.AddErrorLog($"[Worker]:  ReceiptID: {job.Id}:  " + msg);
            msg = DBM.BulkMerge(new[] { new { job.Id, ReceiptFile } }.ToDataTable(), "receipt");
            if (msg.Length > 0) return msg;
            return "";
        }
    }
}

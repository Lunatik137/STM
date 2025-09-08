using BSS;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace STM.Service
{
    public class InsertLogData : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Run(async () =>
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    AddLogActivityData();
                    AddLogErrorData();
                    await Task.Delay(500, stoppingToken);
                }
            });
        }

        private void AddLogActivityData()
        {
            if (CacheObject.lstLogActivity.Count == 0) return;
            List<LogActivity> listData = CacheObject.lstLogActivity.ToList();
            CacheObject.lstLogActivity.Clear();
            DoAddLogActivityData(listData);
        }

        private void DoAddLogActivityData(List<LogActivity> listData)
        {
            try
            {
                string msg = DBM.BulkCopy(listData.ToDataTable(), "logactivity");
                if (msg.Length > 0) Ultils.AddErrorLog(msg);
            }
            catch (Exception ex)
            {
                Log.WriteErrorLog("DoAddLogActivityData Error: " + ex.Message);
            }
        }

        private void AddLogErrorData()
        {
            if (CacheObject.lstLogError.Count == 0) return;
            List<LogError> listData = CacheObject.lstLogError.ToList();
            CacheObject.lstLogError.Clear();
            DoAddLogErrorData(listData);
        }

        private void DoAddLogErrorData(List<LogError> listData)
        {
            try
            {
                string msg = DBM.BulkCopy(listData.ToDataTable(), "logerror");
                if (msg.Length > 0) Log.WriteErrorLog(msg);
            }
            catch (Exception ex)
            {
                Log.WriteErrorLog("DoAddLogErrorData Error: " + ex.Message);
            }
        }
    }
}
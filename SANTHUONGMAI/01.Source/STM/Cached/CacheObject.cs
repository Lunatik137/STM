using BSS;
using STM.Model;
using STM.ViewModels;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Jitbit.Utils;
using System;

public class CacheType
{
    public const int Translation = 1;
    public const int DossierCate = 2;
    public const int HinhThucNop = 3;
    public const int PaymentStatus = 4;
    public const int RepresentativeByType = 5;
}

static public class CacheObject
{
    public static FastCache<string, List<Function>> FCacheUserFunction = new FastCache<string, List<Function>>();
    private static int? _totalHoSo; // Tổng số hồ sơ trong ngày
    public static int ToTalHoSo
    {
        get
        {
            if (_totalHoSo == null)
            {
                DBM.GetOne("usp_Create_MaHS", new { }, out object Count);
                _totalHoSo = Count.ToNumber(0);
            }
            return _totalHoSo.ToNumber(0);
        }
        set { _totalHoSo = value; }
    }

    private static int _YearlyInvoiceCount = 0; // Sinh ID của hóa đơn theo năm
    public static int YearlyInvoiceCount
    {
        get
        {
            if (_YearlyInvoiceCount == 0)
            {
                // Sinh ID của hóa đơn theo năm
                DBM.GetOne("usp_Invoice_GetMaxId", out object Count);
                _YearlyInvoiceCount = Count.ToNumber(0);
            }
            return ++_YearlyInvoiceCount;
        }
    }


    private static int _totalPbtHNI = 0; // Sinh số phiếu báo thu trong ngày
    private static int _totalPbtDNG = 0; // Sinh số phiếu báo thu trong ngày
    private static int _totalPbtHCM = 0; // Sinh số phiếu báo thu trong ngày
    private static DateTime _LastUpdatePbt = DateTime.Now; // Sinh số phiếu báo thu trong ngày
    private static object _OnProcessPbtLockObject = new object();
    public static int GetPhieuBaoThuNbr(string DonVi)
    {
        lock (_OnProcessPbtLockObject)
        {
            return DoGetPhieuBaoThuNbr(DonVi);
        }
    }

    private static int DoGetPhieuBaoThuNbr(string DonVi)
    {
        int _totalPbt = 0;
        // resset đầu ngày
        if (_LastUpdatePbt.Date < DateTime.Now.Date)
        {
            _totalPbtHNI = _totalPbtDNG = _totalPbtHCM = 0;
            _LastUpdatePbt = DateTime.Now;
        }

        // Tính giá trị
        switch (DonVi)
        {
            case "HNI": _totalPbt = _totalPbtHNI; break;
            case "ĐNG": _totalPbt = _totalPbtDNG; break;
            case "HCM": _totalPbt = _totalPbtHCM; break;
        }

        Ultils.AddActivityLog($"GetPhieuBaoThuNbr1: {DonVi}: {_totalPbt}");
        try
        {
            if (_totalPbt > 0) return ++_totalPbt;
            string msg = DBM_RO.ExecStore("usp_Invoice_GetMaxPBTNbr", new { DonVi }, out _totalPbt);
            if (msg.Length > 0)
            {
                Ultils.AddErrorLog($"GetPhieuBaoThuNbr: {msg}");
                return 0;
            }
            ++_totalPbt;
            Ultils.AddActivityLog($"GetPhieuBaoThuNbr2: {DonVi}: {_totalPbt}");
        }
        catch (Exception ex)
        {
            Ultils.AddActivityLog(ex.Message);
            return 0;
        }
        finally
        {
            // Gán lại giá trị
            Ultils.AddActivityLog($"GetPhieuBaoThuNbr End: {DonVi}: {_totalPbt}");
            if (_totalPbt > 0)
                switch (DonVi)
                {
                    case "HNI": _totalPbtHNI = _totalPbt; break;
                    case "ĐNG": _totalPbtDNG = _totalPbt; break;
                    case "HCM": _totalPbtHCM = _totalPbt; break;
                }
        }

        return _totalPbt;
    }


    static ConcurrentDictionary<int, List<object>> ht = new ConcurrentDictionary<int, List<object>>();
    public static ConcurrentQueue<LogActivity> lstLogActivity = new ConcurrentQueue<LogActivity>();
    public static ConcurrentQueue<LogError> lstLogError = new ConcurrentQueue<LogError>();
    public static Dictionary<string, ObjectFile> lstFile = new Dictionary<string, ObjectFile>();

    static string ResetCacheDatabyCacheType(int cacheType)
    {
        List<object> dataNew = new List<object>();
        string msg = "";
        switch (cacheType)
        {
            case CacheType.Translation:
                //msg = DBM_RO.GetList("usp_BE_Core_GetAllCore", new { }, out List<Translation> lstCore);
                //dataNew = lstCore.Cast<object>().ToList();
                break;
            case CacheType.DossierCate:
                break;
        }

        if (msg.Length > 0) return msg;

        if (!ht.TryRemove(cacheType, out List<object> temp)) return $"Remove cache faild: {cacheType}";
        if (!ht.TryAdd(cacheType, dataNew))
        {
            ht.TryAdd(cacheType, temp);
            return $"Reset cache faild: {cacheType}";
        }
        return "";
    }
}
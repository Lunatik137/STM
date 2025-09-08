using BSS;
using CommonCache;
using STM;
using STM.Model.CachedModel;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

//public interface ICacheSystemKey
//{
//    string GetAllSystemKey(out List<SystemKeyCached> result);
//    string GetSystemKeyByCodeKey(string CodeKey, out SystemKeyCached systemKey);
//    string GetLstSystemKeyByParentID(int parentId, out List<SystemKeyCached> result);
//    string GetLstSystemKeyByParentCode(string parentCodeKey, out List<SystemKeyCached> lstSystemKey);
//    string GetLstSystemKeyByParentCodeWithParent(string parentCodeKey, out List<SystemKeyCached> lstSystemKey);
//    string GetDescriptionByCodeKey(string codeKey, out string codeValue);
//    string GetSystemKeyByParentCodeKeyAndValue(string CodeKey, int CodeValue, out SystemKeyCached systemKey);
//    string GetCodeValueByCodeKey(string codeKey, out int codeValue);
//    string GetDescriptionByParentKey(string codeKey, int codeValue);
//}

public static class CacheSystemKey
{
    private static ConcurrentBag<SystemKeyCached> lstCacheSystemKey = null;
    public static string GetAllSystemKey()
    {
        //return DataCached.GetAllSystemKey(out result);
        string msg = DBM.GetList("usp_SystemKey_GetAll", out List<SystemKeyCached> lstCache);
        if (msg.Length > 0)
        {
            Ultils.AddErrorLog(msg);
            return msg;
        }

        lstCacheSystemKey = new ConcurrentBag<SystemKeyCached>();
        foreach (var item in lstCache)
        {
            lstCacheSystemKey.Add(item);
        }

        return msg;
    }
    public static string GetSystemKeyByCodeKey(string CodeKey, out SystemKeyCached systemKey)
    {
        systemKey = null;
        if (lstCacheSystemKey == null)
        {
            string msg = GetAllSystemKey();
            if (msg.Length > 0) return msg;
        }
        if (!string.IsNullOrEmpty(CodeKey)) CodeKey = CodeKey.ToLower();
        systemKey = lstCacheSystemKey.FirstOrDefault(m => m.CodeKey.ToLower() == CodeKey);
        return "";
    }

    public static string GetSystemKeyByParentCodeKeyAndValue(string ParentCodeKey, int CodeValue, out SystemKeyCached systemKey)
    {
        systemKey = new SystemKeyCached();
        string msg = GetLstSystemKeyByParentCode(ParentCodeKey, out List<SystemKeyCached> output);
        if (msg.Length > 0) return msg;

        systemKey = output.FirstOrDefault(m => m.CodeValue == CodeValue);
        return "";
    }

    public static string GetLstSystemKeyByParentID(int parentId, out List<SystemKeyCached> result)
    {
        result = new List<SystemKeyCached>();
        if (lstCacheSystemKey == null)
        {
            string msg = GetAllSystemKey();
            if (msg.Length > 0) return msg;
        }
        result = lstCacheSystemKey.Where(m => m.ParentID == parentId).ToList();
        return "";
    }
    public static string GetLstSystemKeyByParentCode(string parentCodeKey, out List<SystemKeyCached> lstSystemKey)
    {
        string msg;
        lstSystemKey = new List<SystemKeyCached>();
        if (lstCacheSystemKey == null)
        {
            msg = GetAllSystemKey();
            if (msg.Length > 0) return msg;
        }
        lstSystemKey = lstCacheSystemKey.ToList();

        if (parentCodeKey.ObjToString().StringRemoveMarkVietnameseToLower().Equals("all"))
        {
            msg = GetAllSystemKey();
            if (msg.Length > 0) return msg;
        }
        else
        {
            lstSystemKey = new List<SystemKeyCached>();

            msg = GetSystemKeyByCodeKey(parentCodeKey, out SystemKeyCached parentSystemkey);
            if (msg.Length > 0) return msg;
            if (parentSystemkey == null) return "";

            msg = GetLstSystemKeyByParentID(parentSystemkey.ID, out lstSystemKey);
            if (msg.Length > 0) return msg;
            if (lstSystemKey.Count == 0) lstSystemKey.Add(parentSystemkey);
        }

        return "";
    }

    public static string GetLstSystemKeyByParentCodeWithParent(string parentCodeKey, out List<SystemKeyCached> lstSystemKey)
    {
        lstSystemKey = new List<SystemKeyCached>();
        //string msg = GetAllSystemKey(out List<SystemKey> output);
        //if (msg.Length > 0) return msg;

        string msg = GetSystemKeyByCodeKey(parentCodeKey, out SystemKeyCached parentSystemkey);
        if (msg.Length > 0) return msg;
        if (parentSystemkey == null) return "";

        msg = GetLstSystemKeyByParentID(parentSystemkey.ID, out lstSystemKey);
        if (msg.Length > 0) return msg;

        lstSystemKey.Add(parentSystemkey);
        return "";
    }

    /// <summary>
    /// Lấy ra Codevalue bằng Codekey
    /// </summary>
    /// <param name="codeKey"></param>
    /// <param name="codeValue"></param>
    /// <returns></returns>
    public static string GetCodeValueByCodeKey(string codeKey, out int codeValue)
    {
        codeValue = 0;
        string msg = GetSystemKeyByCodeKey(codeKey, out SystemKeyCached systemKey);
        if (msg.Length > 0) return msg;
        if (systemKey == null) return "";
        codeValue = systemKey.CodeValue;
        return "";
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="codeKey"></param>
    /// <param name="codeValue"></param>
    /// <returns></returns>
    public static string GetDescriptionByCodeKey(string codeKey, out string codeValue)
    {
        codeValue = "";
        string msg = GetSystemKeyByCodeKey(codeKey, out SystemKeyCached systemKey);
        if (msg.Length > 0) return msg;
        if (systemKey == null) return "";
        codeValue = systemKey.Description;
        return "";
    }

    /// <summary>
    /// Lấy ra description bằng Codekey và code value
    /// </summary>
    /// <param name="codeKey"></param>
    /// <param name="codeValue"></param>
    /// <returns></returns>
    public static string GetDescriptionByParentKey(string codeKey, int codeValue)
    {
        string msg = GetSystemKeyByParentCodeKeyAndValue(codeKey, codeValue, out SystemKeyCached systemKey);
        if (msg.Length > 0 || systemKey == null) return "";
        if (systemKey == null) return "";
        return systemKey.Description;
    }
}
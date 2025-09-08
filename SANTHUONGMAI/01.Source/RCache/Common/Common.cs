using BSS;
using CommonCache;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

public static class CacheUtils
{


    public static string GetDataCachedRaw<T>(string key, out T data)
    {
        data = default(T);
        try
        {
            if (!RCache.cache.KeyExists(key)) return "Cache not exist";
            return RCache.GetData(key, out data);
        }
        catch (Exception e)
        {
            return "[RCACHED]:" + e.Message + ". Stacktrace: " + e.StackTrace;
        }
    }


    public static string SetDataCachedRaw<T>(string key, DataTable table, out List<T> data)
    {
        data = new List<T>();
        try
        {
            string msg = Convertor.DataTableToList(table, out data);
            if (msg.Length > 0) return msg;
            RCache.cache.KeyDelete(key);
            RCache.cache.StringSet(key, JsonConvert.SerializeObject(data), TimeSpan.FromSeconds(RConstant.DEFAULT_EXPIRED));
        }
        catch (Exception ex)
        {
            return "[RCACHED]:" + ex.Message + ".Stacktrace: " + ex.StackTrace;
        }

        return "";
    }

    public static string SetDataCachedRaw<T>(string key, DataTable table, out T data)
    {
        data = default(T);
        try
        {
            string msg = Convertor.DataTableToList(table, out List<T> lst); // data = table.TableToList<T>().First();
            if (msg.Length > 0) return msg;
            data = lst.FirstOrDefault();
            RCache.cache.KeyDelete(key);
            RCache.cache.StringSet(key, JsonConvert.SerializeObject(data), TimeSpan.FromSeconds(RConstant.DEFAULT_EXPIRED));
        }
        catch (Exception ex)
        {
            return "[RCACHED]:" + ex.Message + ".Stacktrace: " + ex.StackTrace;
        }

        return "";
    }
    /// <summary>
    /// search : text*,*text,*text*
    /// </summary>
    /// <param name="search"></param>
    /// <param name="lsDelete"></param>
    /// <returns></returns>
    public static string DeleteKeyByPrefix(string search = "")
    {
        List<string> lsDelete = new List<string>();
        try
        {
            if (!string.IsNullOrWhiteSpace(search))
            {
                string msg = RCache.KeySearch(search, out lsDelete);
                if (msg.Length > 0) return msg;
            }
        }
        catch (Exception ex)
        {
            return "[RCACHED]:" + ex.Message + ".Stacktrace: " + ex.StackTrace;
        }

        return DeleteKeys(lsDelete);
    }

    /// <summary>
    /// search : text*,*text,*text*
    /// </summary>
    /// <param name="search"></param>
    /// <param name="lsDelete"></param>
    /// <returns></returns>
    public static string DeleteKeys(List<string> lsDelete)
    {
        try
        {
            if (lsDelete == null || lsDelete.Count == 0) return "";
            foreach (var item in lsDelete)
                RCache.cache.KeyDeleteAsync(item);
        }
        catch (Exception ex)
        {
            return "[RCACHED]:" + ex.Message + ".Stacktrace: " + ex.StackTrace;
        }
        return "";
    }
}

using BSS;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace CommonCache
{
    public static class RCache
    {
        private static readonly string _rCache_Server = Common.GetSettingWithDefault("RCACHE_SEVER", "127.0.0.1:6379");
        private static readonly int _dbCacheNum = Common.GetSettingWithDefault("RCACHE_DB_ID", "").ToNumber(0);


        private static Lazy<ConnectionMultiplexer> _multiplexer = new Lazy<ConnectionMultiplexer>(
            () => ConnectionMultiplexer.Connect(_rCache_Server),
            LazyThreadSafetyMode.ExecutionAndPublication);

        public static IDatabase cache = _multiplexer.Value.GetDatabase(_dbCacheNum);

        /// <summary>
        /// search : text*,*text,*text*
        /// </summary>
        /// <param name="search"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public static string KeySearch(string search, out List<string> result)
        {
            result = new List<string>();
            try
            {
                var server = _multiplexer.Value.GetServer(_rCache_Server);

                foreach (var item in search.Split(','))
                {
                    var lsKeys = server.Keys(_dbCacheNum, pattern: $"{item}").Select(e => e.ToString()).ToList();
                    result.AddRange(lsKeys);
                }
                return "";
            }
            catch (Exception e)
            {
                return "[RCACHED]:" + e.Message;
            }
        }

        public static string SetData<T>(string key, T data)
        {
            try
            {
                return SetData(key, data, RConstant.DEFAULT_EXPIRED);
            }
            catch (Exception ex)
            {
                return "[RCACHED]:" + ex.Message + "stacktrace: " + ex.StackTrace;
            }
        }
        public static string SetData<T>(string key, T data, int timeOutSecond)
        {
            try
            {
                cache.StringSet(key, JsonConvert.SerializeObject(data), TimeSpan.FromSeconds(timeOutSecond));
            }
            catch (Exception ex)
            {
                return "[RCACHED]:" + ex.Message;
            }
            return "";
        }
        public static string SetData<T>(string key, T data, TimeSpan? expire = null)
        {
            try
            {
                cache.StringSet(key, JsonConvert.SerializeObject(data), expire ?? TimeSpan.FromSeconds(60));
            }
            catch (Exception ex)
            {
                return "[RCACHED]:" + ex.Message;
            }
            return "";
        }
        public static string SetDataCalmeCase<T>(string key, T data, int timeOutSecond)
        {
            try
            {
                var jsonSerializerSettings = new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                };
                cache.StringSet(key, JsonConvert.SerializeObject(data, jsonSerializerSettings), TimeSpan.FromSeconds(timeOutSecond));
            }
            catch (Exception ex)
            {
                return "[RCACHED]:" + ex.Message;
            }
            return "";
        }
        public static string GetData<T>(string key, out T result)
        {
            result = default(T);
            try
            {
                var res = cache.StringGet(key);
                if (res.IsNull)
                    return "";
                result = JsonConvert.DeserializeObject<T>(res.ToString(), new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                });
            }
            catch (Exception ex)
            {
                return "[RCACHED]:" + ex.Message;
            }
            return "";
        }

        public static string GetData(string key, out string result)
        {
            result = "";
            try
            {
                var res = cache.StringGet(key);
                if (res.IsNull)
                    return "";
                result = res.ToString();
            }
            catch (Exception ex)
            {
                return "[RCACHED]:" + ex.Message;
            }
            return "";
        }


        public static bool InsertListItemRange<T>(string key, List<T> obj, int chunksize = 25000) where T : class
        {
            bool result = false;
            try
            {
                List<RedisValue> lst = new List<RedisValue>();

                foreach (var o in obj)
                {
                    lst.Add(JsonConvert.SerializeObject(o));
                }
                result = cache.ListLeftPush(key, lst.ToArray()) > 0;

            }
            catch (Exception ex)
            {
                Log.WriteErrorLog("[RCACHED]:" + ex.Message);
            }
            return result;
        }

    }
}
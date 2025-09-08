using BSS;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Threading;

namespace CommonCache
{
    public static class RCache
    {
        private static Lazy<ConnectionMultiplexer> _multiplexer = new Lazy<ConnectionMultiplexer>(
            () => ConnectionMultiplexer.Connect(Common.GetSettingWithDefault("RCACHE_SEVER", "127.0.0.1:6379")),
            LazyThreadSafetyMode.ExecutionAndPublication);

        public static IDatabase cache = _multiplexer.Value.GetDatabase(Common.GetSettingWithDefault("RCACHE_DB_ID", "").ToNumber(0));

        public static string SetData<T>(string key, T data)
        {
            try
            {
                cache.StringSet(key, JsonConvert.SerializeObject(data));
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "";
        }
        public static string SetData<T>(string key, T data, int timeOutSecond)
        {
            try
            {
                cache.StringSet(key, JsonConvert.SerializeObject(data), TimeSpan.FromSeconds(timeOutSecond));
            }
            catch (Exception ex)
            {
                return ex.Message;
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
                return ex.Message;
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
                return ex.Message;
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
                return ex.Message;
            }
            return "";
        }

        public async static void KeyExpire(string key, int second)
        {
            try
            {
                cache.KeyExpireAsync(key, TimeSpan.FromSeconds(second));
            }
            catch (Exception)
            {
            }
        }

        public static async void PushListCacheEventLicense<T>(object keyParam, List<dynamic> data)
        {

            var redisValues = Array.ConvertAll(data.ToArray(), item => (RedisValue)item);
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

            }
            return result;
        }
    }
}
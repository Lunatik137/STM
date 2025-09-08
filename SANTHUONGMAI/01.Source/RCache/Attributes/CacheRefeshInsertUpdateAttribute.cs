using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CommonCache
{
    public class CacheRefeshInsertUpdateAttribute : Attribute, IAsyncActionFilter
    {
        private readonly string[] _keysUpdated;
        private readonly int _timeToLeaveSeconds;

        public CacheRefeshInsertUpdateAttribute(string[] keysUpdate = null, int timeToLeaveSeconds = 1000)
        {
            _keysUpdated = keysUpdate;
            _timeToLeaveSeconds = timeToLeaveSeconds;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var cacheConfiguration = context.HttpContext.RequestServices.GetRequiredService<RedisConfiguration>();
            // Kiểm ra cache đã được sử dụng hay chưa
            if (!cacheConfiguration.Enable)
            {
                await next();
                return;
            }

            if (_keysUpdated == null || _keysUpdated.Length <= 0)
            {
                await next();
                return;
            }

            var cacheService = context.HttpContext.RequestServices.GetRequiredService<IResponseCacheService>();
            var excutedContext = await next();

            if (excutedContext.Result is ObjectResult objectResult)
            {
                foreach (var key in _keysUpdated)
                {
                    var cacheResponse = await cacheService.GetCacheResponseAsync(key);
                    if (cacheResponse != null)
                    {
                        if (Utils.GetFieldValue(objectResult.Value, "isOk").ToString().Equals("True"))
                        {
                            // Refresh cache with new thread
                            Thread thread = new Thread(() => RefreshCache(cacheService, objectResult, key));
                            thread.Start();
                        }
                    }
                }
            }
        }

        private async void RefreshCache(IResponseCacheService cacheService, ObjectResult objectResult, string key)
        {
            var cacheResponse = await cacheService.GetCacheResponseAsync(key);

            List<object> ltCache = null;
            JObject ltCacheObject = null;
            try { ltCache = JsonConvert.DeserializeObject<List<object>>(cacheResponse); }
            catch { ltCacheObject = JsonConvert.DeserializeObject<JObject>(cacheResponse); }

            var ltResult = Utils.GetFieldValue(objectResult.Value, "Object");

            if (ltCacheObject == null)
            {
                string ObjectGuidResult = Utils.GetObjectGuid(ltResult);

                var hasObjectChanged = ltCache.Any(o =>
                {
                    var x = JObject.FromObject(o);
                    return Utils.GetObjectGuid(x).Equals(ObjectGuidResult);
                });
                if (hasObjectChanged)
                {
                    for (var element = 0; element < ltCache.Count(); element++)
                    {
                        var ObjectGuidCache = Utils.GetObjectGuid(JObject.FromObject(ltCache[element]));
                        if (ObjectGuidCache != null && ObjectGuidCache.Equals(ObjectGuidResult))
                        {
                            ltCache[element] = JObject.FromObject(ltResult);
                        }
                    }
                }
                else
                {
                    ltCache.Add(JObject.FromObject(ltResult));
                }
                await cacheService.RemoveCacheResponseAsync(key);
                await cacheService.SetCacheResponseAsync(key, ltCache, TimeSpan.FromSeconds(_timeToLeaveSeconds));
            }
            else
            {
                await cacheService.RemoveCacheResponseAsync(key);
                await cacheService.SetCacheResponseAsync(key, ltResult, TimeSpan.FromSeconds(_timeToLeaveSeconds));
            }
        }
    }
}

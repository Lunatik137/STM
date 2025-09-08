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
    public class CacheRefeshDeleteAttribute : Attribute, IAsyncActionFilter, IAuthorizationFilter
    {
        private readonly string[] _keysUpdated;
        private readonly int _timeToLeaveSeconds;
        private string _requestBody;

        public CacheRefeshDeleteAttribute(string[] keysUpdate = null, int timeToLeaveSeconds = 1000)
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
                            // Refresh cache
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

            if (ltCacheObject == null)
            {
                var ltDelete = JObject.Parse(_requestBody);
                if (ltDelete != null)
                {
                    var ObjectGuidDelete = Utils.GetObjectGuid(ltDelete);

                    // Nếu request không có ObjectGuid
                    if (ObjectGuidDelete == null)
                    {
                        return;
                    }

                    for (var index = 0; index < ltCache.Count(); index++)
                    {
                        var x = JObject.FromObject(ltCache[index]);
                        if (Utils.GetObjectGuid(x).Equals(ObjectGuidDelete))
                            ltCache.RemoveAt(index);
                    }
                }
                await cacheService.RemoveCacheResponseAsync(key);
                await cacheService.SetCacheResponseAsync(key, ltCache, TimeSpan.FromSeconds(_timeToLeaveSeconds));
            }
            else
            {
                await cacheService.RemoveCacheResponseAsync(key);
            }
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var bodyStr = "";
            var req = context.HttpContext.Request;

            req.EnableBuffering();

            using (StreamReader reader
                      = new StreamReader(req.Body, Encoding.UTF8, true, 1024, true))
            {
                bodyStr = reader.ReadToEnd();
            }
            _requestBody = bodyStr.Replace("\n", "").Replace(" ", "");
            req.Body.Position = 0;
        }
    }
}

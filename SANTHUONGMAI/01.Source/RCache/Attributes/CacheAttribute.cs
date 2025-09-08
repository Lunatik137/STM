using BSS;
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
using System.Threading.Tasks;

namespace CommonCache
{
    public class RedisCacheAttribute : Attribute, IAsyncActionFilter
    {
        private readonly int _timeToLeaveSeconds;
        //private string _keySearch;

        public RedisCacheAttribute(int timeToLeaveSeconds = 3600)
        {
            _timeToLeaveSeconds = timeToLeaveSeconds;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            JObject cacheMemory = null;
            var cacheKey = GenerateCacheKeyFromRequest(context.HttpContext.Request);
            if (!string.IsNullOrEmpty(cacheKey) && RCache.cache.KeyExists(cacheKey))
                RCache.GetData(cacheKey, out cacheMemory);
            if (cacheMemory != null)
            {
                context.Result = GetCacheResponse(cacheMemory);
                RCache.KeyExpire(cacheKey, _timeToLeaveSeconds);
                return;
            }

            ((MyController)context.Controller).Id = id;

            var excutedContext = await next(); // Thực thi api

            if (excutedContext.Result is ObjectResult objectResult)
                if (Utils.GetFieldValue(objectResult.Value, "isOk").ToString().Equals("True"))
                    RCache.SetData(cacheKey, objectResult.Value, _timeToLeaveSeconds);
        }

        private string GenerateCacheKeyFromRequest(HttpRequest request)
        {
            var keyBuilder = new StringBuilder();
            keyBuilder.Append($"{request.Path.ToString().Replace("/api/", "")}");
            foreach (var (key, value) in request.Query.OrderBy(x => x.Key))
            {
                keyBuilder.Append($"|{ key}-{value}");
            }
            //keyBuilder.Append(_requestBody);
            return keyBuilder.ToString();
        }

        //public void OnAuthorization(AuthorizationFilterContext context)
        //{
        //    var bodyStr = "";
        //    var req = context.HttpContext.Request;

        //    req.EnableBuffering();

        //    using (StreamReader reader
        //              = new StreamReader(req.Body, Encoding.UTF8, true, 1024, true))
        //    {
        //        bodyStr = reader.ReadToEnd();
        //    }
        //    _requestBody = bodyStr.Replace("\n", "").Replace(" ", "");
        //    req.Body.Position = 0;
        //}

        private ContentResult GetCacheResponse(JObject cacheResponse)
        {
            var contentResult = new ContentResult
            {
                Content = JsonConvert.SerializeObject(cacheResponse),
                ContentType = "application/json",
                StatusCode = 200
            };
            return contentResult;
        }
    }
}

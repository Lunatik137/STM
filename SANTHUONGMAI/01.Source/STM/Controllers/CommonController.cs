using BSS;
using CommonCache;
using STM.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace STM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[AuthenPermission]
    
    public class CommonController : Authentication
    {
        public CommonController(IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
        }

        /// <summary>
        /// API lấy danh sách các SystemKey
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        [HttpGet("GetSystemKey")]
        public Result GetSystemKey(string key)
        {
            string msg = CacheSystemKey.GetLstSystemKeyByParentCode(key, out var result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return result.ToResultOk();
        }

        /// <summary>
        /// Xóa cache theo key search : text*,*text,*text*
        /// </summary>
        /// <param name="keySearch"></param>
        /// <returns></returns>
        [HttpGet("RemoveCache")]
        public Result RemoveCache(string keySearch)
        {
            //string msg = RCache.KeySearch(keySearch, out List<string> ltKey);
            //if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            //foreach (var key in ltKey) 
            //    RCache.cache.KeyDelete(key);
            RCache.cache.KeyDelete(keySearch);
            return Result.GetResultOk();
        }
    }
}
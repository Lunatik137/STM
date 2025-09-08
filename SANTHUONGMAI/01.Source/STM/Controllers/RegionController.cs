using BSS;
using STM.Attributes;
using STM.Model.CachedModel;
using STM.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace STM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AuthenPermission]
    
    public class RegionController : Authentication
    {
        private readonly IRegionService _iRegionService;

        public RegionController(IRegionService iRegionService, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _iRegionService = iRegionService;
        }

        [HttpGet("GetByRegionId")]
        public Result GetByRegionId(int regionId)
        {
            if (regionId <= 0) return "ID nhóm quyền không hợp lệ".ToMessageForUser().ToResultError();

            string msg = _iRegionService.GetRegionByParentId(regionId, out List<RegionCached> RegionResponse);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return RegionResponse.ToResultOk();
        }

        /// <summary>
        /// Lấy tỉnh thành của việt nam
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetLocationVN")]
        public Result GetLocationVN(int RegionId = 234)
        {
            string msg = _iRegionService.GetRegionByParentId(RegionId, out List<RegionCached> region);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return region.ToResultOk();
        }

        /// <summary>
        /// Lấy cả địa điểm con
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAllChidrenByRegionId")]
        public Result GetAllChidrenByRegionId(int RegionId = 234)
        {
            string msg = _iRegionService.GetAllChidrenByRegionId(RegionId, userToken, out var result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return result.ToResultOk();
        }
    }
}
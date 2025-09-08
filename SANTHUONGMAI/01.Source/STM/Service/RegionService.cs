using CommonCache;
using STM.Model.CachedModel;
using STM.ViewModels;
using System.Collections.Generic;
using System.Linq;

namespace STM.Services
{
    public interface IRegionService
    {
        public string GetRegionByParentId(int RegionId, out List<RegionCached> RegionResponse);
        public string GetAllChidrenByRegionId(int RegionID, UserToken userToken, out List<RegionVm> result);
        public string GetFullAddressByRegionId(int WardID, int DistrictID, int ProvinceID, string Address, out string FullAddress);
    }
    public class RegionService : IRegionService
    {
        public string GetRegionByParentId(int RegionId, out List<RegionCached> RegionResponse)
        {
            RegionResponse = null;
            string msg = DataCached.GetAllRegion(out List<RegionCached> lstRegion);

            int traversalLevel = lstRegion.Find(x => x.RegionID == RegionId).RegionLevel;

            if (msg.Length > 0) return msg;
            RegionResponse = RecusiverRegionByParentId(RegionId, traversalLevel, lstRegion);
            return "";
        }

        /// <summary>
        /// Duyệt cây region
        /// </summary>
        /// <param name="parentRegionId"></param>
        /// <param name="traversalLevel">Bằng 0 thì duyệt hết cây</param>
        /// <param name="lstBaseRegion"></param>
        /// <returns></returns>
        private List<RegionCached> RecusiverRegionByParentId(int parentRegionId, int traversalLevel, List<RegionCached> lstBaseRegion)
        {
            List<RegionCached> result = new List<RegionCached>();
            var lstRegion = lstBaseRegion.Where(r => r.ParentID == parentRegionId).ToList();
            result.AddRange(lstRegion);

            if (lstRegion.Count == 0 || (traversalLevel != 0 && lstRegion.First().RegionLevel == traversalLevel + 1)) return result;
            lstRegion.ForEach(r =>
            {
                result.AddRange(RecusiverRegionByParentId(r.RegionID, traversalLevel, lstBaseRegion));
            });
            return result;
        }

        public string GetAllChidrenByRegionId(int RegionID, UserToken userToken, out List<RegionVm> result)
        {
            result = null;

            List<RegionCached> RegionResponse = new();
            string msg = DataCached.GetAllRegion(out List<RegionCached> lstRegion);
            if (msg.Length > 0) return msg;

            List<RegionCached> region = lstRegion.Where(r => r.ParentID == RegionID).ToList();
            RegionResponse.AddRange(region);

            foreach (var item in region)
            {
                List<RegionCached> regionChild = lstRegion.Where(r => r.ParentID == item.RegionID).ToList();
                RegionResponse.AddRange(regionChild);
                RegionResponse.AddRange(lstRegion.Where(r => regionChild.Any(x => x.RegionID == r.ParentID)));
            }

            result = RegionResponse.OrderBy(r => r.RegionLevel).ThenBy(r => r.RegionName).Select(r => new RegionVm()
            {
                RegionID = r.RegionID,
                ParentID = r.ParentID,
                RegionName = r.RegionName,
                RegionLevel = r.RegionLevel,
                Order = r.Order
            }).ToList();

            return "";
        }

        public string GetFullAddressByRegionId(int WardID, int DistrictID, int ProvinceID, string Address, out string FullAddress)
        {
            FullAddress = "";
            string msg = DataCached.GetAllRegion(out List<RegionCached> lstRegionCache);
            if (msg.Length > 0) return msg;

            var wardName = "";
            var districtName = "";
            var provinceName = "";
            foreach (var item in lstRegionCache)
            {
                if (item.RegionID == WardID) wardName = item.RegionName;
                if (item.RegionID == DistrictID) districtName = item.RegionName;
                if (item.RegionID == ProvinceID) provinceName = item.RegionName;
            }

            FullAddress = Address + ", " + wardName + ", " + districtName + ", " + provinceName;
            return "";
        }
    }
}

using BSS;
using System;
using System.Collections.Generic;
using System.Data;

namespace CommonCache
{
    public static class DataCached
    {
        public static string GetDossierCateItem<T>(out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw($"{RConstant.DOSSIER_CATE}", out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM.ExecStore("usp_DossierCateItem_GetListCapSoDon", new { }, out DataTable config);
                if (msg.Length > 0) return msg;
                if (config == null || config.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw($"{RConstant.DOSSIER_CATE}", config, out data);
            }
            return "";
        }
   
        public static string GetUserToken<T>(string Token, out T data)
        {
            string msg = CacheUtils.GetDataCachedRaw($"{RConstant.USER_TOKEN}:{Token}", out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM_RO.ExecStore("usp_User_Token_SelectbyToken", new { Token }, out DataTable userToken);
                if (msg.Length > 0) return msg;
                if (userToken == null || userToken.Rows.Count == 0) return ""; // $"Token không tồn tại: {Token}".ToMessageForUser();

                CacheUtils.SetDataCachedRaw($"{RConstant.USER_TOKEN}:{Token}", userToken, out data);
            }
            return "";
        }
        public static string GetAppConfig<T>(out T data)
        {
            string msg = CacheUtils.GetDataCachedRaw($"{RConstant.APP_CONFIG}", out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM_RO.ExecStore("usp_AppConfig_GetForCached", new { }, out DataTable appConfig);
                if (msg.Length > 0) return msg;
                if (appConfig == null || appConfig.Rows.Count == 0) return "";

                return CacheUtils.SetDataCachedRaw($"{RConstant.APP_CONFIG}", appConfig, out data);
            }
            return "";
        }

        public static string GetAllSystemKey<T>(out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw($"{RConstant.SYSTEM_KEY}", out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM_RO.ExecStore("usp_SystemKey_GetAll", out DataTable lstSystemKey);
                if (msg.Length > 0) return msg;
                if (lstSystemKey == null || lstSystemKey.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw($"{RConstant.SYSTEM_KEY}", lstSystemKey, out data);
            }
            return "";
        }

        public static string GetListFunction<T>(out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw(RConstant.LIST_FUNTION, out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM_RO.ExecStore("usp_Function_GetAll", out DataTable lstFuntion);
                if (msg.Length > 0) return msg;
                if (lstFuntion == null || lstFuntion.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw($"{RConstant.LIST_FUNTION}", lstFuntion, out data);
            }
            return "";
        }

        public static string GetAllFunctionCategory<T>(out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw($"{RConstant.FUNCTION_CATEGORY}", out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM_RO.ExecStore("sp_FunctionCategory_GetAllForCached", out DataTable lstFunctionCategory);
                if (msg.Length > 0) return msg;
                if (lstFunctionCategory == null || lstFunctionCategory.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw($"{RConstant.FUNCTION_CATEGORY}", lstFunctionCategory, out data);
            }
            return "";
        }

        public static string GetAllCategoryService<T>(out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw(RConstant.CATEGORYSERVICE, out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM_RO.ExecStore("usp_CategoryService_GetAllForCached", new { }, out DataTable lstCategoryService);
                if (msg.Length > 0) return msg;
                if (lstCategoryService == null || lstCategoryService.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw(RConstant.CATEGORYSERVICE, lstCategoryService, out data);
            }
            return "";
        }

        public static string GetAllUser<T>(Guid AccountID, out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw($"{RConstant.USER}:{AccountID}", out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM_RO.ExecStore("usp_User_GetAllForCached", new { AccountID }, out DataTable lstUsers);
                if (msg.Length > 0) return msg;
                if (lstUsers == null || lstUsers.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw($"{RConstant.USER}:{AccountID}", lstUsers, out data);
            }
            return "";
        }

        public static string GetAllDepartment<T>(Guid AccountID, out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw(RConstant.DEPARTMENT, out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM_RO.ExecStore("usp_Department_GetAllForCached", new { AccountID }, out DataTable lstDepartment);
                if (msg.Length > 0) return msg;
                if (lstDepartment == null || lstDepartment.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw($"{RConstant.DEPARTMENT}:{AccountID}", lstDepartment, out data);
            }
            return "";
        }

        public static string GetUserFuntion<T>(Guid? UserId, out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw($"{RConstant.USER_ROLE}:{UserId}", out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM_RO.ExecStore("usp_Role_GetFunctionByUserId", new { UserId }, out DataTable lstFuntion);
                if (msg.Length > 0) return msg;
                if (lstFuntion == null || lstFuntion.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw($"{RConstant.USER_ROLE}:{UserId}", lstFuntion, out data);
            }
            return "";
        }

        public static string GetAllPosition<T>(out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw(RConstant.POSITION, out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM_RO.ExecStore("usp_Position_GetAllForCached", new { }, out DataTable lstPosition);
                if (msg.Length > 0) return msg;
                if (lstPosition == null || lstPosition.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw($"RConstant.POSITION", lstPosition, out data);
            }
            return "";
        }

        public static string GetAllRole<T>(out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw($"{RConstant.ROLE}", out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM_RO.ExecStore("sp_Role_GetAllForCached", out DataTable lstRole);
                if (msg.Length > 0) return msg;
                if (lstRole == null || lstRole.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw($"{RConstant.ROLE}", lstRole, out data);
            }
            return "";
        }

        public static string GetAllRegion<T>(out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw(RConstant.REGION, out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM_RO.ExecStore("usp_Region_GetAll", new { }, out DataTable lstRegion);
                if (msg.Length > 0) return msg;
                if (lstRegion == null || lstRegion.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw(RConstant.REGION, lstRegion, out data);
            }
            return "";
        }
      
        public static string GetAllOrganizSystemMem<T>(out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw(RConstant.ORGANIZ_SYSTEM_MEM, out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM_RO.ExecStore("usp_OrganizSystem_GetAllMemForCached", new { }, out DataTable ltData);
                if (msg.Length > 0) return msg;
                if (ltData == null || ltData.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw(RConstant.ORGANIZ_SYSTEM_MEM, ltData, out data);
            }
            return "";
        }

        /// <summary>
        /// Xóa cache theo key
        /// </summary>
        /// <param name="PrefixKey">Tiền tố</param>
        /// <param name="SuffixKey">Hậu tố</param>
        /// <returns></returns>
        public static string RemoveCache(string PrefixKey, string SuffixKey = "")
        {
            string key = string.IsNullOrEmpty(SuffixKey) ? PrefixKey : $"{PrefixKey}:{SuffixKey}";
            if (RCache.cache.KeyExists(key))
                return RCache.cache.KeyDelete(key) ? "" : "Lỗi xóa cache.";
            RCache.cache.KeyDelete($"{PrefixKey}:");
            return "";
        }

        public static string GetAllDossierCate<T>(out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw($"{RConstant.DOSSIER_CATE}", out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM.ExecStore("usp_DossierCate_GetAll_v2", new { }, out DataTable config);
                if (msg.Length > 0) return msg;
                if (config == null || config.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw($"{RConstant.DOSSIER_CATE}", config, out data);
            }
            return "";
        }

        public static string GetListRepresentative<T>(out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw($"{RConstant.REPRESENTATIVE}", out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM.ExecStore("usp_Representative_GetListByType", new { }, out DataTable config);
                if (msg.Length > 0) return msg;
                if (config == null || config.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw($"{RConstant.REPRESENTATIVE}", config, out data);
            }
            return "";
        }

        public static string GetForCombobox<T>(out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw($"{RConstant.SYSTEM_CATE_ITEM}", out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM.ExecStore("usp_SystemCate_Get", new { }, out DataTable config);
                if (msg.Length > 0) return msg;
                if (config == null || config.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw($"{RConstant.SYSTEM_CATE_ITEM}", config, out data);
            }
            return "";
        }

        public static string GetListPayCode<T>(out List<T> data)
        {
            string msg = CacheUtils.GetDataCachedRaw($"{RConstant.PAY_CODE}", out data);
            if (msg.Length > 0 || data == null)
            {
                msg = DBM.ExecStore("usp_DepositHistory_GetPayCode", new { }, out DataTable config);
                if (msg.Length > 0) return msg;
                if (config == null || config.Rows.Count == 0) return $"";

                return CacheUtils.SetDataCachedRaw($"{RConstant.PAY_CODE}", config, out data);
            }
            return "";
        }
    }
}

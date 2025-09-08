using BSS;
using CommonCache;
using STM.Cached;
using STM.Model.CachedModel;
using STM.Model.Role;
using STM.ViewModels;
using MoreLinq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace STM.Services
{
    public interface IRoleService
    {
        public string GetRoleById(int RoleID, UserToken userToken, out dynamic result);
        public string GetList(RoleGetListVm request, UserToken userToken, out dynamic result);
        public string DeleteRole(int RoleID, UserToken userToken);
        public string CreateUpdate(CreateUpdateRole model, UserToken userToken);
        public string GetListTab(Guid UserID, out dynamic result);
        public string Check(Guid? UserID, int TabID, string Role, out bool HasRole);
        public string GetPermission(Guid? UserID, int TabID, out Dictionary<string, bool> ButtonShow);
        public string GetAllForCombobox(UserToken userToken, out dynamic result);
    }

    public class RoleService : IRoleService
    {

        public string GetRoleById(int RoleID, UserToken userToken, out dynamic roleResponse)
        {
            roleResponse = new ExpandoObject();
            string msg = DBM_RO.GetList("usp_Role_GetOneByID", new { RoleID }, out List<RoleModel> ltRole);
            if (msg.Length > 0) return msg;
            if (RoleID != 0)
            {
                if (ltRole == null || ltRole.Count == 0 || !ltRole.Any(r => !string.IsNullOrEmpty(r.RoleName))) return "Nhóm quyền không tồn tại".ToMessageForUser();
            }

            //msg = DataCached.GetAllUser(userToken.AccountId, out List<UserInfoModel> ltUserInfo);
            //if (msg.Length > 0) return msg;

            msg = DBM_RO.GetList("sp_Role_GetAllForCached", out List<RoleTypeVM> listRoleType);
            if (msg.Length > 0) return msg;

            var role = ltRole.FirstOrDefault(r => r.RoleID != 0) ?? new RoleModel();
            ltRole = ltRole.Select(r =>
            {
                if (r.RoleID == 0)
                {
                    r.RoleID = role.RoleID;
                    r.RoleName = role.RoleName;
                    r.RoleType = role.RoleType;
                    r.Description = role.Description;
                    r.AccountId = role.AccountId;
                    r.IsDelete = role.IsDelete;
                }
                return r;
            }).ToList();

            // .. Lấy ra phân quyền hiện thị danh mục
            msg = DBM_RO.GetList("usp_RoleCategoryPost_GetByRoleID", new { RoleID }, out List<object> ltCategoryPostID);
            if (msg.Length > 0) return msg;

            roleResponse = ltRole.GroupBy(
                x => new { x.RoleID, x.RoleName, x.Description, x.IsDelete, x.AccountId, x.RoleType },
                x => new { x.CategoryId, x.Identity, x.Type, x.FunctionCategoryName, x.FunctionId, x.FunctionName, x.ApiUrl, x.ButtonShow, x.IsChecked, x.Order },
                (a, b) => new
                {
                    a.RoleID,
                    a.RoleName,
                    a.Description,
                    a.IsDelete,
                    a.AccountId,
                    a.RoleType,
                    //ListUser = RoleID == 0 ? null : ltUserInfo.Where(x => x.RoleID == a.RoleID).Select(x => new { x.UserID, x.UserName, x.FullName, DisplayName = $"{x.FullName} ({x.UserName})" }),
                    ListRole = b.GroupBy(x => new { x.CategoryId, x.Identity, x.Type, x.FunctionCategoryName },
                                                        x => new { x.FunctionId, x.FunctionName, x.ApiUrl, x.ButtonShow, x.IsChecked, x.Order },
                                                        (aa, bb) => new
                                                        {
                                                            aa.CategoryId,
                                                            aa.Identity,
                                                            aa.Type,
                                                            aa.FunctionCategoryName,
                                                            ListItem = bb.OrderBy(x => x.Order)
                                                        }),
                    ListRotype = listRoleType
                }
            ).ToList().FirstOrDefault();
            return "";
        }

        public string GetList(RoleGetListVm request, UserToken userToken, out dynamic result)
        {
            result = new ExpandoObject();

            var searchCondition = new
            {
                request.IsActive,
                RoleName = request.TextSearch,
                request.PageSize,
                request.CurrentPage,
            };

            string msg = Paging.ExecByStoreMySQL("usp_Role_GetList", "p.RoleID", searchCondition, out List<RoleVm> lt, out int total);
            if (msg.Length > 0) return msg;
            msg = DataCached.GetListFunction(out List<Function> ltFunctionCached);
            if (msg.Length > 0) return msg;
            msg = DataCached.GetAllFunctionCategory(out List<FunctionCategory> ltCategoryCached);
            if (msg.Length > 0) return msg;

            var ltFunctionCategory = ltFunctionCached.Join(ltCategoryCached, f => f.CategoryID, c => c.CategoryID, (f, c) => new { c.CategoryID, DescriptionCategory = c.Description, f.FunctionID, DescriptionFunction = f.Description });

            msg = CheckPermissionRole(userToken, out dynamic buttonShow);
            if (msg.Length > 0) return msg;

            result.data = lt.Select(x => new
            {
                x.RoleID,
                x.RoleName,
                x.Description,
                x.IsDelete,
                x.LastUpdate,
                x.RoleType,
                ListCategory = ltFunctionCategory.Join(x.ListFunction, fc => fc.FunctionID, f => f, (fc, f) => fc).GroupBy(
                    fc => new { fc.CategoryID, fc.DescriptionCategory },
                    fc => new { fc.FunctionID, fc.DescriptionFunction },
                    (c, f) => new
                    {
                        c.CategoryID,
                        c.DescriptionCategory,
                        ListFunction = f.ToList()
                    })
            });
            result.total = total;
            result.ButtonShow = buttonShow;
            return "";
        }
        private string CheckPermissionRole(UserToken userToken, out dynamic buttonShow)
        {
            buttonShow = null;
            string msg = Check(userToken.UserID, TabMenu.Role, ButtonShow.IsInsert, out bool IsInsert);
            if (msg.Length > 0) return msg;
            msg = Check(userToken.UserID, TabMenu.Role, ButtonShow.IsUpdate, out bool IsUpdate);
            if (msg.Length > 0) return msg;
            msg = Check(userToken.UserID, TabMenu.Role, ButtonShow.IsDelete, out bool IsDelete);
            if (msg.Length > 0) return msg;

            buttonShow = new
            {
                IsInsert = IsInsert,
                IsUpdate = IsUpdate,
                IsDelete = IsDelete
            };
            return "";
        }
        public string DeleteRole(int RoleID, UserToken userToken)
        {
            string msg = DBM_RO.GetOne("usp_Role_GetRoleById", new { RoleID }, out Role role);
            if (msg.Length > 0) return msg;
            if (role == null) return "Nhóm quyền không tồn tại".ToMessageForUser();

            msg = DBM.ExecStore("usp_Role_DeleteRoleById", new { RoleID });
            if (msg.Length > 0) return msg;

            Log.WriteHistoryLog("Xóa nhóm quyền: " + role.RoleName, role.RoleID.ToString(), userToken.UserID.ToString());
            Log.WriteActivityLog("Xóa nhóm quyền: " + role.RoleName, userToken.UserID, IP: userToken.IpAddress);

            // Lấy ra danh sách User
            //msg = DataCached.GetAllUser(out List<UserInfoModel> ltUserInfo);
            msg = CacheUser.GetAll(userToken.AccountID, out List<UserCached> ltUserInfo);
            if (msg.Length > 0) return msg;

            // Xóa cache
            ltUserInfo.ForEach(ui => { if (ui.RoleID == RoleID.ToString()) DataCached.RemoveCache($"{RConstant.USER_ROLE}:{ui.UserID}"); });
            DataCached.RemoveCache(RConstant.USER);
            return "";
        }

        public string CreateUpdate(CreateUpdateRole model, UserToken userToken)
        {
            string msg = "";
            if (model.RoleID > 0) // Kiểm tra role tồn tại
            {
                msg = DBM_RO.GetOne("usp_Role_GetRoleById", new { model.RoleID }, out Role role);
                if (msg.Length > 0) return msg;
                if (role == null) return "Nhóm quyền không tồn tại".ToMessageForUser();
            }

            // Kiểm tra tồn tại tên nhóm quyền
            msg = DataCached.GetAllRole(out List<Role> ltRoleCached);
            if (msg.Length > 0) return msg;
            if (ltRoleCached.Any(r => r.RoleName.Trim().ToLower() == model.RoleName.Trim().ToLower() && r.RoleID != model.RoleID))
                return $"Đã tồn tại nhóm quyền có tên: {model.RoleName}".ToMessageForUser();

            if (model.ListFuntionID.Count > 0)
            {
                // Kiểm tra tồn tại của từng funtion id
                msg = DataCached.GetListFunction(out List<Function> listFuntion);
                if (msg.Length > 0) return msg;
                model.ListFuntionID.ForEach(r =>
                {
                    if (!listFuntion.Any(k => k.FunctionID == r))
                    {
                        msg = $"Không tồn tại quyền với id = {r}".ToMessageForUser();
                        return;
                    }
                });
                if (msg.Length > 0) return msg;
            }

            // Update 2 bảng thì tạo transaction
            DBM dbm = new();
            dbm.BeginTransac();
            try
            {

                msg = dbm.ExecStore("usp_Role_InsertUpdate", new { model.RoleID, model.RoleName, model.Description, Type = model.RoleType, IsDelete = !model.IsActive }, out int roleIdNew);
                if (msg.Length > 0) return msg;

                // Xóa bảng quan hệ p_role_funtion ----- (bỏ) và p_user_role
                msg = dbm.ExecStore("usp_RoleFuntion_DeleteByRoleID", new { model.RoleID });
                if (msg.Length > 0) return msg;
                msg = dbm.ExecStore("usp_RoleCategoryPost_ClearByRoleID", new { model.RoleID });
                if (msg.Length > 0) return msg;

                //DBM.ZBulkCopy(dbm, model.ListCategoryPost.Select(cp => new { model.RoleID, CategoryID = cp }).ToDataTable(), "role_categorypost");
                //if (msg.Length > 0) return msg;

                var roleFuntion = model.ListFuntionID.Select(r => new { RoleID = roleIdNew, FunctionID = r }).Distinct().ToList();
                if (roleFuntion.Count > 0) msg = DBM.ZBulkCopy(dbm, roleFuntion.ToDataTable(), "p_role_funtion"); // Dùng bulkmerge để insert 1 loạt bản ghi
                if (msg.Length > 0) return msg;

                //var userRole = model.ListUserID.Select(u => new { UserId = u.ToString(), RoleID = roleIdNew }).Distinct().ToList();
                //if (roleFuntion.Count > 0) msg = DBM.ZBulkCopy(dbm, userRole.ToDataTable(), "p_user_role");
                //if (msg.Length > 0) return msg;

                dbm.CommitTransac();
                Log.WriteHistoryLog("Thêm mới/Cập nhật nhóm quyền: " + model.RoleName, model.RoleID.ToString(), userToken.UserID.ToString());
                Log.WriteActivityLog("Thêm mới/Cập nhật nhóm quyền: " + model.RoleName, userToken.UserID, IP: userToken.IpAddress);

                // Xóa cache -- dùng tạm do chưa dùng được KeySearch
                Action RemoveCache = () =>
                {
                    DataCached.RemoveCache($"{RConstant.USER}");
                    DataCached.RemoveCache($"{RConstant.ROLE}");

                    //msg = DataCached.GetAllUser(userToken.AccountId, out List<UserInfoModel> ltUserInfo);
                    msg = DBM_RO.GetList("usp_UserRole_GetListUserByRoleID", new { model.RoleID }, out List<object> ltUserId);
                    if (msg.Length > 0) { Log.WriteErrorLog("Lỗi remove cache -> " + msg); return; }
                    ltUserId.ForEach(u =>
                    {
                        DataCached.RemoveCache($"{RConstant.USER_ROLE}:{u.ObjToString()}");
                    });
                };
                Task task = new(RemoveCache);
                task.Start();
            }
            catch (Exception ex)
            {
                msg = ex.Message + ".Stacktrace: " + ex.StackTrace;
                return msg;
            }
            finally
            {
                // trường hợp có lỗi thì rollback transaction
                if (msg.Length > 0 && dbm.transac != null) dbm.RollBackTransac();
                dbm.Dispose();
            }
            return "";
        }

        public string GetListTab(Guid UserID, out dynamic result)
        {
            result = null;
            try
            {
                string msg = DataCached.GetAllFunctionCategory(out List<FunctionCategory> ltFunctionCategory);
                if (msg.Length > 0) return msg;

                msg = DataCached.GetUserFuntion(UserID, out List<Function> lstUserFuntion);
                if (msg.Length > 0)
                {
                    Ultils.AddErrorLog(msg);
                    return "Bạn chưa được phân quyền.".ToMessageForUser();
                }

                var data = ltFunctionCategory?.Select(x => new
                {
                    x.CategoryID,
                    x.Description,
                    //x.Identity,
                    //x.Type,
                    IsVistTab = lstUserFuntion?.Any(uf => uf.CategoryID == x.CategoryID && uf.ButtonShow == ButtonShow.IsVisitTab)
                }).Where(x => x.IsVistTab == true).ToList();
                result = data;
            }
            catch (Exception ex)
            {
                return ex.Message + ". Stacktrace: " + ex.StackTrace;
            }
            return "";
        }

        public string Check(Guid? UserID, int TabID, string Role, out bool HasRole)
        {
            HasRole = false;
            if (!CacheObject.FCacheUserFunction.TryGet(UserID.ObjToString(), out List<Function> ltFunction))
            {
                string msg = DataCached.GetUserFuntion(UserID, out ltFunction);
                if (msg.Length > 0) return msg;
                if (ltFunction != null && ltFunction.Count > 0)
                    CacheObject.FCacheUserFunction.AddOrUpdate(UserID.ObjToString(), ltFunction, TimeSpan.FromMinutes(30));
            }
            if (ltFunction == null) return "";

            HasRole = ltFunction.Where(f => f.CategoryID == TabID).Any(f => f.ButtonShow == Role);
            return "";
        }

        public string GetPermission(Guid? UserID, int TabID, out Dictionary<string, bool> ButtonShow)
        {
            ButtonShow = new Dictionary<string, bool>();
            if (!CacheObject.FCacheUserFunction.TryGet(UserID.ObjToString(), out List<Function> ltFunction))
            {
                string msg = DataCached.GetUserFuntion(UserID, out ltFunction);
                if (msg.Length > 0) return msg;
                if (ltFunction != null && ltFunction.Count > 0)
                    CacheObject.FCacheUserFunction.AddOrUpdate(UserID.ObjToString(), ltFunction, TimeSpan.FromMinutes(30));
            }

            if (ltFunction == null) return "";
            ltFunction = ltFunction.Where(f => f.CategoryID == TabID).ToList();

            foreach (Function f in ltFunction)
            {
                ButtonShow[f.ButtonShow] = true;
            }
            return "";
        }



        public string GetAllForCombobox(UserToken userToken, out dynamic result)
        {
            result = null;
            string msg = DataCached.GetAllRole(out List<RoleCached> ltRoleCached);
            if (msg.Length > 0) return msg;

            msg = DBM_RO.GetOne("usp_Role_GetRoleTypeByUserID", new { userToken.UserID }, out List<int> roleType);
            if (msg.Length > 0) return msg;

            try
            {
                //if (userToken.AccountType == AccountType.DiemXetNghiem)
                //{
                //    ltRoleCached = ltRoleCached.Where(x => x.RoleID == RoleID.DiemXetNghiem || x.RoleID == RoleID.LayMau).ToList();
                //}
                if (roleType.Any(x => x != AccountType.Admin && x != RoleType.PhongChucNang))
                {
                    ltRoleCached = ltRoleCached.Where(x => Convert.ToInt32(x.RoleType) == userToken.RoleType).ToList();
                }

            }
            catch (Exception ex)
            {
                Ultils.AddErrorLog($"{ex.Message}. Stacktrace: {ex.StackTrace}");
            }

            //List<int> rolecheck = new() { 1, 67};
            result = ltRoleCached.Where(x => x.Type == 6).OrderBy(r => r.Type).ThenBy(r => r.RoleName).Select(r => new
            {
                r.RoleID,
                r.RoleName
            });
            return msg;
        }
    }
}

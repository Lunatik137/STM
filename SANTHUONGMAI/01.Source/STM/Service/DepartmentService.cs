using BSS;
using CommonCache;
using STM.Cached;
using STM.Model;
using STM.Model.CachedModel;
using STM.ViewModels;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

namespace STM.Services
{
    public interface IDepartmentService
    {
        public string GetList(UserToken userToken, string DeptName, out dynamic lstaccountDepts);
        public string GetByDeptId(Guid ObjectGuid, UserToken userToken, out DepartmentModel o);
        public string DoInsertUpdate(DepartmentInputVm input, UserToken userToken);
        public string DoDelete(Guid ObjectGuid, UserToken userToken);
        public string GetUserByDept(DepartmentInputGetListUserVm DepartmentInputGetListUserVm, UserToken userToken, out dynamic result);
        public string GetAllUserByDept(Guid DeptId, string SearchText, UserToken userToken, out List<UserInfoVm> result);
        public string GetAllPosition(UserToken userToken, out dynamic result);
        public string GetAllUserIdInDept(UserToken userToken, Guid DeptId, out List<Guid> result);
        public string DeleteUserByDepartmentId(Guid DepartmentId, UserToken userToken);
        public string GetAllForCombobox(UserToken userToken, out dynamic result);

        //Người đại diện
        public string GetListRepresentative(UserToken userToken, string DeptName, out dynamic lstaccountDepts);
        public string GetAllForComboboxRresentative(UserToken userToken, out object result);
        public string DoDeleteRepresentativ(Guid ObjectGuid, UserToken userToken);
    }

    public class DepartmentService : IDepartmentService
    {
        private readonly IRoleService _roleService;

        public DepartmentService(IRoleService roleService)
        {
            _roleService = roleService;
        }

        public string DoInsertUpdate(DepartmentInputVm input, UserToken userToken)
        {
            DepartmentCached deptOld = null;
            DepartmentCached deptParent = null;
            string msg;
            List<DepartmentCached> ltDepartmentCached = new();

            if (input.IsRepresent == true)
            {
                msg = DBM.GetList("usp_Department_GetAllDepartmentRepresent", new { userToken.AccountID }, out ltDepartmentCached);
                if (msg.Length > 0) return msg;
            }
            else
            {
                msg = DataCached.GetAllDepartment(userToken.AccountID, out ltDepartmentCached);
                if (msg.Length > 0) return msg;
            }

            if (!input.DepartmentParentID.IsGuidEmpty())
            {
                deptParent = ltDepartmentCached.FirstOrDefault(d => d.DepartmentID == input.DepartmentParentID);
                if (deptParent == null) return $"Không tồn tại phòng ban cha có DepartmentID = {input.DepartmentParentID}".ToMessageForUser();
            }

            bool IsInsert = true;
            try
            {
                if (input.IsRepresent == true)
                {
                    msg = DoInsertUpdate_ValidateRepresent(input, userToken);
                    if (msg.Length > 0) return msg.ToMessageForUser();
                }
                else
                {
                    msg = DoInsertUpdate_Validate(input, userToken);
                    if (msg.Length > 0) return msg.ToMessageForUser();
                }

                if (input.DepartmentID == Guid.Empty)
                {
                    IsInsert = true;
                    input.DepartmentID = Guid.NewGuid();
                }
                else
                {
                    deptOld = ltDepartmentCached.FirstOrDefault(d => d.DepartmentID == input.DepartmentID);
                    if (deptOld is null) return $"Không tồn tại phòng ban có mã {input.DepartmentID}".ToMessageForUser();
                }

                msg = DBM.BulkMerge( new[] {
                    new
                    {
                        userToken.AccountID,
                        input.DepartmentID,
                        input.DepartmentParentID,
                        input.StateCode,
                        input.IsRepresent,
                        Level = deptParent is null ? 1 : deptParent.Level + 1,
                        DepartmentName = input.DepartmentName.Trim(),
                        CreateDate = DateTime.Now,
                        LastUpdate = DateTime.Now,
                        CreateUser = userToken.UserID,
                        UpdateUser = userToken.UserID,
                        IsDelete = input.IsRepresent == true? 1 : 0
                    } }.ToDataTable(),
                    "department"
                    );
                if (msg.Length > 0) return msg;

                if (IsInsert) Log.WriteHistoryLog("Thêm phòng ban: " + input.DepartmentName, input.DepartmentID, userToken.UserID, userToken.IpAddress);
                else
                {
                    msg = Common.GetModificationInforOfData(deptOld, input, out string text);
                    if (msg.Length > 0) return msg;
                    Log.WriteHistoryLog("sửa phòng ban: " + text, input.DepartmentID, userToken.UserID, userToken.IpAddress);
                }
            }
            catch (Exception ex)
            {
                msg = ex.Message;
                return msg;
            }
            return DataCached.RemoveCache(RConstant.DEPARTMENT);
        }

        public string GetList(UserToken userToken, string DeptName, out dynamic result)
        {
            result = null;
            string msg = DataCached.GetAllDepartment(userToken.AccountID, out List<DepartmentCached> ltDept);
            if (msg.Length > 0) return msg;
            ltDept ??= new();

            if (!string.IsNullOrWhiteSpace(DeptName)) ltDept = ltDept.Where(d => d.DepartmentName.Contains(DeptName)).ToList();

            // Ẩn/hiện nút theo quyền nguyên tố
            msg = CheckPermissionButtonShow(userToken, out object buttonShow);

            result = new
            {
                data = ltDept.OrderBy(d => d.Level).ThenBy(d => d.DepartmentName),
                buttonShow
            };

            return msg;
        }

        public string GetListRepresentative(UserToken userToken, string DeptName, out dynamic result)
        {
            result = null;
            string msg = DBM.GetList("usp_Department_GetAllDepartmentRepresent", new { userToken.AccountID }, out List<DepartmentCached> ltDept);
            if (msg.Length > 0) return msg;
            ltDept ??= new();

            if (!string.IsNullOrWhiteSpace(DeptName)) ltDept = ltDept.Where(d => d.DepartmentName.Contains(DeptName)).ToList();

            // Ẩn/hiện nút theo quyền nguyên tố
            msg = CheckPermissionButtonShowRepresentative(userToken, out object buttonShow);

            result = new
            {
                data = ltDept.OrderBy(d => d.Level).ThenBy(d => d.DepartmentName),
                ButtonShow = buttonShow
            };

            return msg;
        }

        private string CheckPermissionButtonShowRepresentative(UserToken userToken, out object buttonShow)
        {
            buttonShow = null;
            string msg = _roleService.Check(userToken.UserID, TabMenu.UserRepresent, ButtonShow.IsInsert, out bool IsInsert);
            if (msg.Length > 0) return msg;
            msg = _roleService.Check(userToken.UserID, TabMenu.UserRepresent, ButtonShow.IsUpdate, out bool IsUpdate);
            if (msg.Length > 0) return msg;
            msg = _roleService.Check(userToken.UserID, TabMenu.UserRepresent, ButtonShow.IsDelete, out bool IsDelete);
            if (msg.Length > 0) return msg;

            buttonShow = new { IsInsert, IsUpdate, IsDelete };
            return "";
        }
        private string CheckPermissionButtonShow(UserToken userToken, out object buttonShow)
        {
            buttonShow = null;
            string msg = _roleService.Check(userToken.UserID, TabMenu.User, ButtonShow.IsInsert, out bool IsInsert);
            if (msg.Length > 0) return msg;
            msg = _roleService.Check(userToken.UserID, TabMenu.User, ButtonShow.IsUpdate, out bool IsUpdate);
            if (msg.Length > 0) return msg;
            msg = _roleService.Check(userToken.UserID, TabMenu.User, ButtonShow.IsDelete, out bool IsDelete);
            if (msg.Length > 0) return msg;

            buttonShow = new { IsInsert, IsUpdate, IsDelete };
            return "";
        }
        public string GetByDeptId(Guid ObjectGuid, UserToken userToken, out DepartmentModel o)
        {
            return DBM_RO.GetOne("usp_AccountDept_SelectByObjectGuid", new { ObjectGuid }, out o);
        }

        public string DoDelete(Guid ObjectGuid, UserToken userToken)
        {
            string msg = "";
            if (msg.Length > 0) return msg;

            msg = GetIDByObjectGuid(ObjectGuid, out var dept);
            if (msg.Length > 0) return msg;

            msg = DoDelete_Validate(ObjectGuid, userToken);
            if (msg.Length > 0) return msg;

            msg = DoDelete_CheckExitParentId(ObjectGuid);
            if (msg.Length > 0) return msg;

            msg = DBM.BulkMerge( new[] { new { DepartmentID = ObjectGuid, IsDelete = true } }.ToDataTable(), "department");
            if (msg.Length > 0) return msg;

            Log.WriteHistoryLog("Xóa phòng ban", ObjectGuid.ToString(), userToken.UserID.ToString());
            Log.WriteActivityLog("Xóa phòng ban: " + dept.DepartmentName, userToken.UserID, IP: userToken.IpAddress);

            return DataCached.RemoveCache(RConstant.DEPARTMENT);
        }

        private string DoDelete_CheckExitParentId(Guid DeptId)
        {
            string msg = "";
            msg = CheckExistsParentId(DeptId, out List<DepartmentModel> lstAccountDept);
            if (msg.Length > 0) return msg;
            if (lstAccountDept != null && lstAccountDept.Count > 0)
            {
                string finalDeptName = string.Join(", ", lstAccountDept.Select(p => p.DepartmentName).ToArray());
                return ("Đơn vị đang được gắn với các đơn vị con : " + finalDeptName + ", không thể xóa đơn vị này").ToMessageForUser();
            }
            return msg;
        }

        private string DoInsertUpdate_ValidateRepresent(DepartmentInputVm input, UserToken userToken)
        {
            string msg = DBM.GetList("usp_Department_GetAllDepartmentRepresent", new { userToken.AccountID }, out List<DepartmentCached> ltDepartmentCached);
            if (msg.Length > 0) return msg;
            ltDepartmentCached ??= new();

            string DeptName = input.DepartmentName.Trim();
            if (input.DepartmentID != Guid.Empty)
            {
                var dept = ltDepartmentCached.FirstOrDefault(d => d.DepartmentID == input.DepartmentID);
                if (dept is null) return $"Không tồn tại phòng ban có mã {input.DepartmentID}".ToMessageForUser();

                if (dept.DepartmentID == input.DepartmentParentID) return $"Có lỗi xảy ra trường DepartmentParentId. vui lòng thử lại".ToMessageForUser();
            }

            if (ltDepartmentCached.Where(v => v.DepartmentName == DeptName && v.DepartmentParentID == input.DepartmentParentID).Any())
                return ("Đã tồn tại Tên Đơn vị '" + DeptName + "'").ToMessageForUser();

            if (input.DepartmentParentID != Guid.Empty)
            {
                var deptParent = ltDepartmentCached.FirstOrDefault(d => d.DepartmentID == input.DepartmentParentID);
                if (deptParent == null) return ("Không tồn tại DepartmentId có DepartmentParentId = " + input.DepartmentParentID).ToMessageForUser();
            }

            return msg;
        }
        private string DoInsertUpdate_Validate(DepartmentInputVm input, UserToken userToken)
        {
            string msg = DataCached.GetAllDepartment(userToken.AccountID, out List<DepartmentCached> ltDepartmentCached);
            if (msg.Length > 0) return msg;
            ltDepartmentCached ??= new();

            string DeptName = input.DepartmentName.Trim();
            if (input.DepartmentID != Guid.Empty)
            {
                var dept = ltDepartmentCached.FirstOrDefault(d => d.DepartmentID == input.DepartmentID);
                if (dept is null) return $"Không tồn tại phòng ban có mã {input.DepartmentID}".ToMessageForUser();

                if (dept.DepartmentID == input.DepartmentParentID) return $"Có lỗi xảy ra trường DepartmentParentId. vui lòng thử lại".ToMessageForUser();
            }
            if (input.DepartmentID != Guid.Empty)
            {
                if (ltDepartmentCached.Where(v => v.DepartmentName == DeptName && v.DepartmentParentID == input.DepartmentParentID && v.DepartmentID != input.DepartmentID).Any())
                    return ("Đã tồn tại Tên Đơn vị '" + DeptName + "'").ToMessageForUser();
            }
            else
            {
                if (ltDepartmentCached.Where(v => v.DepartmentName == DeptName && v.DepartmentParentID == input.DepartmentParentID).Any())
                    return ("Đã tồn tại Tên Đơn vị '" + DeptName + "'").ToMessageForUser();
            }

            if (input.DepartmentParentID != Guid.Empty)
            {
                var deptParent = ltDepartmentCached.FirstOrDefault(d => d.DepartmentID == input.DepartmentParentID);
                if (deptParent == null) return ("Không tồn tại DepartmentId có DepartmentParentId = " + input.DepartmentParentID).ToMessageForUser();
            }

            return msg;
        }

        private string GetIDByObjectGuid(Guid ObjectGuid, out DepartmentModel o)
        {
            string msg = GetOneByObjectGuid(ObjectGuid, out o);
            if (msg.Length > 0) return msg;

            if (o == null) return ("Không tồn tại Department có ObjectGuid = " + ObjectGuid).ToMessageForUser();
            return msg;
        }

        private string GetOneByObjectGuid(Guid ObjectGuid, out DepartmentModel o)
        {
            return DBM_RO.GetOne("usp_AccountDept_SelectByObjectGuid", new { ObjectGuid }, out o);
        }

        private string CheckExitDepartmentByParentId(Guid DepartmentParentId, UserToken userToken, out DepartmentModel o)
        {
            return DBM_RO.GetOne("usp_AccountDept_CheckExitDepartmentByParentId", new { DepartmentParentId }, out o);
        }

        private string CheckExistsParentId(Guid DepartmentParentId, out List<DepartmentModel> o)
        {
            return DBM_RO.GetList("usp_AccountDept_CheckExitParentId", new { DepartmentParentId }, out o);
        }

        private string DoDelete_Validate(Guid ObjectGuid, UserToken userToken)
        {
            //var searchCondition = new
            //{
            //    CurrentPage = 0,
            //    PageSize = 25,
            //    ObjectGuid,
            //    AccountId
            //};
            //string msg = DBM_RO.GetList("usp_UserDepartment_SelectDepartGuid",
            //    searchCondition,
            //    new List<string> { "pTotal" },
            //    out List<object> total,
            //    out List<UserDepartmentModel> lst);

            //check tồn tại user trong phòng ban 
            string msg = GetAllUserByDept(ObjectGuid, null, userToken, out List<UserInfoVm> lst);
            if (msg.Length > 0) return msg;

            //string msg = DBM_RO.GetList("usp_UserDepartment_SelectDepartGuid", new { ObjectGuid }, out List<UserDepartmentModel> lstUserDepartment);
            if (msg.Length > 0) return msg;
            //if (lst != null && lst.Count > 0)
            //{
            //    string finalName = string.Join(", ", lst.Take(3).Select(p => p.FullName).ToArray()) + ",... ";
            //    return ("Đơn vị đang được gắn với tài khoản người dùng " + finalName + ", bạn không thể xóa Đơn vị này").ToMessageForUser();
            //}
            return msg;
        }

        public string GetUserByDept(DepartmentInputGetListUserVm input, UserToken userToken, out dynamic result)
        {
            result = new ExpandoObject();
            string msg = DataCached.GetAllDepartment(userToken.AccountID, out List<DepartmentCached> ltDepartmentCached);
            if (msg.Length > 0) return msg;

            if (!input.DeptID.IsGuidEmpty())
            {
                var dept = ltDepartmentCached.FirstOrDefault(d => d.DepartmentID == input.DeptID);
                if (dept is null) return $"Không tồn tạo phòng ban có mã {input.DeptID}".ToMessageForUser();

                msg = GetAllUserByDept(input.DeptID, input.SearchText, userToken, out List<UserInfoVm> ltUser);
                if (msg.Length > 0) return msg;
                result.listPosition = ltUser.Select(u => u.PositionName).Where(u => !string.IsNullOrWhiteSpace(u)).Distinct();

                //if (input.PositionID != Guid.Empty)
                //{
                //    msg = DataCached.GetAllPosition(out List<PositionCached> ltPositionCached);
                //    if (msg.Length > 0) return msg;
                //    string PostionName = (ltPositionCached.FirstOrDefault(p => p.PositionID == input.PositionID)?.PositionName ?? "").StringRemoveMarkVietnameseToLower();

                //    ltUser = ltUser.Where(x => x.PositionName.StringRemoveMarkVietnameseToLower().Contains(PostionName.ToLower())).ToList();
                //}
            }
            else
            {
                msg = CacheUser.GetAll(userToken.AccountID, out List<UserCached> ltUserCached);
                if (msg.Length > 0) return msg;

                int CountDeptLevel = ltDepartmentCached.Select(x => x.Level).Distinct().Count();
                // sắp xếp danh sách phòng ban
                List<DepartmentCached> ltDepartment = new();
                msg = SortDepartmentVmList(CountDeptLevel, 1, ltDepartmentCached, ref ltDepartment);
                if (msg.Length > 0) return msg;
                ltDepartment.Reverse();

                result.Data = ltDepartment.Select(department => new
                {
                    department.DepartmentID,
                    department.DepartmentName,
                    department.Level,
                    department.DepartmentParentID,
                    UserInfoOutputList = ltUserCached.Where(x => x.DepartmentID == department.DepartmentID)
                    .GroupBy(x => new { x.UserID, x.UserName, x.FullName, x.Email, x.PhoneNumber, x.PositionID, x.PositionName, x.Avatar })
                    .Select(u => new
                    {
                        u.Key.Avatar,
                        u.Key.UserID,
                        u.Key.UserName,
                        u.Key.FullName,
                        u.Key.Email,
                        u.Key.PhoneNumber,
                        department.DepartmentID,
                        department.DepartmentName,
                        u.Key.PositionID,
                        u.Key.PositionName,
                        Status = input.IsActive ? "Đang hoạt động" : "Không hoạt động",
                    }).ToList()
                });
            }


            // Ẩn/hiện nút theo quyền nguyên tố
            msg = CheckPermissionButtonShowUser(userToken, out object buttonShow);
            if (msg.Length > 0) return msg;

            result.ButtonShow = buttonShow;
            return msg;
        }

        private string SortDepartmentVmList(int n, int DeptLevel, List<DepartmentCached> input, ref List<DepartmentCached> output)
        {
            string msg;
            try
            {
                if (n == DeptLevel) return "";

                foreach (var Department in input.Where(x => x.Level == DeptLevel).OrderByDescending(x => x.Level))
                {
                    msg = SortDepartmentVmList(n, DeptLevel + 1, input, ref output);
                    if (msg.Length > 0) return msg;

                    output.AddRange(input.Where(x => x.DepartmentParentID == Department.DepartmentID)
                                         .OrderByDescending(x => x.DepartmentName));
                    if (DeptLevel == 1) output.Add(Department);
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "";
        }

        private string CheckPermissionButtonShowUser(UserToken userToken, out object buttonShow)
        {
            buttonShow = null;
            // todo ẩn hiện nút
            //string msg = _roleService.Check(userToken.UserID, Tab.ContactStaff, ButtonShow.IsInsertUpdate, out bool IsInsertUpdate);
            //if (msg.Length > 0) return msg;
            //msg = _roleService.Check(userToken.UserID, Tab.ContactStaff, ButtonShow.IsDelete, out bool IsDelete);
            //if (msg.Length > 0) return msg;
            //msg = _roleService.Check(userToken.UserID, Tab.ContactStaff, ButtonShow.IsImport, out bool IsImport);
            //if (msg.Length > 0) return msg;
            //msg = _roleService.Check(userToken.UserID, Tab.ContactStaff, ButtonShow.IsExport, out bool IsExport);
            //if (msg.Length > 0) return msg;

            //buttonShow = new
            //{
            //    IsInsert = IsInsertUpdate,
            //    IsUpdate = IsInsertUpdate,
            //    IsDelete,
            //    IsImport = IsImport,
            //    IsExport
            //};
            return "";
        }

        public string GetAllUserByDept(Guid DepID, string SearchText, UserToken userToken, out List<UserInfoVm> result)
        {
            result = null;
            SearchText = SearchText.ObjToString().StringRemoveMarkVietnameseToLower();
            string msg = DataCached.GetAllDepartment(userToken.AccountID, out List<DepartmentModel> ltDepartment);
            if (msg.Length > 0) return msg;

            // Lấy ra thông tin phòng ban
            var department = ltDepartment.FirstOrDefault(d => d.DepartmentID == DepID);
            if (department is null) return "Không tìm thấy phòng ban!".ToMessageForUser();

            msg = CacheUser.GetAll(userToken.AccountID, out List<UserCached> ltUserCached);
            if (msg.Length > 0) return msg;

            List<UserCached> ltResult = ltUserCached.Where(u => u.DepartmentID == department.DepartmentID).ToList();
            ltResult.AddRange(RecursiveGetAllUserByDept(department.DepartmentID, ltDepartment, ltUserCached));

            // Lọc theo Postion và search text
            if (!string.IsNullOrEmpty(SearchText)) ltResult = ltResult.Where(x => x.FullNameNoMark.ToLower().Contains(SearchText.ToLower())
                                                                                || x.UserName.ToLower().Contains(SearchText.ToLower())
                                                                                || x.PhoneNumber.ToLower().Contains(SearchText.ToLower())).ToList();

            result = ltResult.Select(u => new UserInfoVm()
            {
                UserID = u.UserID,
                DepartmentID = u.DepartmentID,
                DepartmentName = u.DepartmentName,
                UserName = u.UserName,
                FullName = u.FullName,
                Avatar = u.Avatar,
                PhoneNumber = u.PhoneNumber,
                Sex = u.Sex,
                SexName = u.SexName,
                Birthday = u.Birthday,
                PositionName = u.PositionName,
                PositionID = u.PositionID
            }).ToList();
            return msg;
        }

        private List<UserCached> RecursiveGetAllUserByDept(Guid DeptID, List<DepartmentModel> ltDepartment, List<UserCached> ltUserInfo)
        {
            List<UserCached> ltResult = new();
            var ltDept = ltDepartment.Where(d => d.DepartmentParentID == DeptID).ToList();
            if (ltDept is null || !ltDept.Any()) return ltResult;

            ltResult.AddRange(ltUserInfo.Where(u => ltDept.Any(d => d.DepartmentID == u.DepartmentID)));
            ltDept.ForEach(d => ltResult.AddRange(RecursiveGetAllUserByDept(d.DepartmentID, ltDepartment, ltUserInfo)));

            return ltResult;
        }

        public string GetAllPosition(UserToken userToken, out dynamic result)
        {
            result = null;
            string msg = DataCached.GetAllPosition(out List<PositionCached> positions);
            if (msg.Length > 0) return msg;

            result = positions;
            return msg;
        }

        public string GetAllUserIdInDept(UserToken userToken, Guid DeptID, out List<Guid> result)
        {
            result = null;
            string msg = GetAllUserByDept(DeptID, string.Empty, userToken, out List<UserInfoVm> ltUser);
            if (msg.Length > 0) return msg;

            result = ltUser.Select(u => u.UserID).ToList();
            return msg;
        }

        public string DeleteUserByDepartmentId(Guid departmentID, UserToken userToken)
        {
            string msg = DataCached.GetAllDepartment(userToken.AccountID, out List<DepartmentCached> departments);
            if (msg.Length > 0) return msg;
            if (!departments.Any(r => r.DepartmentID == departmentID)) return $"Phòng ban không hợp lệ hoặc không tồn tại.".ToMessageForUser();

            msg = CacheUser.GetAll(userToken.AccountID, out List<UserCached> ltUserInfo);
            if (msg.Length > 0) return msg;

            msg = DBM.BulkMerge( ltUserInfo.Where(u => u.DepartmentID == departmentID).Select(u => new { u.UserID, IsDelete = true }).ToList().ToDataTable(), "user");
            if (msg.Length > 0) return msg;

            msg = DataCached.RemoveCache(RConstant.USER, "");
            if (msg.Length > 0) return msg;

            return "";
        }

        public string GetAllForCombobox(UserToken userToken, out dynamic result)
        {
            result = null;
            string msg = DataCached.GetAllDepartment(userToken.AccountID, out List<DepartmentCached> ltDepartmentCached);
            if (msg.Length > 0) return msg;

            ltDepartmentCached ??= new();

            result = ltDepartmentCached.OrderBy(p => p.Level).ThenBy(p => p.DepartmentName).Select(p => new
            {
                p.DepartmentID,
                p.DepartmentParentID,
                p.Level,
                p.DepartmentName
            });
            return msg;
        }
        public string GetAllForComboboxRresentative(UserToken userToken, out object result)
        {
            result = null;
            string msg = DBM.GetList("usp_Department_GetAllDepartmentRepresent", new { userToken.AccountID }, out List<DepartmentCached> ltDepartmentCached);
            if (msg.Length > 0) return msg;

            result = ltDepartmentCached.OrderBy(p => p.Level).ThenBy(p => p.DepartmentName).Select(p => new
            {
                p.DepartmentID,
                p.DepartmentParentID,
                p.Level,
                p.DepartmentName
            });
            return msg;
        }

        public string DoDeleteRepresentativ(Guid ObjectGuid, UserToken userToken)
        {
            string msg = "";
            if (msg.Length > 0) return msg;

            msg = DBM.GetOne("usp_Department_CheckExitDepartmentRepresen", new { DepartmentID = ObjectGuid }, out object Check);
            if (msg.Length > 0) return msg;

            if (Check == null)
            {
                return $"Không tồn tại DepartmentID có ID = {ObjectGuid}";
            }

            msg = DBM.BulkMerge( new[] { new { DepartmentID = ObjectGuid, IsRepresent = 0 } }.ToDataTable(), "department");
            if (msg.Length > 0) return msg;

            Log.WriteHistoryLog("Xóa phòng ban", ObjectGuid.ToString(), userToken.UserID.ToString());
            Log.WriteActivityLog("Xóa phòng ban: " + Check, userToken.UserID, IP: userToken.IpAddress);

            return DataCached.RemoveCache(RConstant.DEPARTMENT);
        }
    }
}

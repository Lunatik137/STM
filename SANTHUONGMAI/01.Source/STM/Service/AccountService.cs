//using BSS;
//using STM.Model.CachedModel;
//using STM.Services;
//using STM.ViewModels;
//using CommonCache;
//using MoreLinq;
//using OfficeOpenXml;
//using OfficeOpenXml.Style;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Dynamic;
//using System.IO;
//using System.Linq;

//namespace STM.Service
//{
//    public interface IAccountService
//    {
//        // Đơn vị
//        public string GetAccount(AccountSearch model, UserToken userToken, out dynamic result);
//        public string GetAccountFather(AccountFatherSearchVM input, UserToken userToken, out dynamic result);
//        public string InsertAccount(UserToken userToken, CreateAccountRequest request);
//        public string UpdateByAccountID(UserToken userToken, UpdateAccountRequest request);
//        public string DeleteAccount(UserToken userToken, List<Guid> lstAccountID);

//        // Nhóm đơn vị
//        public string GetGroupAccount(AccountGroupSearch model, UserToken userToken, out dynamic result);
//        public string InsertGroupAccount(UserToken userToken, InsertGroupVM request);
//        public string UpdateGroupAccount(UserToken userToken, UpdateGroupVM request);
//        public string DeleteGroupAccount(UserToken userToken, List<Guid> lstGroupID);

//        // Thêm thành viên vào nhóm thành viên
//        public string GetListMemberForGroup(AddMemberToGroupSearch input, UserToken userToken, out dynamic result);
//        public string InsertMemberToGroup(UserToken userToken, GroupMemberInput lstUserID);
//        public string DeleteMemberGroup(UserToken userToken, GroupMemberInput lstUserID);

//        // Thành viên
//        public string GetAllMember(MemberSearch model, UserToken userToken, out dynamic result);
//        public string InsertMember(UserToken userToken, MemberInsertVM request);
//        public string UpdateMember(UserToken userToken, MemberUpdateVM request);
//        public string DeleteMember(UserToken userToken, List<Guid> lstUserID);

//        // Cập nhật vị trí
//        public string UpdateSortOrder(UserToken userToken, UpdateSortOrderAccount request);

//        // Export
//        public string ExportAccount(UserToken userToken, Export input, out MemoryStream file, out string fileName);
//        public string ExportAccountMember(UserToken userToken, ExportMember input, out MemoryStream file, out string fileName);
//        //Lấy ra combo box Account
//        public string GetAccountComboBox(out object result);

//        //Reset mật khẩu
//        public string ResetPassword(Guid ID, UserToken userToken);
//    }
//    public class AccountService : IAccountService
//    {
//        private readonly IFileService _fileService;
//        private readonly INotifyService _iNotifyService;
//        private readonly IRoleService _roleService;
//        public AccountService(IFileService fileService, INotifyService iNotifyService, IRoleService roleService)
//        {
//            _fileService = fileService;
//            _iNotifyService = iNotifyService;
//            _roleService = roleService;
//        }
//        public string GetAccountComboBox(out dynamic result)
//        {
//            result = new ExpandoObject();
//            string msg = DBM_RO.GetList("usp_Account_GetComboBox", new { }, out List<AccountFatherVM> data);
//            if (msg.Length > 0) return msg;
//            result.data = data;

//            return "";
//        }
//        public string GetAccount(AccountSearch model, UserToken userToken, out dynamic result)
//        {
//            result = null;
//            var Search = new { model.TextSearch, model.CurrentPage, model.PageSize, model.Status, GroupID = model.GroupID.ToString(), IDs = model.ID, model.AccountType };
//            string msg = Common.Paging("usp_Account_GetAccount", Search, out int Total, out List<AccountVM> lstAccountVM);
//            if (msg.Length > 0) return msg;

//            foreach (var item in lstAccountVM)
//            {
//                for (int i = 1; i <= lstAccountVM.Count(); i++)
//                {
//                    item.STT = i;
//                    item.ParentID = item.ParentID == Guid.Empty ? null : item.ParentID;
//                }
//            }

//            // Ẩn/hiện nút theo quyền nguyên tố
//            msg = CheckPermissionButtonShow(1, userToken, out dynamic buttonShow);
//            if (msg.Length > 0) return msg;

//            result = new
//            {
//                lstAccountVM,
//                total = Total,
//                ButtonShow = buttonShow
//            };

//            return "";
//        }
//        private string CheckPermissionButtonShow(int Type, UserToken userToken, out dynamic buttonShow)
//        {
//            buttonShow = null;
//            string msg;
//            if (Type == 1)
//            {
//                msg = _roleService.Check(userToken.UserID, Tab.ContactOrganization, ButtonShow.IsVisitTab, out bool IsVisitTab);
//                if (msg.Length > 0) return msg;
//                msg = _roleService.Check(userToken.UserID, Tab.ContactOrganization, ButtonShow.IsInsert, out bool IsInsert);
//                if (msg.Length > 0) return msg;
//                msg = _roleService.Check(userToken.UserID, Tab.ContactOrganization, ButtonShow.IsUpdate, out bool IsUpdate);
//                if (msg.Length > 0) return msg;
//                msg = _roleService.Check(userToken.UserID, Tab.ContactOrganization, ButtonShow.IsDelete, out bool IsDelete);
//                if (msg.Length > 0) return msg;
//                msg = _roleService.Check(userToken.UserID, Tab.ContactOrganization, ButtonShow.IsExport, out bool IsExport);
//                if (msg.Length > 0) return msg;

//                buttonShow = new { IsVisitTab, IsInsert, IsUpdate, IsDelete, IsExport };
//            }
//            else if (Type == 2)
//            {
//                msg = _roleService.Check(userToken.UserID, Tab.ContactMember, ButtonShow.IsVisitTab, out bool IsVisitTab);
//                if (msg.Length > 0) return msg;
//                msg = _roleService.Check(userToken.UserID, Tab.ContactMember, ButtonShow.IsInsert, out bool IsInsert);
//                if (msg.Length > 0) return msg;
//                msg = _roleService.Check(userToken.UserID, Tab.ContactMember, ButtonShow.IsUpdate, out bool IsUpdate);
//                if (msg.Length > 0) return msg;
//                msg = _roleService.Check(userToken.UserID, Tab.ContactMember, ButtonShow.IsDelete, out bool IsDelete);
//                if (msg.Length > 0) return msg;
//                msg = _roleService.Check(userToken.UserID, Tab.ContactMember, ButtonShow.IsExport, out bool IsExport);
//                if (msg.Length > 0) return msg;

//                buttonShow = new { IsVisitTab, IsInsert, IsUpdate, IsDelete, IsExport };
//            }
//            else if (Type == 3)
//            {
//                msg = _roleService.Check(userToken.UserID, Tab.ContactGroup, ButtonShow.IsVisitTab, out bool IsVisitTab);
//                if (msg.Length > 0) return msg;
//                msg = _roleService.Check(userToken.UserID, Tab.ContactGroup, ButtonShow.IsInsert, out bool IsInsert);
//                if (msg.Length > 0) return msg;
//                msg = _roleService.Check(userToken.UserID, Tab.ContactGroup, ButtonShow.IsUpdate, out bool IsUpdate);
//                if (msg.Length > 0) return msg;
//                msg = _roleService.Check(userToken.UserID, Tab.ContactGroup, ButtonShow.IsDelete, out bool IsDelete);
//                if (msg.Length > 0) return msg;

//                buttonShow = new { IsVisitTab, IsInsert, IsUpdate, IsDelete };
//            }

//            return "";
//        }
//        public string GetAccountFather(AccountFatherSearchVM input, UserToken userToken, out dynamic result)
//        {
//            result = null;
//            var Search = new { input.TextSearch, input.AccountType };
//            string msg = DBM_RO.GetList("usp_Account_GetAllAccountFather", Search, out List<AccountFatherVM> lstAccountFatherVM);
//            if (msg.Length > 0) return msg;

//            result = lstAccountFatherVM;

//            return "";
//        }
//        public string InsertAccount(UserToken userToken, CreateAccountRequest request)
//        {
//            request.CreateDate = DateTime.Now;
//            request.CreaterUser = userToken.UserID;
//            request.AccountID = Guid.NewGuid();

//            string msg = DBM_RO.GetOne("usp_Account_CheckExitAccountName", new { AccountName = request.AccountName }, out CheckName checkExitUnitName);
//            if (msg.Length > 0) return msg;

//            if (checkExitUnitName != null) return "Tên đơn vị đã tồn tại".ToMessageForUser();

//            msg = DBM_RO.GetOne("usp_Account_GetMaxNumber", new { request.ParentID }, out object maxLevel);
//            if (msg.Length > 0) return msg;

//            msg = DBM.BulkCopy( new[] { new
//            {
//                AccountID = request.AccountID,
//                AccountName = request.AccountName,
//                Email = request.Email,
//                AccountType = request.AccountType,
//                PhoneNumber = request.PhoneNumber,
//                Path = request.Path,
//                ProvinceID = request.ProvinceID,
//                DistrictID = request.DistrictID,
//                WardID = request.WardID,
//                Mobile = request.Mobile,
//                Details = request.Details,
//                Address = request.Address,
//                CreaterUser = request.CreaterUser,
//                CreateDate = request.CreateDate,
//                Status = request.Status,
//                SortOrder = request.SortOrder,
//                GroupID = request.GroupID,
//                ParentID = request.ParentID,
//                Level = (maxLevel == "" || maxLevel is null) ? 1 : maxLevel.ToNumber(0) + 1
//            }
//            }.ToDataTable(), "account");
//            if (msg.Length > 0) return msg;

//            Log.WriteHistoryLog("Thêm mới đơn vị: " + request.AccountName, request.AccountID);

//            // Gửi thông báo trên hệ thống
//            List<string> ltUserID = new();
//            ltUserID.Add("51c5fdc7-299b-4ca0-b66d-c1b0bb9eb620"); //thông báo cho admin   

//            msg = _iNotifyService.Insert(userToken, new NotifyInputVm()
//            {
//                Title = $"Thêm mới đơn vị",
//                Content = $"{userToken.Username} đã thêm mới đơn vị: {request.AccountName}",
//                ReferenceId = request.AccountID.ToString(),
//                Type = NotifyType.XemDonVi,
//                ListUserId = ltUserID
//            });
//            if (msg.Length > 0) { return msg; }

//            return "";
//        }
//        public string UpdateByAccountID(UserToken userToken, UpdateAccountRequest request)
//        {
//            request.UpdateTime = DateTime.Now;
//            request.UpdateUser = userToken.UserID;

//            string msg = DBM_RO.GetOne("usp_Account_CheckExitAccountName", new { AccountName = request.AccountName }, out CheckName checkExitUnitName);
//            if (msg.Length > 0) return msg;

//            if (checkExitUnitName != null)
//            {
//                if (checkExitUnitName.Name != null && checkExitUnitName.ID != request.AccountID) return "Tên đơn vị đã tồn tại".ToMessageForUser();
//            }

//            msg = DBM_RO.GetOne("usp_Account_GetMaxNumber", new { request.ParentID }, out object maxLevel);
//            if (msg.Length > 0) return msg;

//            msg = DBM.BulkMerge( new[] { new
//            {
//                AccountID = request.AccountID,
//                AccountName = request.AccountName,
//                Email = request.Email,
//                ParentID = request.ParentID,
//                AccountType = request.AccountType,
//                PhoneNumber = request.PhoneNumber,
//                Path = request.Path,
//                ProvinceID = request.ProvinceID,
//                DistrictID = request.DistrictID,
//                WardID = request.WardID,
//                Mobile = request.Mobile,
//                Details = request.Details,
//                Address = request.Address,
//                UpdateTime = request.UpdateTime,
//                UpdateUser = request.UpdateUser,
//                Status = request.Status,
//                SortOrder = request.SortOrder,
//                GroupID = request.GroupID,
//                Level = (maxLevel == "" || maxLevel is null) ? 1 : maxLevel.ToNumber(0) + 1
//            }
//            }.ToDataTable(), "account");
//            if (msg.Length > 0) return msg;

//            Log.WriteHistoryLog("Cập nhật đơn vị: " + request.AccountName, request.AccountID);

//            // Gửi thông báo trên hệ thống
//            List<string> ltUserID = new();
//            ltUserID.Add("51c5fdc7-299b-4ca0-b66d-c1b0bb9eb620"); //thông báo cho admin   

//            msg = _iNotifyService.Insert(userToken, new NotifyInputVm()
//            {
//                Title = $"Cập nhật đơn vị",
//                Content = $"{userToken.Username} đã cập nhật đơn vị: {request.AccountName}",
//                ReferenceId = request.AccountID.ToString(),
//                Type = NotifyType.XemDonVi,
//                ListUserId = ltUserID
//            });
//            if (msg.Length > 0) { return msg; }

//            return "";
//        }
//        public string DeleteAccount(UserToken userToken, List<Guid> lstAccountID)
//        {
//            string msg = DBM.BulkMerge( lstAccountID.Select(x => new { AccountID = x, IsDelete = 1 }).ToDataTable(), "account");
//            if (msg.Length > 0) return msg;

//            Log.WriteHistoryLog("Xóa Các đơn vị: " + lstAccountID, userToken.UserID);
//            // Gửi thông báo trên hệ thống
//            List<string> ltUserID = new();
//            ltUserID.Add("51c5fdc7-299b-4ca0-b66d-c1b0bb9eb620"); //thông báo cho admin   

//            List<NotifyListVm> ltNotify = new();
//            foreach (var item in lstAccountID)
//            {
//                ltNotify.Add(new NotifyListVm()
//                {
//                    Title = $"Xóa đơn vị",
//                    Content = $"{userToken.Username} đã Xóa đơn vị: {item}",
//                    ReferenceId = item.ToString(),
//                    Type = NotifyType.XemDonVi
//                });
//            }

//            msg = _iNotifyService.InsertList(userToken, new NotifyInputListVm()
//            {
//                lstNotifyListVm = ltNotify,
//                ListUserId = ltUserID
//            });
//            if (msg.Length > 0) { return msg; }
//            return "";
//        }
//        public string GetGroupAccount(AccountGroupSearch model, UserToken userToken, out dynamic result)
//        {
//            result = null;
//            var Search = new { model.TextSearch, model.CurrentPage, model.PageSize, model.Status, model.Type };
//            string msg = Paging.ExecByStoreMySQLGuid("usp_Account_GetAllGroupAccount", "GroupID", Search, out List<AccountGroupVM> lstAccountGroupVM, out int total);
//            if (msg.Length > 0) return msg;

//            // Ẩn/hiện nút theo quyền nguyên tố
//            int Type;
//            msg = CheckPermissionButtonShow(Type = 3, userToken, out dynamic buttonShow);
//            if (msg.Length > 0) return msg;

//            result = new { lstAccountGroupVM, total, ButtonShow = buttonShow };

//            return "";
//        }
//        public string InsertGroupAccount(UserToken userToken, InsertGroupVM request)
//        {
//            request.GroupID = Guid.NewGuid();
//            string msg = DBM_RO.GetOne("usp_Account_CheckExitGroupName", new { GroupName = request.GroupName, Type = request.Type }, out CheckName checkExitUnitName);
//            if (msg.Length > 0) return msg;

//            if (checkExitUnitName != null) return "Tên nhóm đơn vị đã tồn tại".ToMessageForUser();

//            msg = DBM.BulkCopy( new[] { new
//            {
//                GroupID = request.GroupID,
//                GroupName = request.GroupName,
//                SortOrder = request.SortOrder,
//                Type = request.Type,
//                Status = request.Status
//            }
//            }.ToDataTable(), "groupuser");
//            if (msg.Length > 0) return msg;

//            Log.WriteHistoryLog("Thêm mới nhóm đơn vị: " + request.GroupName, request.GroupID);

//            return "";
//        }
//        public string UpdateGroupAccount(UserToken userToken, UpdateGroupVM request)
//        {
//            string msg = DBM_RO.GetOne("usp_Account_CheckExitGroupName", new { GroupName = request.GroupName, Type = request.Type }, out CheckName checkExitUnitName);
//            if (msg.Length > 0) return msg;

//            if (checkExitUnitName != null)
//            {
//                if (checkExitUnitName.Name != null && request.GroupID != checkExitUnitName.ID) return "Tên nhóm đơn vị đã tồn tại".ToMessageForUser();
//            }

//            msg = DBM.BulkMerge( new[] { new
//            {
//                GroupID = request.GroupID,
//                GroupName = request.GroupName,
//                SortOrder = request.SortOrder,
//                Type = request.Type,
//                Status = request.Status
//            }
//            }.ToDataTable(), "groupuser");
//            if (msg.Length > 0) return msg;

//            Log.WriteHistoryLog("Cập nhật nhóm đơn vị: " + request.GroupName, request.GroupID);
//            return "";
//        }
//        public string DeleteGroupAccount(UserToken userToken, List<Guid> lstGroupID)
//        {
//            string msg = DBM.BulkMerge( lstGroupID.Select(x => new { GroupID = x, IsDelete = 1 }).ToDataTable(), "groupuser");
//            if (msg.Length > 0) return msg;

//            Log.WriteHistoryLog("Xóa các nhóm đơn vị: " + lstGroupID, userToken.UserID);
//            return "";
//        }

//        public string GetAllMember(MemberSearch model, UserToken userToken, out dynamic result)
//        {
//            result = null;
//            var Search = new { model.TextSearch, model.CurrentPage, model.PageSize, model.Status, AccountID = model.AccountID.ToString() };
//            string msg = Paging.ExecByStoreMySQLGuid("usp_Account_GetAllMember", "u.UserID", Search, out List<MemberVM> lstMemberVM, out int total);
//            if (msg.Length > 0) return msg;

//            msg = DataCached.GetAllRegion(out List<RegionCached> lstRegionCached);
//            if (msg.Length > 0) return msg;

//            List<string> ltAddress = new();
//            foreach (var u in lstMemberVM)
//            {
//                foreach (var x in lstRegionCached)
//                {
//                    if (x.RegionID == u.ProvinceID) ltAddress.Add(x.RegionName);
//                    else if (x.RegionID == u.DistrictID) ltAddress.Add(x.RegionName);
//                    else if (x.RegionID == u.WardID) ltAddress.Add(x.RegionName);
//                }
//                ltAddress.Add(u.Address);
//                u.FullAddress = string.Join(",", ltAddress.Where(c => !c.IsEmpty()).Reverse());
//            }

//            // Ẩn/hiện nút theo quyền nguyên tố
//            int Type;
//            msg = CheckPermissionButtonShow(Type = 2, userToken, out dynamic buttonShow);
//            if (msg.Length > 0) return msg;

//            result = new { lstMemberVM, total, ButtonShow = buttonShow };

//            return "";
//        }

//        public string InsertMember(UserToken userToken, MemberInsertVM request)
//        {
//            request.UserID = Guid.NewGuid();

//            string msg = DBM_RO.GetOne("usp_User_CheckExistUser", new { request.UserName }, out object checkExist);
//            if (msg.Length > 0) return msg;

//            if (Convert.ToInt32(checkExist) > 0) return $"Đã tồn tại tài khoản có tên đăng nhập: {request.UserName}".ToMessageForUser();

//            DBM dbm = new();
//            dbm.BeginTransac();

//            msg = DBM.ZBulkCopy(dbm, new[] { new
//            {
//                request.UserID,
//                AccountType = AccountType.ThanhVien,
//                request.AccountID,
//                request.UserName,
//                request.Password,
//                request.FullName,
//                FullNameNoMark = request.FullName.StringRemoveMarkVietnamese(),
//                request.PhoneNumber,
//                request.Email,
//                request.Address,
//                request.WardID,
//                request.DistrictID,
//                request.ProvinceID,
//                request.Status,
//                IsActive = true, // input.Status == CommonStatus.DangHoatDong,
//                CreateDate = DateTime.Now,
//                CreateDate_Tick = new DateTimeOffset(DateTime.Now).ToUnixTimeMilliseconds(),
//                CreateUser = userToken.UserID
//            }
//            }.ToDataTable(), "user");
//            if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }


//            msg = DBM.ZBulkCopy(dbm, new[] { new
//            {
//                request.UserID,
//                request.PositionID,
//                DepartmentID = Guid.Empty
//            }
//            }.ToDataTable(), "user_manager");
//            if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }

//            Log.WriteHistoryLog("Thêm mới thành viên: " + request.UserName, request.UserID);
//            dbm.CommitTransac();
//            return "";
//        }

//        public string UpdateMember(UserToken userToken, MemberUpdateVM request)
//        {
//            string msg = DBM_RO.GetOne("usp_User_CheckExistUser", new { request.UserName }, out object checkExist);
//            if (msg.Length > 0) return msg;

//            if (Convert.ToInt32(checkExist) > 0) return $"Đã tồn tại tài khoản có tên đăng nhập: {request.UserName}".ToMessageForUser();

//            DBM dbm = new();
//            dbm.BeginTransac();

//            msg = DBM.ZBulkMerge(dbm, new[] { new
//            {
//                request.UserID,
//                request.AccountID,
//                request.UserName,
//                request.Password,
//                request.FullName,
//                FullNameNoMark = request.FullName.StringRemoveMarkVietnamese(),
//                request.PhoneNumber,
//                request.Email,
//                request.Address,
//                request.WardID,
//                request.DistrictID,
//                request.ProvinceID,
//                request.Status,
//                IsActive = true, // input.Status == CommonStatus.DangHoatDong,
//                LastUpdate = DateTime.Now,
//                LastUpdate_Tick = new DateTimeOffset(DateTime.Now).ToUnixTimeMilliseconds(),
//                UpdateUser = userToken.UserID
//            }
//            }.ToDataTable(), "user");
//            if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }

//            msg = DBM.ExecStore("usp_Account_DeleteAll", new { request.UserID });
//            if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }

//            msg = DBM.ZBulkCopy(dbm, new[] { new
//            {
//                request.UserID,
//                request.PositionID,
//                DepartmentID = Guid.Empty
//            }
//            }.ToDataTable(), "user_manager");
//            if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }

//            Log.WriteHistoryLog("Cập nhật thành viên thành viên: " + request.UserName, request.UserID);
//            dbm.CommitTransac();
//            return "";
//        }

//        public string DeleteMember(UserToken userToken, List<Guid> lstUserID)
//        {
//            string msg = DBM.BulkMerge( lstUserID.Select(x => new { UserID = x, IsDelete = 1 }).ToDataTable(), "user");
//            if (msg.Length > 0) return msg;

//            Log.WriteHistoryLog("Xóa các thành viên: " + lstUserID, userToken.UserID);
//            return "";
//        }

//        public string GetListMemberForGroup(AddMemberToGroupSearch input, UserToken userToken, out dynamic result)
//        {
//            result = null;
//            var Search = new { input.TextSearch, input.GroupID };
//            string msg = DBM_RO.GetList("usp_GroupUser_GetListUserByAccount", Search, out List<ListUser> ltUser);
//            if (msg.Length > 0) return msg;

//            msg = DataCached.GetAllRegion(out List<RegionCached> lstRegionCached);
//            if (msg.Length > 0) return msg;

//            List<string> ltAddress = new();
//            foreach (var u in ltUser)
//            {
//                foreach (var x in lstRegionCached)
//                {
//                    if (x.RegionID == u.ProvinceID) ltAddress.Add(x.RegionName);
//                    else if (x.RegionID == u.DistrictID) ltAddress.Add(x.RegionName);
//                    else if (x.RegionID == u.WardID) ltAddress.Add(x.RegionName);
//                }
//                ltAddress.Add(u.Address);
//                u.FullAddress = string.Join(",", ltAddress.Where(c => !c.IsEmpty()).Reverse());
//            }

//            result = ltUser;
//            return "";
//        }

//        public string InsertMemberToGroup(UserToken userToken, GroupMemberInput lstUserID)
//        {
//            DBM dbm = new();
//            dbm.BeginTransac();

//            string msg = DBM.ExecStore("usp_GroupUser_DeleteUseOnGroup", new { GroupID = lstUserID.GroupID });
//            if(msg.Length > 0) { dbm.RollBackTransac(); return msg; }

//            msg = DBM.BulkCopy( lstUserID.UserID.Select(x => new { UserID = x, GroupID = lstUserID.GroupID }).ToDataTable(), "groupuser_user");
//            if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }

//            return "";
//        }

//        public string DeleteMemberGroup(UserToken userToken, GroupMemberInput lstUserID)
//        {
//            string msg = DBM.ZBulkDelete(new DBM(), lstUserID.UserID.Select(x => new { UserID = x, GroupID = lstUserID.GroupID }).ToDataTable(), "groupuser_user");
//            if (msg.Length > 0) return msg;

//            return "";
//        }

//        public string UpdateSortOrder(UserToken userToken, UpdateSortOrderAccount request)
//        {
//            string msg;
//            if (request.Type == 1)
//            {
//                msg = DBM.BulkMerge( request.lstListUpdateSortOrder.Select(x => new { AccountID = x.ID, SortOrder = x.SortOrder }).ToDataTable(), "account");
//                if (msg.Length > 0) return msg;
//            }
//            else if (request.Type == 2)
//            {
//                msg = DBM.BulkMerge( request.lstListUpdateSortOrder.Select(x => new { GroupID = x.ID, SortOrder = x.SortOrder }).ToDataTable(), "groupuser");
//                if (msg.Length > 0) return msg;
//            }
//            return "";
//        }
//        public string ExportAccount(UserToken userToken, Export model, out MemoryStream file, out string fileName)
//        {
//            fileName = "";
//            file = null;

//            string GroupID = model.GroupID == Guid.Empty ? Guid.Empty.ToString() : model.GroupID.ToString();
//            var Search = new { model.TextSearch, model.Status, GroupID, IDs = model.ID, model.AccountType, CurrentPage = 0, PageSize = 0 };
//            string msg = DBM_RO.GetList("usp_Account_GetAccount", Search,new List<string> {"pTotal"}, out List<object> TotalObj ,out List<AccountVM> lstAccountVM);
//            if (msg.Length > 0) return msg;

//            //    string msg = DBM_RO.GetList("usp_Account_ExportAccount", out List<AccountVM> lstAccountVM);
//            //if (msg.Length > 0) return msg;
//            List<Guid> ltAccountID = new();
//            if (model.AccountID != null)
//            {
//                ltAccountID = model.AccountID.Split(",").Select(Guid.Parse).ToList();
//                lstAccountVM = lstAccountVM.Where(x => ltAccountID.Contains(x.AccountID)).ToList();
//            }

//            msg = DataCached.GetAllSystemKey(out List<SystemKeyCached> lstSystemKeyCached);
//            if (msg.Length > 0) return msg;

//            int accountType = model.AccountType;
//            string name = null;
//            lstSystemKeyCached.ForEach(x => { if (x.CodeValue == accountType && x.ParentID == 128) name = x.Description; });
//            foreach (var item in lstAccountVM)
//            {
//                lstSystemKeyCached.ForEach(x => { if (x.CodeValue == item.Status && x.ParentID == 210) item.StatusName = x.Description; });
//            }

//            fileName = $"{DateTime.Today.ToString("ddMMyyyy")}_Danh sách đơn vị {name}.xlsx";
//            msg = DoExportAccount(userToken, lstAccountVM, name, out file);
//            return msg;
//        }

//        private string DoExportAccount(UserToken userToken, List<AccountVM> lstAccountVM, string name, out MemoryStream file)
//        {
//            file = null;
//            using (var package = new ExcelPackage())
//            {
//                var workbook = package.Workbook;

//                // Sheet 1
//                ExcelWorksheet worksheet = workbook.Worksheets.Add("Sheet1");

//                worksheet.Row(2).Height = 40;
//                worksheet.Column(2).Width = worksheet.Column(5).Width = 30;
//                worksheet.Column(3).Width = worksheet.Column(9).Width = worksheet.Column(4).Width = 35;
//                worksheet.Cells[2, 1, 2, 5].Value = "DANH SÁCH ĐƠN VỊ";
//                worksheet.Cells[3, 1, 3, 5].Value = $"Đơn vị: {name}";
//                worksheet.Cells[2, 1, 2, 5].Style.Font.Bold = true;
//                worksheet.Cells[2, 1, 2, 5].Merge = true;
//                worksheet.Cells[2, 1, 2, 5].Style.Font.Size = 20;
//                worksheet.Cells[3, 1, 3, 5].Style.Font.Size = 18;
//                worksheet.Cells[3, 1, 3, 5].Merge = true;
//                worksheet.Cells[2, 1, 2, 5].Style.HorizontalAlignment =
//                    worksheet.Cells[3, 1, 3, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
//                worksheet.Cells[2, 1, 2, 5].Style.VerticalAlignment =
//                    worksheet.Cells[3, 1, 3, 5].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

//                worksheet.Cells[5, 2].Value = "Ngày kết xuất dữ liệu:"; worksheet.Cells[5, 3].Value = DateTime.Today.ToString("dd/MM/yyyy");
//                worksheet.Cells[6, 2].Value = "Bởi người dùng:"; worksheet.Cells[6, 3].Value = $"{userToken.FullName} ({userToken.Username})";

//                var ltHeader = new[] { "STT", "Tên Đơn VỊ", "Nhóm", "Số điện thoại", "Trạng Thái" }.ToList();

//                for (int i = 0; i < ltHeader.Count; i++)
//                {
//                    int colIndex = i + 1;
//                    worksheet.Cells[8, colIndex].Value = ltHeader[i];
//                    worksheet.Cells[8, colIndex].Style.Font.Bold = true;

//                    //style border cell
//                    worksheet.Cells[8, colIndex].Style.Border.Top.Style =
//                        worksheet.Cells[8, colIndex].Style.Border.Bottom.Style =
//                        worksheet.Cells[8, colIndex].Style.Border.Left.Style =
//                        worksheet.Cells[8, colIndex].Style.Border.Right.Style = ExcelBorderStyle.Thin;

//                    //style color
//                    var backgroundColor = worksheet.Cells[8, colIndex].Style.Fill;
//                    backgroundColor.PatternType = ExcelFillStyle.Solid;
//                    backgroundColor.BackgroundColor.SetColor(Color.SkyBlue);
//                }

//                int rowIndex = 9;
//                lstAccountVM.ForEach(u =>
//                {
//                    var index = 1;

//                    worksheet.Cells[rowIndex, index++].Value = rowIndex - 8;
//                    worksheet.Cells[rowIndex, index++].Value = u.AccountName;
//                    worksheet.Cells[rowIndex, index++].Value = u.GroupName;
//                    worksheet.Cells[rowIndex, index++].Value = u.PhoneNumber;
//                    worksheet.Cells[rowIndex, index++].Value = u.StatusName;

//                    rowIndex++;
//                });

//                MemoryStream memory = new();
//                package.SaveAs(memory);
//                memory.Position = 0;
//                file = memory;
//            }

//            return "";
//        }
//        public string ExportAccountMember(UserToken userToken, ExportMember model, out MemoryStream file, out string fileName)
//        {
//            fileName = "";
//            file = null;

//            var Search = new { model.TextSearch,model.Status, AccountID = model.AccountID.ToString() };
//            string msg = DBM_RO.GetList("usp_Account_GetAllMember", Search, out List<MemberVM> lstMemberVM);
//            if (msg.Length > 0) return msg;

//            string name = null;

//            if (lstMemberVM.Count() == 0 || lstMemberVM == null)
//            {
//                fileName = $"{DateTime.Today.ToString("ddMMyyyy")}_Danh sách thành viên.xlsx";
//            }
//            else if (model.AccountID == Guid.Empty)
//            {
//                fileName = $"{DateTime.Today.ToString("ddMMyyyy")}_Danh sách thành viên.xlsx";
//            }
//            else
//            {
//                name = lstMemberVM.FirstOrDefault().AccountName;
//                fileName = $"{DateTime.Today.ToString("ddMMyyyy")}_Danh sách thành viên thuộc đơn vị {name}.xlsx";
//            }

//            msg = DoExportAccountMember(userToken, lstMemberVM, name, out file);
//            return msg;
//        }

//        private string DoExportAccountMember(UserToken userToken, List<MemberVM> lstAccountVM, string name, out MemoryStream file)
//        {
//            file = null;
//            using (var package = new ExcelPackage())
//            {
//                var workbook = package.Workbook;

//                // Sheet 1
//                ExcelWorksheet worksheet = workbook.Worksheets.Add("Sheet1");

//                worksheet.Row(2).Height = 40;
//                worksheet.Column(2).Width = worksheet.Column(4).Width = worksheet.Column(4).Width = 30;
//                worksheet.Column(5).Width = 40;
//                worksheet.Column(3).Width = worksheet.Column(7).Width = 35;
//                worksheet.Column(6).Width = 20;
//                worksheet.Cells[2, 1, 2, 7].Value = name == null? "DANH SÁCH THÀNH VIÊN" :  $"DANH SÁCH THÀNH VIÊN THUỘC ĐƠN VỊ {name}";
//                worksheet.Cells[2, 1, 2, 7].Style.Font.Bold = true;
//                worksheet.Cells[2, 1, 2, 7].Merge = true;
//                worksheet.Cells[2, 1, 2, 7].Style.Font.Size = 20;
//                worksheet.Cells[2, 1, 2, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
//                worksheet.Cells[2, 1, 2, 7].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

//                worksheet.Cells[4, 2].Value = "Ngày kết xuất dữ liệu:"; worksheet.Cells[4, 3].Value = DateTime.Today.ToString("dd/MM/yyyy");
//                worksheet.Cells[5, 2].Value = "Bởi người dùng:"; worksheet.Cells[5, 3].Value = $"{userToken.FullName} ({userToken.Username})";

//                var ltHeader = new[] { "STT", "Họ và tên", "Tên đăng nhập", "Chức vụ", "Đơn vị", "Số điện thoại", "Email" }.ToList();

//                for (int i = 0; i < ltHeader.Count; i++)
//                {
//                    int colIndex = i + 1;
//                    worksheet.Cells[7, colIndex].Value = ltHeader[i];
//                    worksheet.Cells[7, colIndex].Style.Font.Bold = true;

//                    //style border cell
//                    worksheet.Cells[7, colIndex].Style.Border.Top.Style =
//                        worksheet.Cells[7, colIndex].Style.Border.Bottom.Style =
//                        worksheet.Cells[7, colIndex].Style.Border.Left.Style =
//                        worksheet.Cells[7, colIndex].Style.Border.Right.Style = ExcelBorderStyle.Thin;

//                    //style color
//                    var backgroundColor = worksheet.Cells[7, colIndex].Style.Fill;
//                    backgroundColor.PatternType = ExcelFillStyle.Solid;
//                    backgroundColor.BackgroundColor.SetColor(Color.SkyBlue);
//                }

//                int rowIndex = 8;
//                lstAccountVM.ForEach(u =>
//                {
//                    var index = 1;

//                    worksheet.Cells[rowIndex, index++].Value = rowIndex - 7;
//                    worksheet.Cells[rowIndex, index++].Value = u.FullName;
//                    worksheet.Cells[rowIndex, index++].Value = u.UserName;
//                    worksheet.Cells[rowIndex, index++].Value = u.PositionName == null? "Chưa cập nhật": u.PositionName;
//                    worksheet.Cells[rowIndex, index++].Value = u.AccountName;
//                    worksheet.Cells[rowIndex, index++].Value = u.PhoneNumber;
//                    worksheet.Cells[rowIndex, index++].Value = u.Email;

//                    rowIndex++;
//                });

//                MemoryStream memory = new();
//                package.SaveAs(memory);
//                memory.Position = 0;
//                file = memory;
//            }

//            return "";
//        }

//        public string ResetPassword(Guid ID, UserToken userToken)
//        {
//            string msg;
//            string pw;
//            msg = CacheSystemKey.GetDescriptionByCodeKey("DEFAULT_PASSWORD", out pw);
//            if (msg.Length > 0) return msg;

//            msg = Convertor.StringToMD5(pw, out string password);
//            if (msg.Length > 0) return msg;

//            msg = DBM.BulkMerge( new[] { new { UserID = ID, Password = password } }.ToDataTable(), "user");
//            if (msg.Length > 0) return msg;

//            return "";
//        }
//    }
//}

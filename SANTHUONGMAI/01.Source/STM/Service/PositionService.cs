using BSS;
using CommonCache;
using STM.Cached;
using STM.Model;
using STM.Model.CachedModel;
using STM.Services;
using STM.ViewModels;
using MoreLinq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

namespace STM.Service
{
    public interface IPositionService
    {
        public string GetList(SearchRequestVM request, UserToken userToken, out dynamic result);
        public string Create(UserToken userToken, PositionInsertVm input);
        public string Update(UserToken userToken, PositionUpdateVm input);
        public string GetPositionByID(Guid PositionID, UserToken userToken, out dynamic result);
        public string GetPositionCachedByID(Guid PositionID, UserToken userToken, out PositionCached result);
        public string Delete(UserToken userToken, List<Guid> PositionID);
        public string GetListPositionForCombobox(UserToken userToken, out object result);
        public string GetListTitleForCombobox(UserToken userToken, out object result);
    }
    public class PositionService : IPositionService
    {
        private readonly IRoleService _iRoleService;
        public PositionService(IRoleService iRoleService)
        {
            _iRoleService = iRoleService;
        }
        public string GetPositionByID(Guid PositionID, UserToken userToken, out dynamic positionResponse)
        {
            positionResponse = new ExpandoObject();
            string msg = DBM_RO.GetList("usp_Position_GetOneByID", new { PositionID }, out List<PositionModel> ltPosition);
            if (msg.Length > 0) return msg;
            if (PositionID != Guid.Empty)
            {
                if (ltPosition == null || ltPosition.Count == 0 || !ltPosition.Any(r => !string.IsNullOrEmpty(r.PositionName))) return "Chức vụ không tồn tại".ToMessageForUser();
            }

            msg = CacheUser.GetAll(userToken.AccountID, out List<UserCached> ltUserInfo);
            if (msg.Length > 0) return msg;

            var position = ltPosition.FirstOrDefault(r => r.PositionID != Guid.Empty) ?? new PositionModel();
            ltPosition = ltPosition.Select(r =>
            {
                if (r.PositionID == Guid.Empty)
                {
                    r.PositionID = position.PositionID;
                    r.PositionName = position.PositionName;
                }
                return r;
            }).ToList();
            positionResponse.data = ltPosition;
            return "";
        }
        public string GetPositionCachedByID(Guid PositionID, UserToken userToken, out PositionCached positionResponse)
        {
            positionResponse = null;
            string msg = DataCached.GetAllPosition(out List<PositionCached> ltPositionCached);
            if (msg.Length > 0) return msg;

            var position = ltPositionCached.FirstOrDefault(r => r.PositionID == PositionID);
            if (position == null) return "Chức vụ không tồn tại".ToMessageForUser();

            positionResponse = position;
            return "";
        }
        /// <summary>
        /// tạo chức vụ
        /// </summary>
        /// <param name="userToken"></param>
        /// <param name="input"></param>
        /// <returns></returns>
        public string Create(UserToken userToken, PositionInsertVm input)
        {
            input.PositionID = Guid.NewGuid();
            string msg = DataCached.GetAllPosition(out List<PositionCached> lst);
            if (msg.Length > 0) return msg;

            if (lst != null && lst.Any(x => x.PositionName.ObjToString().ToLower() == input.PositionName.ObjToString().ToLower()))
                return "Chức vụ đã tồn tại!".ToMessageForUser();

            DBM dbm = new();
            dbm.BeginTransac();
            try
            {
                var model = new
                {
                    input.PositionID,
                    input.PositionName,
                    input.Level,
                    input.Note,
                    CreateUser = userToken.UserID,
                    input.Type,
                    userToken.AccountID
                };
                msg = DBM.ZBulkCopy(dbm, new[] { model }.ToDataTable(), "position");
                if (msg.Length > 0) return msg;

                msg = Log.WriteHistoryLog("Thêm mới chức vụ: " + input.PositionName, input.PositionID.ToString(), userToken.UserID.ToString());
                Log.WriteActivityLog("Thêm mới chức vụ: " + input.PositionName, userToken.UserID, IP: userToken.IpAddress);
                if (msg.Length > 0) return msg;

                dbm.CommitTransac();

                // Xóa cache 
                DataCached.RemoveCache(RConstant.POSITION);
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

        public string GetList(SearchRequestVM request, UserToken userToken, out dynamic result)
        {
            result = new ExpandoObject();
            string msg = string.Empty;
            List<PositionCached> ltPositionCached = new();
            var searchCondition = new
            {
                PositionName = request.TextSearch,
                request.PageSize,
                request.CurrentPage
            };
            var search = request.TextSearch.ObjToString().StringRemoveMarkVietnameseToLower();
            if (userToken == null)
            {
                msg = DataCached.GetAllPosition(out ltPositionCached);
                if (msg.Length > 0) return msg;
            }
            else
            {
                msg = DataCached.GetAllPosition(out ltPositionCached);
                if (msg.Length > 0) return msg;
            }

            msg = CheckPermission(userToken, out dynamic buttonShow);
            if (msg.Length > 0) return msg;

            if (ltPositionCached != null)
            {
                result.data = ltPositionCached?.OrderBy(p => p.Level).ThenBy(p => p.PositionName).Where(x => x.PositionName.ObjToString().StringRemoveMarkVietnameseToLower().Contains(search)
                    && (x.Type == PositionType.ChucVu)
                ).Skip((request.CurrentPage - 1) * request.PageSize).Take(request.PageSize).Select(x => new
                {
                    x.PositionID,
                    x.PositionName,
                    x.Level,
                    x.Note,
                    x.Type
                });
                result.total = ltPositionCached.Count;
                result.ButtonShow = buttonShow;
            }
            else
            {
                result.data = Array.Empty<object>().ToList();
                result.total = 0;
                result.ButtonShow = null;
            }
            return "";
        }
        private string CheckPermission(UserToken userToken, out dynamic buttonShow)
        {
            buttonShow = null;
            string msg = _iRoleService.Check(userToken.UserID, TabMenu.Position, ButtonShow.IsInsert, out bool IsInsert);
            if (msg.Length > 0) return msg;
            msg = _iRoleService.Check(userToken.UserID, TabMenu.Position, ButtonShow.IsUpdate, out bool IsUpdate);
            if (msg.Length > 0) return msg;
            msg = _iRoleService.Check(userToken.UserID, TabMenu.Position, ButtonShow.IsDelete, out bool IsDelete);
            if (msg.Length > 0) return msg;
            msg = _iRoleService.Check(userToken.UserID, TabMenu.Position, ButtonShow.IsImport, out bool IsImport);
            if (msg.Length > 0) return msg;

            buttonShow = new { IsInsert, IsUpdate, IsDelete, IsImport };
            return "";
        }
        public string Update(UserToken userToken, PositionUpdateVm input)
        {
            DateTime date = DateTime.Now;
            string msg;
            if (!input.PositionID.IsGuidEmpty()) // Kiểm tra position tồn tại
            {
                msg = GetPositionCachedByID(input.PositionID, userToken, out PositionCached position);
                if (msg.Length > 0) return msg;
                if (position == null) return "Chức vụ không tồn tại".ToMessageForUser();
            }
            msg = DataCached.GetAllPosition(out List<PositionCached> lst);
            if (msg.Length > 0) return msg;
            lst = lst.Where(x => x.PositionID != input.PositionID).ToList();
            if (lst != null && lst.Any(x => x.PositionName.ObjToString().ToLower() == input.PositionName.ObjToString().ToLower()))
                return "Chức vụ đã tồn tại!".ToMessageForUser();

            DBM dbm = new();
            dbm.BeginTransac();
            try
            {
                var model = new { input.PositionID, input.PositionName, input.Level, input.Note, input.Type, UpdateUser = userToken.UserID, LastUpdate = date, LastUpdate_Tick = new DateTimeOffset(date).ToUnixTimeMilliseconds() };
                msg = DBM.ZBulkMerge(dbm, new[] { model }.ToDataTable(), "position");
                if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }

                dbm.CommitTransac();
                Log.WriteHistoryLog("Cập nhật chức vụ: " + input.PositionName, input.PositionID.ToString(), userToken.UserID.ToString());
                if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }
                Log.WriteActivityLog("Cập nhật chức vụ: " + input.PositionName, userToken.UserID, IP: userToken.IpAddress);
                // Xóa cache 
                DataCached.RemoveCache(RConstant.POSITION);
            }
            catch (Exception ex)
            {
                msg = ex.Message + ".Stacktrace: " + ex.StackTrace;
                return msg;
            }
            return "";
        }
        public string Delete(UserToken userToken, List<Guid> ltPositionID)
        {
            //string msg = GetPositionCachedByID(PositionID, userToken, out PositionCached position);
            //if (msg.Length > 0) return msg;

            string msg = DBM.ZBulkDelete(new DBM(), ltPositionID.Select(p => new { PositionID = p, IsDelete = true }).ToDataTable(), "position");
            if (msg.Length > 0) return msg;

            //Log.WriteHistoryLog("Xóa chức vụ: " + position.PositionName, PositionID.ToString(), userToken.UserID.ToString());
            //Log.WriteActivityLog("Xóa chức vụ: " + position.PositionName, userToken.UserID, IP: userToken.IpAddress);

            // Xóa cache 
            DataCached.RemoveCache(RConstant.POSITION);
            return msg;
        }

        public string GetListPositionForCombobox(UserToken userToken, out object result)
        {
            result = null;
            string msg = DataCached.GetAllPosition(out List<PositionCached> ltPositionCached);
            if (msg.Length > 0) return msg;

            if (ltPositionCached == null) ltPositionCached = new List<PositionCached>();

            result = ltPositionCached.Where(p => p.Type == PositionType.ChucVu).OrderBy(p => p.Level).ThenBy(p => p.PositionName).Select(p => new
            {
                p.PositionID,
                p.PositionName,
                p.Level
            });
            return msg;
        }

        public string GetListTitleForCombobox(UserToken userToken, out object result)
        {
            result = null;
            string msg = DataCached.GetAllPosition(out List<PositionCached> ltPositionCached);
            if (msg.Length > 0) return msg;

            // ?
            //try
            //{
            //    ltPositionCached = ltPositionCached.Where(x => x.CreateUser == userToken.UserID).ToList();
            //}
            //catch (Exception)
            //{
            //}

            result = ltPositionCached.Where(p => p.Type == PositionType.ChucDanh).OrderBy(p => p.Level).ThenBy(p => p.PositionName).Select(p => new
            {
                p.PositionID,
                p.PositionName,
                p.Level
            });
            return msg;
        }
    }
}

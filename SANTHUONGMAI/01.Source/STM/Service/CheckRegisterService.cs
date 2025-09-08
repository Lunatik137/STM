using BSS;
using CommonCache;
using STM.Services;
using STM.Ultilities;
using STM.ViewModels;
using MoreLinq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Threading.Tasks;

namespace STM.Service
{
    public interface ICheckRegister
    {
        public string GetUserCheckRegister(SearchRegister request, UserToken userToken, out dynamic result);
        public string GetUserDetailCheckRegister(UserToken userToken, Guid UserID, out List<CheckUserVM> lt);
        public string ApproveUserRegister(CancelUser input, UserToken userToken);
        public string GetOrganCheckRegister(SearchRegister request, UserToken userToken, out dynamic result);
        public string GetOrganDetailCheckRegister(UserToken userToken, Guid AccountID, out List<CheckOrganVM> lt);
    }
    public class CheckRegisterService : ICheckRegister
    {
        private readonly IRoleService _iRoleService;
        private readonly ITemplateService _iTemplateService;

        public CheckRegisterService(IRoleService iRoleService, ITemplateService iTemplateService)
        {
            _iRoleService = iRoleService;
            _iTemplateService = iTemplateService;
            _iTemplateService = iTemplateService;
        }
        public string GetUserCheckRegister(SearchRegister request, UserToken userToken, out dynamic result)
        {
            string msg = "";
            result = new ExpandoObject();
            msg = Common.Paging("usp_UserRegister_GetAll", request, out int Total, out List<CheckUserVM> lt);
            if (msg.Length > 0) return msg;
            foreach (var item in lt)
            {
                if (item.ImgCccds != null)
                {
                    item.ImgCccd = item.ImgCccds.Split(';');
                }
            }
            msg = CheckPermission(userToken, out dynamic buttonShow);
            if (msg.Length > 0) return msg;

            result.Data = lt;
            result.Total = Total;
            result.ButtonShow = buttonShow;
            return msg;
        }
        private string CheckPermission(UserToken userToken, out dynamic buttonShow)
        {
            buttonShow = null;
            string msg = _iRoleService.Check(userToken.UserID, TabMenu.CheckRegister, ButtonShow.IsBrowser, out bool IsBrowser);
            if (msg.Length > 0) return msg;
            msg = _iRoleService.Check(userToken.UserID, TabMenu.CheckRegister, ButtonShow.IsDetail, out bool IsDetail);
            if (msg.Length > 0) return msg;
            msg = _iRoleService.Check(userToken.UserID, TabMenu.CheckRegister, ButtonShow.IsRefuse, out bool IsRefuse);
            if (msg.Length > 0) return msg;

            buttonShow = new { IsBrowser, IsDetail, IsRefuse };
            return "";
        }
        public string ApproveUserRegister(CancelUser input, UserToken userToken)
        {
            DBM dbm = new();
            dbm.BeginTransac();
            string msg = "";

            foreach (var userId in input.UserID)
            {

                if (input.Type == 1) // duyệt đăng kí 
                {
                    msg = DBM_RO.GetOne("usp_User_GetUserRegister", new { userId }, out ApproveUser user);
                    if (msg.Length > 0) return msg;

                    if (user.AccountType == 2) // Khách hàng cá nhân
                    {

                        msg = DBM_RO.GetOne("usp_User_CheckUserRegister", new { userId }, out object cccd);
                        if (msg.Length > 0) return msg;
                        if (cccd != null) return msg = $"Đã tồn tại người dùng có số CMT/CCCD: {cccd}".ToMessageForUser();

                    }
                    else if (user.AccountType == 3) // Doanh nghiệp
                    {
                        if (user.RegistedTaxCode > 0) return msg = $"Đã tồn tại doanh nghiệp đăng ký với mã số thuế: {user.TaxCode}".ToMessageForUser();
                    }
                    else if (user.AccountType == 4) // Cá nhân đại diện
                    {
                        msg = DBM_RO.GetOne("usp_User_CheckRepresentUserRegister", new { userId }, out object organCode);
                        if (msg.Length > 0) return msg;
                        if (organCode != null) return msg = $"Đã tồn tại người dùng có mã đại diện: {organCode}".ToMessageForUser();
                    }
                    // Tổ chức và tổ chức đại diện đã check từ trang đăng ký
                    if (user.IsCheckRegister.ToBoolean(false)) return msg = "Tài khoản đã được duyệt".ToMessageForUser();

                    msg = DBM.ZBulkMerge(dbm, new[] { new
                    {
                      UserID = userId,
                      IsCheckRegister = true,
                      IsDelete = false
                        } }.ToDataTable(), "user");
                    if (msg.Length > 0) return msg;

                    msg = CreatePasswordRegister(user, out string password);
                    if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }

                    msg = Convertor.StringToMD5(password, out string passwordmd5);
                    if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }

                    msg = DBM.ZBulkMerge(dbm, new[] {new {user.UserID, Password = passwordmd5} }.ToDataTable(), "user");
                    if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }

                    string emailString = user.Email;
                    if (Convert.ToString(user.Email).Length > 0)
                    {
                        emailString = Convert.ToString(user.Email);

                    }
                    string userName = user.UserName;
                    string fullName = user.FullName;
                    if (Convert.ToString(user.UserName).Length > 0)
                    {
                        userName = Convert.ToString(user.UserName);
                    }               
                    //msg = DBM_RO.GetOne("usp_User_GetNameToPassByID", new { UserID = userId }, out object NameUser);

                    string Subject = "Thông báo duyệt tài khoản đăng ký";
                    var html = _iTemplateService.RenderAsync($"duyet_thanh_cong", new DuyetDangKy() { UserName = userName, PassWord = password, FullName = user.FullName.ToString() }).Result;

                    //string Body = $"Tài khoản đã được duyệt. Tài khoản được cấp: {userName} / Mật khẩu được cấp: {passwordmd5}";
                    CronJobSyncSendMailVM data = new CronJobSyncSendMailVM
                    {
                        Email = emailString,
                        Subject = Subject,
                        Body = html
                    };
                    msg = DBM.ZBulkCopy(new DBM(), new[] { data }.ToDataTable(), "cron_job_sendmail");
                    if (msg.Length > 0) return msg;
                }
                if (input.Type == 2) // Không duyệt 
                {
                    string emailString = DBM_RO.GetOne("usp_Email_GetByUserID", new { UserID = userId }, out object email);
                    if (Convert.ToString(email).Length > 0)
                    {
                        emailString = Convert.ToString(email);

                    }
                    if (emailString == null || emailString == "") return "Không lấy được Email của User" + userId.ToString();

                    msg = DBM.ZBulkMerge(dbm, new[] { new
                    {
                      UserID = userId,
                      input.Reason,
                      IsCheckRegister = false,
                      IsDelete = true
                    } }.ToDataTable(), "user");
                    if (msg.Length > 0) return msg;
                    

                    string Subject = "Thông báo duyệt tài khoản đăng ký";
                    string Body = $"Tài khoản không được duyệt. Lý do: {input.Reason}";
                    CronJobSyncSendMailVM data = new CronJobSyncSendMailVM
                    {
                        Email = emailString,
                        Subject = Subject,
                        Body = Body
                    };
                    msg = DBM.ZBulkCopy(new DBM(), new[] { data }.ToDataTable(), "cron_job_sendmail");
                    if (msg.Length > 0) return msg;
                }
                dbm.CommitTransac();
            }
            return "";
        }
        private string CreatePasswordRegister(ApproveUser user, out string password)
        {
            string str = user.FullName.StringRemoveMarkVietnameseToLower().Replace(" ", "");
            string str1 = str.Substring(0, 1);
            string str2 = str.Substring(1);
            if(str2.Length > 10) str2 = str2.Substring(0,10);
            //sử dụng phương thức ToUpper() để in hoa ký tự đầu tiên, tức là str1
            str1 = str1.ToUpper();
            //sau đó cộng hai chuỗi str1 và str2 lại với nhau để đưuọc kết quả
            password = $"{str1 + str2}@{Guid.NewGuid().ToString().Substring(0, 8)}";
            return "";
        }
        public string GetOrganCheckRegister(SearchRegister request, UserToken userToken, out dynamic result)
        {
            string msg = "";
            result = new ExpandoObject();
            msg = Common.Paging("usp_BusinessRegister_GetAll", request, out int Total, out List<CheckOrganVM> lt);
            if (msg.Length > 0) return msg;
            foreach (var item in lt)
            {
                if (item.ImgReBusinesses != null)
                {
                    item.ImgReBusiness = item.ImgReBusinesses.Split(';');
                }
            }
            msg = CheckPermission(userToken, out dynamic buttonShow);
            if (msg.Length > 0) return msg;

            result.ButtonShow = buttonShow;
            result.Data = lt;
            result.Total = Total;
            return msg;
        }
        public string GetUserDetailCheckRegister(UserToken userToken, Guid UserID, out List<CheckUserVM> lt)
        {
            string msg = DBM_RO.GetList("usp_UserRegister_GetUserDetail", new { UserID = UserID }, out lt);
            if (msg.Length > 0) return msg;
            return msg;
        }
        public string GetOrganDetailCheckRegister(UserToken userToken, Guid AccountID, out List<CheckOrganVM> lt)
        {
            string msg = DBM_RO.GetList("usp_BusinessRegister_GetDetail", new { AccountID = AccountID }, out lt);
            if (msg.Length > 0) return msg;
            return msg;
        }


    }
}

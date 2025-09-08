using BSS;
using CommonCache;
using STM.Model;
using STM.Model.CachedModel;
using STM.Services;
using STM.Ultilities;
using STM.ViewModels;
using Microsoft.AspNetCore.Http;
using MoreLinq.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Xml;

public interface IAuthenticate
{
    public string DoLogin(UserLogin userLogin, out object obj);
    public string DoLogout();
    public string VerifyCode(ForgotPasswordRequest userRegister, out bool message);
    public string ForgotPassword(CheckEmail request, out TimeOutMessage nocation);
    public string ChangePassword(ChangePassword input);
    public string GetTokenInfo(Guid iD, out UserToken result);


    // login with google
    //public string LoginExternal(string userProfileGoogle, int ExternalLoginType, out UserToken userToken, string EmailLinkedin);

    //Đăng ký
    public string DoRegister(UserRegister userRegister, UserToken userToken);
    //Đăng ký doanh nghiệp
    public string DoRegisterBussiness(BussinessRegister bussiness, UserToken userToken);
    //public string RegisterAccount(AccountRegisterVM request, UserToken userToken);

    //captcha
    public string Captcha(out CaptchaVM data);
}

public class AuthenticateService : IAuthenticate
{
    private readonly ITemplateService _iTemplateService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    //private readonly ICacheUserToken _cacheUserToken;
    private readonly IFileService _iFileService;
    private readonly string URL_ORIGIN = BSS.Common.GetSettingWithDefault("URL_ORIGIN", "");

    public AuthenticateService(IHttpContextAccessor httpContextAccessor, IFileService fileService, ITemplateService iTemplateService)
    {
        _httpContextAccessor = httpContextAccessor;
        _iFileService = fileService;
        _iTemplateService = iTemplateService;
    }

    public string Captcha(out CaptchaVM data)
    {
        data = new();
        Random rd = new Random();
        // Kích thước ảnh
        int width = 800;
        int height = 200;

        Guid a = Guid.NewGuid();
        var mangGuid = a.ToString().Split('-').ToList();
        string text = mangGuid.Last().Substring(0, 6);


        var stream = new MemoryStream();

        return "";
    }
    /// <summary>
    /// check email
    /// </summary>
    /// <param name="request"></param>
    /// <param name="nocation"></param>
    /// <returns></returns>
    public string ForgotPassword(CheckEmail request, out TimeOutMessage nocation)
    {
        nocation = new();
        DBM dbm = new();
        dbm.BeginTransac();
        string msg = DBM_RO.GetOne("usp_user_CheckEmail", new { request.Email }, out object checkExist);
        if (msg.Length > 0) return msg;

        if (checkExist.ToNumber(0) == 0)
        {
            return nocation.Message = "Email không tồn tại!".ToMessageForUser();
        }
        else
        {
            nocation.TimeOut = ExpiredTime.ExpiredTimeCode;
            nocation.Message = "Gửi thành công. Vui lòng check Email!";
        }

        msg = DBM_RO.ExecStore("usp_user_GetUserIDByEmail", new { request.Email, request.Username }, out string userID);
        if (msg.Length > 0) return msg;
        DateTime expiredDate = DateTime.Now.AddMinutes(30);
        var code = Guid.NewGuid().ToString().Replace("-","");
        string url = $"{URL_ORIGIN.TrimEnd('/')}/quen-mat-khau?code={code}";
        msg = DBM.ZBulkMerge(dbm, new[] { new { UserID = Guid.Parse(userID), CodeVerify = code, ExpiredDate = expiredDate } }.ToDataTable(), "user");
        if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }
        ForgotPassword forgot = new ForgotPassword { Url = url};
        var html =  _iTemplateService.RenderAsync($"quen_mat_khau", forgot).Result;
        if (string.IsNullOrEmpty(html)) return "Có lỗi trong quá trình đọc dữ liệu".ToMessageForUser();

        //msg = _iPrintfService.Printf(html, out string _path, out MemoryStream memoryStream);
        //if (msg.Length > 0) return msg;
        //memoryStream.Position = 0;

        string Subject = "Cập nhật mật khẩu";
        string Body = $"{html}";
        CronJobSyncSendMailVM data = new CronJobSyncSendMailVM
        {
            Email = request.Email,
            Subject = Subject,
            Body = Body
        };
        msg = DBM.ZBulkCopy(dbm, new[] { data }.ToDataTable(), "cron_job_sendmail");
        if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }
        dbm.CommitTransac();
        return msg;
    }

    public string DoLogin(UserLogin userLogin, out object obj)
    {
        obj = null;

        string msg = DBM_RO.GetOne("usp_User_GetOneByUserName", new { userLogin.Username }, out Users user);
        if (msg.Length > 0) return $"DoLogin error: {msg}";

        if (user == null) return $"Tên đăng nhập {userLogin.Username} hoặc mật khẩu không đúng".ToMessageForUser();
        if (user.IsDelete) return "Tài khoản đã bị khóa".ToMessageForUser();
        if (user.IsCheckRegister.ToNumber(0) == 0) return "Tài khoản chưa được phê duyệt";
        //if (user.Status == CommonStatus.KhongHoatDong) return "Tài khoản đã bị vô hiệu hóa";
        // Doạn code Check register bên dưới bị sai
        //msg = DBM_RO.GetOne("usp_CheckRegister_ByUserName", new { userLogin.Username }, out object check);
        //if (msg.Length > 0) return msg;
        //if (Convert.ToInt32(check) == 0) return "Tài khoản không được duyệt";

        msg = Convertor.StringToMD5(userLogin.Password, out string mkMd5);
        if (msg.Length > 0) return msg;

        if (!user.Password.ToUpper().Equals(mkMd5)) return $"Tên đăng nhập {userLogin.Username} hoặc mật khẩu không đúng".ToMessageForUser();

        msg = CacheUserToken.CreateToken(user, true, _httpContextAccessor.HttpContext, out UserToken UserToken);
        if (msg.Length > 0) return msg;
        if (UserToken == null) return $"Có lỗi xảy ra khi tạo token: {userLogin.Username}";

        //msg = DBM.ExecStore("usp_LogLogin_Insert", new { UserToken.UserID, UserToken.IpAddress });

        // đăng nhập thành công cập nhật IsFisrtLogin = false
        msg = DBM.ExecStore("usp_User_UpdateFisrtLogin", new { UserToken.UserID });
        if (msg.Length > 0) return msg;

        obj = UserToken;
        return "";
    }
    public string DoLogout()
    {
        return CacheUserToken.Logout(_httpContextAccessor.HttpContext, out _);
    }

    public string VerifyCode(ForgotPasswordRequest request, out bool message)
    {
        message = false;
        string msg = DBM_RO.GetOne("usp_user_CheckCodeVerify", new { request.CodeVerify }, out object codeVerify);
        if (msg.Length > 0) return msg;
        if (codeVerify == null)  { message = false; }
        else if (codeVerify.ObjToString() == request.CodeVerify) { message = true; }
        else { message = false; }

        return "";
    }

    public string ChangePassword(ChangePassword input)
    {
        string msg = DBM_RO.GetOne("usp_user_GetExpiredDateByEmail", new { input.CodeVerify  }, out UserIDExpiredDate userIDExpiredDate);
        if (msg.Length > 0) return msg;

        msg = Convertor.StringToMD5(input.Password, out string PasswordEncode);
        if (msg.Length > 0) return msg;
        DateTime date1 = DateTime.Now.AddMinutes(-2);
        DateTime date2 = userIDExpiredDate.ExpiredDate;
        int result = DateTime.Compare(date1, date2);

        if (result <= 0)
        {
            msg = DBM.BulkMerge(new DBM(), new[] { new { UserID = userIDExpiredDate.UserID, Password = PasswordEncode, CodeVerify = "" } }.ToDataTable(), "user");
            if (msg.Length > 0) return msg;
        }
        else
        {
            return "Không thể đổi mật khẩu do link hết hạn!".ToMessageForUser();
        }


        return "";
    }

    public string GetTokenInfo(Guid ID, out UserToken result)
    {
        return DBM_RO.GetOne("sp_UserToken_GetByID", new { ID }, out result);
    }
    private int GetNationalityRegionID(int provinceID)
    {
        //lấy quốc tịch
        string msg = DataCached.GetAllRegion(out List<RegionCached> lstRegionCached);

        int nationalityRegionID = lstRegionCached.FirstOrDefault(region => region.RegionID == provinceID)?.ParentID ?? 0;
        return nationalityRegionID;
    }
    public string DoRegister(UserRegister userRegister, UserToken userToken)
    {
        //string msg = checkRegisterInfo(userRegister.PhoneNumber, userRegister.Email);
        //if (msg.Length > 0) return msg;

        string msg = DBM_RO.GetOne("usp_User_CheckRegisterExistIdentify", new { userRegister.Identification }, out StringObject checkExist);
        if (msg.Length > 0) return msg;
        if (checkExist != null) return msg = $"Đã tồn tại tài khoản có CCCD/CMT/Hộ chiếu đăng ký: {userRegister.Identification}".ToMessageForUser();
/*        string str = userRegister.FullName.StringRemoveMarkVietnameseToLower().Replace(" ", "");
        string str1 = str.Substring(0, 1);
        string str2 = str.Substring(1);
        //sử dụng phương thức ToUpper() để in hoa ký tự đầu tiên, tức là str1
        str1 = str1.ToUpper();
        //sau đó cộng hai chuỗi str1 và str2 lại với nhau để đưuọc kết quả
        string password = $"{str1 + str2}@{Guid.NewGuid().ToString().Substring(0, 8)}";
        msg = Convertor.StringToMD5(password, out string passwordMD5);
        if (msg.Length > 0) return msg;*/

        // Gửi thông báo đến những người có quyền duyệt đăng ký
        msg = DBM_RO.GetList("sp_Role_GetUserIDByFunctionID", new { TabID = TabMenu.CheckRegister, ButtonShow = ButtonShow.IsReceive }, out List<ID> ltUserID);
        if (msg.Length > 0) return msg;

        Guid userID = Guid.NewGuid();
        string Username = "CN_" + userRegister.Identification;
        // Kiểm tra username đã tồn tại trên hệ thống
        msg = DBM_RO.GetOne("usp_User_GetOneByUserName", new { Username }, out Users user);
        if (msg.Length > 0) return msg = $"DoLogin error: {msg}";
        if (user != null) return msg = $"Đã tồn tại tài khoản đăng ký có CCCD/CMT/Hộ chiếu : {userRegister.Identification}".ToMessageForUser();

        using DBM dbm = new();

        msg = DataCached.GetAllRole(out List<RoleCached> ltRoleCached);
        if (msg.Length > 0) return msg;
        RoleCached role = ltRoleCached.FirstOrDefault(r => r.Type == userRegister.AccountType);
        if (role == null) return msg = $"Không tồn tại nhóm quyền";

        dbm.BeginTransac();

        msg = DBM.ZBulkCopy(dbm, new[] {
            new {
                UserID = userID,
                UserName = Username,
                //Password = passwordMD5,
                userRegister.FullName,
                FullNameNoMark = userRegister.FullName.StringRemoveMarkVietnamese(),
                userRegister.PhoneNumber,
                userRegister.Birthday,
                userRegister.Sex,
                userRegister.Identification,
                userRegister.Address,
                userRegister.Email,
                userRegister.ProvinceID,
                userRegister.RightToSignFiled,
                userRegister.CertificateField,
                userRegister.DistrictID,
                userRegister.WardID,
                userRegister.Certificate,
                userRegister.OrganCode,
                userRegister.OrganName,
                userRegister.AccountType,
                userRegister.TokenName,
                ImgCccd = userRegister.ImgCccd == null? null : string.Join(";", userRegister.ImgCccd),
                //cer.UID,
                Nationality = GetNationalityRegionID(userRegister.ProvinceID),
                Status = CommonStatus.DangHoatDong,
                userRegister.Token
            } }.ToDataTable(), "user");
        if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }
        

        msg = DBM.ZBulkCopy(dbm, new[] { new {
             UserID = userID,
             RoleID = role.RoleID
        } }.ToDataTable(), "p_user_role");
        if (msg.Length > 0) { dbm.RollBackTransac(); return msg; }

        dbm.CommitTransac();
        
        return "";
    }

    public string checkRegisterInfo(string PhoneNumber, string Email)
    {
        string msg = DBM_RO.ExecStore("usp_User_CheckPhoneNumBer", new { PhoneNumber }, out string Phone);
        if (msg.Length > 0) return msg;
        if (Phone != null) return $"Số điện thoại này đã được đăng ký: {PhoneNumber}".ToMessageForUser();

        msg = DBM_RO.ExecStore("usp_user_CheckEmail", new { Email }, out int EmailCount);
        if (msg.Length > 0) return msg;
        if (EmailCount > 0) return "Email đã được đăng ký".ToMessageForUser();

        return "";
    }

    /// <summary>
    /// Service đăng ký doanh nghiệp
    /// </summary>
    /// <param name="bussiness"></param>
    /// <param name="userToken"></param>
    /// <returns></returns>
    public string DoRegisterBussiness(BussinessRegister bussiness, UserToken userToken)
    {
        //string msg = checkRegisterInfo(bussiness.PhoneNumber, bussiness.Email);
        //if (msg.Length > 0) return msg;

        string msg = DBM_RO.ExecStore("usp_User_CheckTax", new { bussiness.TaxCode }, out string Tax);
        if (msg.Length > 0) return msg;
        if (Tax != null) return $"Mã số thuế đã được đăng ký".ToMessageForUser();
        msg = DBM_RO.ExecStore("usp_User_CheckOrganCode", new { bussiness.OrganCode }, out string OrganCode);
        if (OrganCode != null) return $"Mã đại diện đã được đăng ký".ToMessageForUser();
        msg = DBM_RO.GetList("sp_Role_GetUserIDByFunctionID", new { TabID = TabMenu.CheckRegister, ButtonShow = ButtonShow.IsReceive }, out List<ID> ltUserID);
        if (msg.Length > 0) return msg;

        Guid UserID = Guid.NewGuid();
        Guid AccountID = Guid.NewGuid();

        string userName = "";
        if (bussiness.AccountType == AccountType.KHToChuc) userName = "DN_" + bussiness.TaxCode;
        else if (bussiness.AccountType == AccountType.ToChucDaiDien) userName = "DV_" + bussiness.TaxCode;
        else return msg = $"Loại tài khoản không hợp lệ!".ToMessageForUser();

        msg = DataCached.GetAllRole(out List<RoleCached> ltRoleCached);
        if (msg.Length > 0) return msg;
        RoleCached role = ltRoleCached.FirstOrDefault(r => r.Type == bussiness.AccountType);
        if (role == null) return msg = $"Không tồn tại nhóm quyền";
        msg = DBM_RO.GetOne("usp_User_CheckExistUser", new { UserName = userName }, out object checkExist);
        if (msg.Length > 0) return msg;
        if (Convert.ToInt32(checkExist) > 0) return $"Đã tồn tại tài khoản có mã số thuế: {bussiness.TaxCode}".ToMessageForUser();
        /*        string str = bussiness.AccountName.StringRemoveMarkVietnameseToLower().Replace(" ", "");
                string str1 = str.Substring(0, 1);
                string str2 = str.Substring(1);
                //sử dụng phương thức ToUpper() để in hoa ký tự đầu tiên, tức là str1
                str1 = str1.ToUpper();
                //sau đó cộng hai chuỗi str1 và str2 lại với nhau để đưuọc kết quả
                string password = $"{str1 + str2}@{Guid.NewGuid().ToString().Substring(0, 8)}";
                msg = Convertor.StringToMD5(password, out string passwordMD5);*/
        var user = new
        {
            UserID,
            AccountID,
            FullName = bussiness.AccountName,
            bussiness.PhoneNumber,
            bussiness.Email,
            bussiness.Address,
            bussiness.WardID,
            FullNameNoMark = bussiness.AccountName.StringRemoveMarkVietnamese(),
            bussiness.DistrictID,
            bussiness.ProvinceID,
            bussiness.OrganCode,
            bussiness.OrganName,
            bussiness.ForeignName,
            bussiness.ShortName,
            //bussiness.OfficeAddress,
            bussiness.BranchAddress,
            bussiness.LegalRepresentative,
            bussiness.Fax,
            bussiness.Position,
            bussiness.AccountType,
            Nationality = GetNationalityRegionID(bussiness.ProvinceID),
            Status = CommonStatus.KhongHoatDong,
            UserName = userName,
            //Password = passwordMD5,
            IsAdmin = true,
            bussiness.Token,
            bussiness.TokenName
        };

        var account = new
        {
            AccountID,
            bussiness.Address,
            bussiness.AccountName,
            bussiness.AccountType,
            bussiness.Email,
            bussiness.PhoneNumber,
            bussiness.BusinessAreas,
            bussiness.FieldRepresentative,
            bussiness.DistrictID,
            bussiness.ProvinceID,
            bussiness.WardID,
            bussiness.TaxCode,
            bussiness.Landline,
            bussiness.SecondEmail,
            bussiness.FoundedYear,
            ImgReBusiness = bussiness.ImgReBusiness == null ? null : string.Join(";", bussiness.ImgReBusiness)
        };

        DBM dbm = new DBM();
        dbm.BeginTransac();
        try
        {
            msg = DBM.ZBulkCopy(dbm, new[] { user }.ToDataTable(), "user");
            if (msg.Length > 0) return msg;

            msg = DBM.ZBulkCopy(dbm, new[] { account }.ToDataTable(), "account");
            if (msg.Length > 0) return msg;

            msg = DBM.ZBulkCopy(dbm, new[] { new {
                UserID,
                role.RoleID
            } }.ToDataTable(), "p_user_role");
            if (msg.Length > 0) return msg;

            //msg = DBM.ZBulkCopy(dbm, bussiness.Tokens.Select(u => new
            //{
            //    ID = Guid.NewGuid(),
            //    UserID,
            //    u.EffDate,
            //    u.ExpDate,
            //    u.PlaceOfIssue,
            //    u.RepresentID,
            //    u.SerialNumber,
            //    u.TaxProduce,
            //    u.Token,
            //    u.TokenName,
            //    u.SubjectDN,
            //}).ToList().ToDataTable(), "represent_certificate");
            //if (msg.Length > 0) return msg;
            dbm.CommitTransac();
        }
        catch (Exception ex)
        {
            return msg = ex.Message + ". stacktrace: " + ex.StackTrace;
        }
        finally
        {
            if (msg.Length > 0 && dbm.transac != null) dbm.RollBackTransac();
        }

        //RCache.cache.StringSet($"{RConstant.USER_REGISTER}:{UserID}", JsonConvert.SerializeObject(password), TimeSpan.FromDays(30));
        return "";
    }

}

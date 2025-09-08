using BSS;
using CommonCache;
using Jitbit.Utils;
using Microsoft.AspNetCore.Http;
using System;
using System.Net;

public static class CacheUserToken
{
    const int HOUR_TIMEOUT_TOKEN = 8;
    const int HOUR_TIMEOUT_TOKEN_REMEMBER = 24 * 7;
    static FastCache<string, UserToken> FCacheUserToken = new FastCache<string, UserToken>();
    public static string CreateToken(Users accountUser, bool IsRememberPassword, HttpContext _httpContext, out UserToken UserToken)
    {
        string msg;
        UserToken = new UserToken
        {
            ID = Guid.NewGuid(),
            UserID = accountUser.UserID,
            AccountID = accountUser.AccountID,
            IsRememberPassword = IsRememberPassword,
            Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
            ExpiredDate = DateTime.Now.AddHours(IsRememberPassword ? HOUR_TIMEOUT_TOKEN_REMEMBER : HOUR_TIMEOUT_TOKEN),
            CreateDate = DateTime.Now,
            Username = accountUser.UserName,
            IpAddress = Ultils.GetClientIpAddress(_httpContext),
            AccountType = accountUser.AccountType,
            Identification = accountUser.Identification,
            Position = accountUser.Position,
            Fax = accountUser.Fax,
            Birthday = accountUser.Birthday,
            Avatar = accountUser.Avatar,
            FullName = accountUser.FullName,
            PhoneNumber = accountUser.PhoneNumber,
            Email = accountUser.Email,
            WardID = accountUser.WardID,
            DistrictID = accountUser.DistrictID,
            ProvinceID = accountUser.ProvinceID,
            Address = accountUser.Address,
            //FileUrl = accountUser.FileUrl,
            Sex = accountUser.Sex,
            AccountName = accountUser.AccountName,
            RoleType = accountUser.RoleType,
            FullAddress = accountUser.FullAddress,
            IsFirstLogin = accountUser.IsFirstLogin,
            OrganCode = accountUser.OrganCode,
            RightToSignFiled = accountUser.RightToSignFiled,
            CertificateField = accountUser.CertificateField,
            RoleName = accountUser.RoleName,
            DepartmentID = accountUser.DepartmentID,
            StateCode = string.IsNullOrEmpty(accountUser.StateCode) ? "HNI" : accountUser.StateCode,
            SystemDate = DateTime.Now.ToStringDDMMYYYY24H("")
        };

        msg = DBM.ExecStore("usp_User_Token_Insert", new
        {
            UserToken.ID,
            UserToken.UserID,
            UserToken.AccountID,
            IsRememberPassword,
            UserToken.Token,
            UserToken.ExpiredDate,
            UserToken.CreateDate,
        });
        if (msg.Length > 0) return msg;

        UserToken.TimeUpdateExpiredDateToDB = UserToken.ExpiredDate;
        RCache.SetData($"{RConstant.USER_TOKEN}:{UserToken.Token}", UserToken);
        return msg;
    }
    public static Result GetResultUserToken(out UserToken UserToken, HttpContext _httpContext)
    {
        string msg = GetUserToken(out UserToken, out int StatusCode, _httpContext);
        if (msg.Length > 0)
        {
            if (StatusCode == (int)HttpStatusCode.Unauthorized)
                return Result.GetResult(StatusCode, msg);
            return msg.ToResultError();
        }
        return Result.ResultOk;
    }
    public static Result AppGetResultUserToken(out UserToken UserToken, HttpContext _httpContext)
    {
        string msg = GetUserToken(out UserToken, out int StatusCode, _httpContext);
        if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
        return Result.ResultOk;
    }
    private static string GetUserToken(out UserToken UserToken, out int StatusCode, HttpContext _httpContext)
    {
        StatusCode = (int)HttpStatusCode.OK;
        UserToken = null;

        string msg = GetTokenFromRequest(_httpContext, out string token);
        if (msg.Length > 0) return msg;
        if (string.IsNullOrEmpty(token)) return $"Token bị rỗng : {_httpContext.Request.Path}".ToMessageForUser();

        token = token.Replace("Bearer ", "");

        msg = GetUserToken(token, out UserToken, out StatusCode);
        if (msg.Length > 0) return msg;

        // Lấy ra ip
        UserToken.IpAddress = Ultils.GetClientIpAddress(_httpContext);

        return "";
    }

    private static string GetTokenFromRequest(HttpContext _httpContext, out string token)
    {
        token = "";
        HttpRequest request = _httpContext.Request;
        if (request == null) return "request == null";

        if (!string.IsNullOrEmpty(request.Headers["Authorization"]))
            token = request.Headers["Authorization"];
        return "";
    }
    private static string GetUserToken(string Token, out UserToken UserToken, out int StatusCode)
    {
        StatusCode = (int)HttpStatusCode.OK;
        // kiểm tra cache có token
        string msg = "";
        // Cache level 1 lấy từ memory. Level 2 lấy từ redis, level 3 lấy từ DB
        if (!FCacheUserToken.TryGet(Token, out UserToken))
        {
            msg = DataCached.GetUserToken(Token, out UserToken); // lấy từ redis
            if (UserToken != null && UserToken.StateCode.IsEmpty()) UserToken.StateCode = "HNI";
            if (msg.Length == 0 && UserToken != null) FCacheUserToken.AddOrUpdate(Token, UserToken, TimeSpan.FromMinutes(10));
        }

        if (msg.Length > 0 || UserToken == null || UserToken.UserID == Guid.Empty)
        {
            StatusCode = (int)HttpStatusCode.Unauthorized;
            if (msg.Length > 0) Ultils.AddErrorLog("" + msg);
            return $"Token không tồn tại: {Token}".ToMessageForUser();
        }

        if (UserToken.ExpiredDate < DateTime.Now)
        {
            StatusCode = (int)HttpStatusCode.Unauthorized;
            return "Phiên đăng nhập đã hết hạn".ToMessageForUser();
        }

        if ((DateTime.Now - UserToken.TimeUpdateExpiredDateToDB).TotalMinutes > 30)
            if ((DateTime.Now - UserToken.ExpiredDate).TotalMinutes > 30)
            {
                UserToken.TimeUpdateExpiredDateToDB = DateTime.Now.AddHours(8);
                UserToken.ExpiredDate = UserToken.TimeUpdateExpiredDateToDB;
                msg = DBM.ExecStore("usp_User_Token_UpdateExpiredDate", new { UserToken.ID, UserToken.ExpiredDate });
                if (msg.Length > 0) return msg;
            }

        return "";
    }
    public static string Logout(HttpContext _httpContext, out string UserId)
    {
        UserId = "";
        // Lấy token user đang đăng nhập
        string msg = GetTokenFromRequest(_httpContext, out string token);
        if (msg.Length > 0) return msg;

        msg = GetUserToken(token, out UserToken userToken, out int _);
        if (msg.Length > 0) return msg;
        if (userToken == null) return "";
        UserId = userToken.UserID.ToString();

        // Xóa cache token
        RCache.cache.KeyDelete($"{RConstant.USER_TOKEN}:{token}");

        // Xóa user token trong db
        msg = DBM.ExecStore("usp_User_Token_DeleteByToken", new { Token = token });
        if (msg.Length > 0) return msg;

        return msg;
    }
}

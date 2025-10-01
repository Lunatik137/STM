using BSS;
using STM.Application.Common;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Models;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Identity;
using STM.Domain.Constant;
using STM.Domain.Entities;
using STM.Domain.Enums;
using System.Text.Json;
using ZiggyCreatures.Caching.Fusion;

namespace STM.Application.Services;

public interface IIdentityService
{
    string Register(RegisterRequest request, out Guid? userId);
    string Login(LoginRequest request, out LoginResponse response);
    string ExternalLogin(ExternalLoginRequest request, out ExternalLoginResponse response);
    string Refresh(RefreshTokenRequest request, out RefreshTokenResponse response);
    string Logout();
    string ChangePassword(ChangePasswordRequest request);
    string GetUserInfo(out UserInfoVm response);
    string GetTabs(out IEnumerable<TabVm> response);
    string ForgotPassword(ForgotPasswordRequest request);
}

public class IdentityService : IIdentityService
{
    private const int TokenTimeoutInHour = 24 * 7;

    private readonly IUser _user;
    private readonly IToken _token;
    private readonly ITokenManager _tokenManager;

    private readonly IFusionCache _cache;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    private readonly IFileManager _fileManager;
    private readonly IUserService _userService;

    public IdentityService(
        IUser user,
        IToken token,
        ITokenManager tokenManager,
        IFusionCache cache,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IFileManager fileManager,
        IUserService userService)
    {
        _user = user;
        _token = token;
        _tokenManager = tokenManager;
        _cache = cache;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _fileManager = fileManager;
        _userService = userService;
    }

    public string Register(RegisterRequest request, out Guid? userId)
    {
        userId = null;

        var msg = _userService.IsEmailUnique(request.Email);
        if (msg.Length > 0) return msg;
        msg = _userService.IsCitizenshipIdUnique(request.CitizenshipId);
        if (msg.Length > 0) return msg;

        var randomPassword = PasswordGenerator.Generate();
        var newUser = new User
        {
            CitizenshipId = request.CitizenshipId,
            CitizenshipIdImage = request.CitizenshipIdImage,
            CitizenshipIdIssueDate = request.CitizenshipIdIssueDate.Date,
            PhoneNumber = request.PhoneNumber,
            Username = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            Password = _passwordHasher.HashPassword(randomPassword),
            Status = AccountStatus.Pending,
            Gender = request.Gender,
            DateOfBirth = request.DateOfBirth.Date,
            Address = request.Address
        };

        try
        {
            _unitOfWork.Begin();
            msg = _unitOfWork.Users.Upsert(newUser);
            if (msg.Length > 0) return msg;

            if (msg.Length > 0) return msg;

            _unitOfWork.Commit();
            userId = newUser.Id;
        }
        finally
        {
            if (msg.Length > 0) _unitOfWork.Rollback();
        }

        return string.Empty;
    }


    public string Login(LoginRequest request, out LoginResponse response)
    {
        response = null!;
        var msg = _unitOfWork.Users.FindByEmail(request.Email, out var user);
        if (msg.Length > 0) return msg;
        if (user is null || !_passwordHasher.VerifyHashedPassword(user.Password, request.Password))
            return "Tài khoản hoặc mật khẩu không đúng".ToMessageForUser();

        if (user is { Status: AccountStatus.Inactive } || user.IsDeleted)
            return "Tài khoản đã bị khóa".ToMessageForUser();

        msg = _unitOfWork.Roles.FindByUserId(user.Id.ToString(), out var userRoles);
        var accessToken = _tokenManager.GenerateToken(user, userRoles.Select(x => x.Name));

        var refreshToken = _tokenManager.GenerateRefreshToken();
        response = new LoginResponse(accessToken, refreshToken);

        msg = _unitOfWork.Users.AddRefreshToken(new RefreshToken
        {
            UserId = user.Id,
            Token = refreshToken,
            ExpiresOnUtc = DateTime.UtcNow.AddHours(TokenTimeoutInHour)
        });
        if (msg.Length > 0) Log.WriteErrorLog(msg);

        return string.Empty;
    }

    public string ExternalLogin(ExternalLoginRequest request, out ExternalLoginResponse response)
    {
        response = null!;
        var msg = _unitOfWork.Users.FindByEmail(request.ProviderEmail, out var user);
        if (msg.Length > 0) return msg;

        if (user is null)
        {
            var password = PasswordGenerator.Generate();

            user = new User
            {
                Username = request.ProviderEmail,
                Email = request.ProviderEmail,
                FullName = request.FullName,
                Status = AccountStatus.Pending,
                Password = _passwordHasher.HashPassword(password)
            };

            try
            {
                _unitOfWork.Begin();

                msg = _unitOfWork.Users.Upsert(user);
                if (msg.Length > 0) return msg;

                if (msg.Length > 0) return msg;

                _unitOfWork.Commit();
            }
            finally
            {
                if (msg.Length > 0) _unitOfWork.Rollback();
            }
        }
        msg = _unitOfWork.Roles.FindByUserId(user.Id.ToString(), out var userRoles);
        var accessToken = _tokenManager.GenerateToken(user, userRoles.Select(x => x.Name));
        var refreshToken = _tokenManager.GenerateRefreshToken();

        msg = _unitOfWork.Users.AddRefreshToken(new RefreshToken
        {
            UserId = user.Id,
            Token = refreshToken,
            ExpiresOnUtc = DateTime.UtcNow.AddHours(TokenTimeoutInHour)
        });
        if (msg.Length > 0) return msg;

        response = new ExternalLoginResponse(accessToken, refreshToken, user.Status == AccountStatus.Pending);
        return string.Empty;
    }

    public string Refresh(RefreshTokenRequest request, out RefreshTokenResponse response)
    {
        response = null!;
        var msg = _unitOfWork.Users.FindRefreshToken(request.RefreshToken, out var token);
        if (msg.Length > 0) return msg;
        if (token is null || !token.IsActive) return "Refresh Token đã hết hạn".ToMessageForUser();

        msg = _unitOfWork.Users.FindById(token.UserId.ToString(), out var user);
        if (msg.Length > 0) return msg;
        if (user is null) return "Không tìm thấy người dùng".ToMessageForUser();
        msg = _unitOfWork.Roles.FindByUserId(user.Id.ToString(), out var userRoles);
        var accessToken = _tokenManager.GenerateToken(user, userRoles.Select(x => x.Name));
        var refreshToken = _tokenManager.GenerateRefreshToken();

        token.Token = refreshToken;
        token.ExpiresOnUtc = DateTime.UtcNow.AddHours(TokenTimeoutInHour);
        response = new RefreshTokenResponse(accessToken, token.Token);

        msg = _unitOfWork.Users.UpdateRefreshToken(token);
        if (msg.Length > 0) Log.WriteErrorLog(msg);

        return string.Empty;
    }

    public string Logout()
    {
        var jti = _token.Id;
        var exp = _token.Expire;
        if (!string.IsNullOrEmpty(jti) && long.TryParse(exp, out var expEpoch))
        {
            var diff = expEpoch - DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (diff > 0)
            {
                _cache.Set($"{CacheKey.AccessToken}:blacklisted:{jti}", jti, new FusionCacheEntryOptions
                {
                    Duration = TimeSpan.FromSeconds(diff)
                });
            }
        }

        return _unitOfWork.Users.InvalidateToken(_user.Id);
    }

    public string ChangePassword(ChangePasswordRequest request)
    {
        var msg = _unitOfWork.Users.FindById(_user.Id ?? string.Empty, out var user);
        if (msg.Length > 0) return msg;
        if (user is null) return "Không tìm thấy người dùng".ToMessageForUser();

        if (!_passwordHasher.VerifyHashedPassword(user.Password, request.OldPassword))
        {
            return "Mật khẩu cũ không chính xác".ToMessageForUser();
        }

        user.Password = _passwordHasher.HashPassword(request.NewPassword);
        return _unitOfWork.Users.Upsert(user);
    }

    public string GetUserInfo(out UserInfoVm response)
    {
        response = null!;
        var msg = _unitOfWork.Users.FindById(_user.Id ?? string.Empty, out var user);
        if (msg.Length > 0) return msg;
        if (user is null) return "Không tìm thấy người dùng".ToMessageForUser();

        msg = _unitOfWork.UserDepartments.FindDepartmentsByUserId(_user.Id ?? string.Empty, out var userDepartments);
        if (msg.Length > 0) return msg;

        msg = _unitOfWork.Roles.FindByUserId(_user.Id ?? string.Empty, out var userRoles);
        if (msg.Length > 0) return msg;

        var userImages = _fileManager
            .FindFiles([user.Id.ToString()])
            .GetValueOrDefault(user.Id, [])
            .Select(file => file.Url)
            .Take(5)
            .ToList();

        response = new UserInfoVm(
            user.Id,
            user.CitizenshipId,
            user.CitizenshipIdImage,
            user.CitizenshipIdIssueDate,
            user.Username,
            user.FullName,
            user.PhoneNumber,
            user.DateOfBirth,
            user.Gender,
            user.Email,
            user.Avatar ?? userImages.FirstOrDefault(),
            user.Address,
            IsDetailRequired: user.Status == AccountStatus.Pending,
            user.Status,
            user.AccountType,
            Roles: userRoles.Select(ur => new UserRoleVm(ur.Id, ur.EntityId.ToString(), ur.Name)),
            Departments: userDepartments.Select(ud => new UserDepartmentVm(
                ud.Department.Id.ToString(),
                ud.Department.Name,
                ud.PositionId,
                ud.PositionName)),
            userImages
        );

        return string.Empty;
    }
    public string GetTabs(out IEnumerable<TabVm> response)
    {
        response = Enumerable.Empty<TabVm>().ToList();
        var msg = _unitOfWork.Functions.GetAllCategories(out var categories);
        if (msg.Length > 0) return msg;

        msg = _unitOfWork.Functions.GetUserFunctions(_user.Id ?? string.Empty, out var userFunctions);
        if (msg.Length > 0) return msg;

        var userCategories = new HashSet<int>(userFunctions
            .Where(f => f.ButtonShow == ButtonShow.IsVisitTab)
            .Select(f => f.CategoryId));

        response = categories
            .Where(c => userCategories.Contains(c.Id))
            .Select(c => new TabVm(
                c.Id,
                c.Description,
                true));

        return string.Empty;
    }


    public string ForgotPassword(ForgotPasswordRequest request)
    {
        var msg = _unitOfWork.Users.FindByEmail(request.Email, out var user);
        if (msg.Length > 0) return msg;
        if (user is null) return "Không tìm thấy người dùng với email này".ToMessageForUser();

        msg = _unitOfWork.Otps.GetByEmail(request.Email, out var otp);
        if (msg.Length > 0) return msg;
        if (otp == null || otp.ExpiryDate < DateTime.UtcNow || otp.Code != request.Code)
            return "Mã OTP không hợp lệ".ToMessageForUser();

        otp.IsDelete = true;
        msg = _unitOfWork.Otps.Upsert(otp);
        if (msg.Length > 0) return msg;

        user.Password = _passwordHasher.HashPassword(request.NewPassword);
        return _unitOfWork.Users.Upsert(user);
    }
}

using BSS;
using STM.Application.Common;
using STM.Application.Common.Contracts;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Models;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.User;
using STM.Domain.Constant;
using STM.Domain.Entities;
using STM.Domain.Enums;

namespace STM.Application.Services;

public interface IUserService
{
    string GetAll(GetAllUserRequest request, out PaginatedListWithPermissions<UserVm> response);
    string GetDetail(Guid id, out UserDetailVm response);
    string GetInfoByCitizenshipId(GetInfoByCitizenshipIdRequest request, out GetInfoByCitizenshipIdResponse? response);
    string Import(ImportUserRequest request);
    string Create(CreateUserRequest request, out CreateUserResponse response);
    string Update(UpdateUserRequest request);
    string ChangePassword(ChangePasswordRequest request);
    string Delete(Guid id);
    string IsEmailUnique(string email);
    string IsCitizenshipIdUnique(string citizenshipId);
    string IsExternalAccessNameUnique(string externalAccessName);
}

public class UserService : IUserService
{
    private readonly IUser _user;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IRoleService _roleService;
    private readonly IFileManager _fileManager;

    public UserService(
        IUser user,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IRoleService roleService,
        IFileManager fileManager)
    {
        _user = user;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _roleService = roleService;
        _fileManager = fileManager;
    }

    public string GetAll(GetAllUserRequest request, out PaginatedListWithPermissions<UserVm> response)
    {
        response = new PaginatedListWithPermissions<UserVm>(0, [], []);

        var msg = _unitOfWork.Users.GetAll(out var users, _user.Id!, request.DepartmentId.ToString());
        if (msg.Length > 0) return msg;

        users = users.Where(u =>
                (
                    request.TextSearch == null
                    || u.Username.Contains(request.TextSearch)
                    || (u.PhoneNumber != null && u.PhoneNumber.Contains(request.TextSearch))
                    || u.Email.Contains(request.TextSearch)
                )
                && (request.Status == null || u.Status == request.Status))
            .ToList();

        msg = _unitOfWork.Roles.GetAll(out var roles);
        if (msg.Length > 0) return msg;
        msg = _unitOfWork.UserRoles.GetAll(out var userRoles);
        if (msg.Length > 0) return msg;

        var userImagesLookup = _fileManager.FindFiles(users.Select(u => u.Id.ToString()).ToArray());
        var roleLookup = roles.ToDictionary(r => r.EntityId, r => r.Name);

        var userRolesLookup = new Dictionary<Guid, List<string>>();
        foreach (var (userId, roleId) in userRoles)
        {
            if (!roleLookup.TryGetValue(roleId, out var roleName)) continue;
            if (!userRolesLookup.TryGetValue(userId, out var data))
            {
                data = [];
                userRolesLookup[userId] = data;
            }

            data.Add(roleName);
        }

        var buttonShow = CheckPermission();

        response = new PaginatedListWithPermissions<UserVm>(
            users.Count,
            users
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(user => new UserVm
                (
                    user.Id,
                    user.Avatar ?? userImagesLookup.GetValueOrDefault(user.Id, []).FirstOrDefault()?.Url,
                    user.Username,
                    user.FullName,
                    user.Email,
                    user.PhoneNumber,
                    user.DepartmentName,
                    user.Status,
                    userRolesLookup.GetValueOrDefault(user.Id, []),
                    buttonShow
                )).ToList(),
            new Dictionary<string, bool>
            {
                {
                    ButtonShow.IsUserCreate,
                    _roleService.HasFunction(_user.Id!, Category.User, ButtonShow.IsUserCreate, out var isCreate)
                        .Length <= 0 && isCreate
                }
            });
        return msg;
    }

    private Dictionary<string, bool> CheckPermission()
    {
        var canAccessDetail = _roleService
            .HasFunction(_user.Id!, Category.User, ButtonShow.IsUserDetail, out var isDetail)
            .Length <= 0 && isDetail;
        var canAccessUpdate = _roleService
            .HasFunction(_user.Id!, Category.User, ButtonShow.IsUserUpdate, out var isUpdate)
            .Length <= 0 && isUpdate;
        var canAccessDelete = _roleService
            .HasFunction(_user.Id!, Category.User, ButtonShow.IsUserDelete, out var isDelete)
            .Length <= 0 && isDelete;
        var canAccessResetPass = _roleService
            .HasFunction(_user.Id!, Category.User, ButtonShow.IsResetPass, out var isChangePassword)
            .Length <= 0 && isChangePassword;
        var canAccessApproveAccess = _roleService
            .HasFunction(_user.Id!, Category.User, ButtonShow.IsApproveAccess, out var isApprove)
            .Length <= 0 && isApprove;

        return new Dictionary<string, bool>
        {
            { ButtonShow.IsUserDetail, canAccessDetail },
            { ButtonShow.IsUserUpdate, canAccessUpdate },
            { ButtonShow.IsUserDelete, canAccessDelete },
            { ButtonShow.IsResetPass, canAccessResetPass },
            { ButtonShow.IsApprove, canAccessApproveAccess }
        };
    }
    public string GetDetail(Guid id, out UserDetailVm response)
    {
        response = null!;
        var msg = _unitOfWork.Users.FindById(id.ToString(), out var user);
        if (msg.Length > 0) return msg;
        if (user is null || user.IsDeleted) return $"Không tồn tại người dùng có Id: {id}".ToMessageForUser();

        msg = _unitOfWork.UserDepartments.FindDepartmentsByUserId(id.ToString(), out var departments);
        if (msg.Length > 0) return msg;

        msg = _unitOfWork.Roles.FindByUserId(id.ToString(), out var roles);
        if (msg.Length > 0) return msg;

        var userImages = _fileManager
            .FindFiles([user.Id.ToString()])
            .GetValueOrDefault(user.Id, [])
            .Select(file => file.Url)
            .ToList();

        response = new UserDetailVm
        (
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
            user.AccessControlProfileName,
            user.Status,
            user.AccountType,
            roles.Select(x => new RoleVm(x.EntityId, x.Name)),
            departments.Select(x => new UserDepartmentVm(
                x.Department.Id,
                x.Department.Name,
                x.PositionId,
                x.PositionName)),
            userImages
        );
        return msg;
    }

    public string GetInfoByCitizenshipId(
        GetInfoByCitizenshipIdRequest request,
        out GetInfoByCitizenshipIdResponse? response)
    {
        response = null;
        var msg = _unitOfWork.Users.FindByCitizenshipId(request.CitizenshipId, out var user);
        if (msg.Length > 0) return msg;
        if (user is null) return "";

        response = new GetInfoByCitizenshipIdResponse(user.PhoneNumber, user.Email);
        return "";
    }

    public string Create(CreateUserRequest request, out CreateUserResponse response)
    {
        response = null!;

        var msg = IsEmailUnique(request.Email);
        if (msg.Length > 0) return msg;
        msg = IsCitizenshipIdUnique(request.CitizenshipId);
        if (msg.Length > 0) return msg;
        msg = IsExternalAccessNameUnique(request.ExternalAccessName);
        if (msg.Length > 0) return msg;

        var password = PasswordGenerator.Generate();
        var newUser = new User
        {
            CitizenshipId = request.CitizenshipId,
            CitizenshipIdImage = request.CitizenshipIdImage,
            CitizenshipIdIssueDate = request.CitizenshipIdIssueDate.Date,
            Email = request.Email,
            AccessControlProfileName = request.ExternalAccessName,
            FullName = request.FullName,
            DateOfBirth = request.DateOfBirth.Date,
            Gender = request.Gender,
            PhoneNumber = request.PhoneNumber,
            Avatar = request.Avatar,
            Username = request.Email,
            Password = _passwordHasher.HashPassword(password),
            Address = request.Address,
            Status = request.Status,
            CreatedBy = _user.Id!,
            LastUpdatedBy = _user.Id!,
        };

        var userImages = request.FaceImageUrls.Select(url => new FileMetadata
        {
            LinkedEntityId = newUser.Id,
            Url = url
        }).ToArray();

        var userDepartments = request.Departments.ConvertAll(x => new UserDepartment
        {
            UserId = newUser.Id,
            DepartmentId = x.DepartmentId,
            PositionId = x.PositionId
        });

        var userRoles = request.RoleIds.Select(roleId => new UserRole
        {
            UserId = newUser.Id,
            RoleId = roleId
        }).ToList();

        try
        {
            _unitOfWork.Begin();

            msg = _unitOfWork.Users.Upsert(newUser);
            if (msg.Length > 0) return msg;

            msg = _unitOfWork.Files.AddRange(userImages);
            if (msg.Length > 0) return msg;

            msg = _unitOfWork.UserDepartments.UpsertRange(userDepartments);
            if (msg.Length > 0) return msg;

            msg = _unitOfWork.UserRoles.UpsertRange(userRoles);
            if (msg.Length > 0) return msg;

            if (msg.Length > 0) return msg;

            _unitOfWork.Commit();

            response = new CreateUserResponse(newUser.Id);
            return string.Empty;
        }
        finally
        {
            if (msg.Length > 0) _unitOfWork.Rollback();
        }
    }

    public string Import(ImportUserRequest request)
    {
        var newUsers = new List<User>(request.Users.Count);
        newUsers.AddRange(request.Users.Select(user => new User
        {
            CitizenshipId = user.CitizenshipId,
            Username = user.Username,
            Password = _passwordHasher.HashPassword(PasswordGenerator.Generate()),
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            Email = user.Email,
            Status = AccountStatus.Active,
            CreatedBy = _user.Id!,
            LastUpdatedBy = _user.Id!
        }));

        return _unitOfWork.Users.Upsert(newUsers);
    }

    public string Update(UpdateUserRequest request)
    {
        var msg = _unitOfWork.Users.FindById(request.Id.ToString(), out var user);
        if (msg.Length > 0) return msg;
        if (user is null || user.IsDeleted) return $"Không tồn tại người dùng có Id: {request.Id}".ToMessageForUser();

        if (user.CitizenshipId != request.CitizenshipId)
        {
            msg = IsCitizenshipIdUnique(request.CitizenshipId);
            if (msg.Length > 0) return msg;
        }

        if (user.AccessControlProfileName != request.ExternalAccessName)
        {
            msg = IsExternalAccessNameUnique(request.ExternalAccessName);
            if (msg.Length > 0) return msg;
        }

        user.CitizenshipId = request.CitizenshipId;
        user.CitizenshipIdImage = request.CitizenshipIdImage;
        user.CitizenshipIdIssueDate = request.CitizenshipIdIssueDate.Date;
        user.AccessControlProfileName = request.ExternalAccessName;
        user.FullName = request.FullName;
        user.DateOfBirth = request.DateOfBirth.Date;
        user.Gender = request.Gender;
        user.PhoneNumber = request.PhoneNumber;
        user.Avatar = request.Avatar;
        user.Address = request.Address;

        user.Status = request.Status;

        user.LastUpdatedAt = DateTime.UtcNow;
        user.LastUpdatedBy = _user.Id!;

        var userImages = request.FaceImageUrls.Select(url => new FileMetadata
        {
            LinkedEntityId = user.Id,
            Url = url
        }).ToArray();

        var userRoles = request.RoleIds.ConvertAll(roleId => new UserRole
        {
            UserId = user.Id,
            RoleId = roleId
        });

        var userDepartments = request.Departments.ConvertAll(x => new UserDepartment
        {
            UserId = user.Id,
            DepartmentId = x.DepartmentId,
            PositionId = x.PositionId
        });

        try
        {
            _unitOfWork.Begin();

            msg = _unitOfWork.Users.Upsert(user);
            if (msg.Length > 0) return msg;

            msg = _unitOfWork.Files.DeleteByLinkedEntityId(user.Id);
            if (msg.Length > 0) return msg;
            msg = _unitOfWork.Files.AddRange(userImages);
            if (msg.Length > 0) return msg;

            msg = _unitOfWork.UserDepartments.DeleteByUserId(user.Id);
            if (msg.Length > 0) return msg;
            msg = _unitOfWork.UserDepartments.UpsertRange(userDepartments);
            if (msg.Length > 0) return msg;

            msg = _unitOfWork.UserRoles.DeleteByUserId(user.Id);
            if (msg.Length > 0) return msg;
            msg = _unitOfWork.UserRoles.UpsertRange(userRoles);
            if (msg.Length > 0) return msg;

            _unitOfWork.Commit();

            return string.Empty;
        }
        finally
        {
            if (msg.Length > 0) _unitOfWork.Rollback();
        }
    }

    public string ChangePassword(ChangePasswordRequest request)
    {
        var msg = _unitOfWork.Users.FindById(request.UserId.ToString(), out var user);
        if (msg.Length > 0) return msg;
        if (user is null || user.IsDeleted) return "Người dùng không tồn tại".ToMessageForUser();

        var newPassword = PasswordGenerator.Generate();

        user.ForcePasswordChange = true;
        user.Password = _passwordHasher.HashPassword(newPassword!);

        try
        {
            _unitOfWork.Begin();
            msg = _unitOfWork.Users.Upsert(user);
            if (msg.Length > 0) return msg;

            msg = _unitOfWork.Mails.Add(new ResetPasswordMailModel(user.FullName ?? user.Username, newPassword)
                .ToMailRecord(user.Email));
            if (msg.Length > 0) return msg;

            _unitOfWork.Commit();
            return string.Empty;
        }
        finally
        {
            if (msg.Length > 0) _unitOfWork.Rollback();
        }
    }

    public string Delete(Guid id)
    {
        var msg = _unitOfWork.Users.FindById(id.ToString(), out var user);
        if (msg.Length > 0) return msg;
        if (user is null || user.IsDeleted) return "Người dùng không tồn tại".ToMessageForUser();

        user.IsDeleted = true;
        user.LastUpdatedAt = DateTime.UtcNow;
        user.LastUpdatedBy = _user.Id!;

        _unitOfWork.Users.Upsert(user);

        return string.Empty;
    }

    public string IsEmailUnique(string email)
    {
        var msg = _unitOfWork.Users.IsEmailUnique(email, out var isUnique);
        if (msg.Length > 0) return msg;
        return !isUnique ? "Email này đã được sử dụng".ToMessageForUser() : "";
    }

    public string IsCitizenshipIdUnique(string citizenshipId)
    {
        var msg = _unitOfWork.Users.IsCitizenshipIdUnique(citizenshipId, out var isUnique);
        if (msg.Length > 0) return msg;
        return !isUnique ? "Căn cước công dân này đã được sử dụng".ToMessageForUser() : "";
    }

    public string IsExternalAccessNameUnique(string externalAccessName)
    {
        var msg = _unitOfWork.Users.IsAccessProfileNameUnique(externalAccessName, out var isUnique);
        if (msg.Length > 0) return msg;
        return !isUnique ? "Tên tài khoản valley đã được sử dụng".ToMessageForUser() : "";
    }
}

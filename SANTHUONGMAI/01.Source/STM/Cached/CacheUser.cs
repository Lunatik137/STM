
using BSS;
using CommonCache;
using STM.Model.CachedModel;
using MoreLinq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace STM.Cached
{
    public static class CacheUser
    {
        public static string GetAll(Guid AccountID, out List<UserCached> ltUserCached)
        {
            string msg = DataCached.GetAllUser(AccountID, out ltUserCached);
            if (msg.Length > 0) return msg;
            ltUserCached ??= new();

            msg = DataCached.GetAllRole(out List<RoleCached> lstRoleCached);
            if (msg.Length > 0) return msg;

            // Nhóm các nhóm quyền theo UserID
            var ltUseRole = ltUserCached.GroupBy(u => new { u.UserID }, u => new { u.RoleID, ListRole = u.RoleID.Split(",").ToList() },
                (a, b) => new
                {
                    a.UserID,
                    ListRole = b.DistinctBy(x => x.RoleID).ToList()
                });

            // Nhóm các phòng ban - chức vụ theo UserID
            var ltUseManager = ltUserCached.GroupBy(u => new { u.UserID }, u => new { u.DepartmentID, u.DepartmentParentID, u.PositionID, u.DepartmentName, u.PositionName, u.TitleID, u.TitleName },
                (a, b) => new
                {
                    a.UserID,
                    ListUserManager = b.DistinctBy(x => new { x.PositionID, x.DepartmentID, x.TitleID, x.DepartmentName, x.PositionName, x.TitleName }).ToList()
                });

            // Nhóm vào User
            ltUserCached = ltUserCached.DistinctBy(u => u.UserID).Join(ltUseRole, u => u.UserID, r => r.UserID,
                (u, r) =>
                {
                    //var RoleName = lstRoleCached.Where(a => u.RoleID.Split(",").ToList().Any(b => b.ToNumber(0) == a.RoleID) == true).Select(x => x.RoleName.ToString()).ToList();
                    //var Type = lstRoleCached.Where(a => u.RoleID.Split(",").ToList().Any(b => b.ToNumber(0) == a.RoleID) == true).Select(x => x.RoleName.ToString()).ToList();
                    u.RoleName = lstRoleCached.Where(a => u.RoleID.Split(",").ToList().Any(b => b.ToNumber(0) == a.RoleID) == true).Select(x => x.RoleName.ToString()).ToList();
                    u.ListRole = lstRoleCached.Where(a => u.RoleID.Split(",").ToList().Any(b => b.ToNumber(0) == a.RoleID) == true).Select(x =>
                    new UserRoleCached() { RoleID = x.RoleID.ToString(), RoleName = x.RoleName, Type = x.Type }).ToList();
                    u.ListRoleID = u.RoleID.Split(",").ToList();
                    return u;

                }).Join(ltUseManager, u => u.UserID, um => um.UserID,
                (u, um) =>
                {
                    u.ListUserManager = um.ListUserManager.Select(x => new UserManagerCached()
                    {
                        DepartmentID = x.DepartmentID,
                        DepartmentParentID = x.DepartmentParentID,
                        DepartmentName = x.DepartmentName,
                        PositionID = x.PositionID,
                        PositionName = x.PositionName,
                        TitleID = x.TitleID,
                        TitleName = x.TitleName
                    }).ToList();
                    return u;
                }).ToList();

            return msg;
        }
    }
}

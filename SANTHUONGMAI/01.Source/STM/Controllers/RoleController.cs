using BSS;
using STM.Attributes;
using STM.Services;
using STM.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace STM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AuthenPermission]
    
    public class RoleController : Authentication
    {
        private readonly IRoleService _iRoleService;

        public RoleController(IRoleService iRoleService,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _iRoleService = iRoleService;
        }

        [HttpGet("GetByRoleID")]
        public Result GetByRoleId(int roleId)
        {
            if (roleId < 0) return "ID nhóm quyền không hợp lệ".ToMessageForUser().ToResultError();

            string msg = _iRoleService.GetRoleById(roleId, userToken, out object roleResponse);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return roleResponse.ToResultOk();
        }

        [HttpPost("GetList")]
        public Result GetList([FromBody] RoleGetListVm request)
        {
            string msg = _iRoleService.GetList(request, userToken, out object lstRole);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return lstRole.ToResultOk();
        }

        [HttpDelete("DeleteRole")]
        public Result DeleteRole(int roleId)
        {
            if (roleId <= 0) return "ID nhóm quyền không hợp lệ".ToMessageForUser().ToResultError();

            string msg = _iRoleService.DeleteRole(roleId, userToken);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return Result.GetResultOk();
        }

        [HttpPost("CreateOrUpdateRole")]
        public Result CreateOrUpdateRole(CreateUpdateRole model)
        {
            if (!model.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();

            string msg = _iRoleService.CreateUpdate(model, userToken);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return Result.GetResultOk();
        }

        /// <summary>
        /// Lấy ra tab hiển thị của user
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetListTab")]
        public Result GetListTab()
        {
            string msg = _iRoleService.GetListTab(userToken.UserID, out object result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return result.ToResultOk();
        }

        /// <summary>
        /// Lấy ra danh sách nhóm quyền cho combobox
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAllForCombobox")]
        public Result GetAllForCombobox()
        {
            string msg = _iRoleService.GetAllForCombobox(userToken, out object result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return result.ToResultOk();
        }
    }
}
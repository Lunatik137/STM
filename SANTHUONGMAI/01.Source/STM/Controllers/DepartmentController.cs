using BSS;
using STM.Attributes;
using STM.Model;
using STM.Services;
using STM.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace STM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AuthenPermission]
    
    public class DepartmentController : Authentication
    {
        private readonly IDepartmentService _iDepartmentService;

        public DepartmentController(IDepartmentService iDepartmentService, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _iDepartmentService = iDepartmentService;
        }


        /// <summary>
        /// API thêm sửa Phòng Ban
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("InsertUpdate")]
        public Result InsertUpdate([FromBody] DepartmentInputVm input)
        {
            if (!input.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();
            string msg = _iDepartmentService.DoInsertUpdate(input, userToken);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return Result.GetResultOk();
        }

        /// <summary>
        /// Tìm kiếm phòng ban
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetList")]
        public Result GetList([FromQuery] string departmentName = "")
        {
            string msg = _iDepartmentService.GetList(userToken, departmentName, out object lt);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return lt.ToResultOk();
        }
        /// <summary>
        /// Tìm kiếm phòng ban của người đại diện
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetListRepresentative")]
        public Result GetListRepresentative([FromQuery] string departmentName = "")
        {
            string msg = _iDepartmentService.GetListRepresentative(userToken, departmentName, out object lt);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return lt.ToResultOk();
        }

        /// <summary>
        /// API Tìm kiếm Phòng ban theo ID
        /// </summary>
        /// <param name="objectGuid"></param>
        /// <returns></returns>
        [HttpGet("GetByDeptId")]
        public Result GetByDeptId([FromQuery] Guid objectGuid)
        {
            if (objectGuid == Guid.Empty) return "Tham số không hợp lệ".ToMessageForUser().ToResultError();
            string msg = _iDepartmentService.GetByDeptId(objectGuid, userToken, out DepartmentModel dept);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return dept.ToResultOk();
        }

        /// <summary>
        /// Xóa phòng ban
        /// </summary>
        /// <param name="DepartmentId"></param>
        /// <returns></returns>
        [HttpPatch("DeleteDept")]
        public Result DeleteDept([FromQuery] Guid DepartmentId)
        {
            if (DepartmentId == Guid.Empty) return "Yêu cầu không hợp lệ".ToMessageForUser().ToResultError();
            string msg = _iDepartmentService.DoDelete(DepartmentId, userToken);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return Result.GetResultOk();
        }
        /// <summary>
        /// Xóa phòng ban đại diện
        /// </summary>
        /// <param name="DepartmentId"></param>
        /// <returns></returns>
        [HttpPatch("DeleteRepresentativ")]
        public Result DeleteRepresentativ([FromQuery] Guid DepartmentId)
        {
            if (DepartmentId == Guid.Empty) return "Yêu cầu không hợp lệ".ToMessageForUser().ToResultError();
            string msg = _iDepartmentService.DoDeleteRepresentativ(DepartmentId, userToken);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return Result.GetResultOk();
        }

        /// <summary>
        /// Lấy ra danh sách nhân viên trong phòng ban
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("ListUserByDept")]
        public Result ListUserByDept(DepartmentInputGetListUserVm input)
        {
            if (!input.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();
            string msg = _iDepartmentService.GetUserByDept(input, userToken, out object result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return result.ToResultOk();
        }

        /// <summary>
        /// Lấy ra tất cả chức vụ
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAllPosition")]
        public Result GetAllPosition()
        {
            string msg = _iDepartmentService.GetAllPosition(userToken, out object result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return result.ToResultOk();
        }

        /// <summary>
        /// Lấy ra tất cả UserId có trong phòng ban
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAllUserIdInDept")]
        public Result GetAllUserIdInDept([FromQuery] Guid DepartmentId)
        {
            string msg = _iDepartmentService.GetAllUserIdInDept(userToken, DepartmentId, out var result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return result.ToResultOk();
        }


        /// <summary>
        /// Xóa user trong phòng ban
        /// </summary>
        /// <returns></returns>
        [HttpPatch("DeleteUserByDepartmentId")]
        public Result DeleteUserByDepartmentId([FromQuery] Guid DepartmentId)
        {
            string msg = _iDepartmentService.DeleteUserByDepartmentId(DepartmentId, userToken);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return Result.GetResultOk();
        }

        [HttpGet("GetAllForCombobox")]
        public Result GetAllForCombobox()
        {
            string msg = _iDepartmentService.GetAllForCombobox(userToken, out object result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return result.ToResultOk();
        }
        [HttpGet("GetAllForComboboxRresentative")]
        public Result GetAllForComboboxRresentative()
        {
            string msg = _iDepartmentService.GetAllForComboboxRresentative(userToken, out object result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return result.ToResultOk();
        }
    }
}
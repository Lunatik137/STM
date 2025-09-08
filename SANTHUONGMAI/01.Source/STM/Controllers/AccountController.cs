//using BSS;
//using STM.Service;
//using STM.ViewModels;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
//using System.IO;
//using System.Linq;

//namespace STM.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    [AuthenPermission]
//    public class AccountController : Authentication
//    {
//        private readonly IAccountService _iAccountService;
//        public AccountController(IAccountService iAccountService, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
//        {
//            _iAccountService = iAccountService;
//        }

//        /// <summary>
//        /// Get danh sách đơn vị
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost("GetAccount")]
//        public Result GetAccount([FromBody] AccountSearch model)
//        {
//            string msg = _iAccountService.GetAccount(model, userToken, out object result);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return result.ToResultOk();
//        }
//        /// <summary>
//        /// cập nhật đơn vị
//        /// </summary>
//        /// <param name="request"></param>
//        /// <returns></returns>
//        [HttpPost("UpdateByAccountID")]
//        public Result UpdateByAccountID([FromBody] UpdateAccountRequest request)
//        {
//            if (!request.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();

//            string msg = _iAccountService.UpdateByAccountID(userToken, request);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return request.ToResultOk();
//        }
//        /// <summary>
//        /// Thêm đơn vị
//        /// </summary>
//        /// <param name="request"></param>
//        /// <returns></returns>
//        [HttpPost("InsertAccount")]
//        public Result InsertAccount([FromBody] CreateAccountRequest request)
//        {
//            if (!request.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();

//            string msg = _iAccountService.InsertAccount(userToken, request);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return request.ToResultOk();
//        }
//        /// <summary>
//        /// Xóa nhiều đơn vị
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost("DeleteAccount")]
//        public Result DeleteAccount([FromBody] List<Guid> lstAccountID)
//        {
//            string msg = _iAccountService.DeleteAccount(userToken, lstAccountID);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return Result.GetResultOk();
//        }

//        /// <summary>
//        /// Get danh sách nhóm đơn vị
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost("GetGroupAccount")]
//        public Result GetGroupAccount([FromBody] AccountGroupSearch model)
//        {
//            string msg = _iAccountService.GetGroupAccount(model, userToken, out object result);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return result.ToResultOk();
//        }
//        /// <summary>
//        ///Thêm nhóm đơn vị
//        /// </summary>
//        /// <param name="request"></param>
//        /// <returns></returns>
//        [HttpPost("InsertGroupAccount")]
//        public Result InsertGroupAccount([FromBody] InsertGroupVM request)
//        {
//            if (!request.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();

//            string msg = _iAccountService.InsertGroupAccount(userToken, request);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return request.ToResultOk();
//        }
//        /// <summary>
//        /// Sửa nhóm đơn vị
//        /// </summary>
//        /// <param name="request"></param>
//        /// <returns></returns>
//        [HttpPost("UpdateGroupAccount")]
//        public Result UpdateGroupAccount([FromBody] UpdateGroupVM request)
//        {
//            if (!request.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();

//            string msg = _iAccountService.UpdateGroupAccount(userToken, request);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return request.ToResultOk();
//        }
//        /// <summary>
//        /// Xóa nhiều nhóm đơn vị
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost("DeleteGroupAccount")]
//        public Result DeleteGroupAccount([FromBody] List<Guid> lstGroupID)
//        {
//            string msg = _iAccountService.DeleteGroupAccount(userToken, lstGroupID);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return Result.GetResultOk();
//        }

//        /// <summary>
//        /// Get danh sách thành viên
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost("GetAllMember")]
//        public Result GetAllMember([FromBody] MemberSearch model)
//        {
//            string msg = _iAccountService.GetAllMember(model, userToken, out object result);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return result.ToResultOk();
//        }
//        /// <summary>
//        ///Thêm thành viên
//        /// </summary>
//        /// <param name="request"></param>
//        /// <returns></returns>
//        [HttpPost("InsertMember")]
//        public Result InsertMember([FromBody] MemberInsertVM request)
//        {
//            if (!request.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();

//            string msg = _iAccountService.InsertMember(userToken, request);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return request.ToResultOk();
//        }
//        /// <summary>
//        /// Sửa thành viên
//        /// </summary>
//        /// <param name="request"></param>
//        /// <returns></returns>
//        [HttpPost("UpdateMember")]
//        public Result UpdateMember([FromBody] MemberUpdateVM request)
//        {
//            if (!request.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();

//            string msg = _iAccountService.UpdateMember(userToken, request);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return request.ToResultOk();
//        }
//        /// <summary>
//        /// Xóa nhiều thành viên
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost("DeleteMember")]
//        public Result DeleteMember([FromBody] List<Guid> lstUserID)
//        {
//            string msg = _iAccountService.DeleteMember(userToken, lstUserID);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return Result.GetResultOk();
//        }
//        /// <summary>
//        /// Get danh sách
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost("GetListMemberForGroup")]
//        public Result GetListMemberForGroup([FromBody] AddMemberToGroupSearch input)
//        {
//            string msg = _iAccountService.GetListMemberForGroup(input, userToken, out object result);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return result.ToResultOk();
//        }
//        /// <summary>
//        /// Thêm thành viên vào nhóm thành viên
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost("InsertMemberToGroup")]
//        public Result InsertMemberToGroup([FromBody] GroupMemberInput lstUserID)
//        {
//            string msg = _iAccountService.InsertMemberToGroup(userToken, lstUserID);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return Result.GetResultOk();
//        }
//        /// <summary>
//        /// Xóa nhiều thành viên ra khỏi nhóm thành viên
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost("DeleteMemberGroup")]
//        public Result DeleteMemberGroup([FromBody] GroupMemberInput lstUserID)
//        {
//            string msg = _iAccountService.DeleteMemberGroup(userToken, lstUserID);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return Result.GetResultOk();
//        }
//        /// <summary>
//        /// Cập nhật nhiều vị trí
//        /// </summary>
//        /// <param name="request"></param>
//        /// <returns></returns>
//        [HttpPost("UpdateSortOrder")]
//        public Result UpdateSortOrder([FromBody] UpdateSortOrderAccount request)
//        {
//            string msg = _iAccountService.UpdateSortOrder(userToken, request);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return Result.GetResultOk();
//        }
//        /// <summary>
//        /// Xuất file danh sách đơn vị
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost("ExportUser")]
//        public IActionResult ExportUser([FromBody] Export input)
//        {
//            string msg = _iAccountService.ExportAccount(userToken, input, out MemoryStream file, out string fileName);
//            if (msg.Length > 0) return Content(msg);

//            return File(file, "application/force-download", fileName);
//        }
//        /// <summary>
//        /// Export danh sách thành viên
//        /// </summary>
//        /// <param name="input"></param>
//        /// <returns></returns>
//        [HttpPost("ExportAccountMember")]
//        public IActionResult ExportAccountMember([FromBody] ExportMember input)
//        {
//            string msg = _iAccountService.ExportAccountMember(userToken, input, out MemoryStream file, out string fileName);
//            if (msg.Length > 0) return Content(msg);

//            return File(file, "application/force-download", fileName);
//        }
//        /// <summary>
//        /// Get đơn vị cha
//        /// </summary>
//        /// <param name="input"></param>
//        /// <returns></returns>
//        [HttpPost("GetAccountFather")]
//        public Result GetAccountFather([FromBody] AccountFatherSearchVM input)
//        {
//            string msg = _iAccountService.GetAccountFather(input, userToken, out object result);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return result.ToResultOk();
//        }
//        /// <summary>
//        /// Resset mật khẩu
//        /// </summary>
//        /// <param name="ID"></param>
//        /// <returns></returns>
//        [HttpPatch("ResetPassword")]
//        public Result ResetPassword(Guid ID)
//        {
//            string msg = _iAccountService.ResetPassword(ID, userToken);
//            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

//            return Result.GetResultOk();
//        }
//    }
//}
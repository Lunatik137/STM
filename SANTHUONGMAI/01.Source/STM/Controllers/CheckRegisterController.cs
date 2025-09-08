using BSS;
using STM.Attributes;
using STM.Service;
using STM.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Common;
using Result = BSS.Result;

namespace STM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AuthenPermission]
    
    public class CheckRegisterController : Authentication
    {
        private readonly ICheckRegister _iCheckRegister;
        public CheckRegisterController(ICheckRegister iCheckRegister1, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _iCheckRegister = iCheckRegister1;
        }

        /// <summary>
        /// Get ra danh sách cá nhân đăng ký
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetUserCheckRegister")]
        public Result GetUserCheckRegister([FromBody] SearchRegister request)
        {
            string msg = _iCheckRegister.GetUserCheckRegister(request, userToken, out object result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError(msg);

            return result.ToResultOk("Xem danh sách cá nhân đăng ký", request, userToken);
        }

        /// <summary>
        /// Duyệt đăng ký
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("ApproveUserRegister")]
        public Result ApproveUserRegister([FromBody] CancelUser input)
        {
            string msg = _iCheckRegister.ApproveUserRegister(input, userToken);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError(msg);
            return "OK".ToResultOk();
        }

        /// <summary>
        /// Get ra danh sách tổ chức đăng ký
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetOrganCheckRegister")]
        public Result GetOrganCheckRegister([FromBody] SearchRegister request)
        {
            string msg = _iCheckRegister.GetOrganCheckRegister(request, userToken, out object result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError(msg);

            return result.ToResultOk("Xem danh sách cá nhân đăng ký", request, userToken);
        }

        /// <summary>
        /// Get ra chi tiết cá nhân đăng ký
        /// </summary>
        /// <param name="UserID"></param>
        /// <returns></returns>
        [HttpGet("GetUserDetailCheckRegister")]
        public Result GetUserDetailCheckRegister([FromQuery] Guid UserID)
        {
            string msg = _iCheckRegister.GetUserDetailCheckRegister(userToken, UserID, out List<CheckUserVM> lt);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError(msg);

            return lt.ToResultOk();
        }

        /// <summary>
        /// Get ra chi tiết tổ chức đăng ký
        /// </summary>
        /// <param name="AccountID"></param>
        /// <returns></returns>
        [HttpGet("GetOrganDetailCheckRegister")]
        public Result GetOrganDetailCheckRegister([FromQuery] Guid AccountID)
        {
            string msg = _iCheckRegister.GetOrganDetailCheckRegister(userToken, AccountID, out List<CheckOrganVM> lt);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError(msg);

            return lt.ToResultOk();
        }
    }
}

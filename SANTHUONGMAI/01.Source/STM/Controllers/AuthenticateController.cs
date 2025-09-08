using BSS;
using STM.Attributes;
using STM.Services;
using STM.Ultilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PdfLibCore;
using PdfLibCore.Enums;
//using Patagames.Pdf.Net;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using static Common;

namespace STM.Controllers
{
    [ApiController]
    [Route("api/Authservice")]
    
    public class AuthenticateController : ControllerBase
    {
        private readonly IAuthenticate _iAuthenticate;

        public AuthenticateController(IAuthenticate iAuthenticate, IHttpContextAccessor httpContextAccessor)
        {
            _iAuthenticate = iAuthenticate;
        }
        
        [HttpPost("Captcha")]
        public Result Captcha()
        {
            try
            {
                string msg = _iAuthenticate.Captcha(out CaptchaVM data);
                if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

                return data.ToResultOk();
            }
            catch (Exception ex)
            {
                return Log.ProcessError(ex.Message + ". Stack trace: " + ex.StackTrace).ToResultError();
            }
        }

        [HttpPost("Login")]
        public Result Login(UserLogin userLogin)
        {
            if (!userLogin.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();

            string msg = _iAuthenticate.DoLogin(userLogin, out object obj);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError(msg);

            return obj.ToResultOk();
        }

        [HttpGet("Logout")]
        public Result Logout()
        {
            string msg = _iAuthenticate.DoLogout();

            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return Result.GetResultOk();
        }
        /// <summary>
        /// Đăng ký tài khoản cá nhân
        /// </summary>
        /// <param name="userRegister"></param>
        /// <returns></returns>
        [HttpPost("Register")]
        public Result Register([FromBody] UserRegister userRegister)
        {
            if (!userRegister.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();

            string msg = _iAuthenticate.DoRegister(userRegister, userToken: null);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return "Đăng ký thành công".ToResultOk();
        }

        /// <summary>
        /// Đăng ký tài khoản doanh nghiệp , AccountType: Tổ chức là 3, Tổ chức đại diện : 1
        /// </summary>
        /// <param name="bussiness"></param>
        /// <returns></returns>
        [HttpPost("BussinessRegister")]
        public Result BussinessRegister([FromBody] BussinessRegister bussiness)
        {
            if (!bussiness.IsValid(out string messageCheck))
            {
                return messageCheck.ToResultError();
            }

            string msg = _iAuthenticate.DoRegisterBussiness(bussiness, userToken: null);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return "Đăng ký thành công".ToResultOk();
        }
        /// <summary>
        /// send email
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("ForgotPassword")]
        public Result ForgotPassword([FromBody] CheckEmail request)
        {
            if (!request.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();

            string msg = _iAuthenticate.ForgotPassword(request, out TimeOutMessage nocation);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return nocation.ToResultOk();
        }
        /// <summary>
        /// Kiểm tra mã Code
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("VerifyCode")]
        public Result VerifyCode([FromBody] ForgotPasswordRequest request)
        {
            if (!request.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();

            string msg = _iAuthenticate.VerifyCode(request, out bool message);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return message.ToString().ToResultOk();
        }
        /// <summary>
        /// Đổi mật khẩu
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("ChangePassword")]
        public Result ChangePassword([FromBody] ChangePassword input)
        {
            if (!input.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();

            string msg = _iAuthenticate.ChangePassword(input);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return Result.GetResultOk();
        }

        
    }
}

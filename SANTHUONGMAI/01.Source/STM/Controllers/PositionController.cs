using BSS;
using STM.Attributes;
using STM.Service;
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
    
    public class PositionController : Authentication
    {
        private readonly IPositionService _iPositionService;

        public PositionController(IPositionService iPositionService, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _iPositionService = iPositionService;
        }
        /// <summary>
        /// Lấy ra list chức vụ 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetList")]
        public Result GetList([FromBody] SearchRequestVM request)
        {
            string msg = _iPositionService.GetList(request, userToken, out object lstPosition);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return lstPosition.ToResultOk();
        }
        /// <summary>
        /// lấy ra chức vụ băng ID
        /// </summary>
        /// <param name="positionID"></param>
        /// <returns></returns>
        [HttpGet("GetPositionByID")]
        public Result GetPositionByID(Guid positionID)
        {
            if (positionID.IsGuidEmpty()) return "ID chức vụ không hợp lệ".ToMessageForUser().ToResultError();

            string msg = _iPositionService.GetPositionByID(positionID, userToken, out object positionResponse);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();

            return positionResponse.ToResultOk();
        }
        /// <summary>
        /// Thêm một chức vụ
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("Create")]
        public Result Create([FromBody] PositionInsertVm input)
        {
            if (!input.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();

            string msg = _iPositionService.Create(userToken, input);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return Result.GetResultOk();
        }

        /// <summary>
        /// Sửa chức vụ
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut("Update")]
        public Result Update([FromBody] PositionUpdateVm input)
        {
            if (!input.IsValid(out List<ValidationResult> messageCheck)) return messageCheck.First().ErrorMessage.ToResultError();

            string msg = _iPositionService.Update(userToken, input);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return Result.GetResultOk();
        }

        /// <summary>
        /// Xóa chức vụ
        /// </summary>
        /// <param name="PositionID"></param>
        /// <returns></returns>
        [HttpPatch("Delete")]
        public Result Delete(List<Guid> PositionID)
        {
            string msg = _iPositionService.Delete(userToken, PositionID);
            if (msg.Length > 0) return Log.ProcessAndToResultError(msg);

            return "".ToResultOk();
        }

        /// <summary>
        /// Lấy ra danh sách tất cả chức vụ
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetListPositionForCombobox")]
        public Result GetListPositionForCombobox()
        {
            string msg = _iPositionService.GetListPositionForCombobox(userToken, out object result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return result.ToResultOk();
        }

        /// <summary>
        /// Lấy ra danh sách tất cả chức danh
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetListTitleForCombobox")]
        public Result GetListTitleForCombobox()
        {
            string msg = _iPositionService.GetListTitleForCombobox(userToken, out object result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return result.ToResultOk();
        }
    }
}

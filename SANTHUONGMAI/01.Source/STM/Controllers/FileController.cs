using BSS;
using STM.Attributes;
using STM.Model;
using STM.Service;
using STM.Services;
using STM.Ultilities;
using STM.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MoreLinq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using tusdotnet.Interfaces;
using tusdotnet.Models;
using tusdotnet.Models.Configuration;
using tusdotnet.Stores;
using System.Threading;

namespace STM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AuthenPermission]
    
    public class FileController : Authentication
    {
        private readonly IFileService _iFileService;
        private readonly ITemplateService _iTemplateService;
        public FileController(IFileService iFileService, ITemplateService iTemplateService, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _iFileService = iFileService;
            _iTemplateService = iTemplateService;
        }

        /// <summary>
        ///Upload file lên seaweed đầu ra url là đường dẫn file upload trêm seaweed
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost("UploadFile")]
        public Result UploadFile(IFormFile file)
        {
            if (file == null) return "File đầu vào null".ToResultError();
            string msg = _iFileService.UploadFileSeaWeed(file, out string url);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return url.ToResultOk();
        }

        /// <summary>
        /// Báo kết quả upload file
        /// </summary>
        /// <returns></returns>
        [HttpPost("UploadChunkingFile")]
        public Result UploadChunkingFile([FromBody] UploadListFileTusSeaWeedModel input)
        {
            string msg = _iFileService.UploadListFileTusSeaWeed(userToken.UserID, input, out object result);
            if (msg.Length > 0) return Log.ProcessError(msg).ToResultError();
            return result.ToResultOk();
        }
    }
}

using BSS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Api.Infrastructure;
using STM.Application.Contracts.ProductComment;
using STM.Application.Services;

namespace STM.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductCommentController : ControllerBase
    {
        readonly private IProductService _productService;
        public ProductCommentController(IProductService productService)
        {
            _productService = productService;
        }

        /// <summary>
        /// lấy danh sách bình luận của sản phẩm cần có productId
        /// </summary>
        /// <param name="ratingstar">lọc theo số sao</param>
        /// <param name="commentType">1 là bl có hình ảnh 2 là bl có bình luận</param>

        [OptionalAuthorize]
        [HttpGet("{pId}/getAll")]

        public async Task<Result> GetAllCommentOfProductAsync(Guid pId, int p, int? ratingstar, int? commentType)
        {
            if (p <= 0) p = 1;
            int pageSize = 10;
            var result = await _productService.GetAllCommentOfProduct(pId, p, pageSize, ratingstar, commentType);
            return result.Match(
               value => value.ToResultOk(),
               errors => errors.ToResultError()
               );
        }


        /// <summary>
        /// đăng comment cho sản phẩm cần có productId
        /// </summary>

        [HttpPost("{pId}/insert")]
        [Authorize]
        public async Task<Result> CreateCommentOfProductAsync(Guid pId, CreateCommentRequest request)
        {
            var msg = await _productService.CreateCommentOfProduct(pId.ToString(), request);
            return msg.Match(
               value => value.ToResultOk(),
               errors => errors.ToResultError()
               );
        }

        /// <summary>
        /// thích bình  luận
        /// </summary>

        /// <param name="pId"></param>
        /// <param name="Type">type = 1 thích type = 2 bỏ thích</param>
        /// <returns></returns>
        [HttpPost("{pId}/likeItemRating")]
        [Authorize]
        public async Task<Result> LikeItemRatingAsync(Guid pId, int Type)
        {
            var msg = await _productService.LikeItemRatingAsync(pId.ToString(), Type);
            return msg.Match(
               value => "Thành công".ToResultOk(),
               errors => errors.ToResultError()
               );
        }


        [HttpPut("update")]
        [Authorize]
        public async Task<Result> UpdateCommentOfProductAsync(UpdateCommentRequest request)
        {
            var msg = await _productService.UpdateCommentOfProduct(request);
            return msg.Match(
               value => "Cập nhật bình luận thành công".ToResultOk(),
               errors => errors.ToResultError()
               );
        }

        [HttpDelete("delete")]
        [Authorize]
        public async Task<Result> DeleteCommentOfProductAsync(Guid commentId)
        {
            var msg = await _productService.DeleteCommentOfProduct(commentId);
            return msg.Match(
               value => "Xoá bình luận thành công".ToResultOk(),
               errors => errors.ToResultError()
               );
        }

        /// <summary>
        /// reply bình luận
        /// </summary>
        [HttpPost("reply")]
        [Authorize]
        public async Task<Result> ReplyCommentOfProductAsync(Guid rootCommentId,CreateCommentRequest request)
        {
            var msg = await _productService.ReplyCommentOfProduct(rootCommentId, request);
            return msg.Match(
               value => "Trả lời bình luận thành công".ToResultOk(),
               errors => errors.ToResultError()
               );
        }

    }
}

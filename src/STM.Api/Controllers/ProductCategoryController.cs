using BSS;
using FluentValidation;
using MailKit.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NPOI.POIFS.Properties;
using STM.Api.Extensions;
using STM.Application.Common.Constant;
using STM.Application.Contracts.ProductCategory;
using STM.Application.Services;

namespace STM.Api.Controllers
{
    [ApiController]
    [Route("api/productcategories")]
    public class ProductCategoryController : ControllerBase
    {
        private readonly IProductCategoryService _service;

        public ProductCategoryController(IProductCategoryService service)
        {
            _service = service;
        }

        [HttpGet("getList")]
        [Authorize(Policy = Policies.EndpointAccess)]
        public async Task<Result> GetListAsync(int pageNumber = 1, int pageSize = 10, string? searchText = null, int? level = null, Guid? parentId = null)
        {
            return (await _service.GetAll(new GetAllProductCategoryRequest(pageNumber, pageSize, searchText, level, parentId))).ToResult();
        }

        [HttpGet("getDetail")]
        [Authorize(Policy = Policies.EndpointAccess)]
        public async Task<Result> GetDetailAsync(Guid id)
        {
            var result = await _service.GetDetail(new GetProductCategoryDetailRequest(id));
            return result.Match(
                value =>
                {
                    var (response, buttonShow) = value;
                    return new { Data = response, ButtonShow = buttonShow }.ToResultOk();
                },
                errors => errors.ToResultError());
        }

        [HttpGet("getComboBox")]
        [AllowAnonymous]
        public async Task<Result> GetComboBoxAsync()
        {
            return (await _service.GetCombobox()).ToResult();
        }

        /// <summary>
        /// Lấy danh sách danh mục cha
        /// </summary>
        [HttpGet("getListParent")]
        [AllowAnonymous]
        public async Task<Result> GetListParentAsync(string? name)
        {
            var result = await _service.GetListParent(name);
            return result.Match(
                value => value.ToResultOk(),
                errors => errors.ToResultError());
        }
        /// <summary>
        /// tạo mới danh mục
        /// </summary>
        [HttpPost("create")]
        [Authorize(Policy = Policies.EndpointAccess)]
        public async Task<Result> CreateAsync(
            [FromBody] CreateProductCategoryRequest request,
            [FromServices] IValidator<CreateProductCategoryRequest> validator)
        {
            var validationResult = validator.Validate(request);
            if (!validationResult.IsValid)
                return validationResult.Errors.ToValidationErrorResult();
            var result = await _service.Create(request);
            return result.Match(
                _ => "Tạo danh mục thành công".ToResultOk(),
                errors => errors.ToResultError());
        }
        /// <summary>
        /// cập nhật danh mục
        /// </summary>
        [HttpPut("update")]
        [Authorize(Policy = Policies.EndpointAccess)]
        public async Task<Result> UpdateAsync(
            [FromBody] UpdateProductCategoryRequest request,
            [FromServices] IValidator<UpdateProductCategoryRequest> validator)
        {
            var validationResult = validator.Validate(request);
            if (!validationResult.IsValid)
                return validationResult.Errors.ToValidationErrorResult();
            var result = await _service.Update(request);
            return result.Match(
                _ => "Cập nhật danh mục thành công".ToResultOk(),
                errors => errors.ToResultError());
        }
        /// <summary>
        /// xóa nhiều danh mục
        /// </summary>
        [HttpDelete("delete")]
        [Authorize(Policy = Policies.EndpointAccess)]
        public async Task<Result> DeleteAsync([FromBody] List<string> idStrings)
        {
            if (idStrings == null || !idStrings.Any())
                return "Danh sách Id không được rỗng".ToResultError();

            var ids = new List<Guid>();
            foreach (var s in idStrings)
            {
                if (!Guid.TryParse(s, out var parsed))
                    return $"Id không hợp lệ: {s}".ToResultError();
                ids.Add(parsed);
            }
            var result = await _service.DeleteMany(ids);
            return result.Match(
                _ => "Xoá nhiều danh mục thành công".ToResultOk(),
                errors => errors.ToResultError());
        }

        /// <summary>
        /// Lấy danh sách danh mục sản phẩm theo cấu trúc cây
        /// </summary>
        [HttpGet("getTree")]
        [AllowAnonymous]
        public async Task<Result> GetTreeAsync(int pageNumber = 1, int pageSize = 10)
        {
            return (await _service.GetTree(new GetTreeProductCategoryRequest(pageNumber, pageSize))).ToResult();
        }

    }
}

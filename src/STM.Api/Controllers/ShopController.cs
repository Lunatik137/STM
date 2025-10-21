using BSS;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Api.Infrastructure;
using STM.Application.Common.Constant;
using STM.Application.Contracts.ProductCategory;
using STM.Application.Contracts.Shop;
using STM.Application.Services;


namespace STM.Api.Controllers
{
    [ApiController]
    [Route("api/shops")]
    public class ShopController : Controller
    {
        private readonly IShopService _service;

        public ShopController(IShopService service)
        {
            _service = service;
        }
        /// <summary>
        /// Lấy danh sách shop (admin)
        /// </summary>
        [HttpGet("getList")]
        [Authorize(Policy = Policies.EndpointAccess)]
        public async Task<Result> GetListAsync(int pageNumber = 1, int pageSize = 10, string? searchText = null)
        {
            return (await _service.GetAll(new GetAllShopRequest(pageNumber, pageSize, searchText))).ToResult();
        }

        /// <summary>
        /// Lấy chi tiết shop theo Id
        /// </summary>
        [HttpGet("getDetail")]
        public async Task<Result> GetDetailAsync(Guid id)
        {
            var result = await _service.GetDetail(new GetShopDetailRequest(id));
            return result.Match(
                value =>
                {
                    var response = value;
                    return new { Data = response }.ToResultOk();
                },
                errors => errors.ToResultError());
        }

        /// <summary>
        /// Lấy chi tiết shop theo UserId
        /// </summary>
        [HttpGet("getByUserId")]
        public async Task<Result> GetByUserId(Guid userId)
        {
            var result = await _service.GetByUserId(new GetShopByUserIdRequest(userId));
            return result.Match(
                value =>
                {
                    var response = value;
                    return new { Data = response }.ToResultOk();
                },
                errors => errors.ToResultError());
        }

        /// <summary>
        /// tạo thông tin cơ bản
        /// </summary>
        [HttpPost("createBasic")]
        [Authorize]
        public async Task<Result> CreateAsync(
           [FromBody] CreateShopRequest request,
           [FromServices] IValidator<CreateShopRequest> validator)
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return validation.Errors.ToValidationErrorResult();

            var result = await _service.CreateBasic(request);
            return result.Match(
                _ => "Tạo cửa hàng thành công".ToResultOk(),
                errors => errors.ToResultError());
        }

        /// <summary>
        /// cập nhật thông tin cơ bản(seller)
        /// </summary>
        [HttpPut("updateBasic")]
        [Authorize(Policy = Policies.EndpointAccess)]
        public async Task<Result> UpdateBasicAsync(
            [FromBody] UpdateShopBasicRequest request,
            [FromServices] IValidator<UpdateShopBasicRequest> validator)
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return validation.Errors.ToValidationErrorResult();

            var result = await _service.UpdateBasic(request);
            return result.Match(
                _ => "Cập nhật thông tin cơ bản thành công".ToResultOk(),
                errors => errors.ToResultError());
        }

        /// <summary>
        /// cập nhật thuế của shop(seller)
        /// </summary>
        [HttpPut("updateTax")]
        [Authorize(Policy = Policies.EndpointAccess)]
        public async Task<Result> UpdateTaxAsync(
            [FromBody] UpdateShopTaxRequest request,
            [FromServices] IValidator<UpdateShopTaxRequest> validator)
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return validation.Errors.ToValidationErrorResult();

            var result = await _service.UpdateTax(request);
            return result.Match(
                _ => "Cập nhật thông tin thuế thành công".ToResultOk(),
                errors => errors.ToResultError());
        }

        [HttpPut("updateIdentity")]
        [Authorize(Policy = Policies.EndpointAccess)]
        public async Task<Result> UpdateIdentityAsync(
            [FromBody] UpdateShopIdentityRequest request,
            [FromServices] IValidator<UpdateShopIdentityRequest> validator)
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return validation.Errors.ToValidationErrorResult();

            var result = await _service.UpdateIdentity(request);
            return result.Match(
                _ => "Cập nhật thông tin định danh thành công".ToResultOk(),
                errors => errors.ToResultError());
        }

        [HttpPut("updateStep")]
        [Authorize(Policy = Policies.EndpointAccess)]
        public async Task<Result> UpdateStepAsync(
            [FromBody] UpdateShopStepRequest request,
            [FromServices] IValidator<UpdateShopStepRequest> validator)
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return validation.Errors.ToValidationErrorResult();

            var result = await _service.UpdateStep(request);
            return result.Match(
                _ => "Cập nhật bước hoàn tất thành công".ToResultOk(),
                errors => errors.ToResultError());
        }

        /// <summary>
        /// Admin duyệt hoặc từ chối hồ sơ shop
        /// </summary>
        [HttpPut("updateApproval")]
        [Authorize(Policy = Policies.EndpointAccess)]
        public async Task<IActionResult> UpdateApprovalAsync(
            [FromBody] UpdateShopApprovalRequest request,
            [FromServices] IValidator<UpdateShopApprovalRequest> validator)
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

            var result = await _service.UpdateApprovalAsync(request);

            return result.Match<IActionResult>(
                _ => Ok(new { message = "Cập nhật trạng thái duyệt thành công!" }),
                errors => BadRequest(errors.Select(e => e.Description))
            );
        }
        /// <summary>
        /// xóa nhiều shop (admin)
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
            var result = await _service.Delete(ids);
            return result.Match(
                _ => "Xoá nhiều shop thành công".ToResultOk(),
                errors => errors.ToResultError());
        }

        /// <summary>
        /// Lấy chi tiết shop (có hoặc không đăng nhập)
        /// </summary>
        [OptionalAuthorize]
        [HttpGet("detail")]
        public async Task<Result> GetDetail(Guid id)
        {
            var result = await _service.GetDetailForGuest(new GetShopDetailRequest(id));
            return result.Match(
                value =>
                {
                    var (data, buttonShow) = value;
                    return new { Data = data, ButtonShow = buttonShow }.ToResultOk();
                },
                errors => errors.ToResultError()
            );
        }

        /// <summary>
        /// Theo dõi hoặc bỏ theo dõi shop
        /// type = 1 (Follow), type = 2 (Unfollow)
        /// </summary>
        [Authorize]
        [HttpPut("follow")]
        public async Task<Result> FollowShop(Guid id, int type)
        {
            var result = await _service.FollowShopAsync(id, type);
            return result.Match(
                value => type == 1
                    ? "Theo dõi shop thành công".ToResultOk()
                    : "Bỏ theo dõi shop thành công".ToResultOk(),
                errors => errors.ToResultError()
            );
        }

        [Authorize]
        [HttpGet("followed-shops")]
        public async Task<Result> GetFollowedShops()
        {
            return (await _service.GetFollowedShops()).ToResult();
        }
    }
}

using BSS;
using ErrorOr;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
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
        /// Lấy chi tiết shop theo Id
        /// </summary>
        [HttpGet("getDetail")]
        public async Task<BSS.Result> GetDetail(Guid id)
        {
            var result = await _service.GetDetail(new GetShopDetailRequest(id));
            return result.Match(
                value =>
                {
                    var response = value;
                    return new { Data = response}.ToResultOk();
                },
                errors => errors.ToResultError());
        }

    }
}

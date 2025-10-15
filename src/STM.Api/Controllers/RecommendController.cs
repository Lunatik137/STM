using BSS;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using STM.Api.Extensions;
using STM.Application.Contracts.Product;
using STM.Application.Services;

namespace STM.Api.Controllers
{
    [Route("api/recommend")]
    [ApiController]
    public class RecommendController : ControllerBase
    {
        private readonly IProductService _productService;

        public RecommendController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet("relatedCategoryItem")]
        public async Task<Result> RelatedCategoryItem([FromQuery]RelatedItemRequest request)
        {
            if(request.p <= 0) request = request with { p = 1 };
            var result = await _productService.GetRelatedItem(request, 48);
            return result.Match(
                value => new { Data = value }.ToResultOk(),
                errors => errors.ToResultError());
        }
    }
}

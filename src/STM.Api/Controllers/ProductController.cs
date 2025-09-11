using BSS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STM.Application.Common.Constant;
using STM.Application.Services;
using STM.Domain.Entities;

namespace STM.Api.Controllers;

[ApiController]
[Route("api/products")]
//[Authorize(Policy = Policies.EndpointAccess)]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpPost("create")]
    public async Task<Result> CreateAsync(
        [FromBody] Product product,
        CancellationToken cancellationToken)
    {
        await _productService.CreateAsync(product, cancellationToken);
        return Result.GetResultOk();
    }

    [HttpPut("update")]
    public async Task<Result> UpdateAsync(
        [FromBody] Product product,
        CancellationToken cancellationToken)
    {
        await _productService.UpdateAsync(product, cancellationToken);
        return Result.GetResultOk();
    }
}

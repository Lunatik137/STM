

using STM.Application.Contracts.File;
using STM.Domain.Entities;

namespace STM.Application.Contracts.Product
{
    public sealed record GetListProductRequest(int PageNumber = 1, int PageSize = 10, string? SearchText = null,
        string? categoryId = null,
        //string? location = null,
        //int? minPrice = null,
        //int? maxPrice = null,
        string? sortBy = null,
        string? order = null,
        ProductStatus? status = null,
        int? stockFilter = null,
        int? content_quantity = null,
        int? issue = null,
        int? isDeleted = null
        );

    public sealed record ProductVM(
        Guid Id,
        string Name,
        string Description,
        long? Price,
        int? Stock,
        string Sku,
        Guid? CategoryId,
        string Thumbnail,
        ProductStatus Status,
        string? Content_quality,
        string? Wrong_info,
        string? Image_issue,
        string? Missing_info,
        string? Other_issue,
        int SalesCount,
        int Stock_remain,
        string? Violation_note,
        string? Violation_type,
        DateTime? Violation_time,
        DateTime LastUpdateAt,
        string? Recomment,
        Dictionary<string, bool> ButtonShow
        );
    public sealed record ProductUserVM(
        Guid Id,
        string Name,
        string Description,
        long? Price,
        int? Stock,
        string Sku,
        Guid? CategoryId,
        string Thumbnail,
        ProductStatus Status,
        Dictionary<string, bool> ButtonShow
        );
    public sealed record ProductDetailVM(
        Guid Id,
        string Name,
        string Description,
        long? Price,
        int? Stock,
        string Sku,
        Guid? CategoryId,
        string CategoryName,
        string Thumbnail,
        int salesCount,
        double Rating,
        int Number_comment,
        ProductStatus Status,
        IEnumerable<string> Images,
        IEnumerable<ProductAttributeResponse> Attributes,
        Dictionary<string, bool> ButtonShow
        );

    public sealed record ProductGuestVM(
            Guid Id,
        string Name,
        string Description,
        long? Price,
        int? Stock,
        string Sku,
        Guid? CategoryId,
        string Thumbnail,
        ProductStatus Status
        );
}

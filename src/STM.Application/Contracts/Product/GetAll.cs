using STM.Application.Common.Contracts;
using STM.Application.Contracts.File;
using STM.Domain.Entities;

namespace STM.Application.Contracts.Product;

public sealed record GetAllProductRequest() : PagingRequestVm;

public sealed record ProductVm(
    Guid Id,
    string Name,
    string Description,
    long Price,
    int Stock,
    string Sku,
    string Thumbnail,
    ProductStatus Status,
    List<FileMetadataVm> Images);

public sealed record RelatedItemRequest(
    Guid ProductId,
    int p
    );

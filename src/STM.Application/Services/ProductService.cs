
using ErrorOr;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Product;
using STM.Domain.Entities;

namespace STM.Application.Services;

public interface IProductService
{
    Task<List<Product>> GetProductsAsync(int pageSize, int currentPage, string textSearch);
    Task CreateAsync(Product product, CancellationToken cancellationToken = default);
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);
    Task<ErrorOr<(Success, CreateProductResponse)>> CreateProductAsync(CreateProductRequest request);
    Task<ErrorOr<string>> Update(UpdateProductRequest request);
    Task<ErrorOr<string>> DeleteProductAsync(Guid productId);
}

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IUser _user;
    private readonly IFileManager _fileManager;
    private readonly IUnitOfWork _unitOfWork;


    public ProductService(
        IProductRepository productRepository,
        IUser user,
        IFileManager fileManager,
        IUnitOfWork unitOfWorkAsync
        
        )
    {
        _productRepository = productRepository;
        _user = user;
        _fileManager = fileManager;
        _unitOfWork = unitOfWorkAsync;
    }

    public Task CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        return _productRepository.UpsertAsync([product], cancellationToken);
    }

    public async Task<ErrorOr<(Success,CreateProductResponse)>> CreateProductAsync(CreateProductRequest product)
    {
        var newProduct = new Product
        {
            Id = product.Id ?? Guid.NewGuid(),
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Sku = product.Sku,
            Thumbnail = product.Thumbnail,
            Status = product.Status,
            Category_Id = product.CategoryId,
            IsDeleted = false,
            IsVisible = true,

            Created_By = _user.Id!,
            Last_Updated_By = _user.Id!


        };
        var productImages = product.Images.Select(url => new FileMetadata
        {
            LinkedEntityId = newProduct.Id,
            Url = url
        }).ToArray();

        var productAttributes = product.Attributes.ConvertAll(x => new ProductAttribute { Attribute_Id = x.AttributeId, Val = x.Value, Product_Id = newProduct.Id });
        ErrorOr<string> msg = "";

        try
        {
            _unitOfWork.Begin();

             msg = await _unitOfWork.Products.Upsert(newProduct);
            if (msg.IsError) return msg.Errors;

             msg = await _unitOfWork.Files.AddRangeAsync(productImages);
            if (msg.IsError) return msg.Errors;

            msg = await _unitOfWork.ProductAttributes.AddRangeAsync(productAttributes);
            if (msg.IsError) return msg.Errors;

            if (msg.IsError) return msg.Errors;

            _unitOfWork.Commit();

            CreateProductResponse response = new CreateProductResponse(newProduct.Id);
            return (Result.Success, response);
        }
        finally
        {
            if  (msg.IsError) _unitOfWork.Rollback();
        }
    }

    public async Task<ErrorOr<string>> DeleteProductAsync(Guid productId)
    {
        var result = await _unitOfWork.Products.FindById(productId.ToString());
        if (result.IsError) return result.Errors;
        Product product = result.Value!;
        if (product is null || product.IsDeleted) return Error.NotFound(description: "Không tìm thấy sản phầm").ToErrorOr<string>();
        product.IsDeleted = true;
        product.Last_Updated_By = _user.Id!;
        return await _unitOfWork.Products.Upsert(product);
    }

    public Task<List<Product>> GetProductsAsync(int pageSize, int currentPage, string textSearch)
    {
        throw new NotImplementedException();
    }

    public async Task<ErrorOr<string>> Update(UpdateProductRequest request)
    {
        var result = await _unitOfWork.Products.FindById(request.Id.ToString());
        if (result.IsError) return result.Errors;
        Product product = result.Value!;
        if (product is null || product.IsDeleted) return Error.NotFound(description: "Không tìm thấy sản phầm").ToErrorOr<string>();

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.Sku = request.Sku;
        product.Thumbnail = request.Thumbnail;
        product.Status = request.Status;
        product.Category_Id = request.CategoryId;
        product.Last_Updated_By = _user.Id!;

        var existingImages = request.Images.Select(url => new FileMetadata
        {
            LinkedEntityId = product.Id,
            Url = url
        }).ToArray();

        var existingAttributes = request.Attributes.ConvertAll(x => new ProductAttribute { Attribute_Id = x.AttributeId, Val = x.Value, Product_Id = product.Id });
        ErrorOr<string> msg = "";
        try
        {
            _unitOfWork.Begin();
            msg = await _unitOfWork.Products.Upsert(product);
            if (msg.IsError) return msg.Errors;

            msg = await _unitOfWork.Files.DeleteByLinkedEntityIdAsync(product.Id);
            if (msg.IsError) return msg.Errors;

            msg = await _unitOfWork.Files.AddRangeAsync(existingImages);
            if (msg.IsError) return msg.Errors;

            msg = await _unitOfWork.ProductAttributes.DeleteByProductId(product.Id);
            if (msg.IsError) return msg.Errors;

            msg = await _unitOfWork.ProductAttributes.AddRangeAsync(existingAttributes);
            if (msg.IsError) return msg.Errors;

            _unitOfWork.Commit();
            return string.Empty;
        }
        finally
        {
            if (msg.IsError) _unitOfWork.Rollback();
        }


    }

    public Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        return _productRepository.UpsertAsync([product], cancellationToken);
    }

   
}

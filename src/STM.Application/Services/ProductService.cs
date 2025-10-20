
using Azure;
using Azure.Core;
using BSS;
using BSSA.Common.Data;
using ErrorOr;
using Microsoft.VisualBasic;
using MySqlConnector;
using STM.Application.Common.Contracts;
using STM.Application.Common.Extensions;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Position;
using STM.Application.Contracts.Product;
using STM.Application.Contracts.ProductComment;
using STM.Application.Contracts.Shop;
using STM.Domain.Constant;
using STM.Domain.Entities;
using System.Linq;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace STM.Application.Services;

public interface IProductService
{
    Task<List<Product>> GetProductsAsync(int pageSize, int currentPage, string textSearch);
    Task CreateAsync(Product product, CancellationToken cancellationToken = default);
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);
    Task<ErrorOr<(Success, CreateProductResponse)>> CreateProductAsync(CreateProductRequest request);
    Task<ErrorOr<string>> Update(UpdateProductRequest request);
    Task<ErrorOr<string>> DeleteProductAsync(Guid productId);

    Task<ErrorOr<PaginatedListWithPermissions<ProductVM>>> GetAll(GetListProductRequest getListProductRequest);
    Task<ErrorOr<PaginatedListWithPermissions<ProductUserVM>>> GetAllForGuest(GetListProductRequest getListProductRequest);
    Task<ErrorOr<(ProductDetailVM, Dictionary<string, bool>)>> GetDetails(Guid id);
    Task<ErrorOr<(ProductDetailVM, Dictionary<string, bool>)>> GetDetailsForGuest(Guid id);
    Task<ErrorOr<(Success, CreateProductResponse)>> SaveDraftAsync(CreateProductRequest request);
    Task<ErrorOr<string>> ChangeStatus(Guid productId, int v, string? text);
    Task<ErrorOr<ProductCommentVM>> GetAllCommentOfProduct(Guid id, int p, int pageSize, int? ratingstar, int? commentType);
    Task<ErrorOr<CreateCommentResponse>> CreateCommentOfProduct(string pId, CreateCommentRequest request);
    Task<ErrorOr<string>> LikeItemRatingAsync(string v, int Type);
    Task<ErrorOr<string>> FavoriteProductAsync(string v, int type);
    Task<ErrorOr<List<ProductGuestVM>>> GetRelatedItem(RelatedItemRequest request, int pageSize);
    Task<ErrorOr<List<ProductGuestVM>>> GetHotsItem(RelatedItemRequest request, int v);

    Task<ErrorOr<List<ProductGuestVM>>> GetRelatedShopItem(RelatedItemRequest request, int pageSize);
    Task<ErrorOr<string>> UpdateCommentOfProduct(CreateCommentRequest request);
    Task<ErrorOr<string>> DeleteCommentOfProduct(Guid commentId);
}

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IUser _user;
    private readonly IFileManager _fileManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRoleService _roleService;
    private readonly IProductCategoryRepository _productCategoryRepository;
    private readonly IShopService _shopService;
    private readonly IUserService _userService;
    private readonly IShopRepository _shopRepository;
    private readonly IProductCommentRepository _productCommentRepository;

    public ProductService(
        IProductRepository productRepository,
        IUser user,
        IFileManager fileManager,
        IUnitOfWork unitOfWorkAsync
,
        IRoleService roleService,
        IProductCategoryRepository categoryRepository,
        IShopService shopService,
        IUserService userService,
        IShopRepository shopRepository,
        IProductCommentRepository productCommentRepository
        )
    {
        _productRepository = productRepository;
        _user = user;
        _fileManager = fileManager;
        _unitOfWork = unitOfWorkAsync;
        _roleService = roleService;
        _productCategoryRepository = categoryRepository;
        _shopService = shopService;
        _userService = userService;
        _shopRepository = shopRepository;
        _productCommentRepository = productCommentRepository;
    }

    public Task CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        return _productRepository.UpsertAsync([product], cancellationToken);
    }

    public async Task<ErrorOr<(Success, CreateProductResponse)>> CreateProductAsync(CreateProductRequest product)
    {
        var newProduct = new Product
        {
            Id = product.Id ?? Guid.NewGuid(),
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Sku = product.Sku!,
            Thumbnail = product.Thumbnail,
            Status = ProductStatus.Pending,
            Category_Id = product.CategoryId,
            IsDeleted = false,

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
            await _unitOfWork.Begin();

            msg = await _unitOfWork.Products.Upsert(newProduct);
            if (msg.IsError) return msg.Errors;

            msg = await _unitOfWork.Files.AddRangeAsync(productImages);
            if (msg.IsError) return msg.Errors;

            msg = await _unitOfWork.ProductAttributes.AddRangeAsync(productAttributes);
            if (msg.IsError) return msg.Errors;

            if (msg.IsError) return msg.Errors;

            await _unitOfWork.Commit();

            CreateProductResponse response = new CreateProductResponse(newProduct.Id);
            return (ErrorOr.Result.Success, response);
        }
        finally
        {
            if (msg.IsError) await _unitOfWork.Rollback();
        }
    }

    public async Task<ErrorOr<string>> DeleteProductAsync(Guid productId)
    {
        var result = await _unitOfWork.Products.FindById(productId.ToString(), null);
        if (result.IsError) return result.Errors;
        Product product = result.Value!;
        if (product is null || product.IsDeleted) return ErrorOr.Error.NotFound(description: "Không tìm thấy sản phầm".ToUserError());
        product.IsDeleted = true;
        product.Last_Updated_By = _user.Id!;
        return await _unitOfWork.Products.Upsert(product);
    }



    public async Task<ErrorOr<PaginatedListWithPermissions<ProductVM>>> GetAll(GetListProductRequest request)
    {
        var productsResult = await _productRepository.GetAll(request.PageNumber, request.PageSize, request.SearchText,
            request.categoryId, // request.location , request.minPrice, request.maxPrice,
            request.sortBy, request.order, (int)request.status!, request.stockFilter, request.content_quantity, request.issue, request.isDeleted);
        if (productsResult.IsError) return productsResult.Errors;

        var countResult = await _productRepository.CountAll(request.SearchText, (int)request.status!, request.categoryId, request.stockFilter, request.content_quantity, request.issue, request.isDeleted);
        if (countResult.IsError) return countResult.Errors;



        var buttonShow = new Dictionary<string, bool>
        {
            {
                ButtonShow.IsVisitTab,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsVisitTab, out var isVisitTab)
                    .Length <= 0 && isVisitTab
            },
            {
                ButtonShow.IsCreate,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsCreate, out var isCreate)
                    .Length <= 0 && isCreate
            },
            {
                ButtonShow.IsUpdate,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsUpdate, out var isUpdate)
                    .Length <= 0 && isUpdate
            },
            {
                ButtonShow.IsDelete,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsDelete, out var isDelete)
                    .Length <= 0 && isDelete
            },
            {
                ButtonShow.IsDetail,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsDetail, out var isDetail)
                    .Length <= 0 && isDetail
            }
        };
        var response = new PaginatedListWithPermissions<ProductVM>(
            countResult.Value,
            productsResult.Value.Select(p => new ProductVM(p.Id, p.Name, p.Description, p.Price, p.Stock, p.Sku, p.Category_Id, p.Thumbnail, p.Status, p.Content_quality, p.Wrong_info, p.Image_issue, p.Missing_info, p.Other_issue, p.SalesCount, p.Stock_remain, p.Violation_note, p.Violation_type, p.Violation_time, p.LastUpdatedAt, p.Recomment, buttonShow)).ToList()
            , buttonShow
            );
        return response;
    }

    public async Task<ErrorOr<PaginatedListWithPermissions<ProductUserVM>>> GetAllForGuest(GetListProductRequest request)
    {
        var productsResult = await _productRepository.GetAll(request.PageNumber, request.PageSize, request.SearchText,
            request.categoryId, // request.location , request.minPrice, request.maxPrice,
            request.sortBy, request.order, (int)request.status!, request.stockFilter, request.content_quantity, request.issue, request.isDeleted);
        if (productsResult.IsError) return productsResult.Errors;

        var countResult = await _productRepository.CountAll(request.SearchText, (int)request.status!, request.categoryId, request.stockFilter, request.content_quantity, request.issue, request.isDeleted);
        if (countResult.IsError) return countResult.Errors;



        var buttonShow = new Dictionary<string, bool>
        {
            {
                ButtonShow.IsVisitTab,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsVisitTab, out var isVisitTab)
                    .Length <= 0 && isVisitTab
            },
            {
                ButtonShow.IsCreate,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsCreate, out var isCreate)
                    .Length <= 0 && isCreate
            },
            {
                ButtonShow.IsUpdate,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsUpdate, out var isUpdate)
                    .Length <= 0 && isUpdate
            },
            {
                ButtonShow.IsDelete,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsDelete, out var isDelete)
                    .Length <= 0 && isDelete
            },
            {
                ButtonShow.IsDetail,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsDetail, out var isDetail)
                    .Length <= 0 && isDetail
            }
        };
        var response = new PaginatedListWithPermissions<ProductUserVM>(
            countResult.Value,
            productsResult.Value.Select(p => new ProductUserVM(p.Id, p.Name, p.Description, p.Price, p.Stock, p.Sku, p.Category_Id, p.Thumbnail,p.SalesCount, p.Status, buttonShow)).ToList()
            , buttonShow
            );
        return response;
    }


    public Task<List<Product>> GetProductsAsync(int pageSize, int currentPage, string textSearch)
    {
        throw new NotImplementedException();
    }

    public async Task<ErrorOr<(Success, CreateProductResponse)>> SaveDraftAsync(CreateProductRequest product)
    {
        var newProduct = new Product
        {
            Id = product.Id ?? Guid.NewGuid(),
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Sku = product.Sku!,
            Thumbnail = product.Thumbnail,
            Status = ProductStatus.Draft,
            Category_Id = product.CategoryId,
            IsDeleted = false,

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
            await _unitOfWork.Begin();

            msg = await _unitOfWork.Products.Upsert(newProduct);
            if (msg.IsError) return msg.Errors;

            msg = await _unitOfWork.Files.AddRangeAsync(productImages);
            if (msg.IsError) return msg.Errors;

            msg = await _unitOfWork.ProductAttributes.AddRangeAsync(productAttributes);
            if (msg.IsError) return msg.Errors;

            if (msg.IsError) return msg.Errors;

            await _unitOfWork.Commit();

            CreateProductResponse response = new CreateProductResponse(newProduct.Id);
            return (ErrorOr.Result.Success, response);
        }
        finally
        {
            if (msg.IsError) await _unitOfWork.Rollback();
        }
    }

    public async Task<ErrorOr<string>> Update(UpdateProductRequest request)
    {
        var result = await _unitOfWork.Products.FindById(request.Id.ToString(), null);
        if (result.IsError) return result.Errors;
        Product product = result.Value!;
        if (product is null || product.IsDeleted) return ErrorOr.Error.NotFound(description: "Không tìm thấy sản phầm".ToUserError());

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.Sku = request.Sku;
        product.Thumbnail = request.Thumbnail;
        product.Status = request.Status;
        product.Category_Id = request.CategoryId;
        product.Last_Updated_By = _user.Id!;
        product.LastUpdatedAt = DateTime.UtcNow;

        var existingImages = request.Images.Select(url => new FileMetadata
        {
            LinkedEntityId = product.Id,
            Url = url
        }).ToArray();

        var existingAttributes = request.Attributes.ConvertAll(x => new ProductAttribute { Attribute_Id = x.AttributeId, Val = x.Value, Product_Id = product.Id });
        ErrorOr<string> msg = "";
        try
        {
            await _unitOfWork.Begin();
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

            await _unitOfWork.Commit();
            return string.Empty;
        }
        finally
        {
            if (msg.IsError) await _unitOfWork.Rollback();
        }


    }

    public Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        return _productRepository.UpsertAsync([product], cancellationToken);
    }

    async Task<ErrorOr<(ProductDetailVM, Dictionary<string, bool>)>> IProductService.GetDetails(Guid id)
    {
        var result = await _productRepository.FindById(id.ToString(), null);
        if (result.IsError) return result.Errors;

        Product product = result.Value!;
        if (product is null || product.IsDeleted) return ErrorOr.Error.NotFound(description: "Không tìm thấy sản phẩm".ToUserError());


        var buttonShow = new Dictionary<string, bool>
        {
            {
                ButtonShow.IsDetail,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsDetail, out var isDetail)
                    .Length <= 0 && isDetail
            },
            {
                ButtonShow.IsUpdate,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsUpdate, out var isUpdate)
                    .Length <= 0 && isUpdate
            },
            {
                ButtonShow.IsDelete,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsDelete, out var isDelete)
                    .Length <= 0 && isDelete
            }
        };
        string msg = _fileManager.FindFiles([product.Id.ToString()], out var images);
        if (!string.IsNullOrEmpty(msg)) return ErrorOr.Error.Failure(description: msg).ToErrorOr<(ProductDetailVM, Dictionary<string, bool>)>();
        var attributes = await _unitOfWork.ProductAttributes.GetByProductId(result.Value.Id);
        GetShopDetailRequest request = new GetShopDetailRequest((Guid)product.Shop_Id!);
        var shop = await _shopService.GetDetail(request);

        var result2 = await _productCategoryRepository.GetById((Guid)product.Category_Id!);
        if (result2.IsError) return result2.Errors;

        var commentsResult = await _productRepository.GetAllCommentOfProduct(product.Id.ToString(), 0, 0, null, null, null);
        int totalRating = 0;
        for (int i = 0; i < commentsResult.Value.Count; i++)
        {
            totalRating += commentsResult.Value[i].Rating;
            product.Number_comment += 1;
        }
        if (commentsResult.Value.Count != 0)
        {
            product.Rating = Math.Round((double)totalRating / commentsResult.Value.Count, 1);
        }
        else
        {
            product.Rating = 0;
        }
        var response = new ProductDetailVM(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.Sku,
            product.Category_Id,
            result2.Value!.Name,
            product.Thumbnail,
            product.SalesCount,
            product.Rating,
            product.Number_comment,
            product.IsFavorite,
            product.NumberLike,
            product.Status,
            shop.Value,
            images.Select(p => p.Url),
           attributes.Value.Select(p => new ProductAttributeResponse
           {
               AttributeId = p.Attribute_Id,
               Value = p.Val
           }),
            buttonShow
            );
        return (response, buttonShow);
    }

    async Task<ErrorOr<(ProductDetailVM, Dictionary<string, bool>)>> IProductService.GetDetailsForGuest(Guid id)
    {
        ErrorOr<Product> result = new Product();
        if (_user.Id == null)
        {
            result = await _productRepository.FindById(id.ToString(), null);
        }
        if (_user.Id != null)
        {
            result = await _productRepository.FindById(id.ToString(), Guid.Parse(_user.Id));
        }

        if (result.IsError) return result.Errors;

        Product product = result.Value!;
        if (product is null || product.IsDeleted) return ErrorOr.Error.NotFound(description: "Không tìm thấy sản phẩm".ToUserError());


        var buttonShow = new Dictionary<string, bool>
        {
            {
                ButtonShow.IsDetail,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsDetail, out var isDetail)
                    .Length <= 0 && isDetail
            },
            {
                ButtonShow.IsUpdate,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsUpdate, out var isUpdate)
                    .Length <= 0 && isUpdate
            },
            {
                ButtonShow.IsDelete,
                _roleService.HasFunction(_user.Id!, Category.Product, ButtonShow.IsDelete, out var isDelete)
                    .Length <= 0 && isDelete
            }
        };
        string msg = _fileManager.FindFiles([product.Id.ToString()], out var images);
        if (!string.IsNullOrEmpty(msg)) return ErrorOr.Error.Failure(description: msg).ToErrorOr<(ProductDetailVM, Dictionary<string, bool>)>();
        var attributes = await _unitOfWork.ProductAttributes.GetByProductId(result.Value.Id);
        GetShopDetailRequest request = new GetShopDetailRequest((Guid)product.Shop_Id!);
        var shop = await _shopService.GetDetail(request);

        var commentsResult = await _productRepository.GetAllCommentOfProduct(product.Id.ToString(), 0, 0, null, null, null);
        int totalRating = 0;
        for (int i = 0; i < commentsResult.Value.Count; i++)
        {
            totalRating += commentsResult.Value[i].Rating;
            product.Number_comment += 1;
        }
        if (commentsResult.Value.Count != 0)
        {
            product.Rating = Math.Round((double)totalRating / commentsResult.Value.Count, 1);
        }
        else
        {
            product.Rating = 0;
        }

        var result2 = await _productCategoryRepository.GetById((Guid)product.Category_Id!);
        if (result2.IsError) return result2.Errors;
        var response = new ProductDetailVM(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.Sku,
            product.Category_Id,
            result2.Value!.Name,
            product.Thumbnail,
            product.SalesCount,
            product.Rating,
            product.Number_comment,
            product.IsFavorite,
            product.NumberLike,
            product.Status,
            shop.Value,
            images.Select(p => p.Url),
           attributes.Value.Select(p => new ProductAttributeResponse
           {
               AttributeId = p.Attribute_Id,
               Name = p.Name,
               Value = p.Val
           }),
            buttonShow
            );
        return (response, buttonShow);
    }

    public async Task<ErrorOr<string>> ChangeStatus(Guid productId, int v, string? text)
    {
        var result = await _unitOfWork.Products.FindById(productId.ToString(), null);
        if (result.IsError) return result.Errors;
        Product product = result.Value!;
        if (product is null || product.IsDeleted) return ErrorOr.Error.NotFound(description: "Không tìm thấy sản phầm".ToUserError());
        product.Violation_note = text;
        product.Status = (ProductStatus)v;
        product.Last_Updated_By = _user.Id!;
        product.LastUpdatedAt = DateTime.UtcNow;
        ErrorOr<string> msg = "";
        try
        {
            await _unitOfWork.Begin();
            msg = await _productRepository.Upsert(product);
            if (msg.IsError) return msg.Errors;

            await _unitOfWork.Commit();
            return string.Empty;
        }
        finally
        {
            if (msg.IsError) await _unitOfWork.Rollback();
        }


    }

    // thêm kiểm tra chủ shop có quyền được sửa xóa bình luận
    // và chủ nhân của bình luận có quyền sửa xóa bình luận của mình
    // sửa theo sitemap admin có quyền sửa xóa thôi và người đăng nữa


    public async Task<ErrorOr<ProductCommentVM>> GetAllCommentOfProduct(Guid productId, int p, int pageSize, int? ratingstar, int? commentType)
    {
        DateTime date = DateTime.UtcNow;
        var result = await _productRepository.FindById(productId.ToString(), null   );
        if (result.IsError) return result.Errors;
        Product product = result.Value!;
        if (product is null || product.IsDeleted) return ErrorOr.Error.NotFound(description:"Không tìm thấy sản phầm".ToUserError());

        ErrorOr<List<ProductComment>> commentsResult = new List<ProductComment>();
        ErrorOr<List<UserRole>> rolesResult = new List<UserRole>();
        if (_user.Id == null)
        {
            commentsResult = await _productRepository.GetAllCommentOfProduct(productId.ToString(), p, pageSize, ratingstar, commentType, null);
        }
        else if (_user.Id != null)
        {
            commentsResult = await _productRepository.GetAllCommentOfProduct(productId.ToString(), p, pageSize, ratingstar, commentType, Guid.Parse(_user.Id));
            rolesResult = await _roleService.GetRolesByUserId(_user.Id!);

        }
        var countRatingStar = await _productRepository.GetAllCommentOfProduct(productId.ToString(), 0, 0, null, null, null);
        if (commentsResult.IsError) return commentsResult.Errors;
        if (rolesResult.IsError) return rolesResult.Errors;
        List<ProductCommentDetailVm> response = new List<ProductCommentDetailVm>();
        List<ProductCommentDetailVm> count = new List<ProductCommentDetailVm>();
        bool isAdmin = rolesResult.Value.Any(r => r.RoleId.ToString() == IUserService.ADMINISTRATOR);
        bool isOwnerShop = false;
        if (!string.IsNullOrEmpty(_user.Id))
        {
            var shop = await _shopRepository.GetByUserId(Guid.Parse(_user.Id!));
            if (shop.IsError) return shop.Errors;

            if (shop.Value == null)  isOwnerShop = false;
            
            else if (product.Shop_Id == shop.Value!.Id)
            {
                isOwnerShop = true;
            }
        }
    
        for (int i = 0; i < commentsResult.Value.Count; i++)
        {
            var comment = commentsResult.Value[i];
            string msg = _fileManager.FindFiles([comment.Id.ToString()], out var images);
            if (!string.IsNullOrEmpty(msg)) return ErrorOr.Error.Failure(description: msg).ToErrorOr<ProductCommentVM>();

            string msg2 = _userService.GetDetail(comment.User_Id, out var user);
            if (!string.IsNullOrEmpty(msg2)) return ErrorOr.Error.Failure(description: msg2).ToErrorOr<ProductCommentVM>();

            var buttonShow = new Dictionary<string, bool>();
            if (isAdmin || isOwnerShop || comment.User_Id.ToString() == _user.Id)
            {
                buttonShow[ButtonShow.IsUpdate] = true;
                buttonShow[ButtonShow.IsDelete] = true;
            }
            else
            {
                buttonShow[ButtonShow.IsUpdate] = false;
                buttonShow[ButtonShow.IsDelete] = false;
            }

            response.Add(new ProductCommentDetailVm(
                        comment.Id,
                        comment.Product_Id,
                        comment.Content,
                        comment.Rating,
                        ConvertDateTimeToTimeExstence(date, comment.CreatedAt),
                        comment.LastUpdatedAt,
                        new UserCommentVM(user.Id, user.FullName!, user.Avatar),
                        images.Select(p => p.Url).ToList(),
                        comment.NumberLike,
                        comment.IsLike,
                        buttonShow
                        ));

        }
        for (int i = 0; i < countRatingStar.Value.Count; i++)
        {
            var comment = countRatingStar.Value[i];
            string msg = _fileManager.FindFiles([comment.Id.ToString()], out var images);
            if (!string.IsNullOrEmpty(msg)) return ErrorOr.Error.Failure(description: msg).ToErrorOr<ProductCommentVM>();

            
            string msg2 = _userService.GetDetail(comment.User_Id, out var user);
            if (!string.IsNullOrEmpty(msg2)) return ErrorOr.Error.Failure(description: msg2).ToErrorOr<ProductCommentVM>();

            var buttonShow = new Dictionary<string, bool>();
            if (isAdmin || isOwnerShop || comment.User_Id.ToString() == _user.Id)
            {
                buttonShow[ButtonShow.IsUpdate] = true;
                buttonShow[ButtonShow.IsDelete] = true;
            }
            else
            {
                buttonShow[ButtonShow.IsUpdate] = false;
                buttonShow[ButtonShow.IsDelete] = false;
            }
            count.Add(new ProductCommentDetailVm(
                        comment.Id,
                        comment.Product_Id,
                        comment.Content,
                        comment.Rating,
                        ConvertDateTimeToTimeExstence(date, comment.CreatedAt),
                        comment.LastUpdatedAt,
                        new UserCommentVM(user.Id, user.FullName!, user.Avatar),
                        images.Select(p => p.Url).ToList(),
                        comment.NumberLike,
                        comment.IsLike,
                        buttonShow
                        ));
        }

        if (commentType == 1) count = count.Where(x => x.Images != null && x.Images.Any()).ToList();
        else if (commentType == 2) count = count.Where(x => !string.IsNullOrEmpty(x.Content)).ToList();
        var numberOf5Star = countRatingStar.Value.Count(c => c.Rating == 5);
        var numberOf4Star = countRatingStar.Value.Count(c => c.Rating == 4);
        var numberOf3Star = countRatingStar.Value.Count(c => c.Rating == 3);
        var numberOf2Star = countRatingStar.Value.Count(c => c.Rating == 2);
        var numberOf1Star = countRatingStar.Value.Count(c => c.Rating == 1);
        var numberHasImages = count.Count(x => x.Images != null && x.Images.Any());
        var numberHasContent = countRatingStar.Value.Count(c => !string.IsNullOrWhiteSpace(c.Content));
        return new ProductCommentVM(numberOf5Star, numberOf4Star, numberOf3Star, numberOf2Star, numberOf1Star, numberHasImages, numberHasContent, response);


    }
    public string ConvertDateTimeToTimeExstence(DateTime date, DateTime CreateDate)
    {
        if (!(CreateDate == DateTime.MinValue))
        {
            TimeSpan check = date - CreateDate;
            string TimeExistence = null;

            if (check.TotalDays.ToNumber(0) > 365) TimeExistence = $"{check.TotalDays.ToNumber(0) / 365} năm trước";
            else if (check.TotalDays.ToNumber(0) >= 30 && check.TotalDays.ToNumber(0) < 365) TimeExistence = $"{check.TotalDays.ToNumber(0) / 30} tháng trước";
            else if (check.TotalDays.ToNumber(0) >= 1 && check.TotalDays.ToNumber(0) < 30) TimeExistence = $"{check.TotalDays.ToNumber(0)} ngày trước";
            else if (check.TotalHours.ToNumber(0) >= 1 && check.TotalHours.ToNumber(0) < 24) TimeExistence = $"{check.TotalHours.ToNumber(0)} giờ trước";
            else if (check.TotalMinutes.ToNumber(0) >= 1 && check.TotalMinutes.ToNumber(0) < 60) TimeExistence = $"{check.TotalMinutes.ToNumber(0)} phút trước";
            else TimeExistence = $"vừa xong";
            return TimeExistence;
        }
        return "";
    }

    public async Task<ErrorOr<CreateCommentResponse>> CreateCommentOfProduct(string pId, CreateCommentRequest request)
    {
        DateTime date = DateTime.UtcNow;
        var result = await _productRepository.FindById(pId, null);
        if (result.IsError) return result.Errors;
        Product product = result.Value!;
        if (product is null || product.IsDeleted) return ErrorOr.Error.NotFound(description: "Không tìm thấy sản phầm".ToUserError());

        var newComment = new ProductComment
        {
            Id = Guid.NewGuid(),
            Product_Id = product.Id,
            User_Id = Guid.Parse(_user.Id!),
            Content = request.Content,
            Rating = request.Rating,
            CreatedAt = date,
            LastUpdatedAt = date
        };

        var commentImages = request.Images.Select(url => new FileMetadata
        {
            LinkedEntityId = newComment.Id,
            Url = url
        }).ToArray();

        try
        {
            await _unitOfWork.Begin();
            ErrorOr<string> msg = await _unitOfWork.ProductComments.Upsert(newComment);
            if (msg.IsError) return msg.Errors;

            msg = await _unitOfWork.Files.AddRangeAsync(commentImages);
            if (msg.IsError) return msg.Errors;

            if (msg.IsError) return msg.Errors;

            await _unitOfWork.Commit();
        }
        finally
        {
            if (result.IsError) await _unitOfWork.Rollback();
        }

        return new CreateCommentResponse(newComment.Id);
    }

    public async Task<ErrorOr<string>> LikeItemRatingAsync(string v, int Type)
    {
        DateTime date = DateTime.UtcNow;
        var msg = await _productCommentRepository.GetOneById(v);
        if(msg.IsError) return msg.Errors;
        var request = msg.Value!;
        if (request is null) return ErrorOr.Error.NotFound(description: "Không tìm thấy bình luận".ToUserError());
        if (Type != 1 && Type != 2) return  ErrorOr.Error.Failure(description: "Không tồn tại chức vụ".ToUserError());

        ErrorOr<string> result = "";
        if (Type == 1)
        {

            try
            {
                await _unitOfWork.Begin();
                request.NumberLike += 1;
                

                result = await _unitOfWork.ProductComments.Upsert(request);
                if (result.IsError) return result.Errors;

                result = await _unitOfWork.UserLike.Upsert(new UserLike
                {
                    UserID = Guid.Parse(_user.Id!),
                    LinkedEntityID = request.Id,
                });
                if (result.IsError) return result.Errors;

                await _unitOfWork.Commit();
            }
            finally
            {
                if (result.IsError) await _unitOfWork.Rollback();
            }
        }

        if (Type == 2)
        {
            try
            {
                await _unitOfWork.Begin();
                if (request.NumberLike > 0) request.NumberLike -= 1;

                result = await _unitOfWork.ProductComments.Upsert(request);
                if (result.IsError) return result.Errors;

                UserLike userLike = new UserLike { UserID = Guid.Parse(_user.Id!), LinkedEntityID = request.Id };
                result = await _unitOfWork.UserLike.Delete(userLike);
                if (result.IsError) return result.Errors;

                await _unitOfWork.Commit();
            }
            finally
            {
                if (result.IsError) await _unitOfWork.Rollback();
            }
        }

        return string.Empty;
    }

    public async Task<ErrorOr<string>> FavoriteProductAsync(string v, int type)
    {
        var msg = await _productRepository.FindById(v, null);
        if(msg.IsError) return msg.Errors;

        var product = msg.Value!;
        if (product is null) return ErrorOr.Error.NotFound(description: "Sản phẩm không tồn tại".ToUserError());

        if (type != 1 && type != 2) return ErrorOr.Error.Failure(description: "Không tồn tại chức vụ".ToUserError());

        ErrorOr<string> result = "";
        if (type == 1)
        {
            try
            {
                await _unitOfWork.Begin();
                product.NumberLike += 1;
                result = await _unitOfWork.Products.Upsert(product);
                if (result.IsError) return result.Errors;

                result = await _unitOfWork.UserLike.Upsert(new UserLike
                {
                    UserID = Guid.Parse(_user.Id!),
                    LinkedEntityID = product.Id,
                });
                if (result.IsError) return result.Errors;

                await _unitOfWork.Commit();
            }
            finally
            {
                if (result.IsError) await _unitOfWork.Rollback();
            }
        }

        if (type == 2)
        {
            try
            {
                await _unitOfWork.Begin();
                product.NumberLike -= 1;
                result = await _unitOfWork.Products.Upsert(product);
                if (result.IsError) return result.Errors;

                UserLike userLike = new UserLike { UserID = Guid.Parse(_user.Id!), LinkedEntityID = product.Id };
                result = await _unitOfWork.UserLike.Delete(userLike);
                if (result.IsError) return result.Errors;

                await _unitOfWork.Commit();
            }
            finally
            {
                if (result.IsError) await _unitOfWork.Rollback();
            }
        }
        return string.Empty;

    }

    public async Task<ErrorOr<List<ProductGuestVM>>> GetRelatedItem(RelatedItemRequest request, int pageSize)
    {
        var productDetail = await _productRepository.FindById(request.ProductId.ToString(), null);
        if (productDetail.IsError) return productDetail.Errors;

        Product product = productDetail.Value!;
        if (product is null || product.IsDeleted || product.Status != ProductStatus.Active) return ErrorOr.Error.NotFound(description: "Sản phẩm không tồn tại hoặc đã ngừng bán".ToUserError());

        var relatedItemsResult = await _productRepository.GetRelatedItems(product.Category_Id, product.Shop_Id, request.p, pageSize);
        if(relatedItemsResult.IsError) return relatedItemsResult.Errors;

        var response = relatedItemsResult.Value.Select(p => new ProductGuestVM(p.Id, p.Name, p.Description, p.Price, p.Stock, p.Sku, p.Category_Id, p.Thumbnail, p.SalesCount,p.Status)).ToList();


        return response;
    }

    public async Task<ErrorOr<List<ProductGuestVM>>> GetHotsItem(RelatedItemRequest request, int pageSize)
    {
        var productDetail = await _productRepository.FindById(request.ProductId.ToString(), null);
        if (productDetail.IsError) return productDetail.Errors;

        Product product = productDetail.Value!;
        if (product is null || product.IsDeleted || product.Status != ProductStatus.Active) return ErrorOr.Error.NotFound(description: "Sản phẩm không tồn tại hoặc đã ngừng bán".ToUserError());

        var relatedItemsResult = await _productRepository.GetRelatedItems(null, product.Shop_Id, request.p, pageSize);
        if (relatedItemsResult.IsError) return relatedItemsResult.Errors;

        var response = relatedItemsResult.Value.Select(p => new ProductGuestVM(p.Id, p.Name, p.Description, p.Price, p.Stock, p.Sku, p.Category_Id, p.Thumbnail, p.SalesCount, p.Status)).OrderByDescending(p => p.salesCount).ToList();


        return response;
    }

    public async Task<ErrorOr<List<ProductGuestVM>>> GetRelatedShopItem(RelatedItemRequest request, int pageSize)
    {
        var productDetail = await _productRepository.FindById(request.ProductId.ToString(), null);
        if (productDetail.IsError) return productDetail.Errors;

        Product product = productDetail.Value!;
        if (product is null || product.IsDeleted || product.Status != ProductStatus.Active) return ErrorOr.Error.NotFound(description: "Sản phẩm không tồn tại hoặc đã ngừng bán".ToUserError());

        var relatedItemsResult = await _productRepository.GetRelatedItems(null, product.Shop_Id, request.p, pageSize);
        if (relatedItemsResult.IsError) return relatedItemsResult.Errors;

        var response = relatedItemsResult.Value.Select(p => new ProductGuestVM(p.Id, p.Name, p.Description, p.Price, p.Stock, p.Sku, p.Category_Id, p.Thumbnail, p.SalesCount, p.Status)).ToList();


        return response;
    }

    public async Task<ErrorOr<string>> UpdateCommentOfProduct( CreateCommentRequest request)
    {
        DateTime date = DateTime.UtcNow;
        

        var commentFind = await _productCommentRepository.GetOneById(request.Id.ToString()!);
        if (commentFind.IsError) return commentFind.Errors;
        var comment = commentFind.Value!;
        if (comment is null) return ErrorOr.Error.NotFound(description: "Không tìm thấy bình luận".ToUserError());

        comment.Content = request.Content;
        comment.Rating = request.Rating;
        var commentImages = request.Images.Select(url => new FileMetadata
        {
            LinkedEntityId = comment.Id,
            Url = url
        }).ToArray();
        ErrorOr<string> msg = "";
        try
        {
            await _unitOfWork.Begin();

            msg = await _unitOfWork.ProductComments.Upsert(comment);
            if (msg.IsError) return msg.Errors;

            msg = await _unitOfWork.Files.DeleteByLinkedEntityIdAsync(comment.Id);
            if (msg.IsError) return msg.Errors;

            msg = await _unitOfWork.Files.AddRangeAsync(commentImages);
            if (msg.IsError) return msg.Errors;

            await _unitOfWork.Commit();
        }
        finally
        {
            if(msg.IsError) await _unitOfWork.Rollback();
        }
        return "";
    }

    public async Task<ErrorOr<string>> DeleteCommentOfProduct(Guid commentId)
    {
        var commentFind = await _productCommentRepository.GetOneById(commentId.ToString());
        if (commentFind.IsError) return commentFind.Errors;
        var comment = commentFind.Value!;
        if (comment is null) return ErrorOr.Error.NotFound(description: "Không tìm thấy bình luận".ToUserError());

        comment.IsDeleted = true;
        var msg = await _unitOfWork.ProductComments.Delete([comment]);
        if (msg.IsError) return msg.Errors;
        return "";
    }
}

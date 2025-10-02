using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Common.Extensions;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.ProductCategory;
using STM.Application.Contracts.Shop;
using STM.Domain.Constant;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Services
{
    public interface IShopService
    {
        //Task<ErrorOr<PaginatedListWithPermissions<ProductCategoryVm>>> GetAll(GetAllProductCategoryRequest request);
        //Task<ErrorOr<(ProductCategoryDetailVm, Dictionary<string, bool> ButtonShow)>> GetDetail(GetProductCategoryDetailRequest request);
        //Task<ErrorOr<Success>> Create(CreateProductCategoryRequest request);
        //Task<ErrorOr<Success>> Update(UpdateProductCategoryRequest request);
        //Task<ErrorOr<Success>> Delete(Guid id);
        //Task<ErrorOr<List<LookupVm>>> GetCombobox();
        //Task<ErrorOr<List<ProductCategoryVm>>> GetListParent(string? name);
        //Task<ErrorOr<List<ProductCategoryTreeVm>>> GetTree();

        //Task<ErrorOr<PaginatedListWithPermissions<ShopVm>>> GetAll(GetAllShopRequest req);
        Task<ErrorOr<ShopDetailVm>> GetDetail(GetShopDetailRequest request);
        //Task<ErrorOr<Shop>> GetByUserId(Guid userId);

        //Task<ErrorOr<Success>> Create(Shop input);
        //Task<ErrorOr<Success>> UpdateBasic(Shop input);
        //Task<ErrorOr<Success>> UpdateTax(Shop input);
        //Task<ErrorOr<Success>> UpdateIdentity(Shop input);
        //Task<ErrorOr<Success>> Delete(Guid shopId);
    }

    public class ShopService : IShopService
    {
        private readonly IShopRepository _repository;
        private readonly IRoleService _roleService;
        private readonly IUser _user;

        public ShopService(IShopRepository repository, IRoleService roleService, IUser user)
        {
            _repository = repository;
            _roleService = roleService;
            _user = user;
        }
        public async Task<ErrorOr<ShopDetailVm>> GetDetail(GetShopDetailRequest request)
        {
            var result = await _repository.GetById(request.Id);
            if (result.IsError) return result.Errors;

            if (result.Value == null)
                return Error.NotFound("Không tìm thấy shop".ToUserError());

            var response = new ShopDetailVm(
                result.Value.Id,
                result.Value.ShopName,
                result.Value.Description,
                result.Value.LogoUrl,
                result.Value.CreatedAt
            );

            return response;
        }

    }
}

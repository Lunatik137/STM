using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Common.Extensions;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.ProductCategory;
using STM.Domain.Constant;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Services
{
    public interface IProductCategoryService
    {
        Task<ErrorOr<PaginatedListWithPermissions<ProductCategoryVm>>> GetAll(GetAllProductCategoryRequest request);
        Task<ErrorOr<(ProductCategoryDetailVm, Dictionary<string, bool> ButtonShow)>> GetDetail(GetProductCategoryDetailRequest request);
        Task<ErrorOr<Success>> Create(CreateProductCategoryRequest request);
        Task<ErrorOr<Success>> Update(UpdateProductCategoryRequest request);
        Task<ErrorOr<string>> DeleteMany(List<Guid> ids);
        Task<ErrorOr<List<LookupVm>>> GetCombobox();
        Task<ErrorOr<List<ProductCategoryVm>>> GetListParent(string? name);
        Task<ErrorOr<List<ProductCategoryTreeVm>>> GetTree(GetTreeProductCategoryRequest request);
    }

    public class ProductCategoryService : IProductCategoryService
    {
        private readonly IProductCategoryRepository _repository;
        private readonly IRoleService _roleService;
        private readonly IUser _user;
        private readonly IUnitOfWork _unitOfWork;

        public ProductCategoryService(IProductCategoryRepository repository, IRoleService roleService, IUser user, IUnitOfWork unitOfWorkAsync)
        {
            _repository = repository;
            _roleService = roleService;
            _user = user;
            _unitOfWork = unitOfWorkAsync;
        }

        public async Task<ErrorOr<PaginatedListWithPermissions<ProductCategoryVm>>> GetAll(GetAllProductCategoryRequest request)
        {
            List<ProductCategory> categories = new();
            int total = 0;

            // Nếu có ParentId → lấy toàn bộ con – cháu – chắt (BFS)
            if (request.ParentId.HasValue)
            {
                var leafResult = await _repository.GetLeafCategories(request.ParentId.Value);
                if (leafResult.IsError) return leafResult.Errors;
                categories = leafResult.Value;

                // Search theo tên (nếu có)
                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    var keyword = request.SearchText.Trim().ToLower();
                    categories = categories
                        .Where(c => c.Name != null && c.Name.ToLower().Contains(keyword))
                        .ToList();
                }

                // Lọc theo Level (nếu có)
                if (request.Level.HasValue)
                {
                    categories = categories
                        .Where(c => c.Level == request.Level.Value)
                        .ToList();
                }

                total = categories.Count;
            }
            else
            {
                // Không có ParentId → gọi store như cũ
                var dbResult = await _repository.GetAll(
                    request.SearchText,
                    request.Level,
                    request.ParentId
                );
                if (dbResult.IsError) return dbResult.Errors;

                categories = dbResult.Value;
                total = categories.Count;
            }

            
            var buttonShow = new Dictionary<string, bool>
    {
        { ButtonShow.IsVisitTab, _roleService.HasFunction(_user.Id!, Category.ProductCategory, ButtonShow.IsVisitTab, out var isVisitTab).Length <= 0 && isVisitTab },
        { ButtonShow.IsCreate, _roleService.HasFunction(_user.Id!, Category.ProductCategory, ButtonShow.IsCreate, out var isCreate).Length <= 0 && isCreate },
        { ButtonShow.IsUpdate, _roleService.HasFunction(_user.Id!, Category.ProductCategory, ButtonShow.IsUpdate, out var isUpdate).Length <= 0 && isUpdate },
        { ButtonShow.IsDelete, _roleService.HasFunction(_user.Id!, Category.ProductCategory, ButtonShow.IsDelete, out var isDelete).Length <= 0 && isDelete },
        { ButtonShow.IsDetail, _roleService.HasFunction(_user.Id!, Category.ProductCategory, ButtonShow.IsDetail, out var isDetail).Length <= 0 && isDetail }
    };

            var response = new PaginatedListWithPermissions<ProductCategoryVm>(
                total,
                categories.Select(x => new ProductCategoryVm(
                    x.Id,
                    x.Name,
                    x.Description,
                    x.Image,
                    x.Level,
                    x.HasChild,
                    x.Active
                )).ToList(),
                buttonShow
            );

            return response;
        }



        public async Task<ErrorOr<(ProductCategoryDetailVm, Dictionary<string, bool> ButtonShow)>> GetDetail(GetProductCategoryDetailRequest request)
        {
            var result = await _repository.GetById(request.Id);
            if (result.IsError) return result.Errors;

            if (result.Value is null)
                return Error.NotFound(description:"Không tìm thấy danh mục".ToUserError());

            var buttonShow = new Dictionary<string, bool>
        {
            {
                ButtonShow.IsDetail,
                _roleService.HasFunction(_user.Id!, Category.ProductCategory, ButtonShow.IsDetail, out var isDetail)
                    .Length <= 0 && isDetail
            },
            {
                ButtonShow.IsUpdate,
                _roleService.HasFunction(_user.Id!, Category.ProductCategory, ButtonShow.IsUpdate, out var isUpdate)
                    .Length <= 0 && isUpdate
            },
            {
                ButtonShow.IsDelete,
                _roleService.HasFunction(_user.Id!, Category.ProductCategory, ButtonShow.IsDelete, out var isDelete)
                    .Length <= 0 && isDelete
            }
        };

            var response = new ProductCategoryDetailVm(
                result.Value.Id,
                result.Value.Name,
                result.Value.Description,
                result.Value.Image,
                result.Value.ParentId,
                result.Value.Level,
                result.Value.HasChild,
                result.Value.Active
            );

            return (response, buttonShow);
        }


        public async Task<ErrorOr<List<ProductCategoryVm>>> GetListParent(string? name)
        {
            var result = await _repository.GetListParent(name);
            if (result.IsError)
                return result.Errors;

            var list = result.Value
                .Select(x => new ProductCategoryVm(x.Id, x.Name, x.Description, x.Image, x.Level, x.HasChild, x.Active))
                .ToList();

            return list;
        }



        public async Task<ErrorOr<Success>> Create(CreateProductCategoryRequest request)
        {
            if (request.Level == 1)
            {
                var existing = await _repository.GetAll(request.Name, 1, null);
                if (!existing.IsError && existing.Value.Any(x =>
                    string.Equals(x.Name, request.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    return Error.Conflict("Danh mục đã tồn tại".ToUserError());
                }
            }

            var category = new ProductCategory
            {
                Id = Guid.CreateVersion7(),
                ParentId = request.ParentId,
                Name = request.Name,
                Description = request.Description,
                Image = request.Image,
                Level = request.Level,
                IsDeleted = false,
                CreatedBy = _user.Id
            };
            await _repository.Create(category);
            return Result.Success;
        }

        public async Task<ErrorOr<Success>> Update(UpdateProductCategoryRequest request)
        {
            var category = new ProductCategory
            {
                Id = request.Id,
                ParentId = request.ParentId,
                Name = request.Name,
                Description = request.Description,
                Image = request.Image,
                Level = request.Level,
                LastUpdatedBy = _user.Id,
                Active = request.Active
            };
            await _repository.Update(category);
            return Result.Success;
        }

        public async Task<ErrorOr<string>> DeleteMany(List<Guid> ids)
        {
            foreach (var id in ids)
            {
                var result = await _unitOfWork.ProductCategories.GetById(id);
                if (result.IsError) return result.Errors;
                ProductCategory? category = result.Value;
                if (category == null || category.IsDeleted)
                    return Error.NotFound(description:$"Không tìm thấy danh mục {id}".ToUserError());

                category.IsDeleted = true;
                category.LastUpdatedBy = _user.Id;
                await _unitOfWork.ProductCategories.Upsert(category);
            }
            return "";
        }

        public Task<ErrorOr<List<LookupVm>>> GetCombobox()
        {
            return _repository.GetCombobox();
        }

        public async Task<ErrorOr<List<ProductCategoryTreeVm>>> GetTree(GetTreeProductCategoryRequest request)
        {
            var result = await _repository.GetTree(request.PageNumber, request.PageSize);
            if (result.IsError)
                return result.Errors;

            // Map từ entity sang VM
            var list = result.Value
                .Select(x => new ProductCategoryTreeVm(
                    x.Id,
                    x.ParentId,
                    x.Name,
                    x.Description,
                    x.Image,
                    x.Level,
                    x.HasChild,
                    x.Active,
                    new List<ProductCategoryTreeVm>()
                ))
                .ToList();

            // Build tree từ list
            var lookup = list.ToDictionary(c => c.Id, c => c);
            var tree = new List<ProductCategoryTreeVm>();


            foreach (var category in list)
            {
                if (category.ParentId == null)
                {
                    tree.Add(category);
                }
                else if (lookup.TryGetValue(category.ParentId.Value, out var parent))
                {
                    parent.Children.Add(category);
                }
            }

            return tree;
        }

    }
}

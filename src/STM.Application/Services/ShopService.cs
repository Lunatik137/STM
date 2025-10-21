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

        Task<ErrorOr<PaginatedListWithPermissions<ShopVm>>> GetAll(GetAllShopRequest req);
        Task<ErrorOr<ShopDetailVm>> GetDetail(GetShopDetailRequest request);
        Task<ErrorOr<ShopDetailVm>> GetByUserId(GetShopByUserIdRequest request);

        Task<ErrorOr<Success>> CreateBasic(CreateShopRequest request);
        Task<ErrorOr<Success>> UpdateBasic(UpdateShopBasicRequest request);
        Task<ErrorOr<Success>> UpdateTax(UpdateShopTaxRequest request);
        Task<ErrorOr<Success>> UpdateIdentity(UpdateShopIdentityRequest request);
        Task<ErrorOr<Success>> UpdateStep(UpdateShopStepRequest request);
        Task<ErrorOr<Success>> UpdateApprovalAsync(UpdateShopApprovalRequest request);
        Task<ErrorOr<string>> Delete(List<Guid> ids);
        Task<ErrorOr<string>> FollowShopAsync(Guid shopId, int type);
        Task<ErrorOr<(ShopDetailVm, Dictionary<string, bool>)>> GetDetailForGuest(GetShopDetailRequest request);
        Task<ErrorOr<List<ShopVM>>> GetFollowedShops();
    }

    public class ShopService : IShopService
    {
        private readonly IShopRepository _repository;
        private readonly IRoleService _roleService;
        private readonly IUser _user;
        private readonly IUnitOfWork _unitOfWork;

        public ShopService(IShopRepository repository, IRoleService roleService, IUser user, IUnitOfWork unitOfWorkAsync)
        {
            _repository = repository;
            _roleService = roleService;
            _user = user;
            _unitOfWork = unitOfWorkAsync;
        }
        public async Task<ErrorOr<PaginatedListWithPermissions<ShopVm>>> GetAll(GetAllShopRequest request)
        {
            var result = await _repository.GetAll(request.PageNumber, request.PageSize, request.SearchText);
            if (result.IsError) return result.Errors;

            var count = await _repository.CountAll(request.SearchText);
            if (count.IsError) return count.Errors;

            var buttonShow = new Dictionary<string, bool>
            {
                { ButtonShow.IsVisitTab, _roleService.HasFunction(_user.Id!, Category.Shop, ButtonShow.IsVisitTab, out var isVisitTab).Length <= 0 && isVisitTab },
                { ButtonShow.IsCreate, _roleService.HasFunction(_user.Id!, Category.Shop, ButtonShow.IsCreate, out var isCreate).Length <= 0 && isCreate },
                { ButtonShow.IsUpdate, _roleService.HasFunction(_user.Id!, Category.Shop, ButtonShow.IsUpdate, out var isUpdate).Length <= 0 && isUpdate },
                { ButtonShow.IsDelete, _roleService.HasFunction(_user.Id!, Category.Shop, ButtonShow.IsDelete, out var isDelete).Length <= 0 && isDelete },
                { ButtonShow.IsDetail, _roleService.HasFunction(_user.Id!, Category.Shop, ButtonShow.IsDetail, out var isDetail).Length <= 0 && isDetail }
            };

            var response = new PaginatedListWithPermissions<ShopVm>(
                count.Value,
                result.Value.Select(x => new ShopVm(
                    x.Id,
                    x.UserId,
                    x.ShopName,
                    x.LogoUrl,
                    x.Description,
                    x.TaxCode,
                    x.FullName,
                    x.StepCompleted,
                    x.IsActive
                )).ToList(),
                buttonShow
            );

            return response;
        }
        public async Task<ErrorOr<ShopDetailVm>> GetDetail(GetShopDetailRequest request)
        {
            var result = await _repository.GetById(request.Id, null);
            if (result.IsError) return result.Errors;

            if (result.Value == null)
                return Error.NotFound(description: "Không tìm thấy shop".ToUserError());

            var response = new ShopDetailVm(
                result.Value.Id,
                result.Value.ShopName,
                result.Value.Description,
                result.Value.LogoUrl,
                result.Value.CreatedAt,
                result.Value.FollowerCount,
                result.Value.IsFollow
            );

            return response;
        }

        public async Task<ErrorOr<ShopDetailVm>> GetByUserId(GetShopByUserIdRequest request)
        {
            var result = await _repository.GetByUserId(request.UserId);
            if (result.Value == null)
            {
                return Error.NotFound(description: "Không tìm thấy shop".ToUserError());
            }
            var response = new ShopDetailVm(
                result.Value.Id,
                result.Value.ShopName,
                result.Value.Description,
                result.Value.LogoUrl,
                result.Value.CreatedAt,
                result.Value.FollowerCount,
                result.Value.IsFollow
            );

            return response;
        }

        // Tạo mới shop (Step 1)
        public async Task<ErrorOr<Success>> CreateBasic(CreateShopRequest request)
        {
            var entity = new Shop
            {
                Id = Guid.CreateVersion7(),
                UserId = request.UserId,
                ShopName = request.ShopName,
                LogoUrl = request.LogoUrl,
                Description = request.Description,
                AddressId = request.AddressId
                
            };

            var result = await _repository.Create(entity);
            if (result.IsError) return result.Errors;
            return Result.Success;
        }

        // Update thông tin cơ bản
        public async Task<ErrorOr<Success>> UpdateBasic(UpdateShopBasicRequest request)
        {
            var entity = new Shop
            {
                Id = request.Id,
                ShopName = request.ShopName,
                LogoUrl = request.LogoUrl,
                Description = request.Description,
                AddressId = request.AddressId,
                IsActive = (bool)request.IsActive

            };
            return await _repository.UpdateBasic(entity);
        }

        // Update thông tin thuế
        public async Task<ErrorOr<Success>> UpdateTax(UpdateShopTaxRequest request)
        {
            var entity = new Shop
            {
                Id = request.Id,
                BusinessType = request.BusinessType,
                BusinessName = request.BusinessName,
                BusinessAddress = request.BusinessAddress,
                EmailForInvoice = request.EmailForInvoice,
                TaxCode = request.TaxCode,
                LicenseFileUrl = request.LicenseFileUrl
            };
            return await _repository.UpdateTax(entity);
        }

        // Update thông tin định danh
        public async Task<ErrorOr<Success>> UpdateIdentity(UpdateShopIdentityRequest request)
        {
            var entity = new Shop
            {
                Id = request.Id,
                Nationality = request.Nationality,
                IdentityType = request.IdentityType,
                IdentityNumber = request.IdentityNumber,
                FullName = request.FullName,
                IdentityImageUrl = request.IdentityImageUrl,
                FaceRecognitionUrl = request.FaceRecognitionUrl
            };
            return await _repository.UpdateIdentity(entity);
        }

        // Update StepCompleted
        public async Task<ErrorOr<Success>> UpdateStep(UpdateShopStepRequest request)
        {
            var entity = new Shop
            {
                Id = request.Id,
                StepCompleted = request.StepCompleted
            };
            return await _repository.UpdateStepCompleted(entity);
        }
        // duyệt shop
        public async Task<ErrorOr<Success>> UpdateApprovalAsync(UpdateShopApprovalRequest request)
        {
            var shop = new Shop
            {
                Id = request.Id,
                ApprovalStatus = request.ApprovalStatus,
                ApprovalNote = request.ApprovalNote
            };

            var result = await _repository.UpdateApprovalAsync(shop);
            if (result.IsError)
                return result.Errors;

            return Result.Success;
        }

        // Xóa nhiều
        public async Task<ErrorOr<string>> Delete(List<Guid> ids)
        {
            foreach (var id in ids)
            {
                var result = await _unitOfWork.Shops.GetById(id, null);
                if (result.IsError) return result.Errors;
                Shop? shop = result.Value;
                if (shop == null || shop.IsDeleted)
                    return Error.NotFound(description: $"Không tìm thấy cửa hàng {id}".ToUserError());

                shop.IsDeleted = true;
                await _unitOfWork.Shops.Upsert(shop);
            }
            return "";
        }

        public async Task<ErrorOr<string>> FollowShopAsync(Guid shopId, int type)
        {
            var msg = await _repository.GetById(shopId, null);
            if (msg.IsError) return msg.Errors;

            var shop = msg.Value!;
            if (shop is null) return ErrorOr.Error.NotFound(description: "Shop không tồn tại".ToUserError());

            if (type != 1 && type != 2)
                return ErrorOr.Error.Failure(description: "Kiểu thao tác không hợp lệ".ToUserError());

            ErrorOr<string> result = "";
            if (type == 1)
            {
                // Follow
                try
                {
                    await _unitOfWork.Begin();
                    shop.FollowerCount += 1;

                    result = await _unitOfWork.Shops.Upsert(shop);
                    if (result.IsError) return result.Errors;

                    result = await _unitOfWork.UserLike.Upsert(new UserLike
                    {
                        UserID = Guid.Parse(_user.Id!),
                        LinkedEntityID = shop.Id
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
                // Unfollow
                try
                {
                    await _unitOfWork.Begin();
                    if (shop.FollowerCount > 0) shop.FollowerCount -= 1;

                    result = await _unitOfWork.Shops.Upsert(shop);
                    if (result.IsError) return result.Errors;

                    UserLike userLike = new UserLike
                    {
                        UserID = Guid.Parse(_user.Id!),
                        LinkedEntityID = shop.Id
                    };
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

        public async Task<ErrorOr<(ShopDetailVm, Dictionary<string, bool>)>> GetDetailForGuest(GetShopDetailRequest request)
        {
            var result = await _repository.GetById(request.Id, _user.Id != null ? Guid.Parse(_user.Id!) : null);
            if (result.IsError) return result.Errors;

            var shop = result.Value!;
            if (shop == null || shop.IsDeleted)
                return Error.NotFound(description: "Không tìm thấy shop".ToUserError());

            // 🔹 Lấy trực tiếp từ procedure (không cần query phụ)
            bool isFollow = shop.IsFollow;

            var buttonShow = new Dictionary<string, bool>
    {
        {
            ButtonShow.IsDetail,
            _roleService.HasFunction(_user.Id!, Category.Shop, ButtonShow.IsDetail, out var isDetail)
                .Length <= 0 && isDetail
        },
        {
            ButtonShow.IsUpdate,
            _roleService.HasFunction(_user.Id!, Category.Shop, ButtonShow.IsUpdate, out var isUpdate)
                .Length <= 0 && isUpdate
        },
        {
            ButtonShow.IsDelete,
            _roleService.HasFunction(_user.Id!, Category.Shop, ButtonShow.IsDelete, out var isDelete)
                .Length <= 0 && isDelete
        }
    };

            var response = new ShopDetailVm(
                shop.Id,
                shop.ShopName,
                shop.LogoUrl,
                shop.Description,
                shop.CreatedAt,
                shop.FollowerCount,
                isFollow
            );

            return (response, buttonShow);
        }

        public async Task<ErrorOr<List<ShopVM>>> GetFollowedShops()
        {
            var result = await _unitOfWork.Shops.GetFollowedShops(Guid.Parse(_user.Id!));
            if (result.IsError) return result.Errors;

            return result.Value.Select(x => new ShopVM(
                x.Id,
                    x.ShopName,
                    x.LogoUrl,
                    x.Description,
                    x.FollowerCount,
                    x.CreatedAt
            )).ToList();
        }

    }
}

using BSS;
using BSSA.Common.Data;
using ErrorOr;
using NPOI.POIFS.Properties;
using STM.Application.Common.Repositories;
using STM.Domain.Constant;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Infrastructure.Repositories
{
    public class ShopRepository(DBMA dbm) :
        RepositoryBase<Shop, Guid>(dbm, "shops"),
    IShopRepository
    {
        public Task<ErrorOr<List<Shop>>> GetAll(int pageNumber, int pageSize, string? searchText)
         => DBMA.GetListAsync<Shop>("usp_Shop_GetAll", new
         {
             PageNumber = pageNumber,
             PageSize = pageSize,
             SearchText = searchText
         });

        public async Task<ErrorOr<int>> CountAll(string? searchText)
        {
            var rs = await DBMA.ExecStoreScalarAsync<int>("usp_Shop_CountAll", new { SearchText = searchText });
            return rs;
        }
        

        public Task<ErrorOr<Shop?>> GetById(Guid id, Guid? userId)
        {
            return DBMA.GetOneAsync<Shop>(
            "usp_Shop_GetById",
            new { Id = id, UserId = userId }
        );
        }
        public Task<ErrorOr<Shop?>> GetByUserId(Guid userId)
        {
            return DBMA.GetOneAsync<Shop>(
            "usp_Shop_GetByUserId",
            new { UserId = userId }
        );
        }

        public Task<ErrorOr<List<Shop>>> GetFollowedShops(Guid userId)
        {
            return DBMA.GetListAsync<Shop>(
            "usp_UserLike_GetFollowedShops",
            new { UserId = userId}
        );
        }

        //Tạo Shop cơ bản (Step 1)
        public Task<ErrorOr<Success>> Create(Shop shop)
            => DBMA.ExecStoreAsync("usp_Shop_Create", new
            {
                ShopId = shop.Id.ToString(),
                UserId = shop.UserId.ToString(),
                ShopName = shop.ShopName,
                LogoUrl = shop.LogoUrl,
                Description = shop.Description,
                AddressId = shop.AddressId?.ToString(),
                CreatedBy = shop.CreatedBy
            });

        //Cập nhật thông tin cơ bản (Step 1)
        public Task<ErrorOr<Success>> UpdateBasic(Shop shop)
            => DBMA.ExecStoreAsync("usp_Shop_UpdateBasic", new
            {
                ShopId = shop.Id.ToString(),
                ShopName = shop.ShopName,
                LogoUrl = shop.LogoUrl,
                Description = shop.Description,
                AddressId = shop.AddressId?.ToString(),
                IsActive = shop.IsActive,
                LastUpdatedBy = shop.LastUpdatedBy
            });

        //Cập nhật thông tin thuế (Step 2)
        public Task<ErrorOr<Success>> UpdateTax(Shop shop)
            => DBMA.ExecStoreAsync("usp_Shop_UpdateTax", new
            {
                ShopId = shop.Id.ToString(),
                BusinessType = shop.BusinessType,
                BusinessName = shop.BusinessName,
                BusinessAddress = shop.BusinessAddress,
                EmailForInvoice = shop.EmailForInvoice,
                TaxCode = shop.TaxCode,
                LicenseFileUrl = shop.LicenseFileUrl,
                LastUpdatedBy = shop.LastUpdatedBy
            });

        //Cập nhật thông tin định danh (Step 3)
        public Task<ErrorOr<Success>> UpdateIdentity(Shop shop)
            => DBMA.ExecStoreAsync("usp_Shop_UpdateIdentity", new
            {
               ShopId = shop.Id.ToString(),
               Nationality = shop.Nationality,
               IdentityType = shop.IdentityType,
               IdentityNumber = shop.IdentityNumber,
               FullName = shop.FullName,
               IdentityImageUrl = shop.IdentityImageUrl,
               FaceRecognitionUrl = shop.FaceRecognitionUrl,
               LastUpdatedBy = shop.LastUpdatedBy
            });

        //Cập nhật bước hoàn tất (Step Completed)
        public Task<ErrorOr<Success>> UpdateStepCompleted(Shop shop)
            => DBMA.ExecStoreAsync("usp_Shop_UpdateStepCompleted", new
            {
               ShopId = shop.Id.ToString(),
               StepCompleted = shop.StepCompleted,
               LastUpdatedBy = shop.LastUpdatedBy
            });

        public Task<ErrorOr<Success>> UpdateApprovalAsync(Shop shop)
        => DBMA.ExecStoreAsync("usp_Shop_UpdateApproval", new
        {
            ShopId = shop.Id.ToString(),
            ApprovalStatus = shop.ApprovalStatus,
            ApprovalNote = shop.ApprovalNote
        });


        public async Task<ErrorOr<string>> Upsert(List<Shop> shops)
        {
            var result = await dbm.BulkMergeAsync(shops.ToDataTable(), "shops");
            if (result.IsError) return result.Errors;
            return "";
        }

        public async Task<ErrorOr<string>> Upsert(Shop shop) => await Upsert([shop]);
    }
}

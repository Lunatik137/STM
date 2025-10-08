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
             p_Name = searchText,
             p_PageNumber = pageNumber,
             p_PageSize = pageSize
         });

        public async Task<ErrorOr<int>> CountAll(string? searchText)
        {
            var rs = await DBMA.ExecStoreScalarAsync<int>("usp_Shop_CountAll", new { p_Name = searchText });
            return rs;
        }

        public Task<ErrorOr<Shop?>> GetById(Guid id)
        {
            return DBMA.GetOneAsync<Shop>(
            "usp_Shop_GetById",
            new { Id = id }
        );
        }
        public Task<ErrorOr<Shop?>> GetByUserId(Guid userId)
       => DBMA.GetOneAsync<Shop>("usp_Shop_GetByUserId",
           new { p_UserId = userId.ToString() });

        // 🟢 Tạo Shop cơ bản (Step 1)
        public Task<ErrorOr<Success>> Create(Shop shop)
            => DBMA.ExecStoreAsync("usp_Shop_Create", new
            {
                p_ShopId = shop.Id.ToString(),
                p_UserId = shop.UserId.ToString(),
                p_ShopName = shop.ShopName,
                p_LogoUrl = shop.LogoUrl,
                p_Description = shop.Description,
                p_AddressId = shop.AddressId?.ToString(),
                p_CreatedBy = shop.CreatedBy
            });

        // 🟢 Cập nhật thông tin cơ bản (Step 1)
        public Task<ErrorOr<Success>> UpdateBasic(Shop shop)
            => DBMA.ExecStoreAsync("usp_Shop_UpdateBasic", new
            {
                p_ShopId = shop.Id.ToString(),
                p_ShopName = shop.ShopName,
                p_LogoUrl = shop.LogoUrl,
                p_Description = shop.Description,
                p_AddressId = shop.AddressId?.ToString(),
                p_LastUpdatedBy = shop.LastUpdatedBy
            });

        // 🟢 Cập nhật thông tin thuế (Step 2)
        public Task<ErrorOr<Success>> UpdateTax(Shop shop)
            => DBMA.ExecStoreAsync("usp_Shop_UpdateTax", new
            {
                p_ShopId = shop.Id.ToString(),
                p_BusinessType = shop.BusinessType,
                p_BusinessName = shop.BusinessName,
                p_BusinessAddress = shop.BusinessAddress,
                p_EmailForInvoice = shop.EmailForInvoice,
                p_TaxCode = shop.TaxCode,
                p_LicenseFileUrl = shop.LicenseFileUrl,
                p_LastUpdatedBy = shop.LastUpdatedBy
            });

        // 🟢 Cập nhật thông tin định danh (Step 3)
        public Task<ErrorOr<Success>> UpdateIdentity(Shop shop)
            => DBMA.ExecStoreAsync("usp_Shop_UpdateIdentity", new
            {
                p_ShopId = shop.Id.ToString(),
                p_Nationality = shop.Nationality,
                p_IdentityType = shop.IdentityType,
                p_IdentityNumber = shop.IdentityNumber,
                p_FullName = shop.FullName,
                p_IdentityImageUrl = shop.IdentityImageUrl,
                p_FaceRecognitionUrl = shop.FaceRecognitionUrl,
                p_LastUpdatedBy = shop.LastUpdatedBy
            });

        // 🟢 Cập nhật bước hoàn tất (Step Completed)
        public Task<ErrorOr<Success>> UpdateStepCompleted(Shop shop)
            => DBMA.ExecStoreAsync("usp_Shop_UpdateStepCompleted", new
            {
                p_ShopId = shop.Id.ToString(),
                p_StepCompleted = shop.StepCompleted,
                p_LastUpdatedBy = shop.LastUpdatedBy
            });

        public Task<ErrorOr<Success>> Delete(Guid shopId)
            => DBMA.ExecStoreAsync("usp_Shop_Delete", new {
                p_ShopId = shopId.ToString(),
            });

        public Task<ErrorOr<Success>> DeleteMany(List<Guid> ids, string lastUpdatedBy)
            => DBMA.ExecStoreAsync("usp_Shop_DeleteMany", new
            {
                Ids = string.Join(",", ids),
                LastUpdatedBy = lastUpdatedBy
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

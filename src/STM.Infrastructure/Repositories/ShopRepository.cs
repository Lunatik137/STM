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
        public Task<ErrorOr<int>> CountAll(string? searchText)
        {
            return DBMA.ExecStoreScalarAsync<int>(
            "usp_Shop_CountAll",
            new { Name = searchText }
        );
        }

        public Task<ErrorOr<Success>> Create(Shop shop)
        {
            return DBMA.ExecStoreAsync("usp_Shop_Create", shop);
        }

        public Task<ErrorOr<Success>> Delete(Guid shopId)
        {
            return DBMA.ExecStoreAsync("usp_Shop_Delete", new
            {
                Id = shopId
            });
        }

        public Task<ErrorOr<List<Shop>>> GetAll(int pageNumber, int pageSize, string? searchText)
        {
            return DBMA.GetListAsync<Shop>(
            "usp_Shop_GetAll",
            new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Name = searchText
            }
        );
        }

        public Task<ErrorOr<Shop?>> GetById(Guid id)
        {
            return DBMA.GetOneAsync<Shop>(
            "usp_Shop_GetById",
            new { Id = id }
        );
        }
        public Task<ErrorOr<Shop?>> GetByUserId(Guid userId)
        {
            return DBMA.GetOneAsync<Shop>(
            "usp_Shop_GetById",
            new { UserId = userId }
        );
        }

        public Task<ErrorOr<Success>> UpdateBasic(Shop shop)
        {
            throw new NotImplementedException();
        }

        public Task<ErrorOr<Success>> UpdateIdentity(Shop shop)
        {
            throw new NotImplementedException();
        }

        public Task<ErrorOr<Success>> UpdateTax(Shop shop)
        {
            throw new NotImplementedException();
        }
    }
}

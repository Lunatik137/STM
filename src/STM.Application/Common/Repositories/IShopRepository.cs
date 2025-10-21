using ErrorOr;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Common.Repositories
{
    public interface IShopRepository : IRepository<Shop, Guid>
    {
        Task<ErrorOr<string>> Upsert(Shop newShop);

        Task<ErrorOr<string>> Upsert(List<Shop> shops);
        Task<ErrorOr<Success>> Create(Shop shop);
        Task<ErrorOr<Success>> UpdateBasic(Shop shop);
        Task<ErrorOr<Success>> UpdateTax(Shop shop);
        Task<ErrorOr<Success>> UpdateIdentity(Shop shop);
        Task<ErrorOr<Success>> UpdateStepCompleted(Shop shop);
        Task<ErrorOr<Success>> UpdateApprovalAsync(Shop shop);
        //Task<ErrorOr<Success>> Delete(Guid shopId);
        Task<ErrorOr<Shop?>> GetById(Guid id, Guid? userId);
        Task<ErrorOr<Shop?>> GetByUserId(Guid userId);
        Task<ErrorOr<List<Shop>>> GetFollowedShops(Guid userId);
        Task<ErrorOr<List<Shop>>> GetAll(int pageNumber, int pageSize, string? searchText);
        Task<ErrorOr<int>> CountAll(string? searchText);
    }
}

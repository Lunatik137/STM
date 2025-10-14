using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Domain.Entities;

namespace STM.Application.Common.Repositories
{
    public interface IUserLikeRepository : IRepository<UserLike, Guid>
    {
        Task<ErrorOr<string>> Delete(UserLike userLike);
        Task<ErrorOr<string>> Upsert(UserLike userLike);
    }
}

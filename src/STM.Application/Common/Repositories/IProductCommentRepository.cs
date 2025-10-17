using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Domain.Entities;

namespace STM.Application.Common.Repositories
{
    public interface IProductCommentRepository : IRepository<ProductComment, Guid>
    {
        Task<ErrorOr<string>> Delete(ProductComment[] comment);
        Task<ErrorOr<ProductComment>> GetOneById(string v);
        Task<ErrorOr<string>> Upsert(ProductComment newComment);

        Task<ErrorOr<string>> Upsert(List<ProductComment> newComments);
    }
}

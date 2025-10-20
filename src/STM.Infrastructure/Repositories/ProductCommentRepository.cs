using BSSA.Common.Data;
using ErrorOr;
using MailKit.Search;
using NPOI.POIFS.Properties;
using STM.Application.Common.Contracts;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories
{
    public class ProductCommentRepository(DBMA dbm) :
    RepositoryBase<ProductComment, Guid>(dbm, "product_comments"),
    IProductCommentRepository
    {
        public async Task<ErrorOr<string>> Upsert(ProductComment newComment)
        {
            return await Upsert([newComment]);
        }

        public async Task<ErrorOr<string>> Upsert(List<ProductComment> newComments)
        {
            var result = await dbm.BulkMergeAsync( newComments.ToDataTable(), "product_comments");
            if (result.IsError) return result.Errors;
            return "";
        }

        public async Task<ErrorOr<ProductComment>> GetOneById(string v)
        {
            var result = await DBMA.GetOneAsync<ProductComment>("usp_ProductComment_GetOneByID", new { Id = v });
            if (result.IsError) return result.Errors;
            return result.Value!;
        }

        public async Task<ErrorOr<string>> Delete(ProductComment[] comment)
        {
            var result = await DBMA.BulkMergeAsync(comment.ToDataTable(), "product_comments");
            if (result.IsError) return result.Errors;
            return "";
        }
    }
}


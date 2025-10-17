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
    public class UserLikeRepository(BSSA.Common.Data.DBMA dbm) : RepositoryBase<UserLike, Guid>(dbm, "user_like"), IUserLikeRepository
    {
        public async Task<ErrorOr<string>> Upsert(UserLike userLike)
        {
            return await Upsert([userLike]);
        }

        public async Task<ErrorOr<string>> Upsert(List<UserLike> userLikes)
        {
            var result = await dbm.BulkMergeAsync(userLikes.ToDataTable(), "user_like");
            if (result.IsError) return result.Errors;
            return "";
        }

        public async Task<ErrorOr<string>> Delete(UserLike userLike)
        {   
            var rs = await dbm.BulkDeleteAsync(
                  new[]
                  {
                    new { UserID = userLike.UserID, LinkedEntityID = userLike.LinkedEntityID }
                  }.ToDataTable(),
                  "user_like",
                  new List<string> { "UserID", "LinkedEntityID" }
             );


            //var result = await dbm.ExecStoreAsync("usp_UserLike_Delete", new
            //{
            //    UserID = userLike.UserID,
            //    LinkedEntityID = userLike.LinkedEntityID
            //} );
            if (rs.IsError) return rs.Errors;
            return "";
        }
    }
}

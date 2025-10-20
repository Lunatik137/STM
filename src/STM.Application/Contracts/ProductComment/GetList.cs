

using Antlr4.Runtime.Tree;

namespace STM.Application.Contracts.ProductComment
{
    public sealed record ProductCommentVM(
        int  TotalStar5,
        int  TotalStar4,
        int  TotalStar3,
        int  TotalStar2,
        int  TotalStar1,
        int  TotalHasImage,
        int  TotalHasContent,
        IEnumerable<ProductCommentDetailVm> list,
        int totalComments
        );
    public sealed record ProductCommentDetailVm(
        Guid Id,
        Guid ProductId,
        string Content,
        int Rating,
        string TimeExistance,
        DateTime LastUpdatedAt,
        UserCommentVM User,
        IEnumerable<string> Images,
        int NumberLike,
        bool IsLike,
        int Level,
        Guid? ParentId,
        
        Dictionary<string, bool> ButtonShow,
        IEnumerable<ReplyCommentVM> replyComments
    );

    public sealed record ReplyCommentVM(
        Guid Id,
        Guid ProductId,
        string Content,
        int Rating,
        string TimeExistance,
        DateTime LastUpdatedAt,
        UserCommentVM User,
        IEnumerable<string> Images,
        int NumberLike,
        bool IsLike,
        int Level,
        Guid? ParentId,
        Dictionary<string, bool> ButtonShow
    );
    public sealed record UserCommentVM(
        Guid UserId,
        string Username,
        string? Avatar
    );
}

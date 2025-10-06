

using Antlr4.Runtime.Tree;

namespace STM.Application.Contracts.ProductComment
{
    public sealed record ProductCommentVM(
        int  numberOf5Star,
        int            numberOf4Star,
        int            numberOf3Star,
        int            numberOf2Star,
        int            numberOf1Star,
        int            numberHasImages,
        int            numberHasContent,
        IEnumerable<ProductCommentDetailVm> list
        );
    public sealed record ProductCommentDetailVm(
        Guid Id,
        Guid ProductId,
        string Content,
        int Rating,
        DateTime LastUpdatedAt,
        UserCommentVM User,
        IEnumerable<string> Images
    );

    public sealed record UserCommentVM(
        Guid UserId,
        string Username,
        string? Avatar
    );
}

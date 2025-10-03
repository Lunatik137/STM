

namespace STM.Application.Contracts.ProductComment
{
    public sealed record ProductCommentVm(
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



using System.Net.Security;

namespace STM.Application.Contracts.ProductComment
{
    public sealed record CreateCommentRequest(
        string Content,
        int Rating,
        List<string> Images,
        CommentLevel Level
        );

    public sealed record UpdateCommentRequest(
        Guid Id,
        string Content,
        int Rating,
        List<string> Images
        );

    public enum CommentLevel
    {
        Normal = 1,
        Reply = 2
    }


    public sealed record CreateCommentResponse(Guid Id);
}

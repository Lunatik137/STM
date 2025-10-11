

namespace STM.Application.Contracts.ProductComment
{
    public sealed record CreateCommentRequest(
        Guid? Id,
        string Content,
        int Rating,
        List<string> Images
        );


    public sealed record CreateCommentResponse(Guid Id);
}

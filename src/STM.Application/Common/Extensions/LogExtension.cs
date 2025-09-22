namespace STM.Application.Common.Extensions;

internal static class LogExtension
{
    public static string ToUserError(this string msg)
    {
        return "[MessageForUser] " + msg;
    }
}

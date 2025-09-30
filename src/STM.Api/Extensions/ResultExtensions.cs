using BSS;
using ErrorOr;
using FluentValidation.Results;
using Result = BSS.Result;

namespace STM.Api.Extensions;

public static class ResultExtensions
{
    public static Result ToValidationErrorResult(this IEnumerable<ValidationFailure> errors)
    {
        return new Result(1, errors.Select(error => error.ErrorMessage).First());
    }

    public static Result AsResultError(this string message)
    {
        Serilog.Log.Logger.Error(message);
        return Log.ProcessError(message).ToResultError();
    }

    public static Result ToResult<T>(this ErrorOr<T> result) where T : class
    {
        return result.Match(
            value => value.ToResultOk(),
            errors => errors.ToResultError());
    }

    public static Result ToResultError(this List<Error> errors)
    {
        var errMsgs = errors.Select(e => $"{e.Code}: {e.Description}");
        foreach (var error in errMsgs)
        {
            Serilog.Log.Logger.Error(error);
        }
        return Log.ProcessError(errMsgs.First()).ToResultError();
    }
}

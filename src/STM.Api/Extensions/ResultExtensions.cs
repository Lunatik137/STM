using BSS;
using FluentValidation.Results;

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
}
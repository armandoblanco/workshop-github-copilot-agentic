using Contoso.Maintenance.Api.Services;

namespace Contoso.Maintenance.Api.Endpoints;

/// <summary>Convierte un <see cref="OperationResult{T}"/> en una respuesta HTTP.</summary>
internal static class ResultExtensions
{
    public static IResult ToHttpResult<T>(this OperationResult<T> result) => result.Error switch
    {
        ErrorKind.None => TypedResults.Ok(result.Value),
        ErrorKind.NotFound => TypedResults.Problem(result.Message, statusCode: StatusCodes.Status404NotFound),
        ErrorKind.Validation => TypedResults.Problem(result.Message, statusCode: StatusCodes.Status400BadRequest),
        ErrorKind.Conflict => TypedResults.Problem(result.Message, statusCode: StatusCodes.Status409Conflict),
        _ => TypedResults.Problem("Error inesperado.", statusCode: StatusCodes.Status500InternalServerError)
    };
}

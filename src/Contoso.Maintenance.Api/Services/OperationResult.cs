namespace Contoso.Maintenance.Api.Services;

/// <summary>Tipo de error de negocio que puede devolver un servicio.</summary>
public enum ErrorKind
{
    None,
    NotFound,
    Validation,
    Conflict
}

/// <summary>Resultado de una operación de negocio, sin usar excepciones para el flujo normal.</summary>
public sealed record OperationResult<T>(T? Value, ErrorKind Error, string? Message)
{
    public bool IsSuccess => Error == ErrorKind.None;

    public static OperationResult<T> Success(T value) => new(value, ErrorKind.None, null);

    public static OperationResult<T> NotFound(string message) => new(default, ErrorKind.NotFound, message);

    public static OperationResult<T> Invalid(string message) => new(default, ErrorKind.Validation, message);

    public static OperationResult<T> Conflict(string message) => new(default, ErrorKind.Conflict, message);
}

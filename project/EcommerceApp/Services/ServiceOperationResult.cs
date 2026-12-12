namespace EcommerceApp.Services;

public enum ServiceFailureKind
{
    None,
    Validation,
    Conflict,
    NotFound
}

public sealed record ServiceError(string Field, string Message, bool IsConflict = false);

public sealed record ServiceOperationResult<T>(
    ServiceFailureKind Failure,
    T? Value,
    IReadOnlyList<ServiceError> Errors)
{
    public bool Succeeded => Failure == ServiceFailureKind.None;

    public static ServiceOperationResult<T> Success(T value) =>
        new(ServiceFailureKind.None, value, Array.Empty<ServiceError>());

    public static ServiceOperationResult<T> Validation(params ServiceError[] errors) =>
        new(ServiceFailureKind.Validation, default, errors);

    public static ServiceOperationResult<T> Conflict(string message, string field = "") =>
        new(
            ServiceFailureKind.Conflict,
            default,
            new[] { new ServiceError(field, message) });

    public static ServiceOperationResult<T> NotFound() =>
        new(ServiceFailureKind.NotFound, default, Array.Empty<ServiceError>());
}

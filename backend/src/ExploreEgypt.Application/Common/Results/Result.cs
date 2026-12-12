
namespace ExploreEgypt.Application.Common.Results;

/// <summary>
/// Represents the result of an application operation.
/// </summary>
/// <typeparam name="T">The type of data returned by the operation.</typeparam>
public sealed class Result<T>
{
    private Result(
        bool succeeded,
        string message,
        T? data,
        IReadOnlyList<string> errors,
        ResultErrorCode errorCode)
    {
        Succeeded = succeeded;
        Message = message;
        Data = data;
        Errors = errors;
        ErrorCode = errorCode;
    }

    /// <summary>
    /// Gets a value indicating whether the operation succeeded.
    /// </summary>
    public bool Succeeded { get; }

    /// <summary>
    /// Gets the message describing the operation result.
    /// </summary>
    public string Message { get; }

    /// <summary>
    /// Gets the data returned by the operation.
    /// </summary>
    public T? Data { get; }

    /// <summary>
    /// Gets the errors returned when the operation fails.
    /// </summary>
    public IReadOnlyList<string> Errors { get; }

    /// <summary>
    /// Gets the error category associated with the operation result.
    /// </summary>
    public ResultErrorCode ErrorCode { get; }

    /// <summary>
    /// Creates a successful operation result.
    /// </summary>
    /// <param name="data">The data returned by the operation.</param>
    /// <param name="message">The success message.</param>
    /// <returns>A successful result containing the specified data.</returns>
    public static Result<T> Success(
        T data,
        string message = "Operation completed successfully.")
    {
        return new Result<T>(
            true,
            message,
            data,
            Array.Empty<string>(),
            ResultErrorCode.None);
    }

    /// <summary>
    /// Creates a failed operation result.
    /// </summary>
    /// <param name="message">The failure message.</param>
    /// <param name="errors">Additional error details.</param>
    /// <param name="errorCode">The category of the failure.</param>
    /// <returns>A failed result containing the specified errors.</returns>
    public static Result<T> Failure(
        string message,
        IEnumerable<string>? errors = null,
        ResultErrorCode errorCode = ResultErrorCode.Validation)
    {
        return new Result<T>(
            false,
            message,
            default,
            errors?.ToArray() ?? Array.Empty<string>(),
            errorCode);
    }
}

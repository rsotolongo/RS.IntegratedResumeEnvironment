namespace RS.IntegratedResumeEnvironment.Domain.Common;

/// <summary>
/// Outcome of an operation: a value or an error.
/// </summary>
/// <typeparam name="TValue">The success value.</typeparam>
/// <typeparam name="TError">The failure.</typeparam>
public sealed class Result<TValue, TError> : IFailable<Result<TValue, TError>>
    where TError : Error
{
    private Result(TValue? value, TError? error, bool isSuccess)
    {
        StoredValue = value;
        StoredError = error;
        IsSuccess = isSuccess;
    }

    /// <inheritdoc/>
    public bool IsSuccess { get; }

    /// <summary>
    /// Gets the value of a successful result.
    /// </summary>
    public TValue Value => IsSuccess ? StoredValue! : throw new InvalidOperationException("Failed result has no value.");

    /// <summary>
    /// Gets the error of a failed result.
    /// </summary>
    public TError Error => !IsSuccess ? StoredError! : throw new InvalidOperationException("Successful result has no error.");

    private TValue? StoredValue { get; }

    private TError? StoredError { get; }

    /// <summary>
    /// Converts a value to a successful result.
    /// </summary>
    /// <param name="value">The value.</param>
    public static implicit operator Result<TValue, TError>(TValue value) => FromTValue(value);

    /// <summary>
    /// Converts an error to a failed result.
    /// </summary>
    /// <param name="error">The error.</param>
    public static implicit operator Result<TValue, TError>(TError error) => FromTError(error);

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The result.</returns>
    public static Result<TValue, TError> Success(TValue value)
    {
        return new Result<TValue, TError>(value, error: null, isSuccess: true);
    }

    /// <inheritdoc/>
    public static Result<TValue, TError> Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        if (error is not TError typed)
        {
            throw new InvalidCastException($"Error '{error.Code}' is not a {typeof(TError).Name}.");
        }

        return new Result<TValue, TError>(value: default, error: typed, isSuccess: false);
    }

    /// <summary>
    /// Creates a successful result from a value.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The result.</returns>
    public static Result<TValue, TError> FromTValue(TValue value)
    {
        return Success(value);
    }

    /// <summary>
    /// Creates a failed result from an error.
    /// </summary>
    /// <param name="error">The error.</param>
    /// <returns>The result.</returns>
    public static Result<TValue, TError> FromTError(TError error)
    {
        return new Result<TValue, TError>(value: default, error: error, isSuccess: false);
    }
}

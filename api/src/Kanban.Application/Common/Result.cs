namespace Kanban.Application.Common;

public enum ErrorType
{
    None,
    NotFound,
    Validation,
    Conflict
}

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Value { get; private set; }
    public ErrorType Error { get; private set; }
    public string? Message { get; private set; }

    private Result() { }

    public static Result<T> Success(T value)
    {
        return new Result<T>
        {
            IsSuccess = true,
            Value = value,
            Error = ErrorType.None
        };
    }

    public static Result<T> Failure(ErrorType error, string message)
    {
        if (error == ErrorType.None)
            throw new ArgumentException("A failure must have an error type.", nameof(error));

        return new Result<T>
        {
            IsSuccess = false,
            Error = error,
            Message = message
        };
    }
}
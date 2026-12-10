namespace ServiceDesk.Api.Common;
public class Result<T>
{
    public bool IsSuccess { get; private init; }

    public T? Data { get; private init; }

    public string? ErrorCode { get; private init; }

    private Result() { }

    public static Result<T> Success(T data)
    {
        return new Result<T>
        {
            IsSuccess = true,
            Data = data
        };
    }

    public static Result<T> Failure(string errorCode)
    {
        return new Result<T>
        {
            IsSuccess = false,
            ErrorCode = errorCode
        };
    }
}
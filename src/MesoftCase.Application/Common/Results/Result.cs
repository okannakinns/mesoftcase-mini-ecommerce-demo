namespace MesoftCase.Application.Common.Results;

public class Result
{
    protected Result(bool isSuccess, Error error, string message)
    {
        if (isSuccess && error != Error.None)
        {
            throw new InvalidOperationException("Successful results cannot contain an error.");
        }

        if (!isSuccess && error == Error.None)
        {
            throw new InvalidOperationException("Failed results must contain an error.");
        }

        IsSuccess = isSuccess;
        Error = error;
        Message = message;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public string Message { get; }

    public string? ErrorCode => IsFailure ? Error.Code : null;

    public Error Error { get; }

    public static Result Success(string message = "")
    {
        return new Result(true, Error.None, message);
    }

    public static Result Failure(Error error)
    {
        return new Result(false, error, error.Message);
    }

    public static Result Failure(string message, string errorCode = "")
    {
        return Failure(new Error(errorCode, MesoftCase.Application.Common.Messages.MessageType.None, message));
    }
}

public sealed class Result<T> : Result
{
    private readonly T? _data;

    private Result(T data, string message)
        : base(true, Error.None, message)
    {
        _data = data;
    }

    private Result(Error error)
        : base(false, error, error.Message)
    {
    }

    public T Data => IsSuccess
        ? _data!
        : throw new InvalidOperationException("Cannot read the data of a failed result.");

    public static Result<T> Success(T data, string message = "")
    {
        return new Result<T>(data, message);
    }

    public static new Result<T> Failure(Error error)
    {
        return new Result<T>(error);
    }

    public static new Result<T> Failure(string message, string errorCode = "")
    {
        return Failure(new Error(errorCode, MesoftCase.Application.Common.Messages.MessageType.None, message));
    }
}

using TodoApp.Domain.Enums;

namespace TodoApp.Domain.Validation;

public sealed class ResponseResult
{
    public ResponseResultType Type { get; }
    public string Message { get; }
    public bool IsSuccess => Type == ResponseResultType.Success;

    private ResponseResult(ResponseResultType type, string message)
    {
        Type = type;
        Message = message;
    }

    public static ResponseResult Success(string message) => new(ResponseResultType.Success, message);

    public static ResponseResult Error(ResponseResultType type, string message) => new(type, message);

    public static ResponseResult FromRepository(ResponseResultType repositoryResult, string successMessage) =>
        repositoryResult switch
        {
            ResponseResultType.Success => Success(successMessage),
            ResponseResultType.NoChanges => Error(repositoryResult, "No changes were made."),
            ResponseResultType.DatabaseError => Error(repositoryResult, "A database error occurred."),
            _ => Error(repositoryResult, "An unexpected error occurred.")
        };
}

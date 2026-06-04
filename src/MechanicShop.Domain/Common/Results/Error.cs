namespace MechanicShop.Domain.Common.Results;

public readonly record struct Error
{
    public string Code { get;}
    public string Description { get; }
    public ErrorType Type { get; }

    private Error(string code, string description, ErrorType type)
    {
        Code = code;
        Description = description;
        Type = type;
    }

    public static Error Failure(string code, string description) =>
        new(code, description, ErrorType.Failure);
    public static Error Unexpected(string code, string description) =>
        new(code, description, ErrorType.Unexpected);
    public static Error Validation(string code, string description) =>
        new(code, description, ErrorType.Validation);
    public static Error Conflict(string code, string description) =>
        new(code, description, ErrorType.Conflict);
    public static Error NotFound(string code, string description) =>
        new(code, description, ErrorType.NotFound);
    public static Error UnAuthorized(string code, string description) =>
        new(code, description, ErrorType.UnAuthorized);
    public static Error Forbidden(string code, string description) =>
        new(code, description, ErrorType.Forbidden);
}
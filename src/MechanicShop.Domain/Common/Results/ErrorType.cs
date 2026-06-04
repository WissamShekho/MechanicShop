namespace MechanicShop.Domain.Common.Results;

public enum ErrorType
{
    Failure,
    Unexpected,
    Validation,
    Conflict,
    NotFound,
    UnAuthorized,
    Forbidden
}
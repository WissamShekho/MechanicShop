namespace MechanicShop.Domain.Common.Results.Interfaces;

public interface IResult
{
    bool IsSuccess { get; }
    bool IsError { get; }
    List<Error> Errors { get; }
    Error TopError { get; }

}

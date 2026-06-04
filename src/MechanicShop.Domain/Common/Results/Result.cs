using MechanicShop.Domain.Common.Results.Interfaces;

namespace MechanicShop.Domain.Common.Results;


public sealed class Result<T> : IResult
{
    private T? _value { get; }
    private List<Error>? _errors { get; }
    public bool IsSuccess => _errors is null;
    public bool IsError => !IsSuccess;

    private Result(T value)
    {
        _value = value;
    }

    private Result(Error error)
    {
        _errors = [error];
    }

    private Result(List<Error> errors)
    {
        if (errors is null || errors.Count == 0)
            throw new ArgumentNullException(nameof(errors), "Cannot create an empty list of errors");

        _errors = errors;
    }

    public List<Error> Errors => _errors ?? [];
    public T Value => _value ?? default!;
    public Error TopError => (_errors?.Count > 0) ? _errors[0] : default;


    public static Result<T> Success(T value) =>
        new(value);

    public static Result<T> Failure(Error error) =>
        new(error);

    public static Result<T> Failure(List<Error> errors) =>
        new(errors);

    public static implicit operator Result<T>(List<Error> errors) => new(errors);
    public static implicit operator Result<T>(Error error) => new(error);
    public static implicit operator Result<T>(T value) => new(value);
}
using FluentValidation;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Common.Results.Interfaces;
using MediatR;

namespace MechanicShop.Application.common.Behaviors;


public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
: IPipelineBehavior<TRequest, TResponse>
where TRequest : IRequest<TResponse>
where TResponse : IResult
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next(cancellationToken);

        var validationContext = new ValidationContext<TRequest>(request);
        var validationResults = await Task.WhenAll(validators.Select(v => v.ValidateAsync(validationContext, cancellationToken)));

        var errors = validationResults.SelectMany(vr => vr.Errors);

        if (errors.Any())
            return (dynamic) errors.Select(e => Error.Validation(e.PropertyName, e.ErrorMessage)).ToList();

        return await next(cancellationToken);
    }
}
using FluentValidation;
using MediatR;

namespace SkipLine.Services.Product.Application.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators
) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            // Eğer bu istek için tanımlanmış bir Validator yoksa devam et
            if (!validators.Any())
                return await next(cancellationToken);

            var context = new ValidationContext<TRequest>(request);

            // Tüm validator'ları asenkron çalıştır
            var validationResults = await Task.WhenAll(
                validators.Select(v => v.ValidateAsync(context, cancellationToken))
            );

            // Hataları topla
            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            // Hata varsa FluentValidation'ın kendi ValidationException'ını fırlat
            if (failures.Count != 0)
                throw new ValidationException(failures);

            // Hata yoksa akışa devam et (Handler çalışsın)
            return await next(cancellationToken);
        }
    }
}
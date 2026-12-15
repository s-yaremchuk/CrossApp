using FluentValidation;

namespace Api;

public sealed record BookRequest(string Id, string Isbn, string Title, int Year, bool IsIssued = false);

public sealed class BookRequestValidator : AbstractValidator<BookRequest>
{
    public BookRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Isbn).NotEmpty();
        RuleFor(x => x.Title).NotEmpty();
        RuleFor(x => x.Year).InclusiveBetween(1450, DateTime.Today.Year);
    }
}

public sealed class ValidationFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var input = context.Arguments.OfType<BookRequest>().First();
        var result = new BookRequestValidator().Validate(input);
        if (!result.IsValid)
            return Results.ValidationProblem(result.Errors.GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
        return await next(context);
    }
}

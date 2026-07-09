using FluentValidation;

namespace NelerOluyor.Backend.Middlewares.Filters;

public class ValidationFilter<T> : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var validator = context.HttpContext.RequestServices.GetService<IValidator<T>>();
        if (validator == null)
        {
            return await next(context);
        }

        T? argument = default;
        for (var i = 0; i < context.Arguments.Count; i++)
        {
            if (context.Arguments[i] is not T validArg) continue;
            argument = validArg;
            break;
        }

        if (argument == null)
        {
            return await next(context);
        }

        var validationResult = await validator.ValidateAsync(argument);

        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary(),
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        return await next(context);
    }
}
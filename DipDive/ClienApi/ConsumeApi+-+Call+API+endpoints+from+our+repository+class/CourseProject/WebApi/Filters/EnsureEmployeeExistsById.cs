using WebApi.Models;

namespace WebApi.Filters
{
    public class EnsureEmployeeExistsById : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var employeesRepository = context.HttpContext.RequestServices.GetRequiredService<IEmployeesRepository>();
            var id = context.GetArgument<int>(1);
            if (!employeesRepository.EmployeeExists(id))
            {
                return Microsoft.AspNetCore.Http.Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    {"id", new[] { $"Employee doesn't exist, id: {id}" } }
                },
                statusCode: 404);
            }
            return await next(context);
        }
    }
}

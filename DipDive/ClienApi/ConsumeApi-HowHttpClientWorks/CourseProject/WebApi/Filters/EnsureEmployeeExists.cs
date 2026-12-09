using WebApi.Models;

namespace WebApi.Filters
{
    public class EnsureEmployeeExists : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var employeesRepository = context.HttpContext.RequestServices.GetRequiredService<IEmployeesRepository>();
            var employee = context.Arguments.OfType<Employee>().FirstOrDefault();
            if (employee is null)
            {
                return Microsoft.AspNetCore.Http.Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    {"id", new[] { $"Employee is not provided or doesn't exist." } }
                },
                statusCode: 404);
            }
            return await next(context);
        }
    }
}

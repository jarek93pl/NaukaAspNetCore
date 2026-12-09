using WebApi.Models;

namespace WebApi.Filters
{
    public class EmployeeUpdateFilter : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var id = context.GetArgument<int>(1);
            var employee = context.GetArgument<Employee>(2);

            if (id != employee.Id)
            {
                return Microsoft.AspNetCore.Http.Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    {"id", new[] { "Employee id is not the same as id." } }
                },
                statusCode: 400);
            }

            return await next(context);
        }    
    }
}

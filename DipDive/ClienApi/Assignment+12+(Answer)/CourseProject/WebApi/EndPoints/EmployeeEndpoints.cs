using WebApi.Filters;
using WebApi.Models;

namespace WebApi.Endpoints
{
    public static class EmployeeEndpoints
    {
        public static void MapEmployeeEndpoints(this WebApplication app)
        {   
            var group = app.MapGroup("/employees");

            group.MapGet("/", GetAll);
            group.MapGet("/{id:int}", GetById).AddEndpointFilter<EnsureEmployeeExistsById>();
            group.MapPost("/", Create).AddEndpointFilter<EnsureEmployeeExists>();
            group.MapPut("/{id:int}", Update)
                .AddEndpointFilter<EnsureEmployeeExists>()
                .AddEndpointFilter<EnsureEmployeeExistsById>()
                .AddEndpointFilter<EmployeeUpdateFilter>();

            group.MapDelete("/{id:int}", Delete).AddEndpointFilter<EnsureEmployeeExistsById>();
        }


        private static IResult GetAll(IEmployeesRepository employeesRepository)
        {
            var employees = employeesRepository.GetEmployees();
            return TypedResults.Ok(employees);
        }

        private static IResult GetById(IEmployeesRepository employeesRepository, int id)
        {
            var employee = employeesRepository.GetEmployeeById(id);
            return TypedResults.Ok(employee);
        }

        private static IResult Create(IEmployeesRepository employeesRepository, Employee employee)
        {            
            employeesRepository.AddEmployee(employee);
            return TypedResults.Created($"/employees/{employee.Id}", employee);
        }

        private static IResult Update(IEmployeesRepository employeesRepository, int id, Employee employee)
        {
            employeesRepository.UpdateEmployee(employee);
            return TypedResults.NoContent();                
        }

        private static IResult Delete(IEmployeesRepository employeesRepository, int id)
        {
            var employee = employeesRepository.GetEmployeeById(id);
            employeesRepository.DeleteEmployee(employee);
            
            return TypedResults.Ok(employee);
        }
    }
}

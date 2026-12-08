using Microsoft.AspNetCore.Http.HttpResults;
using WebApi.Models;
using WebApi.Results;

namespace WebApi.Endpoints
{
    public static class EmployeeEndpoints
    {
        public static void MapEmployeeEndpoints(this WebApplication app)
        {   
            var group = app.MapGroup("/employees");

            group.MapGet("/", GetAll);
            group.MapGet("/{id:int}", GetById);
            group.MapPost("/", Create);
            group.MapPut("/{id:int}", Update);
            group.MapDelete("/{id:int}", Delete);
        }


        private static IResult GetAll()
        {
            var employees = EmployeesRepository.GetEmployees();
            return TypedResults.Ok(employees);
        }

        private static IResult GetById(int id)
        {
            var employee = EmployeesRepository.GetEmployeeById(id);
            return employee is not null
                ? TypedResults.Ok(employee)
                : Microsoft.AspNetCore.Http.Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    {"id", new[] { $"Employee with the id {id} doesn't exist." } }
                },
                statusCode: 404);
        }

        private static IResult Create(Employee employee)
        {
            if (employee is null || employee.Id < 0)
            {
                return Microsoft.AspNetCore.Http.Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    {"id", new[] { "Employee is not provided or is not valid." } }
                },
                statusCode: 400);
            }
            EmployeesRepository.AddEmployee(employee);
            return TypedResults.Created($"/employees/{employee.Id}", employee);
        }

        private static IResult Update(int id, Employee employee)
        {
            if (id != employee.Id)
            {
                return Microsoft.AspNetCore.Http.Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    {"id", new[] { "Employee id is not the same as id." } }
                },
                statusCode: 400);
            }
            return EmployeesRepository.UpdateEmployee(employee)
                ? TypedResults.NoContent()
                : Microsoft.AspNetCore.Http.Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    {"id", new[] { "Employee doesn't exist." } }
                },
                statusCode: 404);
        }

        private static IResult Delete(int id)
        {
            var employee = EmployeesRepository.GetEmployeeById(id);
            return EmployeesRepository.DeleteEmployee(employee)
                ? TypedResults.Ok(employee)
                : Microsoft.AspNetCore.Http.Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    {"id", new[] { $"Employee with the id {id} doesn't exist." } }
                },
                statusCode: 404);
        }
    }
}

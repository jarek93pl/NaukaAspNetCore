using Asp.Versioning.Builder;
using Microsoft.AspNetCore.Http.HttpResults;
using WebApi.Filters;
using WebApi.Models;
using WebApi.Results;

namespace WebApi.Endpoints
{
    public static class DepartmentEndpoints
    {
        public static void MapDepartmentEndpoints(this WebApplication app, ApiVersionSet apiVersionSet)
        {
            var group = app.MapGroup("/departments")
                .WithApiVersionSet(apiVersionSet);

            group.MapGet("/search/{filter?}", GetDepartments)
                .MapToApiVersion(1)  
                .WithGroupName("v1")
                .WithTags("Departments");

            group.MapGet("/search/{filter?}", GetDepartmentsV2)
                .MapToApiVersion(2)                
                .WithGroupName("v2")
                .WithTags("Departments");

            group.MapGet("/{id:int}/exists", DepartmentExists)
                .WithTags("Departments");

            group.MapGet("/{id:int}", GetDepartmentById)
                .AddEndpointFilter<EnsureDepartmentExistsFilter>()
                .WithTags("Departments");

            group.MapPost("/", CreateDepartment)
                .AddEndpointFilter<DepartmentCreateFilter>()
                .WithTags("Departments")
                .WithSummary("Creates a new department.")
                .WithDescription("Creates a new department with the specified details.");

            group.MapPut("/{id:int}", UpdateDepartment)
                .AddEndpointFilter<EnsureDepartmentExistsFilter>()
                .AddEndpointFilter<DepartmentUpdateFilter>()
                .WithTags("Departments");

            group.MapDelete("/{id:int}", DeleteDepartment)
                .AddEndpointFilter<EnsureDepartmentExistsFilter>()
                .WithTags("Departments")
                .Produces(StatusCodes.Status404NotFound);
        }

        private static Ok<List<Department>> GetDepartments(string? filter, IDepartmentsRepository departmentsRepository)
        {
            Console.WriteLine("GetDepartmentsV1 called");

            var departments = departmentsRepository.GetDepartments(filter);
            return TypedResults.Ok(departments);
        }

        private static Ok<List<Department>> GetDepartmentsV2(string? filter, IDepartmentsRepository departmentsRepository)
        {
            Console.WriteLine("GetDepartmentsV2 called");

            var departments = departmentsRepository.GetDepartments(filter);
            return TypedResults.Ok(departments);
        }

        private static Ok<bool> DepartmentExists(int id, IDepartmentsRepository departmentsRepository)
        {
            var exists = departmentsRepository.DepartmentExists(id);
            return TypedResults.Ok(exists);
        }

        private static Ok<Department> GetDepartmentById(int id, IDepartmentsRepository departmentsRepository)
        {
            var department = departmentsRepository.GetDepartmentById(id);
            return TypedResults.Ok(department);
        }

        private static Created<Department> CreateDepartment(Department department, IDepartmentsRepository departmentsRepository)
        {
            departmentsRepository.AddDepartment(department);
            return TypedResults.Created($"/departments/{department.Id}", department);
        }

        private static NoContent UpdateDepartment(int id, Department department, IDepartmentsRepository departmentsRepository)
        {
            departmentsRepository.UpdateDepartment(department);
            return TypedResults.NoContent();
        }

        private static Ok<Department> DeleteDepartment(int id, IDepartmentsRepository departmentsRepository)
        {
            var department = departmentsRepository.GetDepartmentById(id);
            departmentsRepository.DeleteDepartment(department);
            return TypedResults.Ok(department);
        }
    }
}
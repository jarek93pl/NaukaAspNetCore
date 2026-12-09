using Microsoft.AspNetCore.Http.HttpResults;
using WebApi.Filters;
using WebApi.Models;
using WebApi.Results;

namespace WebApi.Endpoints
{
    public static class DepartmentEndpoints
    {
        public static void MapDepartmentEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/departments");

            group.MapGet("/{filter?}", GetDepartments);

            group.MapGet("/{id:int}/exists", DepartmentExists);

            group.MapGet("/{id:int}", GetDepartmentById)
                .AddEndpointFilter<EnsureDepartmentExistsFilter>();

            group.MapPost("/", CreateDepartment)
                .AddEndpointFilter<DepartmentCreateFilter>();

            group.MapPut("/{id:int}", UpdateDepartment)
                .AddEndpointFilter<EnsureDepartmentExistsFilter>()
                .AddEndpointFilter<DepartmentUpdateFilter>();

            group.MapDelete("/{id:int}", DeleteDepartment)
                .AddEndpointFilter<EnsureDepartmentExistsFilter>();
        }

        private static Ok<List<Department>> GetDepartments(string? filter, IDepartmentsRepository departmentsRepository)
        {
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
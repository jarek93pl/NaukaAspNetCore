using WebApi.Endpoints;
using WebApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddValidation();
builder.Services.AddSingleton<IEmployeesRepository, EmployeesRepository>();
builder.Services.AddSingleton<IDepartmentsRepository, DepartmentsRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
}

app.UseStatusCodePages();

app.MapAppEndpoints();
app.MapEmployeeEndpoints();
app.MapDepartmentEndpoints();

app.Run();

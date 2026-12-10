using Polly;
using WebApp.Filters;
using WebApp.MessageHandlers;
using WebApp.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages().AddMvcOptions(options =>
{
    options.Filters.Add<WriteToConsoleResourceFilter>();
});

//builder.Services.AddSingleton<IDepartmentsRepository, DepartmentsRepository>();
//builder.Services.AddSingleton<IEmployeesRepository, EmployeesRepository>();

builder.Services.AddTransient<IDepartmentsApiRepository, DepartmentsApiRepository>();
builder.Services.AddTransient<IEmployeesApiRepository, EmployeesApiRepository>();
builder.Services.AddTransient<ValidateApiHeaderHandler>();

builder.Services.AddHttpClient("ApiEndpoints", (HttpClient client) =>
{
    client.BaseAddress = new Uri("http://localhost:5065/");    
})
//.AddHttpMessageHandler<ValidateApiHeaderHandler>()
.AddTransientHttpErrorPolicy(policy =>
{
    return policy.WaitAndRetryAsync(new[] 
    { 
        TimeSpan.FromMicroseconds(100),
        TimeSpan.FromMicroseconds(200),
        TimeSpan.FromMicroseconds(300)
    });
});

builder.Services.AddAuthentication("CookieScheme").AddCookie("CookieScheme", options =>
{
    options.Cookie.Name = "CookieScheme";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(5);
});

var app = builder.Build();

app.UseRouting();

app.MapStaticAssets();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}"
        );

    endpoints.MapRazorPages();
});

app.Run();

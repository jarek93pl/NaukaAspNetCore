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
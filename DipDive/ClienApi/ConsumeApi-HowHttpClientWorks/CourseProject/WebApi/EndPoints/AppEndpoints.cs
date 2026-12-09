using WebApi.Results;

namespace WebApi.Endpoints
{
    public static class AppEndpoints
    {
        public static void MapAppEndpoints(this WebApplication app)
        {
            app.MapGet("/", HtmlResult () =>
            {
                string html = "<h2>Welcome to our API</h2>" +
                              "Our API is used to learn ASP.NET CORE.";
                return new HtmlResult(html);
            });
        }
    }
}

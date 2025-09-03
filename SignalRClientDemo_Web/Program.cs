namespace SignalRClientDemo_Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();
            app.UseStaticFiles();
            //app.UseRouting();
            //最小API
            //app.MapGet("/weatherforecast", (HttpContext httpContext) => DateTime.Now);
            app.MapFallbackToFile("index.html");
            app.Run();
        }
    }
}
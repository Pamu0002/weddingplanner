using Ocelot.Middleware;
using Ocelot.DependencyInjection;
namespace APIGate
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
            builder.Services.AddOcelot(builder.Configuration);
            var app = builder.Build();

            app.UseOcelot();

            //app.MapGet("/", () => "Hello World!");

            app.Run();
        }
    }
}

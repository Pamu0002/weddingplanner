using GuestService0031.Data;
using Microsoft.EntityFrameworkCore;

namespace GuestService0033
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<GuestDbContext0031>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );

          
            builder.Services.AddControllers();
            builder.Services.AddHttpClient("ApiGateway", client =>
            {
                client.BaseAddress = new Uri("http://localhost:5262"); 
            });

           
            builder.Services.AddHttpClient();

        
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

       
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "GuestService0033 API V1");
                    c.RoutePrefix = string.Empty; 
                });
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}

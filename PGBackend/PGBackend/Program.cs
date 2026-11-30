
using Microsoft.EntityFrameworkCore;
using PGBackend.Repositories;
using PGBackend.Services;

namespace PGBackend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddHttpClient();
            builder.Services.AddLogging();
            builder.Services.AddPooledDbContextFactory<GymDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresDatabase")));
            builder.Services.AddScoped<IGymAttendanceRepository, GymAttendanceRepository>();
            builder.Services.AddHostedService<APIScanService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Biblioteca.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<BibliotecaAPIContext>(options =>
            // options.UseSqlServer(builder.Configuration.GetConnectionString("BibliotecaAPIContext") ?? throw new InvalidOperationException("Connection string 'BibliotecaAPIContext' not found."))
             //options.UseNpgsql(builder.Configuration.GetConnectionString("BibliotecaAPIContext.postgres") ?? throw new InvalidOperationException("Connection string 'BibliotecaAPIContext' not found."))
             options.UseNpgsql(builder.Configuration.GetConnectionString("BibliotecaAPIContext.render")?? throw new InvalidOperationException("Connection string 'BibliotecaAPIContext.render' not found."))
            //options.UseOracle(builder.Configuration.GetConnectionString("BibliotecaAPIContext.oracle") ?? throw new InvalidOperationException("Connection string 'BibliotecaAPIContext' not found."))
            //options.UseMySql(
            // builder.Configuration.GetConnectionString("BibliotecaAPIContext.mariadb") ?? throw new InvalidOperationException("Connection string 'BibliotecaAPIContext' not found."),
            //Microsoft.EntityFrameworkCore.ServerVersion.Parse("12.0.2-MariaDB"))  
            );


            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();   

            //Configure JSON options
            builder.Services
                .AddControllers()
                .AddNewtonsoftJson(
                options =>
                options.SerializerSettings.ReferenceLoopHandling
                = Newtonsoft.Json.ReferenceLoopHandling.Ignore
            );

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.UseSwagger();
            app.UseSwaggerUI();


            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

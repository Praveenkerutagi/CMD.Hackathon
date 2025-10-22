using CMD.Hackathon.Application.Mapping;
using CMD.Hackathon.Application.Services;
using CMD.Hackathon.Application.Exceptions;
using CMD.Hackathon.Infrastructure.Database;
using CMD.Hackathon.Infrastructure.Repositories;
using CMD.Hackathon.Infrastructure.Repositories.AdoNet;
using CMD.Hackathon.Infrastructure.Repositories.EFCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CMD.Hackathon.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // ---------------------------
            // Serilog configuration
            // ---------------------------
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("Project", "CMD.Hackathon")
                .Enrich.WithMachineName()
                .Enrich.WithThreadId()
                .WriteTo.Console()
                .WriteTo.File(
                    path: "Logs/log-.txt",
                    rollingInterval: RollingInterval.Day,
                    restrictedToMinimumLevel: LogEventLevel.Information,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Project} {SourceContext} {Message:lj} {Properties}{NewLine}{Exception}"
                )
                .CreateLogger();

            try
            {
                Log.Information("Starting web host");

                var builder = WebApplication.CreateBuilder(args);

                // replace default logger with Serilog
                builder.Host.UseSerilog();

                #region Services registration / DI

                // Controllers + JSON options
                builder.Services.AddControllers()
                    .AddJsonOptions(options =>
                    {
                        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                    });

                builder.Services.AddEndpointsApiExplorer();
                builder.Services.AddSwaggerGen();

                // AutoMapper
                builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

                // DbContext (SQL Server)
                builder.Services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlServer(builder.Configuration.GetConnectionString("HackathonDB"),
                        sqlOptions => sqlOptions.MigrationsAssembly("CMD.Hackathon.Infrastructure")));

                // Repositories
                // Default EF implementation
                builder.Services.AddScoped<IAppointmentRepository, AppointmentRepositoryEF>();
                builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
                builder.Services.AddScoped<IClinicRepository, ClinicRepository>();

                // ADO.NET repository (registered manually for later switching)
                builder.Services.AddScoped<AppointmentRepositoryAdo>(provider =>
                    new AppointmentRepositoryAdo(builder.Configuration.GetConnectionString("HackathonDB")));

                // Application services
                builder.Services.AddScoped<IAppointmentService, AppointmentService>();

                #endregion

                var app = builder.Build();

                // Ensure DB created & seeded
                using (var scope = app.Services.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    db.Database.EnsureCreated();
                }

                #region Middleware pipeline

                // Global exception handler should be very early in pipeline
                app.UseGlobalExceptionMiddleware();

                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }

                app.UseHttpsRedirection();
                app.UseAuthorization();
                app.MapControllers();

                #endregion

                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Host terminated unexpectedly");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    } 
}

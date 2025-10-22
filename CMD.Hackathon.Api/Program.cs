
using CMD.Hackathon.Application.Interfaces;
using CMD.Hackathon.Application.Mapping;
using CMD.Hackathon.Application.Services;
using CMD.Hackathon.Infrastructure.Persistence;
using CMD.Hackathon.Infrastructure.Repositories;
using CMD.Hackathon.Infrastructure.Repositories.EFCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace CMD.Hackathon.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // AutoMapper
            builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
            // mapping profile lives in Application project

            // DbContext - InMemory for Level 2 quick run
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase("CMDHackathonDB"));

            // Repositories (Infrastructure)
            builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IClinicRepository, ClinicRepository>();

            // Services (Application)
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();

            
            var app = builder.Build();

            // ensure DB seeded by forcing context creation
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Database.EnsureCreated(); // for InMemory this triggers OnModelCreating
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}

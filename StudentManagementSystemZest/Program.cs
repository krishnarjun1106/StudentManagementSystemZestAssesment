
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StudentManagementSystemZest.Data;
using StudentManagementSystemZest.Repositories;
using StudentManagementSystemZest.Repositories.Interfaces;
using StudentManagementSystemZest.Services;
using StudentManagementSystemZest.Services.Interfaces;
using System.Text;

namespace StudentManagementSystemZest
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //cors policy 
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAllOrigin", builder =>
                {
                    builder.WithOrigins("http://localhost:4200")
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
                });
            });



            // Add services to the container.

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
              options.UseSqlServer(builder.Configuration.GetConnectionString("WebApiDBConnection")));

            //registering repo and services for dependency injection
            builder.Services.AddScoped<IStudentRepository,StudentRepository>();
            builder.Services.AddScoped<Services.Interfaces.IStudentService, Services.StudentService>();


            builder.Services.AddScoped<IAuthRepository, AuthRepository>();
            builder.Services.AddScoped<IAuthService, AuthService>();

            // Register AutoMapper
            builder.Services.AddAutoMapper(typeof(Program));

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            // 1. Add Authentication Services
           builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8
                        .GetBytes(builder.Configuration.GetSection("Jwt:Key").Value!)),
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration.GetSection("Jwt:Issuer").Value,
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration.GetSection("Jwt:Audience").Value,
                    ValidateLifetime = true
                };
            });


            var app = builder.Build();

            // This puts our safety net right at the start of the response pipeline.
            app.UseMiddleware<StudentManagementSystemZest.Middleware.ExceptionMiddleware>();


              //enable cors
            app.UseCors("AllowAllOrigin");

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

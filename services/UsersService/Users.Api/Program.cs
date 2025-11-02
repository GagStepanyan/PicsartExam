using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Users.Application;
using Users.Application.Services;
using Users.Domain.Interfaces;
using Users.Infrastructure;
using Users.Infrastructure.Authentication;
using Users.Infrastructure.Repositories;

namespace Users.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
           
            builder.Services.AddAutoMapper(typeof(ApplicationAssemblyMarker));


            // ---------------- DB ----------------
            builder.Services.AddDbContext<AppUserDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("Database")));

            // ------------- Repositories ----------
            builder.Services.AddScoped<IUserRepository, UserRepository>();

            // ------------- Application Services ---
            builder.Services.AddScoped<AuthService>();

            // ------------- JWT Provider -----------
            builder.Services.AddScoped<IJwtProvider, JwtProvider>();

            // ------------- AutoMapper -------------
            builder.Services.AddAutoMapper(typeof(ApplicationAssemblyMarker));

            // ------------- Authentication ----------
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
                        )
                    };
                });

            // ------------- Authorization ------------
            builder.Services.AddAuthorization();

            // ------------- MVC + Swagger -------------
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Users Service API", Version = "v1" });

                // JWT authentication support in Swagger
                var jwtScheme = new OpenApiSecurityScheme
                {
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Description = "Enter your JWT token",
                    Reference = new OpenApiReference
                    {
                        Id = JwtBearerDefaults.AuthenticationScheme,
                        Type = ReferenceType.SecurityScheme
                    }
                };

                c.AddSecurityDefinition(jwtScheme.Reference.Id, jwtScheme);
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    { jwtScheme, Array.Empty<string>() }
                });
            });

            var app = builder.Build();

            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.Run();
        }
    }
}

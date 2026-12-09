using LeilaoRT.Api.Data;
using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Middleware;
using LeilaoRT.Api.Services;
using LeilaoRT.Api.Services.Interfaces;
using LeilaoRT.Domain.Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

namespace LeilaoRT.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            
            string? key = builder.Configuration["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(key))
                throw new InvalidOperationException("JWT Key is not configured.");
            string? issuer = builder.Configuration["Jwt:Issuer"];
            if (string.IsNullOrWhiteSpace(issuer))
                throw new InvalidOperationException("JWT Issuer is not configured.");
            string? audience = builder.Configuration["Jwt:Audience"];
            if (string.IsNullOrWhiteSpace(audience))
                throw new InvalidOperationException("JWT Audience is not configured.");
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);

            builder.Services
                .AddControllers()
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.InvalidModelStateResponseFactory = context =>
                    {
                        var errors = context.ModelState
                            .Where(x => x.Value!.Errors.Count > 0)
                            .ToDictionary(x => x.Key, x => x.Value!.Errors
                                .Select(e => e.ErrorMessage)
                                .ToArray());
                        var response = new ValidationErrorResponse
                        {
                            StatusCode = StatusCodes.Status400BadRequest,
                            Message = "Validation failed",
                            Errors = errors
                        };
                        return new BadRequestObjectResult(response);
                    };
                });
            builder.Services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = issuer,

                        ValidateAudience = true,
                        ValidAudience = audience,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

                        ValidateLifetime = true,

                        ClockSkew = TimeSpan.Zero
                    };
                    options.Events = new JwtBearerEvents
                    {
                        OnChallenge = async context =>
                        {
                            context.HandleResponse();

                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            context.Response.ContentType = "application/json";

                            ErrorResponse response = new ErrorResponse
                            {
                                StatusCode = StatusCodes.Status401Unauthorized,
                                Message = "Unauthorized"
                            };
                            
                            await context.Response.WriteAsJsonAsync(response);
                        },
                        OnForbidden = async context =>
                        {
                            context.Response.StatusCode = StatusCodes.Status403Forbidden;
                            context.Response.ContentType = "application/json";

                            ErrorResponse response = new ErrorResponse
                            {
                                StatusCode = StatusCodes.Status403Forbidden,
                                Message = "Forbidden"
                            };

                            await context.Response.WriteAsJsonAsync(response);
                        }
                    };
                });
            builder.Services.AddOpenApi();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<IAuctionService, AuctionService>();
            builder.Services.AddScoped<IItemService, ItemService>();
            builder.Services.AddScoped<IItemCostService, ItemCostService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddScoped<ITemporaryPasswordGenerator, TemporaryPasswordGenerator>();
            builder.Services.AddScoped<AdminSeeder>();
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped<PasswordHasher<User>>();
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "JWT Authorization header using the Bearer scheme."
                });

                options.AddSecurityRequirement(document =>
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference("bearer", document)] = []
                    });
            });

            var app = builder.Build();

            using (IServiceScope scope = app.Services.CreateScope())
            {
                AppDbContext dbContext =
                    scope.ServiceProvider.GetRequiredService<AppDbContext>();

                await dbContext.Database.MigrateAsync();

                AdminSeeder adminSeeder =
                    scope.ServiceProvider.GetRequiredService<AdminSeeder>();

                await adminSeeder.SeedAsync();
            }

            app.UseMiddleware<ExceptionMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            
            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseMiddleware<MustChangePasswordMiddleware>();

            app.UseAuthorization();

            app.MapControllers();

            await app.RunAsync();
        }
    }
}

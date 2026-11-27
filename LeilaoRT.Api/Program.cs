using LeilaoRT.Api.Data;
using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Middleware;
using LeilaoRT.Api.Services;
using LeilaoRT.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeilaoRT.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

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
            builder.Services.AddOpenApi();
            builder.Services.AddScoped<IAuctionService, AuctionService>();
            builder.Services.AddScoped<IItemService, ItemService>();
            builder.Services.AddScoped<IItemCostService, ItemCostService>();
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            app.UseMiddleware<ExceptionMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.MapControllers();

            app.Run();
        }
    }
}

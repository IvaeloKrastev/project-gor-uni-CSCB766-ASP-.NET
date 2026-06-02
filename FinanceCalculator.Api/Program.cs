using FinanceCalculator.Api.Mapping;
using FinanceCalculator.Application;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddCalculatorApplication();
builder.Services.AddAutoMapper(typeof(CalculatorMappingProfile));
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactClient", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "https://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        var isClientError = exception is ArgumentException or InvalidOperationException;

        context.Response.StatusCode = isClientError
            ? StatusCodes.Status400BadRequest
            : StatusCodes.Status500InternalServerError;

        await context.Response.WriteAsJsonAsync(new
        {
            message = isClientError
                ? exception?.Message
                : "An unexpected error occurred while calculating."
        });
    });
});

app.UseHttpsRedirection();
app.UseCors("ReactClient");
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.MapGet("/api/health", () => Results.Ok(new
{
    status = "Healthy",
    application = "Finance Calculator"
}));

app.Run();

public partial class Program;

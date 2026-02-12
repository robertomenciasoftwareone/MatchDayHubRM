using MatchDayHub.Infrastructure.DependencyInjection;
using MatchDayHub.Infrastructure.Data;
using MatchDayHub.Infrastructure.Middleware;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext with In-Memory database
builder.Services.AddDbContext<MatchDayHubDbContext>(options =>
    options.UseInMemoryDatabase("MatchDayHubDb"));

// Add services
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddApplicationServices();
builder.Services.AddLogging();

var app = builder.Build();

// Initialize database with seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MatchDayHubDbContext>();
    context.Database.EnsureCreated();
}

// Add Global Exception Middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "MatchDayHub API";
        options.Favicon = "/swagger-ui/favicon.svg";
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

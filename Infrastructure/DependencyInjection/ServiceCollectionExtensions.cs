namespace MatchDayHub.Infrastructure.DependencyInjection;

using Microsoft.Extensions.DependencyInjection;
using MatchDayHub.Domain.Ports;
using MatchDayHub.Infrastructure.Persistence;
using MatchDayHub.Application.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register repositories - EF Core (In-Memory Database)
        services.AddScoped<IMatchRepository, EfCoreMatchRepository>();
        services.AddScoped<IFootballPlayerRepository, EfCoreFootballPlayerRepository>();
        services.AddScoped<IProductRepository, EfCoreProductRepository>();

        // Register use cases - Match
        services.AddScoped<GetMatchByIdUseCase>();
        services.AddScoped<GetAllMatchesUseCase>();
        services.AddScoped<CreateMatchUseCase>();
        services.AddScoped<UpdateMatchUseCase>();
        services.AddScoped<DeleteMatchUseCase>();

        // Register use cases - FootballPlayer
        services.AddScoped<GetFootballPlayerByIdUseCase>();
        services.AddScoped<GetAllFootballPlayersUseCase>();
        services.AddScoped<CreateFootballPlayerUseCase>();
        services.AddScoped<UpdateFootballPlayerUseCase>();
        services.AddScoped<DeleteFootballPlayerUseCase>();

        // Register use cases - Product
        services.AddScoped<GetProductByIdUseCase>();
        services.AddScoped<GetAllProductsUseCase>();
        services.AddScoped<GetProductsByPlayerIdUseCase>();
        services.AddScoped<CreateProductUseCase>();
        services.AddScoped<UpdateProductUseCase>();
        services.AddScoped<DeleteProductUseCase>();

        return services;
    }
}

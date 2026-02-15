using CleanArchitectureRestaurant.Application.Interfaces;
using CleanArchitectureRestaurant.Infrastructure.Persistence;
using CleanArchitectureRestaurant.Infrastructure.Repository;
using CleanArchitectureRestaurant.Infrastructure.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitectureRestaurant.Infrastructure.Extensions;

public static class ServiceCollectionExtension
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("RestaurantsDb");
        services.AddDbContext<RestaurantDbContext>(options => options.UseSqlServer(connectionString));

        // Add restaurants into the Database.
        services.AddScoped<IRestaurantSeeder, RestaurantSeeder>();

        /* Connect the interface of the RestaurantRepository (= application layer) 
         * to the class of the implemented restaurant (= infrastructure layer),
           so the reference can be use in the RestaurantsController file of the presentation layer. */
        services.AddScoped<IRestaurantRepository, RestaurantRepository>();

        /*
         * In Program.cs bestaat RestaurantDbContext niet wanneer je 
         *  builder.services.AddDbContext<RestaurantDbContext>
         * gebruikt.
         * 
         * Hiervoor heb je een public extension method nodig van het type IServiceCollection, 
         * namelijk AddInfrastructure.
         */
    }
}

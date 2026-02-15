using CleanArchitectureRestaurant.Application.Interfaces;
using CleanArchitectureRestaurant.Domain.Entities;
using CleanArchitectureRestaurant.Infrastructure.Persistence;

namespace CleanArchitectureRestaurant.Infrastructure.Seeders
{
    internal class RestaurantSeeder(RestaurantDbContext restaurantDbContext) : IRestaurantSeeder
    {
        /// <summary>
        /// Add the restaurants for the first time. (When the Database table is empty.)
        /// </summary>
        /// <returns></returns>
        public async Task Seed()
        {
            if (await restaurantDbContext.Database.CanConnectAsync())
            {
                if (!restaurantDbContext.Restaurants.Any())
                {
                    var restaurants = GetRestaurants();
                    restaurantDbContext.Restaurants.AddRange(restaurants);
                    await restaurantDbContext.SaveChangesAsync();
                }
            }
        }

        private IEnumerable<Restaurant> GetRestaurants()
        {
            List<Restaurant> restaurants = [
                new()
            {
                Name = "KFC",
                Category = "Fast Food",
                Description =
                    "KFC (short for Kentury Fried Chicken) is an American fast food restaurant",
                ContactEmail = "contact@kfc.com",
                HasDelivery = true,
                Dishes =
                [
                    new()
                    {
                        Name = "Nashville Hot Chicken",
                        Description = "Nashville Hot Chicken (10 pcs.)",
                        Price = 10.30M,
                    },
                    new()
                    {
                        Name = "Chicken Nuggets",
                        Description = "Chicken Nuggets (5 pcs.)",
                        Price = 5.30M,
                    }
                ],
                Address = new ()
                {
                    City = "London",
                    Street = "Cork st 5",
                    PostalCode = "WC2N 5DU"
                }
            },
            new ()
            {
                Name = "Mc Donald",
                Category = "Fast Food",
                Description =
                    "McDonald's Corporation (McDonald's), incorporated on December 11, 1964",
                ContactEmail = "contact@mcdonalds.com",
                HasDelivery = true,
                Address = new ()
                {
                    City = "London",
                    Street = "Boost 193",
                    PostalCode = "W1F 85R"
                }
            }
            ];

            return restaurants;
        }
    }
}

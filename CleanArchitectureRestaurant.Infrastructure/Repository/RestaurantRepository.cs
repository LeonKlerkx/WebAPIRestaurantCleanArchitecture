using CleanArchitectureRestaurant.Application.Interfaces;
using CleanArchitectureRestaurant.Domain.Entities;
using CleanArchitectureRestaurant.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureRestaurant.Infrastructure.Repository
{
    internal class RestaurantRepository(RestaurantDbContext restaurantDbContext) : IRestaurantRepository
    {
        public async Task<Result<Restaurant>> AddRestaurant(Restaurant newRestaurant)
        {
            restaurantDbContext.Restaurants.Add(newRestaurant);
            await restaurantDbContext.SaveChangesAsync();
            return Result<Restaurant>.Success(newRestaurant, Result<Restaurant>.Codes.Created);
        }

        /// <summary>
        /// Haalt alle restaurants uit de Database.
        /// </summary>
        /// <returns>Alle restaurants die opgeslagen zijn in de <see cref="Result{T}">Result</see> klasse.</returns>
        public async Task<Result<List<Restaurant>>> GetRestaurants()
        {
            List<Restaurant> getRestaurants = await restaurantDbContext.Restaurants.ToListAsync();

            return Result<List<Restaurant>>.Success(getRestaurants);
        }

        public async Task<Result<Restaurant>> GetRestaurantById(int restaurantId)
        {
            Restaurant? getRestaurant = await restaurantDbContext.Restaurants.FindAsync(restaurantId);

            if (getRestaurant == null)
                return Result<Restaurant>.Failure("Het restaurant is niet gevonden");
            else
                return Result<Restaurant>.Success(getRestaurant);
        }

        public async Task<Result<Restaurant>> UpdateRestaurant(Restaurant updateRestaurant, int restaurantId)
        {
            var findRestaurant = await restaurantDbContext.Restaurants.FindAsync(restaurantId);

            if (findRestaurant == null)
                return Result<Restaurant>.Failure("Het geselecteerde restaurant bestaat niet.");

            if (updateRestaurant.Id != restaurantId)
                return Result<Restaurant>.Failure("Het gewijzigde restaurant komt niet overeen met de daadwerkelijke restaurant.");

            findRestaurant.Name = updateRestaurant.Name;
            findRestaurant.Description = updateRestaurant.Description;
            findRestaurant.Category = updateRestaurant.Category;
            findRestaurant.HasDelivery = updateRestaurant.HasDelivery;
            findRestaurant.ContactEmail = updateRestaurant.ContactEmail;
            findRestaurant.ContactNumber = updateRestaurant.ContactNumber;

            // When the Address property in the updated value is filled in.
            if (updateRestaurant.Address != null)
            {
                // Make a new instance when the address is null in de current row.
                if (findRestaurant.Address == null)
                    findRestaurant.Address = new();

                findRestaurant.Address.City = updateRestaurant.Address.City;
                findRestaurant.Address.Street = updateRestaurant.Address.Street;
                findRestaurant.Address.PostalCode = updateRestaurant.Address.PostalCode;
            }

            await restaurantDbContext.SaveChangesAsync();

            return Result<Restaurant>.Success(findRestaurant, Result<Restaurant>.Codes.Updated);
        }

        public async Task<Result<Restaurant>> DeleteRestaurant(int restaurantId)
        {
            var findRestaurant = await restaurantDbContext.Restaurants.FindAsync(restaurantId);

            if (findRestaurant == null)
                return Result<Restaurant>.Failure("Er is geen restaurant gevonden om te kunnen verwijderen.", Result<Restaurant>.Codes.NotFound);

            var findDishesRestaurant = await restaurantDbContext.Dishes
                .Where(dishes => dishes.RestaurantId == restaurantId)
                .FirstOrDefaultAsync();

            if (findDishesRestaurant != null)
                return Result<Restaurant>.Failure("Restaurant kan niet worden verwijderd, aangezien het restaurant dishes heeft.");

            restaurantDbContext.Restaurants.Remove(findRestaurant);
            await restaurantDbContext.SaveChangesAsync();

            return Result<Restaurant>.Success(findRestaurant, Result<Restaurant>.Codes.Deleted);
        }
    }
}

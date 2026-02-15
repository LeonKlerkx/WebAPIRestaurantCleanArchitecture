using CleanArchitectureRestaurant.Domain.Entities;

namespace CleanArchitectureRestaurant.Application.Interfaces;

public interface IRestaurantRepository
{
    Task<Result<Restaurant>> AddRestaurant(Restaurant newRestaurant);

    Task<Result<List<Restaurant>>> GetRestaurants();

    Task<Result<Restaurant>> GetRestaurantById(int restaurantId);

    Task<Result<Restaurant>> UpdateRestaurant(Restaurant updateRestaurant, int restaurantId);

    Task<Result<Restaurant>> DeleteRestaurant(int restaurantId);
}

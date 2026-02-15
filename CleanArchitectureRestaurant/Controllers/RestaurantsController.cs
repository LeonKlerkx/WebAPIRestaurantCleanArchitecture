using CleanArchitectureRestaurant.Application.Interfaces;
using CleanArchitectureRestaurant.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureRestaurant.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantsController : ApiControllerBase
    {
        private readonly IRestaurantRepository _restaurantRepository;

        public RestaurantsController(IRestaurantRepository restaurantRepository) =>
            _restaurantRepository = restaurantRepository;

        /// <summary>
        /// Add a restaurant into the Database through Clean Architecture.
        /// </summary>
        /// <param name="newRestaurant">The object which will be added.</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> AddRestaurant(Restaurant newRestaurant)
        {
            var addRestaurant = await _restaurantRepository.AddRestaurant(newRestaurant);

            return HandleResult(addRestaurant);
        }

        [HttpGet]
        public async Task<ActionResult> GetRestaurants()
        {
            // Vraagt alle restauranten via de Interface (application layer) op.
            Result<List<Restaurant>> result = await _restaurantRepository.GetRestaurants();

            return HandleResult(result);
        }

        [HttpGet("{restaurantId}")]
        public async Task<ActionResult> GetRestaurantById(int restaurantId)
        {
            var getRestaurant = await _restaurantRepository.GetRestaurantById(restaurantId);

            return HandleResult(getRestaurant);
        }

        [HttpPut("{restaurantId}")]
        public async Task<ActionResult> UpdateRestaurant(Restaurant updateRestaurant, int restaurantId)
        {
            var restaurantUpdated = await _restaurantRepository.UpdateRestaurant(updateRestaurant, restaurantId);

            return HandleResult(restaurantUpdated);
        }

        [HttpDelete("{restaurantId}")]
        public async Task<ActionResult> DeleteRestaurant(int restaurantId)
        {
            var restaurantDeleted = await _restaurantRepository.DeleteRestaurant(restaurantId);

            return HandleResult(restaurantDeleted);
        }

        /// <summary>
        /// Deze method heeft enkel het doel om de method
        /// <see cref="CleanArchitectureRestaurant.API.Exceptions.GlobalExceptionHandler.TryHandleAsync(HttpContext, Exception, CancellationToken)">TryHandleAsync</see>
        /// uit de klasse <see cref="CleanArchitectureRestaurant.API.Exceptions.GlobalExceptionHandler">GlobalExceptionHandler</see>
        /// te testen.
        /// </summary>
        /// <returns>Een throw Exception die als vangnet dient als een onverwachte fout optreedt (bijvoorbeeld Database offline, bug).</returns>
        /// <exception cref="Exception"></exception>
        [HttpGet("test")]
        public IActionResult Get()
        {
            throw new Exception("Dit is een test exception voor de GlobalExceptionHandler!");
        }
    }
}

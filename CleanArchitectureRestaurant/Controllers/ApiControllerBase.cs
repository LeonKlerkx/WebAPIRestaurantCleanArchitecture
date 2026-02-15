using CleanArchitectureRestaurant.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureRestaurant.Controllers
{
    [ApiController]
    public class ApiControllerBase : ControllerBase
    {
        /// <summary>
        /// Handel de aanvraag af.
        /// </summary>
        /// <typeparam name="T">Generieke Data klassen.</typeparam>
        /// <param name="result">De inhoud van de parameters van de klassen.</param>
        /// <returns>Geeft de correcte body aan de controller terug
        ///             op basis van wat als parameter wordt meegegeven.</returns>
        protected ActionResult HandleResult<T>(Result<T> result)
        {
            if (result == null)
                return NotFound();

            // CREATE operation
            if (result.IsSucces && result.Code == Result<T>.Codes.Created)
                return Created();

            // UPDATE & DELETE operation
            if (result.IsSucces &&
                (result.Code == Result<T>.Codes.Updated || result.Code == Result<T>.Codes.Deleted)
                )
                return NoContent();

            if (result.Code == Result<T>.Codes.NotFound)
                return NotFound(result.Error);

            if (result.IsSucces)
                return result.Value is null ? NotFound() : Ok(result.Value);

            return result.Error switch
            {
                "Not Found" => NotFound(result.Error),
                "Unauthorized" => Unauthorized(),
                _ => BadRequest(result.Error)
            };
        }
    }
}

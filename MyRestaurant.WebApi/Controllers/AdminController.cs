using Microsoft.AspNetCore.Mvc;
using MyRestaurant.BLL;
using MyRestaurant.Domain.DTOs.Meals;
using MyRestaurant.Framework.HttpContext;
using MyRestaurant.Framework.Querying;
using MyRestaurant.WebApi.Models;

namespace MyRestaurant.WebApi.Controllers
{
    [Route("api")]
    [ApiController]
    public class AdminController(IConfiguration configuration, IContextAccessor contextAccessor) : ApiControllerBase
    {
        [HttpPost("Meal/GetList")]
        public async Task<ActionResult<ResponseModel<IEnumerable<MealQueryResult>>>> GetMealsList(QueryParams queryParams, CancellationToken cancellationToken)
        {
            var applicationService = new ApplicationService(configuration.GetConnectionString("Restaurant") ?? throw new ArgumentNullException("Connection string is missing!"), contextAccessor);
            var data = await applicationService.GetMealsListAsync(queryParams, cancellationToken);
            return Respond(ResponseModel<IEnumerable<MealQueryResult>>.Ok(data));
        }
    }
}

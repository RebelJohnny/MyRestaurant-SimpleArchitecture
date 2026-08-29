using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using MyRestaurant.BLL;
using MyRestaurant.Domain.DTOs.MealPeriods.Commands;
using MyRestaurant.Domain.DTOs.MealPeriods.Queries;
using MyRestaurant.Domain.DTOs.Meals.Commands;
using MyRestaurant.Domain.DTOs.Meals.Queries;
using MyRestaurant.Domain.DTOs.Menus.Commands;
using MyRestaurant.Domain.DTOs.Menus.Queries;
using MyRestaurant.Domain.DTOs.Personnels.Commands;
using MyRestaurant.Domain.DTOs.Personnels.Queries;
using MyRestaurant.Framework.HttpContext;
using MyRestaurant.Framework.Querying;
using MyRestaurant.WebApi.Models;

namespace MyRestaurant.WebApi.Controllers
{
    [Route("api")]
    [ApiController]
    public class AdminController(IConfiguration configuration, IContextAccessor contextAccessor) : ApiControllerBase
    {
        private readonly ApplicationService applicationService = new(configuration.GetConnectionString("Restaurant") ?? throw new ArgumentNullException("Connection string is missing!"), contextAccessor);

        #region Meal
        [HttpPost("Meal")]
        public async Task<ActionResult<ResponseModel<MealDTO>>> CreateMealAsync(CreateMealCommand command, CancellationToken cancellationToken)
        {
            var data = await applicationService.CreateMealAsync(command, cancellationToken);
            if (!data.IsSuccess)
            {
                return Respond(data.Error!);
            }
            return Respond(ResponseModel<MealDTO>.Created(data.Value!));
        }
        [HttpPut("Meal/{id}")]
        public async Task<ActionResult<ResponseModel>> UpdateMealAsync(long id, UpdateMealCommand commmand, CancellationToken cancellationToken)
        {
            commmand.Id = id;
            var data = await applicationService.UpdateMealAsync(commmand, cancellationToken);
            if (!data.IsSuccess)
            {
                return Respond(data.Error!);
            }
            return Respond(ResponseModel.Ok());
        }
        [HttpDelete("Meal/{id}")]
        public async Task<ActionResult<ResponseModel>> DeleteMealAsync(long id, CancellationToken cancellationToken)
        {
            var data = await applicationService.DeleteMealAsync(id, cancellationToken);
            if (!data.IsSuccess)
            {
                return Respond(data.Error!);
            }
            return Respond(ResponseModel.NoContent());
        }
        [HttpPost("Meal/GetList")]
        public async Task<ActionResult<ResponseModel<IEnumerable<MealQueryResult>>>> GetMealsListAsync(QueryParams queryParams, CancellationToken cancellationToken)
        {
            var data = await applicationService.GetMealsListAsync(queryParams, cancellationToken);
            return Respond(ResponseModel<IEnumerable<MealQueryResult>>.Ok(data));
        }
        [HttpGet("Meal/{id}")]
        public async Task<ActionResult<ResponseModel<MealFormData>>> GetMealByIdAsync(long id, CancellationToken cancellationToken)
        {
            var data = await applicationService.GetMealByIdAsync(id, cancellationToken);
            return Respond(ResponseModel<MealFormData>.Ok(data));
        }
        [HttpGet("Meal")]
        public async Task<ActionResult<ResponseModel<IEnumerable<MealQueryResult>>>> GetAllMealsAsync(CancellationToken cancellationToken)
        {
            var data = await applicationService.GetAllMealsAsync(cancellationToken);
            return Respond(ResponseModel<IEnumerable<MealQueryResult>>.Ok(data));
        }
        #endregion
        #region MealPeriod
        [HttpPost("MealPeriod")]
        public async Task<ActionResult<ResponseModel<MealPeriodDTO>>> CreateMealPeriodAsync(CreateMealPeriodCommand command, CancellationToken cancellationToken)
        {
            var data = await applicationService.CreateMealPeriodAsync(command, cancellationToken);
            if (!data.IsSuccess)
            {
                return Respond(data.Error!);
            }
            return Respond(ResponseModel<MealPeriodDTO>.Created(data.Value!));
        }
        [HttpPut("MealPeriod/{id}")]
        public async Task<ActionResult<ResponseModel>> UpdateMealPeriodAsync(long id, UpdateMealPeriodCommand commmand, CancellationToken cancellationToken)
        {
            commmand.Id = id;
            var data = await applicationService.UpdateMealPeriodAsync(commmand, cancellationToken);
            if (!data.IsSuccess)
            {
                return Respond(data.Error!);
            }
            return Respond(ResponseModel.Ok());
        }
        [HttpDelete("MealPeriod/{id}")]
        public async Task<ActionResult<ResponseModel>> DeleteMealPeriodAsync(long id, CancellationToken cancellationToken)
        {
            var data = await applicationService.DeleteMealPeriodAsync(id, cancellationToken);
            if (!data.IsSuccess)
            {
                return Respond(data.Error!);
            }
            return Respond(ResponseModel.NoContent());
        }
        [HttpPost("MealPeriod/GetList")]
        public async Task<ActionResult<ResponseModel<IEnumerable<MealPeriodQueryResult>>>> GetMealPeriodsListAsync(QueryParams queryParams, CancellationToken cancellationToken)
        {
            var data = await applicationService.GetMealPeriodsListAsync(queryParams, cancellationToken);
            return Respond(ResponseModel<IEnumerable<MealPeriodQueryResult>>.Ok(data));
        }
        [HttpGet("MealPeriod/{id}")]
        public async Task<ActionResult<ResponseModel<MealPeriodQueryResult>>> GetMealPeriodByIdAsync(long id, CancellationToken cancellationToken)
        {
            var data = await applicationService.GetMealPeriodByIdAsync(id, cancellationToken);
            return Respond(ResponseModel<MealPeriodQueryResult>.Ok(data));
        }
        [HttpGet("MealPeriod")]
        public async Task<ActionResult<ResponseModel<IEnumerable<MealPeriodQueryResult>>>> GetAllMealPeriodsAsync(CancellationToken cancellationToken)
        {
            var data = await applicationService.GetAllMealPeriodsAsync(cancellationToken);
            return Respond(ResponseModel<IEnumerable<MealPeriodQueryResult>>.Ok(data));
        }

        [HttpPut("MealPeriod/Activate/{id}")]
        public async Task<ActionResult<ResponseModel>> ActivateMealPeriodAsync(long id, CancellationToken cancellationToken)
        {
            var data = await applicationService.ActivateMealPeriodAsync(id, cancellationToken);
            if (!data.IsSuccess)
            {
                return Respond(data.Error!);
            }
            return Respond(ResponseModel.Ok());
        }
        [HttpPut("MealPeriod/Deactivate/{id}")]
        public async Task<ActionResult<ResponseModel>> DeactivateMealPeriodAsync(long id, CancellationToken cancellationToken)
        {
            var data = await applicationService.DeactivateMealPeriodAsync(id, cancellationToken);
            if (!data.IsSuccess)
            {
                return Respond(data.Error!);
            }
            return Respond(ResponseModel.Ok());
        }
        #endregion
        #region Personnel
        [HttpPost("Personnel")]
        public async Task<ActionResult<ResponseModel<PersonnelDTO>>> CreatePersonnelAsync(CreatePersonnelCommand command, CancellationToken cancellationToken)
        {
            var data = await applicationService.CreatePersonnelAsync(command, cancellationToken);
            if (!data.IsSuccess)
            {
                return Respond(data.Error!);
            }
            return Respond(ResponseModel<PersonnelDTO>.Created(data.Value!));
        }
        [HttpPut("Personnel/{id}")]
        public async Task<ActionResult<ResponseModel>> UpdatePersonnelAsync(long id, UpdatePersonnelCommand commmand, CancellationToken cancellationToken)
        {
            commmand.Id = id;
            var data = await applicationService.UpdatePersonnelAsync(commmand, cancellationToken);
            if (!data.IsSuccess)
            {
                return Respond(data.Error!);
            }
            return Respond(ResponseModel.Ok());
        }
        [HttpDelete("Personnel/{id}")]
        public async Task<ActionResult<ResponseModel>> DeletePersonnelAsync(long id, CancellationToken cancellationToken)
        {
            var data = await applicationService.DeletePersonnelAsync(id, cancellationToken);
            if (!data.IsSuccess)
            {
                return Respond(data.Error!);
            }
            return Respond(ResponseModel.NoContent());
        }
        [HttpPost("Personnel/GetList")]
        public async Task<ActionResult<ResponseModel<IEnumerable<PersonnelQueryResult>>>> GetPersonnelsListAsync(QueryParams queryParams, CancellationToken cancellationToken)
        {
            var data = await applicationService.GetPersonnelsListAsync(queryParams, cancellationToken);
            return Respond(ResponseModel<IEnumerable<PersonnelQueryResult>>.Ok(data));
        }
        [HttpGet("Personnel/{id}")]
        public async Task<ActionResult<ResponseModel<PersonnelFormData>>> GetPersonnelByIdAsync(long id, CancellationToken cancellationToken)
        {
            var data = await applicationService.GetPersonnelByIdAsync(id, cancellationToken);
            return Respond(ResponseModel<PersonnelFormData>.Ok(data));
        }
        [HttpGet("Personnel")]
        public async Task<ActionResult<ResponseModel<IEnumerable<PersonnelQueryResult>>>> GetAllPersonnelsAsync(CancellationToken cancellationToken)
        {
            var data = await applicationService.GetAllPersonnelsAsync(cancellationToken);
            return Respond(ResponseModel<IEnumerable<PersonnelQueryResult>>.Ok(data));
        }
        [HttpGet("Personnel/Reserves/{id}")]
        public async Task<ActionResult<ResponseModel<IEnumerable<PersonnelReserveQueryResult>>>> GetPersonnelReservesAsync(long id, [FromQuery] GetPersonnelReservesQuery query, CancellationToken cancellationToken)
        {
            query.PersonnelId = id;
            var data = await applicationService.GetPersonnelReservesOnMealPeriodAsync(query, cancellationToken);
            return Respond(ResponseModel<IEnumerable<PersonnelReserveQueryResult>>.Ok(data));
        }
        [HttpPut("Personnel/Reserves/{id}")]
        public async Task<ActionResult<ResponseModel>> ReserveForPersonnelAsync(long id, ReserveForPersonnelCommand command, CancellationToken cancellationToken)
        {
            command.PersonnelId = id;
            var data = await applicationService.ReserveForPersonnelAsync(command, cancellationToken);
            if (!data.IsSuccess)
            {
                return Respond(data.Error!);
            }
            return Respond(ResponseModel.Ok());
        }
        [HttpPut("Personnel/Receive/{id}")]
        public async Task<ActionResult<ResponseModel>> ReceiveForPersonnelAsync(long id, ReceiveMealsCommand command, CancellationToken cancellationToken)
        {
            command.PersonnelId = id;
            var data = await applicationService.ReceiveMealsForPersonnelOnDayMealPeriodAsync(command, cancellationToken);
            if (!data.IsSuccess)
            {
                return Respond(data.Error!);
            }
            return Respond(ResponseModel.Ok());
        }
        #endregion
        #region Menu
        [HttpGet("Menu")]
        public async Task<ActionResult<ResponseModel<IEnumerable<MenuQueryResult>>>> GetMenuAsync([FromQuery] GetMenuQuery query, CancellationToken cancellationToken)
        {
            var data = await applicationService.GetMenuOnMealPeriodAsync(query, cancellationToken);
            return Respond(ResponseModel<IEnumerable<MenuQueryResult>>.Ok(data));
        }
        [HttpPut("Menu")]
        public async Task<ActionResult<ResponseModel>> UpdateMenuAsync(UpdateMenuOnDayCommand command, CancellationToken cancellationToken)
        {
            var data = await applicationService.UpdateMenuOnDayMealPeriodAsync(command, cancellationToken);
            if (!data.IsSuccess)
            {
                return Respond(data.Error!);
            }
            return Respond(ResponseModel.Ok());
        }
        [HttpGet("Menu/Day")]
        public async Task<ActionResult<ResponseModel<IEnumerable<MenuDayMealDTO>>>> GetMealsForDayMealPeriodAsync([FromQuery]GetMealsForDayMealPeriodQuery query, CancellationToken cancellationToken)
        {
            var data = await applicationService.GetMealsForDayMealPeriodAsync(query, cancellationToken);
            return Respond(ResponseModel<IEnumerable<MenuDayMealDTO>>.Ok(data));
        }
        #endregion
    }
}

using MyRestaurant.DAL;
using MyRestaurant.DAL.Connection;
using MyRestaurant.Domain.DTOs.Meals;
using MyRestaurant.Framework.HttpContext;
using MyRestaurant.Framework.Querying;

namespace MyRestaurant.BLL
{
    public class ApplicationService(string connectionString, IContextAccessor contextAccessor)
    {
        private readonly SqlConnectionFactory factory = new(connectionString);
        #region Meal
        public async Task<IEnumerable<MealQueryResult>> GetMealsListAsync(QueryParams queryParams, CancellationToken cancellationToken)
        {
            var repository = new Repository(factory);
            var result = await repository.GetMealsListAsync(queryParams, cancellationToken);
            contextAccessor.AddPaginationHeaders(result.PageMetaData);
            return result.Items;
        }
        #endregion
    }
}

namespace MyRestaurant.Domain.DTOs.Menus.Queries
{
    public sealed class GetMealsForDayMealPeriodQuery
    {
        public DateTimeOffset Date { get; set; }
        public long MealPeriodId { get; set; }
    }
}

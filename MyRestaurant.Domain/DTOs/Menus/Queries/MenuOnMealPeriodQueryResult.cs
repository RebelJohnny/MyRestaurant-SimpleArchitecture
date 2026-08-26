namespace MyRestaurant.Domain.DTOs.Menus.Queries
{
    public class MenuOnMealPeriodQueryResult
    {
        public DateTimeOffset Date { get; set; }
        public long MealId { get; set; }
        public string MealName { get; set; }
        public short MealType { get; set; }
    }
}

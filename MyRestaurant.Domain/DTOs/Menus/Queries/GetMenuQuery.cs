namespace MyRestaurant.Domain.DTOs.Menus.Queries
{
    public sealed class GetMenuQuery
    {
        public long MealPeriodId { get; set; }
        public string Culture { get; set; }
        public int WeekDiff { get; set; }
    }
}

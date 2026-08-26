namespace MyRestaurant.Domain.DTOs.Menus.Queries
{
    public sealed class MenuQueryResult
    {
        public int DayOfWeek { get; set; }
        public DateTimeOffset Date { get; set; }
        public IEnumerable<MenuDayMealDTO> Meals { get; set; }
    }
}

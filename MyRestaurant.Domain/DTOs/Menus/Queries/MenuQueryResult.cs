namespace MyRestaurant.Domain.DTOs.Menus.Queries
{
    public sealed class MenuQueryResult
    {
        public int DayOfWeek => (int)Date.DayOfWeek;
        public DateTimeOffset Date { get; set; }
        public IEnumerable<MenuDayMealDTO> Meals { get; set; }
    }
}

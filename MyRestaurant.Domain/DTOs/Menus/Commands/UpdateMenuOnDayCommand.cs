namespace MyRestaurant.Domain.DTOs.Menus.Commands
{
    public sealed class UpdateMenuOnDayCommand
    {
        public DateTimeOffset Date { get; set; }
        public long MealPeriodId { get; set; }
        public List<long> MealIds { get; set; }
    }
}

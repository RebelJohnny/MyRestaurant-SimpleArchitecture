namespace MyRestaurant.Domain.DTOs.MealPeriods.Commands
{
    public sealed class CreateMealPeriodCommand
    {
        public string Name { get; set; }
        public int Time { get; set; }
    }
}

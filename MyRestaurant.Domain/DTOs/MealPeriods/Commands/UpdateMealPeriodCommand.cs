namespace MyRestaurant.Domain.DTOs.MealPeriods.Commands
{
    public sealed class UpdateMealPeriodCommand
    {
        public long Id { get; set; }
        public string Name{ get; set; }
        public int Time { get; set; }
    }
}

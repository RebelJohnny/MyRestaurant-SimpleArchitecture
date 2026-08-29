namespace MyRestaurant.Domain.DTOs.Personnels.Commands
{
    public sealed class ReceiveMealsCommand
    {
        public long PersonnelId { get; set; }
        public DateTimeOffset Date { get; set; }
        public long MealPeriodId { get; set; }
    }
}

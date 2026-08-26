namespace MyRestaurant.Domain.DTOs.MealPeriods.Commands
{
    public sealed record MealPeriodDTO
    {
        public required long Id { get; init; }
        public required string Name { get; init; }
        public required int Time { get; init; }
    }
}

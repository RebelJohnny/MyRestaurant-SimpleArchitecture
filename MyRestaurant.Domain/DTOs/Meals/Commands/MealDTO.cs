using MyRestaurant.Domain.Enums;

namespace MyRestaurant.Domain.DTOs.Meals.Commands
{
    public sealed record MealDTO
    {
        public required long Id { get; init; }
        public required string Name { get; init; }
        public required MealTypeEnum Type { get; init; }
    }
}

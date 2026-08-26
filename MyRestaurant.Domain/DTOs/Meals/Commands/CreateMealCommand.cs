using MyRestaurant.Domain.Enums;

namespace MyRestaurant.Domain.DTOs.Meals.Commands
{
    public sealed class CreateMealCommand
    {
        public string Name { get; set; }
        public MealTypeEnum Type { get; set; }
    }
}

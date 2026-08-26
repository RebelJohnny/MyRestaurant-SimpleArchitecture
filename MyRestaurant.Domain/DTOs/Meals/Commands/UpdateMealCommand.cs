using MyRestaurant.Domain.Enums;

namespace MyRestaurant.Domain.DTOs.Meals.Commands
{
    public sealed class UpdateMealCommand
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public MealTypeEnum Type { get; set; }
    }
}

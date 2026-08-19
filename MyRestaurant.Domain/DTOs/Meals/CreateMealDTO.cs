using MyRestaurant.Domain.Enums;

namespace MyRestaurant.Domain.DTOs.Meals
{
    public sealed class CreateMealDTO
    {
        public string Name { get; set; }
        public MealTypeEnum Type { get; set; }
    }
}

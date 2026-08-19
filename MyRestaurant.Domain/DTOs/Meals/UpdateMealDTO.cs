using MyRestaurant.Domain.Enums;

namespace MyRestaurant.Domain.DTOs.Meals
{
    public sealed class UpdateMealDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public MealTypeEnum Type { get; set; }
    }
}

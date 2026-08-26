using MyRestaurant.Domain.Enums;

namespace MyRestaurant.Domain.DTOs.Meals.Queries
{
    public sealed class MealFormData
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public MealTypeEnum Type { get; set; }
    }
}

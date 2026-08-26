using MyRestaurant.Domain.Enums;

namespace MyRestaurant.Domain.DTOs.Menus.Queries
{
    public sealed class MenuDayMealDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public MealTypeEnum Type { get; set; }
    }
}

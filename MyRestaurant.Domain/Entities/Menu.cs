using MyRestaurant.Domain.Entities.Abstracts;

namespace MyRestaurant.Domain.Entities
{
    public class Menu : AuditableEntity
    {
        public DateTimeOffset Date { get; set; }
        public long MealPeriodId { get; set; }
        public List<MenuMeal> Meals { get; set; }
        public byte[] RowVersion { get; set; }
    }

    public class MenuMeal : AuditableEntity
    {
        // Id is MealId
        public byte[] RowVersion { get; set; }
        public long MenuId { get; set; }
    }
}

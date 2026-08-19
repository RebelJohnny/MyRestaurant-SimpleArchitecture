using MyRestaurant.Domain.Entities.Abstracts;
using MyRestaurant.Domain.Enums;

namespace MyRestaurant.Domain.Entities
{
    public sealed class Meal : AuditableEntity
    {
        public string Name { get; set; }
        public MealTypeEnum Type { get; set; }
        public byte[] RowVersion { get; set; }
        public bool IsDeleted { get; set; }
    }
}

using MyRestaurant.Domain.Entities.Abstracts;

namespace MyRestaurant.Domain.Entities
{
    public sealed class MealPeriod : Entity
    {
        public string Name { get; set; }
        public int Time { get; set; }
        public bool IsActive { get; set; }
        public byte[] RowVersion { get; set; }
        public bool IsDeleted { get; set; }
    }
}

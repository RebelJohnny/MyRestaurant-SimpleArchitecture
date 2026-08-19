using MyRestaurant.Domain.Entities.Abstracts;

namespace MyRestaurant.Domain.Entities
{
    public class Personnel : AuditableEntity
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public List<PersonnelReserve> Reserves { get; set; }
        public byte[] RowVersion { get; set; }
        public bool IsDeleted { get; set; }
    }
    public class PersonnelReserve : AuditableEntity
    {
        public DateTimeOffset Date { get; set; }
        public long MealPeriodId { get; set; }
        public List<PersonnelReservedMeal> Meals { get; set; }
        public byte[] RowVersion { get; set; }
        public long PersonnelId { get; set; }
    }
    public class PersonnelReservedMeal : AuditableEntity
    {
        //Id is MealId
        public short Count { get; set; }
        public bool IsReceived { get; set; }
        public byte[] RowVersion { get; set; }
        public long PersonnelReserveId { get; set; }
    }
}

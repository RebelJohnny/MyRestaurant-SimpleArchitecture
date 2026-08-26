namespace MyRestaurant.Domain.Entities.Abstracts
{
    public abstract class AuditableEntity : Entity
    {

        public DateTimeOffset CreatedAt { get; set; }
        public long CreatedBy { get; set; }
        public DateTimeOffset? ModifedAt { get; set; }
        public long? ModifiedBy { get; set; }
    }
}

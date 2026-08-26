namespace MyRestaurant.Domain.DTOs.Meals.Queries
{
    public sealed class MealQueryResult
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public short Type { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}

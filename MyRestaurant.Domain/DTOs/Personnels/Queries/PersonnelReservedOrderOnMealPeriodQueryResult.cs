namespace MyRestaurant.Domain.DTOs.Personnels.Queries
{
    public sealed class PersonnelReservedOrderOnMealPeriodQueryResult
    {
        public DateTimeOffset Date { get; set; }
        public long MealId { get; set; }
        public short Count { get; set; }
        public string MealName { get; set; }
        public short MealType { get; set; }
    }
}

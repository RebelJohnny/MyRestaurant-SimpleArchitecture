namespace MyRestaurant.Domain.DTOs.Personnels.Queries
{
    public sealed class GetPersonnelReservesQuery
    {
        public long PersonnelId { get; set; }
        public long MealPeriodId { get; set; }
        public string Culture { get; set; }
        public int WeekDiff { get; set; }
    }
}

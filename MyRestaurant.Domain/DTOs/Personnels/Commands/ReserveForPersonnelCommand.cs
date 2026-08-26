namespace MyRestaurant.Domain.DTOs.Personnels.Commands
{
    public sealed class ReserveForPersonnelCommand
    {
        public long PersonnelId { get; set; }
        public long MealPeriodId { get; set; }
        public DateTimeOffset Date { get; set; }
        public List<ReservedMealForPersonnelDTO> Meals { get; set; }
    }
    public sealed class ReservedMealForPersonnelDTO
    {
        public long Id { get; set; }
        public short Count { get; set; } = 1;
    }
}

using MyRestaurant.Domain.Enums;

namespace MyRestaurant.Domain.DTOs.Personnels.Queries
{
    public sealed class PersonnelReserveQueryResult
    {
        public int DayOfWeek => (int)Date.DayOfWeek;
        public DateTimeOffset Date { get; set; }
        public IEnumerable<PersonnelReservedMealDTO> Meals { get; set; }
    }
    public sealed class PersonnelReservedMealDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public MealTypeEnum Type { get; set; }
        public int Count { get; set; }
    }
}

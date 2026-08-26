namespace MyRestaurant.Domain.DTOs.Personnels.Commands
{
    public sealed record PersonnelDTO
    {
        public required long Id { get; init; }
        public required string Code { get; init; }
        public required string Name { get; init; }
    }
}

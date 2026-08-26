namespace MyRestaurant.Domain.DTOs.Personnels.Commands
{
    public sealed class UpdatePersonnelCommand
    {
        public long Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
    }
}

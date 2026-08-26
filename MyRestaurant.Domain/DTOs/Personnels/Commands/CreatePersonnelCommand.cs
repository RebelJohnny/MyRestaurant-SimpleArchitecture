namespace MyRestaurant.Domain.DTOs.Personnels.Commands
{
    public sealed class CreatePersonnelCommand
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}

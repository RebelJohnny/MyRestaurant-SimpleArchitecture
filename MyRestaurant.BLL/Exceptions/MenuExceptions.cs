using MyRestaurant.Domain.Messages;
using MyRestaurant.Framework.Exceptions;

namespace MyRestaurant.BLL.Exceptions
{
    internal class MenuExceptions
    {
        public static Error MenuDateInThePast = new() { Title = RestaurantMessages.MenuExceptions_Title, Message = RestaurantMessages.MenuDateInThePast };
    }
}

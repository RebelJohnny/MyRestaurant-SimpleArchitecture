using MyRestaurant.Domain.Messages;
using MyRestaurant.Framework.Exceptions;

namespace MyRestaurant.BLL.Exceptions
{
    internal class GeneralExceptions
    {
        public static Error UnhandledException = new() { Title = RestaurantMessages.UnhandledException };
    }
}

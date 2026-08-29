using MyRestaurant.Domain.Messages;
using MyRestaurant.Framework.Exceptions;

namespace MyRestaurant.BLL.Exceptions
{
    internal class PersonnelExceptions
    {
        public static Error PersonnelCodeRequired = new() {
            Title = RestaurantMessages.PersonnelExceptions_Title, 
            Message = RestaurantMessages.PersonnelCodeRequired 
        };
        public static Error PersonnelNameRequired = new() { Title = RestaurantMessages.PersonnelExceptions_Title, Message = RestaurantMessages.PersonnelNameRequired };
        public static Error PersonnelCodeExists = new() { Title = RestaurantMessages.PersonnelExceptions_Title, Message = RestaurantMessages.PersonnelCodeExists };

        public static Error ReserveDateInThePast = new() { Title = RestaurantMessages.ReserveExceptions_Title, Message = RestaurantMessages.ReserveDateInThePast };
        public static Error MealAlreadyReceived = new() { Title = RestaurantMessages.ReserveExceptions_Title, Message = RestaurantMessages.MealAlreadyReceived };
        public static Error MealsNotInMenuForDayPeriod = new() { Title = RestaurantMessages.ReserveExceptions_Title, Message = RestaurantMessages.MealsNotInMenuForDayPeriod };
        public static Error AllMealsAlreadyReceivedForPersonnel = new() { Title = RestaurantMessages.ReserveExceptions_Title, Message = RestaurantMessages.AllMealsAlreadyReceivedForPersonnel };
        public static Error GiveMainMealOnError = new() { Title = RestaurantMessages.ReserveExceptions_Title, Message = RestaurantMessages.GiveMainMealOnError };
    }
}

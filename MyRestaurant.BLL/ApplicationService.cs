using MD.PersianDateTime;
using MyRestaurant.BLL.Exceptions;
using MyRestaurant.DAL;
using MyRestaurant.DAL.Connection;
using MyRestaurant.Domain.DTOs.MealPeriods.Commands;
using MyRestaurant.Domain.DTOs.MealPeriods.Queries;
using MyRestaurant.Domain.DTOs.Meals.Commands;
using MyRestaurant.Domain.DTOs.Meals.Queries;
using MyRestaurant.Domain.DTOs.Menus.Commands;
using MyRestaurant.Domain.DTOs.Menus.Queries;
using MyRestaurant.Domain.DTOs.Personnels.Commands;
using MyRestaurant.Domain.DTOs.Personnels.Queries;
using MyRestaurant.Domain.Entities;
using MyRestaurant.Domain.Entities.Abstracts;
using MyRestaurant.Domain.Enums;
using MyRestaurant.Framework.Exceptions;
using MyRestaurant.Framework.Helpers;
using MyRestaurant.Framework.HttpContext;
using MyRestaurant.Framework.Querying;

namespace MyRestaurant.BLL
{
    public class ApplicationService(string connectionString, IContextAccessor contextAccessor)
    {
        private readonly SqlConnectionFactory sqlFactory = new(connectionString);
        private readonly TimestampIdGenerator idGenerator = new();
        #region Meal
        public async Task<IEnumerable<MealQueryResult>> GetMealsListAsync(QueryParams queryParams, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var result = await repository.GetMealsListAsync(queryParams, cancellationToken);
            contextAccessor.AddPaginationHeaders(result.PageMetaData);
            return result.Items;
        }
        public async Task<MealFormData> GetMealByIdAsync(long id, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var result = await repository.GetMealByIdAsync(id, cancellationToken) ?? throw Error.NotFound;
            return result;
        }
        public async Task<IEnumerable<MealQueryResult>> GetAllMealsAsync(CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            return await repository.GetAllMealsAsync(cancellationToken);
        }
        public async Task<Result<MealDTO>> CreateMealAsync(CreateMealCommand createMealDTO, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var id = idGenerator.NextId();
            if (string.IsNullOrEmpty(createMealDTO.Name))
            {
                return Result<MealDTO>.Failure(MealExceptions.MealNameRequired);
            }
            if (createMealDTO.Type == MealTypeEnum.None)
            {
                return Result<MealDTO>.Failure(MealExceptions.MealTypeRequired);
            }
            if (await repository.IsMealNameExistsAsync(createMealDTO.Name, id, cancellationToken))
            {
                return Result<MealDTO>.Failure(MealExceptions.MealNameExists);
            }
            var meal = new Meal
            {
                Id = idGenerator.NextId(),
                Name = createMealDTO.Name,
                Type = createMealDTO.Type
            };
            var result = await repository.AddMealAsync(meal, cancellationToken);
            if (!result)
            {
                return Result<MealDTO>.Failure(GeneralExceptions.UnhandledException);
            }
            var mealDTO = new MealDTO
            {
                Id = meal.Id,
                Name = meal.Name,
                Type = meal.Type
            };
            return Result<MealDTO>.Success(mealDTO);
        }
        public async Task<Result> UpdateMealAsync(UpdateMealCommand updateMealDTO, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            if (string.IsNullOrEmpty(updateMealDTO.Name))
            {
                return Result.Failure(MealExceptions.MealNameRequired);
            }
            if (updateMealDTO.Type == MealTypeEnum.None)
            {
                return Result.Failure(MealExceptions.MealTypeRequired);
            }
            if (await repository.IsMealNameExistsAsync(updateMealDTO.Name, updateMealDTO.Id, cancellationToken))
            {
                return Result.Failure(MealExceptions.MealNameExists);
            }
            var meal = new Meal
            {
                Id = updateMealDTO.Id,
                Name = updateMealDTO.Name,
                Type = updateMealDTO.Type
            };
            var result = await repository.UpdateMealAsync(meal, cancellationToken);
            if (!result)
            {
                return Result.Failure(GeneralExceptions.UnhandledException);
            }
            return Result.Success();
        }
        public async Task<Result> DeleteMealAsync(long id, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var usedInOtherForms = await repository.IsMealUsedInFutureMenuAsync(id, cancellationToken);
            if (usedInOtherForms > 0)
            {
                return Result.Failure(MealExceptions.MealUsedByOtherForms);
            }
            var result = await repository.DeleteMealAsync(id, null, cancellationToken);
            if (!result)
            {
                return Result.Failure(GeneralExceptions.UnhandledException);
            }
            return Result.Success();
        }
        #endregion
        #region MealPeriod
        public async Task<IEnumerable<MealPeriodQueryResult>> GetMealPeriodsListAsync(QueryParams queryParams, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var result = await repository.GetMealPeriodsListAsync(queryParams, cancellationToken);
            contextAccessor.AddPaginationHeaders(result.PageMetaData);
            return result.Items;
        }
        public async Task<MealPeriodQueryResult> GetMealPeriodByIdAsync(long id, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var result = await repository.GetMealPeriodByIdAsync(id, cancellationToken) ?? throw Error.NotFound;
            return result;
        }
        public async Task<IEnumerable<MealPeriodQueryResult>> GetAllMealPeriodsAsync(CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            return await repository.GetAllMealPeriodsAsync(cancellationToken);
        }
        public async Task<Result<MealPeriodDTO>> CreateMealPeriodAsync(CreateMealPeriodCommand createMealPeriodDTO, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var id = idGenerator.NextId();
            if (string.IsNullOrEmpty(createMealPeriodDTO.Name))
            {
                return Result<MealPeriodDTO>.Failure(MealPeriodExceptions.MealPeriodNameRequired);
            }
            if (createMealPeriodDTO.Time < 0 || createMealPeriodDTO.Time > 86400)
            {
                return Result<MealPeriodDTO>.Failure(MealPeriodExceptions.MealPeriodInvalidTime);
            }
            if (await repository.IsMealPeriodNameExistsAsync(createMealPeriodDTO.Name, id, cancellationToken))
            {
                return Result<MealPeriodDTO>.Failure(MealPeriodExceptions.MealPeriodNameExists);
            }
            var mealPeriod = new MealPeriod
            {
                Id = idGenerator.NextId(),
                Name = createMealPeriodDTO.Name,
                Time = createMealPeriodDTO.Time,
            };
            var result = await repository.AddMealPeriodAsync(mealPeriod, cancellationToken);
            if (!result)
            {
                return Result<MealPeriodDTO>.Failure(GeneralExceptions.UnhandledException);
            }
            var mealPeriodDTO = new MealPeriodDTO
            {
                Id = mealPeriod.Id,
                Name = mealPeriod.Name,
                Time = mealPeriod.Time
            };
            return Result<MealPeriodDTO>.Success(mealPeriodDTO);
        }
        public async Task<Result> UpdateMealPeriodAsync(UpdateMealPeriodCommand updateMealPeriodDTO, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            if (string.IsNullOrEmpty(updateMealPeriodDTO.Name))
            {
                return Result.Failure(MealPeriodExceptions.MealPeriodNameRequired);
            }
            if (updateMealPeriodDTO.Time < 0 || updateMealPeriodDTO.Time > 86400)
            {
                return Result.Failure(MealPeriodExceptions.MealPeriodInvalidTime);
            }
            if (await repository.IsMealPeriodNameExistsAsync(updateMealPeriodDTO.Name, updateMealPeriodDTO.Id, cancellationToken))
            {
                return Result.Failure(MealPeriodExceptions.MealPeriodNameExists);
            }
            var mealPeriod = new MealPeriod
            {
                Id = updateMealPeriodDTO.Id,
                Name = updateMealPeriodDTO.Name,
                Time = updateMealPeriodDTO.Time
            };
            var result = await repository.UpdateMealPeriodAsync(mealPeriod, cancellationToken);
            if (!result)
            {
                return Result.Failure(GeneralExceptions.UnhandledException);
            }
            return Result.Success();
        }
        public async Task<Result> DeleteMealPeriodAsync(long id, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var result = await repository.DeleteMealPeriodAsync(id, cancellationToken);
            if (!result)
            {
                return Result.Failure(GeneralExceptions.UnhandledException);
            }
            return Result.Success();
        }
        public async Task<Result> ActivateMealPeriodAsync(long id, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var result = await repository.ActivateMealPeriodAsync(id, cancellationToken);
            if (!result)
            {
                return Result.Failure(GeneralExceptions.UnhandledException);
            }
            return Result.Success();
        }
        public async Task<Result> DeactivateMealPeriodAsync(long id, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var result = await repository.DeactivateMealPeriodAsync(id, cancellationToken);
            if (!result)
            {
                return Result.Failure(GeneralExceptions.UnhandledException);
            }
            return Result.Success();
        }
        #endregion
        #region Personnel
        public async Task<IEnumerable<PersonnelQueryResult>> GetPersonnelsListAsync(QueryParams queryParams, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var result = await repository.GetPersonnelsListAsync(queryParams, cancellationToken);
            contextAccessor.AddPaginationHeaders(result.PageMetaData);
            return result.Items;
        }
        public async Task<PersonnelFormData> GetPersonnelByIdAsync(long id, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var result = await repository.GetPersonnelByIdAsync(id, cancellationToken) ?? throw Error.NotFound;
            return result;
        }
        public async Task<IEnumerable<PersonnelQueryResult>> GetAllPersonnelsAsync(CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            return await repository.GetAllPersonnelsAsync(cancellationToken);
        }
        public async Task<Result<PersonnelDTO>> CreatePersonnelAsync(CreatePersonnelCommand createPersonnelDTO, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var id = idGenerator.NextId();
            if (string.IsNullOrEmpty(createPersonnelDTO.Code))
            {
                return Result<PersonnelDTO>.Failure(PersonnelExceptions.PersonnelCodeRequired);
            }
            if (string.IsNullOrEmpty(createPersonnelDTO.Name))
            {
                return Result<PersonnelDTO>.Failure(PersonnelExceptions.PersonnelNameRequired);
            }
            if (await repository.IsPersonnelCodeExistsAsync(createPersonnelDTO.Code, id, cancellationToken))
            {
                return Result<PersonnelDTO>.Failure(PersonnelExceptions.PersonnelCodeExists);
            }
            var personnel = new Personnel
            {
                Id = idGenerator.NextId(),
                Code = createPersonnelDTO.Code,
                Name = createPersonnelDTO.Name
            };
            var result = await repository.AddPersonnelAsync(personnel, cancellationToken);
            if (!result)
            {
                return Result<PersonnelDTO>.Failure(GeneralExceptions.UnhandledException);
            }
            var personnelDTO = new PersonnelDTO
            {
                Id = personnel.Id,
                Code = personnel.Code,
                Name = personnel.Name
            };
            return Result<PersonnelDTO>.Success(personnelDTO);
        }
        public async Task<Result> UpdatePersonnelAsync(UpdatePersonnelCommand updatePersonnelDTO, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            if (string.IsNullOrEmpty(updatePersonnelDTO.Code))
            {
                return Result.Failure(PersonnelExceptions.PersonnelCodeRequired);
            }
            if (string.IsNullOrEmpty(updatePersonnelDTO.Name))
            {
                return Result.Failure(PersonnelExceptions.PersonnelNameRequired);
            }
            if (await repository.IsPersonnelCodeExistsAsync(updatePersonnelDTO.Code, updatePersonnelDTO.Id, cancellationToken))
            {
                return Result.Failure(PersonnelExceptions.PersonnelCodeExists);
            }
            var personnel = new Personnel
            {
                Id = updatePersonnelDTO.Id,
                Code = updatePersonnelDTO.Code,
                Name = updatePersonnelDTO.Name
            };
            var result = await repository.UpdatePersonnelAsync(personnel, cancellationToken);
            if (!result)
            {
                return Result.Failure(GeneralExceptions.UnhandledException);
            }
            return Result.Success();
        }
        public async Task<Result> DeletePersonnelAsync(long id, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var result = await repository.DeletePersonnelAsync(id, null, cancellationToken);
            if (!result)
            {
                return Result.Failure(GeneralExceptions.UnhandledException);
            }
            return Result.Success();
        }
        public async Task<IEnumerable<PersonnelReserveQueryResult>> GetPersonnelReservesOnMealPeriodAsync(GetPersonnelReservesQuery reservesQuery, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var targetDay = new PersianDateTime(DateTimeOffset.Now.AddDays(reservesQuery.WeekDiff * 7).DateTime);
            var startDate = targetDay.GetFirstDayOfWeek().ToDateTime();
            var endDate = targetDay.GetPersianWeekend().ToDateTime();
            var targetedWeek = await repository.GetPersonnelReservedOrdersOnMealPeriodAsync(reservesQuery.PersonnelId, startDate, endDate, reservesQuery.MealPeriodId, cancellationToken);
            var reservedOrdersForWeek = targetedWeek.GroupBy(r => r.Date).Select(g => new PersonnelReserveQueryResult
            {
                Date = g.Key,
                Meals = g.Select(m => new PersonnelReservedMealDTO
                {
                    Id = m.MealId,
                    Name = m.MealName,
                    Count = m.Count,
                    Type = (MealTypeEnum)m.MealType
                })
            }).ToList();
            var datesWithReservedOrders = reservedOrdersForWeek.Select(x => x.Date);
            for (DateTime i = startDate; i.Date <= endDate.Date; i = i.AddDays(1))
            {
                if (!datesWithReservedOrders.Any(x => x.Date == i.Date))
                {
                    reservedOrdersForWeek.Add(new PersonnelReserveQueryResult
                    {
                        Date = i,
                        Meals = []
                    });
                }
            }
            return reservedOrdersForWeek.OrderBy(x => x.Date);
        }
        public async Task<Result> ReserveForPersonnelAsync(ReserveForPersonnelCommand updateReserveDTO, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            if (updateReserveDTO.Date.Date.CompareTo(DateTimeOffset.Now.Date) < 0)
            {
                return Result.Failure(PersonnelExceptions.ReserveDateInThePast);
            }
            var newId = idGenerator.NextId();
            var result = await repository.UpdatePersonnelReservesOnDayMealPeriodAsync(updateReserveDTO.PersonnelId, updateReserveDTO.Date, updateReserveDTO.MealPeriodId, updateReserveDTO.Meals, newId, default, cancellationToken);
            if (!result)
            {
                return Result.Failure(GeneralExceptions.UnhandledException);
            }
            return Result.Success();
        }
        public async Task<Result> ReceiveMealsForPersonnelOnDayMealPeriodAsync(ReceiveMealsCommand receiveDTO, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var hasMeals = await repository.IsPersonnelReceivedAllMealsOnDayMealPeriodAsync(receiveDTO.PersonnelId, receiveDTO.Date, receiveDTO.MealPeriodId, cancellationToken);
            if (!hasMeals)
            {
                return Result.Failure(PersonnelExceptions.MealAlreadyReceived);
            }
            var result = await repository.ReceiveMealsForPersonnelOnDayMealPeriodAsync(receiveDTO.PersonnelId, receiveDTO.Date, receiveDTO.MealPeriodId, cancellationToken);
            if (result.Count == 0)
            {
                return Result.Failure(PersonnelExceptions.GiveMainMealOnError);
            }
            return Result.Success();
        }
        #endregion
        #region Menu
        public async Task<IEnumerable<MenuQueryResult>> GetMenuOnMealPeriodAsync(GetMenuQuery menuQuery, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            var targetDay = new PersianDateTime(DateTimeOffset.Now.AddDays(menuQuery.WeekDiff * 7).DateTime);
            var startDate = targetDay.GetFirstDayOfWeek().ToDateTime();
            var endDate = targetDay.GetPersianWeekend().ToDateTime();
            var result = await repository.GetMenuOnMealPeriodAsync(startDate, endDate, menuQuery.MealPeriodId, cancellationToken);
            var menuForWeek = result.GroupBy(m => m.Date).Select(g => new MenuQueryResult
            {
                Date = g.Key,
                Meals = g.Select(m => new MenuDayMealDTO
                {
                    Id = m.MealId,
                    Name = m.MealName,
                    Type = (MealTypeEnum)m.MealType
                })
            }).ToList();
            var datesWithMenu = menuForWeek.Select(x => x.Date);
            for (DateTime i = startDate; i.Date <= endDate.Date; i = i.AddDays(1))
            {
                if (!datesWithMenu.Any(x => x.Date == i.Date))
                {
                    menuForWeek.Add(new MenuQueryResult
                    {
                        Date = i,
                        Meals = []
                    });
                }
            }
            return menuForWeek.OrderBy(x => x.Date);
        }
        public async Task<Result> UpdateMenuOnDayMealPeriodAsync(UpdateMenuOnDayCommand updateMenuDTO, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            if (updateMenuDTO.Date.Date.CompareTo(DateTimeOffset.Now.Date) < 0)
            {
                return Result.Failure(MenuExceptions.MenuDateInThePast);
            }
            var newId = idGenerator.NextId();
            var result = await repository.UpdateMenuOnDayMealPeriodAsync(updateMenuDTO.Date, updateMenuDTO.MealPeriodId, updateMenuDTO.MealIds, newId, default, cancellationToken);
            if (!result)
            {
                return Result.Failure(GeneralExceptions.UnhandledException);
            }
            return Result.Success();
        }
        public async Task<IEnumerable<MenuDayMealDTO>> GetMealsForDayMealPeriodAsync(GetMealsForDayMealPeriodQuery query, CancellationToken cancellationToken)
        {
            var repository = new Repository(sqlFactory);
            return await repository.GetMealsForDayMealPeriodAsync(query.Date, query.MealPeriodId, cancellationToken);
        }
        #endregion
    }
}

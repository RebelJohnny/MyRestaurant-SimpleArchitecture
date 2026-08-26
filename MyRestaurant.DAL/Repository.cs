using Microsoft.Data.SqlClient;
using MyRestaurant.DAL.Connection;
using MyRestaurant.Domain.DTOs.MealPeriods.Queries;
using MyRestaurant.Domain.DTOs.Meals.Queries;
using MyRestaurant.Domain.DTOs.Menus.Queries;
using MyRestaurant.Domain.DTOs.Personnels.Queries;
using MyRestaurant.Domain.Entities;
using MyRestaurant.Domain.Enums;
using MyRestaurant.Framework.Querying;
using MyRestaurant.Framework.Querying.Filters;
using MyRestaurant.Framework.Querying.Pagination;
using System.Data;

namespace MyRestaurant.DAL
{
    public class Repository(IDbConnectionFactory connectionFactory)
    {
        #region Meal
        public async Task<PagedResult<MealQueryResult>> GetMealsListAsync(QueryParams queryParams, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            var items = new List<MealQueryResult>();
            int totalCount = 0;
            var sortColumnMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["name"] = "Name",
                ["type"] = "Type",
                ["createdAt"] = "CreatedAt"
            };
            var sortQuery = queryParams.Sorts.Count == 0
                ? "CreatedAt DESC"
                : string.Join(",",
                    queryParams.Sorts.Select(sort =>
                    {
                        if (!sortColumnMap.TryGetValue(sort.Field, out var column))
                        {
                            throw new InvalidOperationException("Invalid Sort Field");
                        }
                        return $"{column} {(sort.IsDescending ? "DESC" : "ASC")}";
                    }));
            var queryBuilder = new SqlQueryBuilder();
            var predicate = PredicateBuilder<MealQueryResult>.Build(queryBuilder, queryParams.Filters);
            string paginationQuery = queryParams.PaginationParams.PageIndex < 0 ? string.Empty : """
                            OFFSET @offset ROWS
                            FETCH NEXT @pageSize ROWS ONLY
                            """;
            string query = $"""
                            SELECT COUNT(*)
                            FROM Meals
                            WHERE {predicate} AND IsDeleted = 0;

                            SELECT Id, Name, Type, CreatedAt
                            FROM Meals
                            WHERE {predicate} AND IsDeleted = 0
                            ORDER BY {sortQuery}
                            {paginationQuery}
                            """;

            using var command = new SqlCommand(query, connection);
            foreach (var parameter in queryBuilder.Parameters)
            {
                command.Parameters.Add(new SqlParameter
                {
                    ParameterName = parameter.Name,
                    DbType = parameter.DbType,
                    Value = parameter.Value
                });
            }
            if (queryParams.PaginationParams.PageIndex >= 0)
            {
                command.Parameters.AddWithValue("@offset", queryParams.PaginationParams.PageIndex * queryParams.PaginationParams.PageSize);
                command.Parameters.AddWithValue("@pageSize", queryParams.PaginationParams.PageSize);
            }
            try
            {
                await connection.OpenAsync(cancellationToken);
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                if (await reader.ReadAsync(cancellationToken))
                {
                    totalCount = Convert.ToInt32(reader.GetValue(0));
                }

                await reader.NextResultAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    items.Add(new MealQueryResult
                    {
                        Id = reader.GetInt64(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Type = reader.GetInt16(reader.GetOrdinal("Type")),
                        CreatedAt = reader.GetDateTimeOffset(reader.GetOrdinal("CreatedAt"))
                    });
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error occured on reading meals", ex);
            }
            return new PagedResult<MealQueryResult>(queryParams.PaginationParams.PageIndex, queryParams.PaginationParams.PageSize, totalCount, items);
        }
        public async Task<MealFormData?> GetMealByIdAsync(long id, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = """
                            SELECT Id, Name, Type 
                            FROM Meals
                            WHERE Id = @id AND IsDeleted = 0
                            """;
            using var commmand = new SqlCommand(query, connection);
            commmand.Parameters.AddWithValue("@id", id);

            await connection.OpenAsync(cancellationToken);
            using var reader = await commmand.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                return new MealFormData
                {
                    Id = reader.GetInt64(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Type = (MealTypeEnum)reader.GetInt16(reader.GetOrdinal("Type")),
                };
            }
            return null;
        }
        public async Task<List<MealQueryResult>> GetAllMealsAsync(CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            var items = new List<MealQueryResult>();
            string query = """
                            SELECT Id, Name, Type, CreatedAt
                            FROM Meals
                            WHERE IsDeleted = 0
                            ORDER BY CreatedAt DESC
                            """;
            using var command = new SqlCommand(query, connection);
            try
            {
                await connection.OpenAsync(cancellationToken);
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    items.Add(new MealQueryResult
                    {
                        Id = reader.GetInt64(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Type = reader.GetInt16(reader.GetOrdinal("Type")),
                        CreatedAt = reader.GetDateTimeOffset(reader.GetOrdinal("CreatedAt"))
                    });
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error occured on reading meals", ex);
            }
            return items;
        }
        public async Task<bool> IsMealNameExistsAsync(string mealName, long excludeMealId, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = "SELECT COUNT(1) FROM Meals WHERE TRIM(Name) = TRIM(@name) AND Id <> @id AND IsDeleted = 0";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@name", mealName);
            command.Parameters.AddWithValue("@id", excludeMealId);

            await connection.OpenAsync(cancellationToken);
            return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) > 0;
        }
        public async Task<bool> AddMealAsync(Meal meal, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = """
                            INSERT INTO Meals (Id, Name, Type, CreatedAt, CreatedBy, IsDeleted)
                            VALUES (@id, @name, @type,  GETDATE(), @createdBy, 0)
                            """;
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", meal.Id);
            command.Parameters.AddWithValue("@name", meal.Name);
            command.Parameters.AddWithValue("@type", meal.Type);
            command.Parameters.AddWithValue("@createdBy", meal.CreatedBy);

            try
            {
                await connection.OpenAsync(cancellationToken);
                return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
            }
            catch (SqlException ex)
            {
                //log
                throw;
            }
        }
        public async Task<bool> UpdateMealAsync(Meal meal, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = """
                            UPDATE Meals
                            SET Name = @name, Type = @type, ModifiedAt = GETDATE(), ModifiedBy = @modifiedBy
                            WHERE Id = @id AND IsDeleted = 0
                            """;
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", meal.Id);
            command.Parameters.AddWithValue("@name", meal.Name);
            command.Parameters.AddWithValue("@type", meal.Type);
            command.Parameters.AddWithValue("@modifiedBy", (object?)meal.ModifiedBy ?? DBNull.Value);

            try
            {
                await connection.OpenAsync(cancellationToken);
                return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
            }
            catch (SqlException ex)
            {
                throw;
            }
        }
        public async Task<bool> DeleteMealAsync(long id, long? userId, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = """
                            UPDATE Meals
                            SET IsDeleted = 1, ModifiedAt = GETDATE(), ModifiedBy = @modifiedBy
                            WHERE Id = @id AND IsDeleted = 0
                            """;

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@modifiedBy", (object?)userId ?? DBNull.Value);

            try
            {
                await connection.OpenAsync(cancellationToken);
                return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) return false;
                throw;
            }
        }
        #endregion
        #region MealPeriod
        public async Task<bool> AddMealPeriodAsync(MealPeriod mealPeriod, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = """
                            INSERT INTO MealPeriods (Id, Name, Time, IsActive, IsDeleted)
                            VALUES (@id, @name, @time,  1, 0)
                            """;
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", mealPeriod.Id);
            command.Parameters.AddWithValue("@name", mealPeriod.Name);
            command.Parameters.AddWithValue("@time", mealPeriod.Time);

            try
            {
                await connection.OpenAsync(cancellationToken);
                return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
            }
            catch (SqlException ex)
            {
                //log
                throw;
            }
        }
        public async Task<bool> UpdateMealPeriodAsync(MealPeriod mealPeriod, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = """
                            UPDATE MealPeriods
                            SET Name = @name, Time = @time
                            WHERE Id = @id AND IsDeleted = 0
                            """;
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", mealPeriod.Id);
            command.Parameters.AddWithValue("@name", mealPeriod.Name);
            command.Parameters.AddWithValue("@time", mealPeriod.Time);

            try
            {
                await connection.OpenAsync(cancellationToken);
                return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
            }
            catch (SqlException ex)
            {
                throw;
            }
        }
        public async Task<bool> DeleteMealPeriodAsync(long id, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = """
                            UPDATE MealPeriods
                            SET IsDeleted = 1
                            WHERE Id = @id AND IsDeleted = 0
                            """;

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                await connection.OpenAsync(cancellationToken);
                return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) return false;
                throw;
            }
        }
        public async Task<bool> ActivateMealPeriodAsync(long id, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = """
                            UPDATE MealPeriods
                            SET IsActive = 1
                            WHERE Id = @id AND IsDeleted = 0
                            """;

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                await connection.OpenAsync(cancellationToken);
                return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) return false;
                throw;
            }
        }
        public async Task<bool> DeactivateMealPeriodAsync(long id, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = """
                            UPDATE MealPeriods
                            SET IsActive = 0
                            WHERE Id = @id AND IsDeleted = 0
                            """;

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                await connection.OpenAsync(cancellationToken);
                return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) return false;
                throw;
            }
        }
        public async Task<PagedResult<MealPeriodQueryResult>> GetMealPeriodsListAsync(QueryParams queryParams, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            var items = new List<MealPeriodQueryResult>();
            int totalCount = 0;
            var sortColumnMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["name"] = "Name",
                ["time"] = "Time"
            };
            var sortQuery = queryParams.Sorts.Count == 0
                ? "Time ASC"
                : string.Join(",",
                    queryParams.Sorts.Select(sort =>
                    {
                        if (!sortColumnMap.TryGetValue(sort.Field, out var column))
                        {
                            throw new InvalidOperationException("Invalid Sort Field");
                        }
                        return $"{column} {(sort.IsDescending ? "DESC" : "ASC")}";
                    }));
            var queryBuilder = new SqlQueryBuilder();
            var predicate = PredicateBuilder<MealPeriodQueryResult>.Build(queryBuilder, queryParams.Filters);
            string paginationQuery = queryParams.PaginationParams.PageIndex < 0 ? string.Empty : $"""
                            OFFSET @offset ROWS
                            FETCH NEXT @pageSize ROWS ONLY
                            """;
            string query = $"""
                            SELECT COUNT(*)
                            FROM MealPeriods
                            WHERE {predicate} AND IsDeleted = 0;

                            SELECT Id, Name, Time, IsActive
                            FROM MealPeriods
                            WHERE {predicate} AND IsDeleted = 0
                            ORDER BY {sortQuery}
                            {paginationQuery}
                            """;

            using var command = new SqlCommand(query, connection);
            foreach (var parameter in queryBuilder.Parameters)
            {
                command.Parameters.Add(new SqlParameter
                {
                    ParameterName = parameter.Name,
                    DbType = parameter.DbType,
                    Value = parameter.Value
                });
            }
            if (queryParams.PaginationParams.PageIndex >= 0)
            {
                command.Parameters.AddWithValue("@offset", queryParams.PaginationParams.PageIndex * queryParams.PaginationParams.PageSize);
                command.Parameters.AddWithValue("@pageSize", queryParams.PaginationParams.PageSize);
            }
            try
            {
                await connection.OpenAsync(cancellationToken);
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                if (await reader.ReadAsync(cancellationToken))
                {
                    totalCount = Convert.ToInt32(reader.GetValue(0));
                }

                await reader.NextResultAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    items.Add(new MealPeriodQueryResult
                    {
                        Id = reader.GetInt64(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Time = reader.GetInt32(reader.GetOrdinal("Time")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                    });
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error occured on reading meal periods", ex);
            }
            return new PagedResult<MealPeriodQueryResult>(queryParams.PaginationParams.PageIndex, queryParams.PaginationParams.PageSize, totalCount, items);
        }
        public async Task<MealPeriodQueryResult?> GetMealPeriodByIdAsync(long id, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = """
                            SELECT Id, Name, Time, IsActive 
                            FROM MealPeriods
                            WHERE Id = @id AND IsDeleted = 0
                            """;
            using var commmand = new SqlCommand(query, connection);
            commmand.Parameters.AddWithValue("@id", id);

            await connection.OpenAsync(cancellationToken);
            using var reader = await commmand.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                return new MealPeriodQueryResult
                {
                    Id = reader.GetInt64(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Time = reader.GetInt32(reader.GetOrdinal("Time")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                };
            }
            return null;
        }
        public async Task<List<MealPeriodQueryResult>> GetAllMealPeriodsAsync(CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            var items = new List<MealPeriodQueryResult>();
            string query = """
                            SELECT Id, Name, Time, IsActive
                            FROM MealPeriods
                            WHERE IsDeleted = 0
                            ORDER BY CreatedAt DESC
                            """;
            using var command = new SqlCommand(query, connection);
            try
            {
                await connection.OpenAsync(cancellationToken);
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    items.Add(new MealPeriodQueryResult
                    {
                        Id = reader.GetInt64(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Time = reader.GetInt32(reader.GetOrdinal("Time")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                    });
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error occured on reading meals", ex);
            }
            return items;
        }
        public async Task<bool> IsMealPeriodNameExistsAsync(string mealPeriodName, long excludeMealPeriodId, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = "SELECT COUNT(1) FROM MealPeriods WHERE TRIM(Name) = TRIM(@name) AND Id <> @id AND IsDeleted = 0";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@name", mealPeriodName);
            command.Parameters.AddWithValue("@id", excludeMealPeriodId);

            await connection.OpenAsync(cancellationToken);
            return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) > 0;
        }
        #endregion
        #region Personnel
        public async Task<bool> AddPersonnelAsync(Personnel personnel, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = """
                            INSERT INTO Personnels (Id, Code, Name, CreatedAt, CreatedBy, IsDeleted)
                            VALUES (@id, @code, @name, GETDATE(), @createdBy, 0)
                            """;
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", personnel.Id);
            command.Parameters.AddWithValue("@code", personnel.Code);
            command.Parameters.AddWithValue("@name", personnel.Name);
            command.Parameters.AddWithValue("@createdBy", personnel.CreatedBy);

            try
            {
                await connection.OpenAsync(cancellationToken);
                return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
            }
            catch (SqlException ex)
            {
                //log
                throw;
            }
        }
        public async Task<bool> UpdatePersonnelAsync(Personnel personnel, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = """
                            UPDATE Personnels
                            SET Name = @name, Code = @code, ModifiedAt = GETDATE(), ModifiedBy = @modifiedBy
                            WHERE Id = @id AND IsDeleted = 0
                            """;
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", personnel.Id);
            command.Parameters.AddWithValue("@name", personnel.Name);
            command.Parameters.AddWithValue("@code", personnel.Code);
            command.Parameters.AddWithValue("@modifiedBy", (object?)personnel.ModifiedBy ?? DBNull.Value);

            try
            {
                await connection.OpenAsync(cancellationToken);
                return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
            }
            catch (SqlException ex)
            {
                throw;
            }
        }
        public async Task<bool> DeletePersonnelAsync(long id, long? userId, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = """
                            UPDATE Personnels
                            SET IsDeleted = 1, ModifiedAt = GETDATE(), ModifiedBy = @modifiedBy
                            WHERE Id = @id AND IsDeleted = 0
                            """;

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@modifiedBy", (object?)userId ?? DBNull.Value);

            try
            {
                await connection.OpenAsync(cancellationToken);
                return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) return false;
                throw;
            }
        }
        public async Task<PagedResult<PersonnelQueryResult>> GetPersonnelsListAsync(QueryParams queryParams, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            var items = new List<PersonnelQueryResult>();
            int totalCount = 0;
            var sortColumnMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["code"] = "Code",
                ["name"] = "Name",
                ["createdAt"] = "CreatedAt"
            };
            var sortQuery = queryParams.Sorts.Count == 0
                ? "CreatedAt DESC"
                : string.Join(",",
                    queryParams.Sorts.Select(sort =>
                    {
                        if (!sortColumnMap.TryGetValue(sort.Field, out var column))
                        {
                            throw new InvalidOperationException("Invalid Sort Field");
                        }
                        return $"{column} {(sort.IsDescending ? "DESC" : "ASC")}";
                    }));
            var queryBuilder = new SqlQueryBuilder();
            var predicate = PredicateBuilder<PersonnelQueryResult>.Build(queryBuilder, queryParams.Filters);
            string paginationQuery = queryParams.PaginationParams.PageIndex < 0 ? string.Empty : $"""
                            OFFSET @offset ROWS
                            FETCH NEXT @pageSize ROWS ONLY
                            """;
            string query = $"""
                            SELECT COUNT(*)
                            FROM Personnels
                            WHERE {predicate} AND IsDeleted = 0;

                            SELECT Id, Code, Name, CreatedAt
                            FROM Personnels
                            WHERE {predicate} AND IsDeleted = 0
                            ORDER BY {sortQuery}
                            {paginationQuery}
                            """;

            using var command = new SqlCommand(query, connection);
            foreach (var parameter in queryBuilder.Parameters)
            {
                command.Parameters.Add(new SqlParameter
                {
                    ParameterName = parameter.Name,
                    DbType = parameter.DbType,
                    Value = parameter.Value
                });
            }
            if (queryParams.PaginationParams.PageIndex >= 0)
            {
                command.Parameters.AddWithValue("@offset", queryParams.PaginationParams.PageIndex * queryParams.PaginationParams.PageSize);
                command.Parameters.AddWithValue("@pageSize", queryParams.PaginationParams.PageSize);
            }
            try
            {
                await connection.OpenAsync(cancellationToken);
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                if (await reader.ReadAsync(cancellationToken))
                {
                    totalCount = Convert.ToInt32(reader.GetValue(0));
                }

                await reader.NextResultAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    items.Add(new PersonnelQueryResult
                    {
                        Id = reader.GetInt64(reader.GetOrdinal("Id")),
                        Code = reader.GetString(reader.GetOrdinal("Code")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        CreatedAt = reader.GetDateTimeOffset(reader.GetOrdinal("CreatedAt"))
                    });
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error occured on reading meals", ex);
            }
            return new PagedResult<PersonnelQueryResult>(queryParams.PaginationParams.PageIndex, queryParams.PaginationParams.PageSize, totalCount, items);
        }
        public async Task<PersonnelFormData?> GetPersonnelByIdAsync(long id, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = """
                            SELECT Id, Code, Name
                            FROM Personnels
                            WHERE Id = @id AND IsDeleted = 0
                            """;
            using var commmand = new SqlCommand(query, connection);
            commmand.Parameters.AddWithValue("@id", id);

            await connection.OpenAsync(cancellationToken);
            using var reader = await commmand.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                return new PersonnelFormData
                {
                    Id = reader.GetInt64(reader.GetOrdinal("Id")),
                    Code = reader.GetString(reader.GetOrdinal("String")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                };
            }
            return null;
        }
        public async Task<List<PersonnelQueryResult>> GetAllPersonnelsAsync(CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            var items = new List<PersonnelQueryResult>();
            string query = """
                            SELECT Id, Code, Name, CreatedAt
                            FROM Personnels
                            WHERE IsDeleted = 0
                            ORDER BY CreatedAt DESC
                            """;
            using var command = new SqlCommand(query, connection);
            try
            {
                await connection.OpenAsync(cancellationToken);
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    items.Add(new PersonnelQueryResult
                    {
                        Id = reader.GetInt64(reader.GetOrdinal("Id")),
                        Code = reader.GetString(reader.GetOrdinal("Code")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        CreatedAt = reader.GetDateTimeOffset(reader.GetOrdinal("CreatedAt"))
                    });
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error occured on reading meals", ex);
            }
            return items;
        }
        public async Task<bool> IsPersonnelCodeExistsAsync(string personnelCode, long excludePersonnelId, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = "SELECT COUNT(1) FROM Personnels WHERE TRIM(Code) = TRIM(@code) AND Id <> @id AND IsDeleted = 0";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@code", personnelCode);
            command.Parameters.AddWithValue("@id", excludePersonnelId);

            await connection.OpenAsync(cancellationToken);
            return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) > 0;
        }
        public async Task<IEnumerable<PersonnelReservedOrderOnMealPeriodQueryResult>> GetPersonnelReservedOrdersOnMealPeriodAsync(long personnelId, DateTime startDate, DateTime endDate, long mealPeriodId, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            var items = new List<PersonnelReservedOrderOnMealPeriodQueryResult>();
            string query = """
                            SELECT
                                pr.Date,
                                prm.Id AS MealId,
                                prm.Count,
                                m.Name AS MealName,
                                m.Type AS MealType
                            FROM Personnel p
                            INNER JOIN PersonnelReserve pr
                                ON pr.PersonnelId = p.Id
                            INNER JOIN PersonnelReservedMeal prm
                                ON prm.PersonnelReserveId = pr.Id
                            INNER JOIN Meals m
                                ON m.Id = prm.MealId
                            WHERE p.Id = @personnelId
                              AND CAST(r.Date AS date) >= @startDate
                              AND CAST(r.Date AS date) <= @endDate
                              AND r.MealPeriodId = @mealPeriodId
                            ORDER BY r.Date;
                            """;
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@personnelId", personnelId);
            command.Parameters.AddWithValue("@startDate", startDate);
            command.Parameters.AddWithValue("@endDate", endDate);
            command.Parameters.AddWithValue("@mealPeriodId", mealPeriodId);
            try
            {
                await connection.OpenAsync(cancellationToken);
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    items.Add(new PersonnelReservedOrderOnMealPeriodQueryResult
                    {
                        Date = reader.GetDateTime(reader.GetOrdinal("Date")),
                        MealId = reader.GetInt64(reader.GetOrdinal("MealId")),
                        Count = reader.GetInt16(reader.GetOrdinal("Count")),
                        MealName = reader.GetString(reader.GetOrdinal("MealName")),
                        MealType = reader.GetInt16(reader.GetOrdinal("Mealtype"))
                    });
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error occured on reading meals", ex);
            }
            return items;
        }
        #endregion
        #region Menu
        public async Task<IEnumerable<MenuOnMealPeriodQueryResult>> GetMenuOnMealPeriodAsync(DateTime startDate, DateTime endDate, long mealPeriodId, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            var items = new List<MenuOnMealPeriodQueryResult>();
            string query = """
                            SELECT
                                u.Date,
                                um.Id AS MealId,
                                m.Name AS MealName,
                                m.Type AS MealType
                            FROM Menus u
                            INNER JOIN MenuMeal um
                                ON um.MenuId = u.Id
                            INNER JOIN Meals m
                                ON m.Id = um.Id
                            WHERE u.MealPeriodId = @mealPeriodId
                              AND CAST(u.Date AS date) >= @startDate
                              AND CAST(u.Date AS date) <= @endDate
                            ORDER BY u.Date;
                            """;
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@startDate", startDate);
            command.Parameters.AddWithValue("@endDate", endDate);
            command.Parameters.AddWithValue("@mealPeriodId", mealPeriodId);
            try
            {
                await connection.OpenAsync(cancellationToken);
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    items.Add(new MenuOnMealPeriodQueryResult
                    {
                        Date = reader.GetDateTime(reader.GetOrdinal("Date")),
                        MealId = reader.GetInt64(reader.GetOrdinal("MealId")),
                        MealName = reader.GetString(reader.GetOrdinal("MealName")),
                        MealType = reader.GetInt16(reader.GetOrdinal("Mealtype"))
                    });
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error occured on reading meals", ex);
            }
            return items;
        }
        #endregion
    }
}

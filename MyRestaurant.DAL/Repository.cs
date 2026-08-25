using Microsoft.Data.SqlClient;
using MyRestaurant.DAL.Connection;
using MyRestaurant.Domain.DTOs.Meals;
using MyRestaurant.Domain.Entities;
using MyRestaurant.Framework.Querying;
using MyRestaurant.Framework.Querying.Filters;
using MyRestaurant.Framework.Querying.Pagination;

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
            string paginationQuery = queryParams.PaginationParams.PageIndex < 0 ? string.Empty : @$"
                            OFFSET @offset ROWS
                            FETCH NEXT @pageSize ROWS ONLY";
            string query = @$"
                            SELECT COUNT(*)
                            FROM Meals
                            WHERE {predicate} AND IsDeleted = 0;

                            SELECT Id, Name, Type, CreatedAt
                            FROM Meals
                            WHERE {predicate} AND IsDeleted = 0
                            ORDER BY {sortQuery}
                            {paginationQuery}";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddRange(queryBuilder.Parameters.ToArray());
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
            string query = @"
                            SELECT Id, Name, Type 
                            FROM Meals
                            WHERE Id = @id AND IsDeleted = 0";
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
                    Type = reader.GetInt16(reader.GetOrdinal("Type")),
                };
            }
            return null;
        }
        public async Task<List<MealQueryResult>> GetAllMealsAsync(CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            var items = new List<MealQueryResult>();
            string query = @$"
                            SELECT Id, Name, Type, CreatedAt
                            FROM Meals
                            WHERE AND IsDeleted = 0
                            ORDER BY CreatedAt DESC";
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
        public async Task<bool> IsMealNameExistsAsync(string mealName, int excludeMealId, CancellationToken cancellationToken)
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
            string query = @"
                            INSERT INTO Meals (Id, Name, Type, CreatedAt)
                            VALUES (@id, @name, @type,  GETDATE())";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", meal.Id);
            command.Parameters.AddWithValue("@name", meal.Name);
            command.Parameters.AddWithValue("@type", meal.Type);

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
        public async Task<bool> UpdateMealAsync(Meal meal, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = @"
                            UPDATE Meals
                            SET Name = @name, Type = @type, UpdatedAt = GETDATE()
                            WHERE Id = @id AND IsDeleted = 0";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", meal.Id);
            command.Parameters.AddWithValue("@name", meal.Name);
            command.Parameters.AddWithValue("@type", meal.Type);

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
        public async Task<bool> DeleteMealAsync(long id, CancellationToken cancellationToken)
        {
            await using var connection = (SqlConnection)connectionFactory.CreateConnection();
            string query = @"
                            UPDATE Meals
                            SET IsDeleted = 1, UpdatedAt = GETDATE()
                            WHERE Id = @id AND IsDeleted = 0";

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
        #endregion
    }
}

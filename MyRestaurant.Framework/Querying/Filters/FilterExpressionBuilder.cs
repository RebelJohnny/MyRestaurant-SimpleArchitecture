using System.Data;
using System.Globalization;
using System.Reflection;
using System.Text.Json;

namespace MyRestaurant.Framework.Querying.Filters
{
    public static class PredicateBuilder<T> where T : class
    {
        private static string BuildStringFilter(SqlQueryBuilder queryBuilder, string fieldName, JsonElement element, FilterFn filterFn)
        {
            string value = element.GetString() ?? throw FilterExceptions.InvalidStringFilterException;
            return filterFn switch
            {
                FilterFn.Fuzzy => $"{fieldName} LIKE {queryBuilder.AddParameter($"%{value}%", DbType.String)}",
                FilterFn.Contains => $"{fieldName} LIKE {queryBuilder.AddParameter($"%{value}%", DbType.String)}",
                FilterFn.StartsWith => $"{fieldName} LIKE {queryBuilder.AddParameter($"{value}%", DbType.String)}",
                FilterFn.EndsWith => $"{fieldName} LIKE {queryBuilder.AddParameter($"%{value}", DbType.String)}",
                FilterFn.Equals => $"{fieldName} = {queryBuilder.AddParameter(value, DbType.String)}",
                FilterFn.NotEquals => $"NOT {fieldName} = {queryBuilder.AddParameter(value, DbType.String)}",
                FilterFn.Empty => $"{fieldName} IS NULL",
                FilterFn.NotEmpty => $"{fieldName} IS NOT NULL",
                _ => throw new NotImplementedException()
            };
        }
        private static string BuildInt16Filter(SqlQueryBuilder queryBuilder, string fieldName, JsonElement element, FilterFn filterFn)
        {
            return filterFn switch
            {
                FilterFn.Equals => $"{fieldName} = {queryBuilder.AddParameter(element.GetInt16(), DbType.Int16)}",
                FilterFn.NotEquals => $"NOT {fieldName} = {queryBuilder.AddParameter(element.GetInt16(), DbType.Int16)}",
                FilterFn.Between => @$"{fieldName} > {queryBuilder.AddParameter(element[0].GetInt16(), DbType.Int16)}
                                    AND {fieldName} < {queryBuilder.AddParameter(element[1].GetInt16(), DbType.Int16)}",
                FilterFn.BetweenInclusive => $"{fieldName} BETWEEN {queryBuilder.AddParameter(element[0].GetInt16(), DbType.Int16)} AND {fieldName} < {queryBuilder.AddParameter(element[1].GetInt16(), DbType.Int16)}",
                FilterFn.GreaterThan => $"{fieldName} > {queryBuilder.AddParameter(element.GetInt16(), DbType.Int16)}",
                FilterFn.GreaterThanOrEqualTo => $"{fieldName} >= {queryBuilder.AddParameter(element.GetInt16(), DbType.Int16)}",
                FilterFn.LessThan => $"{fieldName} < {queryBuilder.AddParameter(element.GetInt16(), DbType.Int16)}",
                FilterFn.LessThanOrEqualTo => $"{fieldName} <= {queryBuilder.AddParameter(element.GetInt16(), DbType.Int16)}",
                FilterFn.Empty => $"{fieldName} IS NULL",
                FilterFn.NotEmpty => $"{fieldName} IS NOT NULL",
                _ => throw new NotImplementedException(),
            };
        }
        private static string BuildInt32Filter(SqlQueryBuilder queryBuilder, string fieldName, JsonElement element, FilterFn filterFn)
        {
            return filterFn switch
            {
                FilterFn.Equals => $"{fieldName} = {queryBuilder.AddParameter(element.GetInt32(), DbType.Int32)}",
                FilterFn.NotEquals => $"NOT {fieldName} = {queryBuilder.AddParameter(element.GetInt32(), DbType.Int32)}",
                FilterFn.Between => @$"{fieldName} > {queryBuilder.AddParameter(element[0].GetInt32(), DbType.Int32)}
                                    AND {fieldName} < {queryBuilder.AddParameter(element[1].GetInt32(), DbType.Int32)}",
                FilterFn.BetweenInclusive => $"{fieldName} BETWEEN {queryBuilder.AddParameter(element[0].GetInt32(), DbType.Int32)} AND {fieldName} < {queryBuilder.AddParameter(element[1].GetInt32(), DbType.Int32)}",
                FilterFn.GreaterThan => $"{fieldName} > {queryBuilder.AddParameter(element.GetInt32(), DbType.Int32)}",
                FilterFn.GreaterThanOrEqualTo => $"{fieldName} >= {queryBuilder.AddParameter(element.GetInt32(), DbType.Int32)}",
                FilterFn.LessThan => $"{fieldName} < {queryBuilder.AddParameter(element.GetInt32(), DbType.Int32)}",
                FilterFn.LessThanOrEqualTo => $"{fieldName} <= {queryBuilder.AddParameter(element.GetInt32(), DbType.Int32)}",
                FilterFn.Empty => $"{fieldName} IS NULL",
                FilterFn.NotEmpty => $"{fieldName} IS NOT NULL",
                _ => throw new NotImplementedException(),
            };
        }
        private static string BuildInt64Filter(SqlQueryBuilder queryBuilder, string fieldName, JsonElement element, FilterFn filterFn)
        {
            return filterFn switch
            {
                FilterFn.Equals => $"{fieldName} = {queryBuilder.AddParameter(element.GetInt64(), DbType.Int64)}",
                FilterFn.NotEquals => $"NOT {fieldName} = {queryBuilder.AddParameter(element.GetInt64(), DbType.Int64)}",
                FilterFn.Between => @$"{fieldName} > {queryBuilder.AddParameter(element[0].GetInt64(), DbType.Int64)}
                                    AND {fieldName} < {queryBuilder.AddParameter(element[1].GetInt64(), DbType.Int64)}",
                FilterFn.BetweenInclusive => $"{fieldName} BETWEEN {queryBuilder.AddParameter(element[0].GetInt64(), DbType.Int64)} AND {fieldName} < {queryBuilder.AddParameter(element[1].GetInt64(), DbType.Int64)}",
                FilterFn.GreaterThan => $"{fieldName} > {queryBuilder.AddParameter(element.GetInt64(), DbType.Int64)}",
                FilterFn.GreaterThanOrEqualTo => $"{fieldName} >= {queryBuilder.AddParameter(element.GetInt64(), DbType.Int64)}",
                FilterFn.LessThan => $"{fieldName} < {queryBuilder.AddParameter(element.GetInt64(), DbType.Int64)}",
                FilterFn.LessThanOrEqualTo => $"{fieldName} <= {queryBuilder.AddParameter(element.GetInt64(), DbType.Int64)}",
                FilterFn.Empty => $"{fieldName} IS NULL",
                FilterFn.NotEmpty => $"{fieldName} IS NOT NULL",
                _ => throw new NotImplementedException(),
            };
        }
        private static string BuildDateTimeFilter(SqlQueryBuilder queryBuilder, string fieldName, JsonElement element, FilterFn filterFn)
        {
            return filterFn switch
            {
                FilterFn.Equals => $"{fieldName} = {queryBuilder.AddParameter(element.GetDateTime(), DbType.DateTime)}",
                FilterFn.NotEquals => $"NOT {fieldName} = {queryBuilder.AddParameter(element.GetDateTime(), DbType.DateTime)}",
                FilterFn.Between => @$"{fieldName} > {queryBuilder.AddParameter(element[0].GetDateTime(), DbType.DateTime)}
                                    AND {fieldName} < {queryBuilder.AddParameter(element[1].GetDateTime(), DbType.DateTime)}",
                FilterFn.BetweenInclusive => $"{fieldName} BETWEEN {queryBuilder.AddParameter(element[0].GetDateTime(), DbType.DateTime)} AND {fieldName} < {queryBuilder.AddParameter(element[1].GetDateTime(), DbType.DateTime)}",
                FilterFn.GreaterThan => $"{fieldName} > {queryBuilder.AddParameter(element.GetDateTime(), DbType.DateTime)}",
                FilterFn.GreaterThanOrEqualTo => $"{fieldName} >= {queryBuilder.AddParameter(element.GetDateTime(), DbType.DateTime)}",
                FilterFn.LessThan => $"{fieldName} < {queryBuilder.AddParameter(element.GetDateTime(), DbType.DateTime)}",
                FilterFn.LessThanOrEqualTo => $"{fieldName} <= {queryBuilder.AddParameter(element.GetDateTime(), DbType.DateTime)}",
                FilterFn.Empty => $"{fieldName} IS NULL",
                FilterFn.NotEmpty => $"{fieldName} IS NOT NULL",
                _ => throw new NotImplementedException(),
            };
        }
        private static string BuildDateTimeOffsetFilter(SqlQueryBuilder queryBuilder, string fieldName, JsonElement element, FilterFn filterFn)
        {
            return filterFn switch
            {
                FilterFn.Equals => $"{fieldName} = {queryBuilder.AddParameter(element.GetDateTimeOffset(), DbType.DateTimeOffset)}",
                FilterFn.NotEquals => $"NOT {fieldName} = {queryBuilder.AddParameter(element.GetDateTimeOffset(), DbType.DateTimeOffset)}",
                FilterFn.Between => @$"{fieldName} > {queryBuilder.AddParameter(element[0].GetDateTimeOffset(), DbType.DateTimeOffset)}
                                    AND {fieldName} < {queryBuilder.AddParameter(element[1].GetDateTimeOffset(), DbType.DateTimeOffset)}",
                FilterFn.BetweenInclusive => $"{fieldName} BETWEEN {queryBuilder.AddParameter(element[0].GetDateTimeOffset(), DbType.DateTimeOffset)} AND {fieldName} < {queryBuilder.AddParameter(element[1].GetDateTimeOffset(), DbType.DateTimeOffset)}",
                FilterFn.GreaterThan => $"{fieldName} > {queryBuilder.AddParameter(element.GetDateTimeOffset(), DbType.DateTimeOffset)}",
                FilterFn.GreaterThanOrEqualTo => $"{fieldName} >= {queryBuilder.AddParameter(element.GetDateTimeOffset(), DbType.DateTimeOffset)}",
                FilterFn.LessThan => $"{fieldName} < {queryBuilder.AddParameter(element.GetDateTimeOffset(), DbType.DateTimeOffset)}",
                FilterFn.LessThanOrEqualTo => $"{fieldName} <= {queryBuilder.AddParameter(element.GetDateTimeOffset(), DbType.DateTimeOffset)}",
                FilterFn.Empty => $"{fieldName} IS NULL",
                FilterFn.NotEmpty => $"{fieldName} IS NOT NULL",
                _ => throw new NotImplementedException(),
            };
        }
        public static string Build(SqlQueryBuilder queryBuilder, List<FilterParams> filterParams)
        {
            CultureInfo culture = new CultureInfo("en-US");
            CultureInfo.CurrentCulture = culture;
            var filters = new List<string>();
            foreach (var filter in filterParams)
            {
                Type t = typeof(T);
                var property = t.GetProperty(filter.Field, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public) ?? throw FilterExceptions.InvalidFilterFieldException(filter.Field);
                string propertyTypeName = property.PropertyType.Name;
                bool isNullable = propertyTypeName.Contains("Nullable");
                if (isNullable)
                {
                    propertyTypeName = Nullable.GetUnderlyingType(property.PropertyType).Name;
                }
                string expression = propertyTypeName switch
                {
                    "String" => PredicateBuilder<T>.BuildStringFilter(queryBuilder, property.Name, filter.Value, filter.FilterFn),
                    "Int16" => PredicateBuilder<T>.BuildInt16Filter(queryBuilder, property.Name, filter.Value, filter.FilterFn),
                    "Int32" => PredicateBuilder<T>.BuildInt32Filter(queryBuilder, property.Name, filter.Value, filter.FilterFn),
                    "Int64" => PredicateBuilder<T>.BuildInt64Filter(queryBuilder, property.Name, filter.Value, filter.FilterFn),
                    "DateTime" => PredicateBuilder<T>.BuildDateTimeFilter(queryBuilder, property.Name, filter.Value, filter.FilterFn),
                    "DateTimeOffset" => PredicateBuilder<T>.BuildDateTimeOffsetFilter(queryBuilder, property.Name, filter.Value, filter.FilterFn),
                    _ => throw new ArgumentOutOfRangeException(),
                };
                filters.Add(expression);
            }
            if (filters.Count == 0)
            {
                return "1 = 1";
            }

            return string.Join("\n AND ", filters);
        }
    }
}
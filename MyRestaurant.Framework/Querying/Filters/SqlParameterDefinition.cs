using System.Data;

namespace MyRestaurant.Framework.Querying.Filters
{
    public sealed record SqlParameterDefinition(string Name, object? Value, DbType DbType);
}

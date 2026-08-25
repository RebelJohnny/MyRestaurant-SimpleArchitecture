using System.Data;

namespace MyRestaurant.Framework.Querying.Filters
{
    public sealed class SqlQueryBuilder
    {
        private readonly List<SqlParameterDefinition> _parameters = [];
        private int _parameterIndex;

        public string AddParameter(object? value, DbType dbType)
        {
            var name = $"@p{_parameterIndex++}";
            _parameters.Add(new SqlParameterDefinition(name, value, dbType));
            return name;
        }

        public IReadOnlyList<SqlParameterDefinition> Parameters => _parameters;
    }
}

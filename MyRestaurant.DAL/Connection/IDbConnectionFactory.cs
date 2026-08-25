using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace MyRestaurant.DAL.Connection
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
    public class SqlConnectionFactory(string connectionString) : IDbConnectionFactory
    {
        //private readonly string _connectionString = configuration.GetConnectionString("Restaurant")
        //        ?? throw new ArgumentNullException("Connection string is missing!");

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}

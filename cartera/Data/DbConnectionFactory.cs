using Microsoft.Data.SqlClient;
using System.Data;

namespace cartera.Data
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionFactory;

        public DbConnectionFactory(IConfiguration configuration)
        {
            _connectionFactory = configuration.GetConnectionString("Default") ??
                throw new InvalidOperationException("Falta la cadena de conexión 'Default' en el archivo de configuración.");
        }
        public IDbConnection CreateConnection() => new SqlConnection(_connectionFactory);
    }
}

using cartera.Data;
using cartera.Model;
using Dapper;

namespace cartera.Repository
{
    public class ClienteRepository 
    {
        public readonly DbConnectionFactory _connection;

        public ClienteRepository(DbConnectionFactory connection)=> _connection = connection;

        public async Task<IEnumerable<Cliente>>Obtener()
        {
            const string query = "SELECT id, Identificacion, nombre, correo FROM cartera.dbo.Cliente;";

            using var connection = _connection.CreateConnection();
            return await connection.QueryAsync<Cliente>(query);

        }

        public async Task<Cliente?> ObtenerPorId(int id)
        {
            const string query = "SELECT id, Identificacion, nombre, correo FROM cartera.dbo.Cliente WHERE id = @Id;";
            using var connection = _connection.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Cliente>(query, new { Id = id });
        }

        public async Task<int> Crear(Cliente cliente)
        {
            const string query = "INSERT INTO cartera.dbo.Cliente (Identificacion, nombre, correo) VALUES (@Identificacion, @Nombre, @Email); SELECT CAST(SCOPE_IDENTITY() as int);";
            using var connection = _connection.CreateConnection();
            return await connection.ExecuteScalarAsync<int>(query, cliente);
        }

        public async Task<bool> Actualizar(Cliente cliente)
        {
            const string query = "UPDATE cartera.dbo.Cliente SET Identificacion = @Identificacion, nombre = @Nombre, correo = @Email WHERE id = @Id;";
            using var connection = _connection.CreateConnection();
            var rowsAffected = await connection.ExecuteAsync(query, cliente);
            return rowsAffected > 0;
        }

        public async Task<bool> Eliminar(int id)
        {
            const string query = "DELETE FROM cartera.dbo.Cliente WHERE id = @Id;";
            using var connection = _connection.CreateConnection();
            var rowsAffected = await connection.ExecuteAsync(query, new { Id = id });
            return rowsAffected > 0;
        }
    }
}

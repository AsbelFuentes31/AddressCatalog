using Microsoft.Data.SqlClient;

namespace AddressCatalog.Infrastructure.Data;

public sealed class SqlConnectionFactory(string connectionString)
{
    public SqlConnection CreateConnection()
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("No se encontró la cadena de conexión DefaultConnection.");
        }

        return new SqlConnection(connectionString);
    }
}

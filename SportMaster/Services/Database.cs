using Microsoft.Data.SqlClient;

namespace SportMaster.Services;

public static class Database
{
    public static SqlConnection OpenConnection()
    {
        List<Exception> errors = [];

        foreach (var connectionString in DatabaseSettings.ConnectionStrings)
        {
            var connection = new SqlConnection(connectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch (Exception ex)
            {
                errors.Add(ex);
                connection.Dispose();
            }
        }

        throw new InvalidOperationException(
            "Не удалось подключиться к базе данных pr01. Проверьте имя сервера в DatabaseSettings.",
            errors.Count > 0 ? errors[0] : null);
    }
}

using Microsoft.Data.SqlClient;
using SportMaster.Models;

namespace SportMaster.Services;

public sealed class AuthService
{
    public AppUser? Authenticate(string login, string password)
    {
        const string sql = """
                           SELECT TOP (1)
                               u.user_id,
                               u.role_id,
                               u.LastName,
                               u.FirstName,
                               u.MiddleName,
                               u.login,
                               r.role
                           FROM dbo.Users AS u
                           INNER JOIN dbo.Roles AS r ON r.role_id = u.role_id
                           WHERE u.login = @login AND u.password = @password;
                           """;

        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@login", login);
        command.Parameters.AddWithValue("@password", password);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new AppUser
        {
            UserId = reader.GetInt32(0),
            RoleId = reader.GetInt32(1),
            LastName = reader.GetString(2),
            FirstName = reader.GetString(3),
            MiddleName = reader.IsDBNull(4) ? null : reader.GetString(4),
            Login = reader.GetString(5),
            RoleName = reader.GetString(6)
        };
    }
}

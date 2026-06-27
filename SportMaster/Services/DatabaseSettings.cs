namespace SportMaster.Services;

public static class DatabaseSettings
{
    public static readonly string[] ConnectionStrings =
    [
        "Server=localhost;Database=pr01;Trusted_Connection=True;TrustServerCertificate=True;",
        "Server=.;Database=pr01;Trusted_Connection=True;TrustServerCertificate=True;",
        "Server=localhost\\SQLEXPRESS;Database=pr01;Trusted_Connection=True;TrustServerCertificate=True;",
        "Server=.\\SQLEXPRESS;Database=pr01;Trusted_Connection=True;TrustServerCertificate=True;",
        "Server=(localdb)\\MSSQLLocalDB;Database=pr01;Trusted_Connection=True;TrustServerCertificate=True;"
    ];
}

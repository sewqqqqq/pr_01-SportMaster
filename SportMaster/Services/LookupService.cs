using Microsoft.Data.SqlClient;
using SportMaster.Models;

namespace SportMaster.Services;

public static class LookupService
{
    public static List<LookupItem> GetSuppliers()
    {
        const string sql = """
                           SELECT supplier_id, name
                           FROM dbo.Suppliers
                           ORDER BY name;
                           """;
        return ReadLookup(sql);
    }

    public static List<LookupItem> GetStatuses()
    {
        const string sql = """
                           SELECT status_id, status
                           FROM dbo.Statuses
                           ORDER BY status_id;
                           """;
        return ReadLookup(sql);
    }

    public static List<LookupItem> GetUsers()
    {
        const string sql = """
                           SELECT user_id,
                                  CONCAT(LastName, ' ', FirstName, CASE WHEN MiddleName IS NULL OR MiddleName = N'' THEN N'' ELSE CONCAT(' ', MiddleName) END)
                           FROM dbo.Users
                           ORDER BY LastName, FirstName;
                           """;
        return ReadLookup(sql);
    }

    public static List<LookupItem> GetPickUpPoints()
    {
        const string sql = """
                           SELECT PickUp_Point_id, Address
                           FROM dbo.PickUpPoints
                           ORDER BY PickUp_Point_id;
                           """;
        return ReadLookup(sql);
    }

    public static List<LookupItem> GetMeasurements()
    {
        const string sql = """
                           SELECT measurement_id, measurement
                           FROM dbo.Measurement
                           ORDER BY measurement_id;
                           """;
        return ReadLookup(sql);
    }

    public static List<LookupItem> GetCategories()
    {
        const string sql = """
                           SELECT category_id, name
                           FROM dbo.Categories
                           ORDER BY name;
                           """;
        return ReadLookup(sql);
    }

    public static List<LookupItem> GetProducers()
    {
        const string sql = """
                           SELECT producer_id, name
                           FROM dbo.Producers
                           ORDER BY name;
                           """;
        return ReadLookup(sql);
    }

    private static List<LookupItem> ReadLookup(string sql)
    {
        var items = new List<LookupItem>();

        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            items.Add(new LookupItem
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }

        return items;
    }
}

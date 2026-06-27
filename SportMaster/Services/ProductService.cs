using Microsoft.Data.SqlClient;
using SportMaster.Models;

namespace SportMaster.Services;

public sealed class ProductService
{
    public List<ProductListItem> GetProducts(string searchText, int? supplierId, string sortKey)
    {
        var items = new List<ProductListItem>();
        var orderClause = sortKey switch
        {
            "qty_asc" => "p.quantity ASC, p.product_id ASC",
            "qty_desc" => "p.quantity DESC, p.product_id DESC",
            "price_asc" => "p.price ASC, p.product_id ASC",
            "price_desc" => "p.price DESC, p.product_id DESC",
            _ => "p.product_id ASC"
        };

        var sql = $"""
                   SELECT p.product_id,
                          p.product_name_id,
                          p.article_id,
                          ISNULL(pn.name, N''),
                          ISNULL(p.description, N''),
                          p.price,
                          p.quantity,
                          p.supplier_id,
                          ISNULL(s.name, N''),
                          ISNULL(pr.name, N''),
                          ISNULL(c.name, N''),
                          ISNULL(m.measurement, N''),
                          ISNULL(p.sale, 0),
                          p.photo
                   FROM dbo.Products AS p
                   LEFT JOIN dbo.ProductNames AS pn ON pn.product_name_id = p.product_name_id
                   LEFT JOIN dbo.Suppliers AS s ON s.supplier_id = p.supplier_id
                   LEFT JOIN dbo.Producers AS pr ON pr.producer_id = p.producer_id
                   LEFT JOIN dbo.Categories AS c ON c.category_id = p.category_id
                   LEFT JOIN dbo.Measurement AS m ON m.measurement_id = p.measurement_id
                   WHERE (@search = N'' OR pn.name LIKE @like OR p.article_id LIKE @like OR ISNULL(p.description, N'') LIKE @like)
                     AND (@supplier_id IS NULL OR p.supplier_id = @supplier_id)
                   ORDER BY {orderClause};
                   """;

        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@search", searchText ?? string.Empty);
        command.Parameters.AddWithValue("@like", $"%{searchText ?? string.Empty}%");
        command.Parameters.AddWithValue("@supplier_id", (object?)supplierId ?? DBNull.Value);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(MapProduct(reader));
        }

        return items;
    }

    public ProductListItem? GetProductById(int productId)
    {
        const string sql = """
                           SELECT p.product_id,
                                  p.product_name_id,
                                  p.article_id,
                                  ISNULL(pn.name, N''),
                                  ISNULL(p.description, N''),
                                  p.price,
                                  p.quantity,
                                  p.supplier_id,
                                  ISNULL(s.name, N''),
                                  ISNULL(pr.name, N''),
                                  ISNULL(c.name, N''),
                                  ISNULL(m.measurement, N''),
                                  ISNULL(p.sale, 0),
                                  p.photo
                           FROM dbo.Products AS p
                           LEFT JOIN dbo.ProductNames AS pn ON pn.product_name_id = p.product_name_id
                           LEFT JOIN dbo.Suppliers AS s ON s.supplier_id = p.supplier_id
                           LEFT JOIN dbo.Producers AS pr ON pr.producer_id = p.producer_id
                           LEFT JOIN dbo.Categories AS c ON c.category_id = p.category_id
                           LEFT JOIN dbo.Measurement AS m ON m.measurement_id = p.measurement_id
                           WHERE p.product_id = @product_id;
                           """;

        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@product_id", productId);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return MapProduct(reader);
    }

    public int SaveProduct(int? productId, string name, string description, int price, int quantity, int supplierId)
    {
        using var connection = Database.OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            if (productId is null)
            {
                var productNameId = ExecuteScalarInt(connection, transaction, "SELECT ISNULL(MAX(product_name_id), 0) + 1 FROM dbo.ProductNames;");
                var newProductId = ExecuteScalarInt(connection, transaction, "SELECT ISNULL(MAX(product_id), 0) + 1 FROM dbo.Products;");
                var articleId = $"PRD{newProductId:000}";

                using var insertName = new SqlCommand("INSERT INTO dbo.ProductNames (product_name_id, name) VALUES (@id, @name);", connection, transaction);
                insertName.Parameters.AddWithValue("@id", productNameId);
                insertName.Parameters.AddWithValue("@name", name);
                insertName.ExecuteNonQuery();

                using var insertProduct = new SqlCommand("""
                                                         INSERT INTO dbo.Products
                                                         (product_id, article_id, product_name_id, measurement_id, price, supplier_id, producer_id, category_id, sale, quantity, description, photo)
                                                         VALUES
                                                         (@product_id, @article_id, @product_name_id, @measurement_id, @price, @supplier_id, @producer_id, @category_id, @sale, @quantity, @description, NULL);
                                                         """, connection, transaction);
                insertProduct.Parameters.AddWithValue("@product_id", newProductId);
                insertProduct.Parameters.AddWithValue("@article_id", articleId);
                insertProduct.Parameters.AddWithValue("@product_name_id", productNameId);
                insertProduct.Parameters.AddWithValue("@measurement_id", 2);
                insertProduct.Parameters.AddWithValue("@price", price);
                insertProduct.Parameters.AddWithValue("@supplier_id", supplierId);
                insertProduct.Parameters.AddWithValue("@producer_id", 1);
                insertProduct.Parameters.AddWithValue("@category_id", 1);
                insertProduct.Parameters.AddWithValue("@sale", 0);
                insertProduct.Parameters.AddWithValue("@quantity", quantity);
                insertProduct.Parameters.AddWithValue("@description", description);
                insertProduct.ExecuteNonQuery();

                transaction.Commit();
                return newProductId;
            }

            var existing = GetProductById(productId.Value);
            if (existing is null)
            {
                throw new InvalidOperationException("Товар не найден.");
            }

            using var updateName = new SqlCommand("UPDATE dbo.ProductNames SET name = @name WHERE product_name_id = @product_name_id;", connection, transaction);
            updateName.Parameters.AddWithValue("@name", name);
            updateName.Parameters.AddWithValue("@product_name_id", existing.ProductNameId);
            updateName.ExecuteNonQuery();

            using var updateProduct = new SqlCommand("""
                                                     UPDATE dbo.Products
                                                     SET price = @price,
                                                         supplier_id = @supplier_id,
                                                         quantity = @quantity,
                                                         description = @description
                                                     WHERE product_id = @product_id;
                                                     """, connection, transaction);
            updateProduct.Parameters.AddWithValue("@price", price);
            updateProduct.Parameters.AddWithValue("@supplier_id", supplierId);
            updateProduct.Parameters.AddWithValue("@quantity", quantity);
            updateProduct.Parameters.AddWithValue("@description", description);
            updateProduct.Parameters.AddWithValue("@product_id", productId.Value);
            updateProduct.ExecuteNonQuery();

            transaction.Commit();
            return productId.Value;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void DeleteProduct(int productId)
    {
        using var connection = Database.OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            var product = GetProductById(productId);
            if (product is null)
            {
                return;
            }

            using var deleteDetails = new SqlCommand("DELETE FROM dbo.OrderDetails WHERE article_id = @product_id;", connection, transaction);
            deleteDetails.Parameters.AddWithValue("@product_id", productId);
            deleteDetails.ExecuteNonQuery();

            using var delete = new SqlCommand("DELETE FROM dbo.Products WHERE product_id = @product_id;", connection, transaction);
            delete.Parameters.AddWithValue("@product_id", productId);
            delete.ExecuteNonQuery();

            using var deleteName = new SqlCommand("DELETE FROM dbo.ProductNames WHERE product_name_id = @product_name_id;", connection, transaction);
            deleteName.Parameters.AddWithValue("@product_name_id", product.ProductNameId);
            deleteName.ExecuteNonQuery();

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static ProductListItem MapProduct(SqlDataReader reader)
    {
        return new ProductListItem
        {
            ProductId = reader.GetInt32(0),
            ProductNameId = reader.GetInt32(1),
            ArticleId = reader.GetString(2),
            Name = reader.GetString(3),
            Description = reader.GetString(4),
            Price = reader.GetInt32(5),
            Quantity = reader.GetInt32(6),
            SupplierId = reader.GetInt32(7),
            SupplierName = reader.GetString(8),
            ProducerName = reader.GetString(9),
            CategoryName = reader.GetString(10),
            MeasurementName = reader.GetString(11),
            Sale = reader.GetInt32(12),
            PhotoSource = ProductPhotoHelper.LoadPhoto(reader.IsDBNull(13) ? null : (byte[])reader[13])
        };
    }

    private static int ExecuteScalarInt(SqlConnection connection, SqlTransaction transaction, string sql)
    {
        using var command = new SqlCommand(sql, connection, transaction);
        return Convert.ToInt32(command.ExecuteScalar());
    }
}

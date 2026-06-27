using Microsoft.Data.SqlClient;
using SportMaster.Models;

namespace SportMaster.Services;

public sealed class OrderService
{
    public List<OrderListItem> GetOrders(int? userId = null)
    {
        var sql = """
                           SELECT o.order_id,
                                  o.order_date,
                                  o.delivery_date,
                                  o.PickUpId,
                                  pp.Address,
                                  o.user_id,
                                  CONCAT(u.LastName, ' ', u.FirstName, CASE WHEN u.MiddleName IS NULL OR u.MiddleName = N'' THEN N'' ELSE CONCAT(' ', u.MiddleName) END),
                                  o.Code,
                                  o.status_id,
                                  st.status
                           FROM dbo.Orders AS o
                           INNER JOIN dbo.Users AS u ON u.user_id = o.user_id
                           INNER JOIN dbo.Statuses AS st ON st.status_id = o.status_id
                           INNER JOIN dbo.PickUpPoints AS pp ON pp.PickUp_Point_id = o.PickUpId
                           """;

        if (userId is null)
        {
            sql += " ORDER BY o.order_date DESC, o.order_id DESC;";
        }
        else
        {
            sql += " WHERE o.user_id = @user_id ORDER BY o.order_date DESC, o.order_id DESC;";
        }

        var items = new List<OrderListItem>();
        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(sql, connection);
        if (userId is not null)
        {
            command.Parameters.AddWithValue("@user_id", userId.Value);
        }
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            items.Add(new OrderListItem
            {
                OrderId = reader.GetInt32(0),
                OrderDate = reader.GetDateTime(1),
                DeliveryDate = reader.GetDateTime(2),
                PickUpId = reader.GetInt32(3),
                PickUpAddress = reader.GetString(4),
                UserId = reader.GetInt32(5),
                UserName = reader.GetString(6),
                Code = reader.GetInt32(7),
                StatusId = reader.GetInt32(8),
                StatusName = reader.GetString(9)
            });
        }

        return items;
    }

    public OrderListItem? GetOrderById(int orderId)
    {
        const string sql = """
                           SELECT o.order_id,
                                  o.order_date,
                                  o.delivery_date,
                                  o.PickUpId,
                                  pp.Address,
                                  o.user_id,
                                  CONCAT(u.LastName, ' ', u.FirstName, CASE WHEN u.MiddleName IS NULL OR u.MiddleName = N'' THEN N'' ELSE CONCAT(' ', u.MiddleName) END),
                                  o.Code,
                                  o.status_id,
                                  st.status
                           FROM dbo.Orders AS o
                           INNER JOIN dbo.Users AS u ON u.user_id = o.user_id
                           INNER JOIN dbo.Statuses AS st ON st.status_id = o.status_id
                           INNER JOIN dbo.PickUpPoints AS pp ON pp.PickUp_Point_id = o.PickUpId
                           WHERE o.order_id = @order_id;
                           """;

        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@order_id", orderId);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new OrderListItem
        {
            OrderId = reader.GetInt32(0),
            OrderDate = reader.GetDateTime(1),
            DeliveryDate = reader.GetDateTime(2),
            PickUpId = reader.GetInt32(3),
            PickUpAddress = reader.GetString(4),
            UserId = reader.GetInt32(5),
            UserName = reader.GetString(6),
            Code = reader.GetInt32(7),
            StatusId = reader.GetInt32(8),
            StatusName = reader.GetString(9)
        };
    }

    public OrderReceiptInfo? GetOrderReceipt(int orderId)
    {
        const string headerSql = """
                                 SELECT o.order_id,
                                        o.order_date,
                                        o.delivery_date,
                                        o.Code,
                                        CONCAT(u.LastName, ' ', u.FirstName, CASE WHEN u.MiddleName IS NULL OR u.MiddleName = N'' THEN N'' ELSE CONCAT(' ', u.MiddleName) END),
                                        pp.Address,
                                        st.status
                                 FROM dbo.Orders AS o
                                 INNER JOIN dbo.Users AS u ON u.user_id = o.user_id
                                 INNER JOIN dbo.Statuses AS st ON st.status_id = o.status_id
                                 INNER JOIN dbo.PickUpPoints AS pp ON pp.PickUp_Point_id = o.PickUpId
                                 WHERE o.order_id = @order_id;
                                 """;

        const string itemsSql = """
                                SELECT od.article_id,
                                       ISNULL(pn.name, N''),
                                       p.price,
                                       ISNULL(p.sale, 0),
                                       od.quantity,
                                       ISNULL(p.description, N''),
                                       p.photo
                                FROM dbo.OrderDetails AS od
                                INNER JOIN dbo.Products AS p ON p.product_id = od.article_id
                                INNER JOIN dbo.ProductNames AS pn ON pn.product_name_id = p.product_name_id
                                WHERE od.order_id = @order_id
                                ORDER BY od.OrderDetails_id;
                                """;

        using var connection = Database.OpenConnection();

        using var headerCommand = new SqlCommand(headerSql, connection);
        headerCommand.Parameters.AddWithValue("@order_id", orderId);
        using var headerReader = headerCommand.ExecuteReader();

        if (!headerReader.Read())
        {
            return null;
        }

        var orderDate = headerReader.GetDateTime(1);
        var deliveryDate = headerReader.GetDateTime(2);
        var code = headerReader.GetInt32(3);
        var clientName = headerReader.GetString(4);
        var pickupAddress = headerReader.GetString(5);
        var statusName = headerReader.GetString(6);

        headerReader.Close();

        using var itemsCommand = new SqlCommand(itemsSql, connection);
        itemsCommand.Parameters.AddWithValue("@order_id", orderId);
        using var itemsReader = itemsCommand.ExecuteReader();

        var items = new List<OrderLineItem>();
        while (itemsReader.Read())
        {
            var unitPrice = itemsReader.GetInt32(2);
            var sale = itemsReader.GetInt32(3);
            var quantity = itemsReader.GetInt32(4);
            items.Add(new OrderLineItem
            {
                ProductId = itemsReader.GetInt32(0),
                Name = itemsReader.GetString(1),
                UnitPrice = unitPrice,
                Sale = sale,
                Quantity = quantity,
                Description = itemsReader.GetString(5),
                PhotoSource = ProductPhotoHelper.LoadPhoto(itemsReader.IsDBNull(6) ? null : (byte[])itemsReader[6])
            });
        }

        return new OrderReceiptInfo
        {
            OrderId = orderId,
            OrderDate = orderDate,
            DeliveryDate = deliveryDate,
            Code = code,
            ClientName = clientName,
            PickUpAddress = pickupAddress,
            StatusName = statusName,
            Items = items
        };
    }

    public int SaveOrder(int? orderId, DateTime orderDate, int code, int statusId, int userId, int pickUpId, IReadOnlyCollection<OrderLineItem> items)
    {
        using var connection = Database.OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            if (items.Count == 0)
            {
                throw new InvalidOperationException("Добавьте хотя бы один товар.");
            }

            var deliveryDate = orderDate.AddDays(3);
            var normalizedItems = items
                .Select(item => new OrderLineItem
                {
                    ProductId = item.ProductId,
                    Name = item.Name,
                    Description = item.Description,
                    UnitPrice = item.UnitPrice,
                    Sale = item.Sale,
                    Quantity = Math.Max(1, item.Quantity),
                    MeasurementName = item.MeasurementName,
                    PhotoSource = item.PhotoSource
                })
                .ToList();

            if (orderId is not null)
            {
                var existingDetails = GetOrderDetailSnapshots(connection, transaction, orderId.Value);
                RestoreStock(connection, transaction, existingDetails);

                using var deleteDetails = new SqlCommand("DELETE FROM dbo.OrderDetails WHERE order_id = @order_id;", connection, transaction);
                deleteDetails.Parameters.AddWithValue("@order_id", orderId.Value);
                deleteDetails.ExecuteNonQuery();
            }

            if (orderId is null)
            {
                var newOrderId = ExecuteScalarInt(connection, transaction, "SELECT ISNULL(MAX(order_id), 0) + 1 FROM dbo.Orders;");
                using var insert = new SqlCommand("""
                                                  INSERT INTO dbo.Orders
                                                  (order_id, order_date, delivery_date, PickUpId, user_id, Code, status_id)
                                                  VALUES
                                                  (@order_id, @order_date, @delivery_date, @pick_up_id, @user_id, @code, @status_id);
                                                  """, connection, transaction);
                insert.Parameters.AddWithValue("@order_id", newOrderId);
                insert.Parameters.AddWithValue("@order_date", orderDate.Date);
                insert.Parameters.AddWithValue("@delivery_date", deliveryDate.Date);
                insert.Parameters.AddWithValue("@pick_up_id", pickUpId);
                insert.Parameters.AddWithValue("@user_id", userId);
                insert.Parameters.AddWithValue("@code", code);
                insert.Parameters.AddWithValue("@status_id", statusId);
                insert.ExecuteNonQuery();
                InsertOrderDetails(connection, transaction, newOrderId, normalizedItems);
                ReserveStock(connection, transaction, normalizedItems);
                transaction.Commit();
                return newOrderId;
            }

            using var update = new SqlCommand("""
                                              UPDATE dbo.Orders
                                              SET order_date = @order_date,
                                                  delivery_date = @delivery_date,
                                                  PickUpId = @pick_up_id,
                                                  user_id = @user_id,
                                                  Code = @code,
                                                  status_id = @status_id
                                              WHERE order_id = @order_id;
                                              """, connection, transaction);
            update.Parameters.AddWithValue("@order_id", orderId.Value);
            update.Parameters.AddWithValue("@order_date", orderDate.Date);
            update.Parameters.AddWithValue("@delivery_date", deliveryDate.Date);
            update.Parameters.AddWithValue("@pick_up_id", pickUpId);
            update.Parameters.AddWithValue("@user_id", userId);
            update.Parameters.AddWithValue("@code", code);
            update.Parameters.AddWithValue("@status_id", statusId);
            update.ExecuteNonQuery();

            InsertOrderDetails(connection, transaction, orderId.Value, normalizedItems);
            ReserveStock(connection, transaction, normalizedItems);
            transaction.Commit();
            return orderId.Value;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void DeleteOrder(int orderId)
    {
        using var connection = Database.OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            var existingDetails = GetOrderDetailSnapshots(connection, transaction, orderId);
            RestoreStock(connection, transaction, existingDetails);

            using var deleteDetails = new SqlCommand("DELETE FROM dbo.OrderDetails WHERE order_id = @order_id;", connection, transaction);
            deleteDetails.Parameters.AddWithValue("@order_id", orderId);
            deleteDetails.ExecuteNonQuery();

            using var deleteOrder = new SqlCommand("DELETE FROM dbo.Orders WHERE order_id = @order_id;", connection, transaction);
            deleteOrder.Parameters.AddWithValue("@order_id", orderId);
            deleteOrder.ExecuteNonQuery();

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void InsertOrderDetails(SqlConnection connection, SqlTransaction transaction, int orderId, IReadOnlyCollection<OrderLineItem> items)
    {
        var nextDetailId = ExecuteScalarInt(connection, transaction, "SELECT ISNULL(MAX(OrderDetails_id), 0) + 1 FROM dbo.OrderDetails;");

        foreach (var item in items)
        {
            using var insert = new SqlCommand("""
                                              INSERT INTO dbo.OrderDetails
                                              (OrderDetails_id, order_id, article_id, quantity)
                                              VALUES
                                              (@detail_id, @order_id, @article_id, @quantity);
                                              """, connection, transaction);
            insert.Parameters.AddWithValue("@detail_id", nextDetailId++);
            insert.Parameters.AddWithValue("@order_id", orderId);
            insert.Parameters.AddWithValue("@article_id", item.ProductId);
            insert.Parameters.AddWithValue("@quantity", item.Quantity);
            insert.ExecuteNonQuery();
        }
    }

    private static void ReserveStock(SqlConnection connection, SqlTransaction transaction, IReadOnlyCollection<OrderLineItem> items)
    {
        foreach (var item in items)
        {
            using var check = new SqlCommand("SELECT quantity FROM dbo.Products WHERE product_id = @product_id;", connection, transaction);
            check.Parameters.AddWithValue("@product_id", item.ProductId);

            var currentQuantity = Convert.ToInt32(check.ExecuteScalar());
            if (currentQuantity < item.Quantity)
            {
                throw new InvalidOperationException($"Недостаточно товара «{item.Name}» на складе.");
            }

            using var update = new SqlCommand("""
                                              UPDATE dbo.Products
                                              SET quantity = quantity - @quantity
                                              WHERE product_id = @product_id;
                                              """, connection, transaction);
            update.Parameters.AddWithValue("@quantity", item.Quantity);
            update.Parameters.AddWithValue("@product_id", item.ProductId);
            update.ExecuteNonQuery();
        }
    }

    private static List<OrderDetailSnapshot> GetOrderDetailSnapshots(SqlConnection connection, SqlTransaction transaction, int orderId)
    {
        const string sql = """
                           SELECT article_id, quantity
                           FROM dbo.OrderDetails
                           WHERE order_id = @order_id;
                           """;

        var items = new List<OrderDetailSnapshot>();
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@order_id", orderId);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new OrderDetailSnapshot(reader.GetInt32(0), reader.GetInt32(1)));
        }

        return items;
    }

    private static void RestoreStock(SqlConnection connection, SqlTransaction transaction, IEnumerable<OrderDetailSnapshot> items)
    {
        foreach (var item in items)
        {
            using var update = new SqlCommand("""
                                              UPDATE dbo.Products
                                              SET quantity = quantity + @quantity
                                              WHERE product_id = @product_id;
                                              """, connection, transaction);
            update.Parameters.AddWithValue("@quantity", item.Quantity);
            update.Parameters.AddWithValue("@product_id", item.ProductId);
            update.ExecuteNonQuery();
        }
    }

    private static int ExecuteScalarInt(SqlConnection connection, SqlTransaction transaction, string sql)
    {
        using var command = new SqlCommand(sql, connection, transaction);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private sealed record OrderDetailSnapshot(int ProductId, int Quantity);
}

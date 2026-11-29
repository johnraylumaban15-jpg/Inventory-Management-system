using System;
using System.Collections.Generic;
using System.Data;
using InventoryApp.BL;
using Microsoft.Data.SqlClient;

namespace InventoryApp.DL;

public class InventoryDL
{
    public List<InventoryItem> GetAllItems()
    {
        var items = new List<InventoryItem>();
        const string sql = @"
            SELECT ItemId, Name, Quantity, Price
            FROM dbo.InventoryItems
            ORDER BY ItemId DESC;";

        using SqlConnection conn = DatabaseHelper.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);

        conn.Open();
        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new InventoryItem
            {
                Id = reader.GetInt32(reader.GetOrdinal("ItemId")),
                Name = reader["Name"]?.ToString() ?? string.Empty,
                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                Price = reader.GetDecimal(reader.GetOrdinal("Price"))
            });
        }

        return items;
    }

    public bool AddItem(InventoryItem item)
    {
        const string sql = @"
            INSERT INTO dbo.InventoryItems (Name, Quantity, Price)
            VALUES (@Name, @Quantity, @Price);";

        using SqlConnection conn = DatabaseHelper.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = item.Name;
        cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
        var pPrice = cmd.Parameters.Add("@Price", SqlDbType.Decimal);
        pPrice.Precision = 18;
        pPrice.Scale = 2;
        pPrice.Value = item.Price;

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool UpdateStock(int id, int newQuantity)
    {
        const string sql = @"
            UPDATE dbo.InventoryItems
            SET Quantity = @Quantity
            WHERE ItemId = @ItemId;";

        using SqlConnection conn = DatabaseHelper.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = newQuantity;
        cmd.Parameters.Add("@ItemId", SqlDbType.Int).Value = id;

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool DeleteItem(int id)
    {
        const string sql = @"
            DELETE FROM dbo.InventoryItems
            WHERE ItemId = @ItemId;";

        using SqlConnection conn = DatabaseHelper.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@ItemId", SqlDbType.Int).Value = id;

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }
}
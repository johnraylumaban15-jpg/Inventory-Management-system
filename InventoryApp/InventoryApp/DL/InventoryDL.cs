using System;
using System.Collections.Generic;
using System.Data;
using InventoryApp.Models;
using Microsoft.Data.SqlClient;

namespace InventoryApp.DL;

public class InventoryDL
{
    public List<InventoryItem> GetAllItems()
    {
        const string sql = @"
            SELECT Id, Name, Quantity, Price
            FROM dbo.InventoryItems
            ORDER BY Id DESC;";

        var items = new List<InventoryItem>();

        using SqlConnection conn = DatabaseHelper.CreateConnection();
        using SqlCommand cmd = new(sql, conn);

        conn.Open();
        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new InventoryItem
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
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
            OUTPUT INSERTED.Id
            VALUES (@Name, @Quantity, @Price);";

        using SqlConnection conn = DatabaseHelper.CreateConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = item.Name;
        cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
        SqlParameter priceParam = cmd.Parameters.Add("@Price", SqlDbType.Decimal);
        priceParam.Precision = 18;
        priceParam.Scale = 2;
        priceParam.Value = item.Price;

        conn.Open();
        object? idObj = cmd.ExecuteScalar();
        if (idObj is null || idObj == DBNull.Value)
            return false;

        item.Id = Convert.ToInt32(idObj);
        return true;
    }

    public bool UpdateStock(int id, int newQuantity)
    {
        const string sql = @"
            UPDATE dbo.InventoryItems
            SET Quantity = @Quantity
            WHERE Id = @Id;";

        using SqlConnection conn = DatabaseHelper.CreateConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = newQuantity;

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool DeleteItem(int id)
    {
        const string sql = @"
            DELETE FROM dbo.InventoryItems
            WHERE Id = @Id;";

        using SqlConnection conn = DatabaseHelper.CreateConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }
}

using System;
using System.Data;
using InventoryApp.BL;
using Microsoft.Data.SqlClient;

namespace InventoryApp.DL;

public class AuthDL
{
    public bool UsernameExists(string username)
    {
        const string sql = "SELECT COUNT(1) FROM dbo.Users WHERE Username = @Username;";

        using SqlConnection conn = DatabaseHelper.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = username;

        conn.Open();
        int count = Convert.ToInt32(cmd.ExecuteScalar());
        return count > 0;
    }

    public bool CreateUser(User user)
    {
        const string sql = @"
            INSERT INTO dbo.Users (FullName, Username, PasswordHash, Role)
            VALUES (@FullName, @Username, @PasswordHash, @Role);";

        using SqlConnection conn = DatabaseHelper.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = user.FullName;
        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = user.Username;
        cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 256).Value = user.PasswordHash;
        cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 50).Value = user.Role;

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public User? GetUserByUsername(string username)
    {
        const string sql = @"
            SELECT UserId, FullName, Username, PasswordHash, Role
            FROM dbo.Users
            WHERE Username = @Username;";

        using SqlConnection conn = DatabaseHelper.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = username;

        conn.Open();
        using SqlDataReader reader = cmd.ExecuteReader();
        if (!reader.Read())
            return null;

        return new User
        {
            Id = reader.GetInt32(reader.GetOrdinal("UserId")),
            FullName = reader["FullName"]?.ToString() ?? string.Empty,
            Username = reader["Username"]?.ToString() ?? string.Empty,
            PasswordHash = reader["PasswordHash"]?.ToString() ?? string.Empty,
            Role = reader["Role"]?.ToString() ?? string.Empty
        };
    }

    public User? GetUserById(int userId)
    {
        const string sql = @"
            SELECT UserId, FullName, Username, PasswordHash, Role
            FROM dbo.Users
            WHERE UserId = @UserId;";

        using SqlConnection conn = DatabaseHelper.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        conn.Open();
        using SqlDataReader reader = cmd.ExecuteReader();
        if (!reader.Read())
            return null;

        return new User
        {
            Id = reader.GetInt32(reader.GetOrdinal("UserId")),
            FullName = reader["FullName"]?.ToString() ?? string.Empty,
            Username = reader["Username"]?.ToString() ?? string.Empty,
            PasswordHash = reader["PasswordHash"]?.ToString() ?? string.Empty,
            Role = reader["Role"]?.ToString() ?? string.Empty
        };
    }

    public bool UpdateProfile(int userId, string fullName, string username)
    {
        const string sql = @"
            UPDATE dbo.Users
            SET FullName = @FullName,
                Username = @Username
            WHERE UserId = @UserId;";

        using SqlConnection conn = DatabaseHelper.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
        cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = fullName;
        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = username;

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool UpdatePasswordHash(int userId, string newPasswordHash)
    {
        const string sql = @"
            UPDATE dbo.Users
            SET PasswordHash = @PasswordHash
            WHERE UserId = @UserId;";

        using SqlConnection conn = DatabaseHelper.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
        cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 256).Value = newPasswordHash;

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }
}
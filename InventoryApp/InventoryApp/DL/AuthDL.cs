using System;
using System.Data;
using InventoryApp.Models;
using Microsoft.Data.SqlClient;

namespace InventoryApp.DL;

public class AuthDL
{
    public bool UsernameExists(string username)
    {
        const string sql = @"
            SELECT COUNT(1)
            FROM dbo.Users
            WHERE LOWER(Username) = LOWER(@Username);";

        using SqlConnection conn = DatabaseHelper.CreateConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = username.Trim();

        conn.Open();
        int count = Convert.ToInt32(cmd.ExecuteScalar());
        return count > 0;
    }

    public bool CreateUser(User user)
    {
        if (UsernameExists(user.Username))
            return false;

        const string sql = @"
            INSERT INTO dbo.Users (FullName, Username, PasswordHash, Role, AvatarPath)
            OUTPUT INSERTED.Id
            VALUES (@FullName, @Username, @PasswordHash, @Role, @AvatarPath);";

        using SqlConnection conn = DatabaseHelper.CreateConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = user.FullName;
        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = user.Username;
        cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 256).Value = user.PasswordHash;
        cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 50).Value = user.Role;
        cmd.Parameters.Add("@AvatarPath", SqlDbType.NVarChar, 500).Value =
            string.IsNullOrWhiteSpace(user.AvatarPath) ? DBNull.Value : user.AvatarPath;

        conn.Open();
        object? idObj = cmd.ExecuteScalar();
        if (idObj is null || idObj == DBNull.Value)
            return false;

        user.Id = Convert.ToInt32(idObj);
        return true;
    }

    public User? GetUserByUsername(string username)
    {
        const string sql = @"
            SELECT TOP (1) Id, FullName, Username, PasswordHash, Role, AvatarPath
            FROM dbo.Users
            WHERE LOWER(Username) = LOWER(@Username);";

        using SqlConnection conn = DatabaseHelper.CreateConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = username.Trim();

        conn.Open();
        using SqlDataReader reader = cmd.ExecuteReader();
        return reader.Read() ? MapUser(reader) : null;
    }

    public User? GetUserById(int userId)
    {
        const string sql = @"
            SELECT TOP (1) Id, FullName, Username, PasswordHash, Role, AvatarPath
            FROM dbo.Users
            WHERE Id = @Id;";

        using SqlConnection conn = DatabaseHelper.CreateConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = userId;

        conn.Open();
        using SqlDataReader reader = cmd.ExecuteReader();
        return reader.Read() ? MapUser(reader) : null;
    }

    public bool UpdateProfile(int userId, string fullName, string username)
    {
        const string checkSql = @"
            SELECT COUNT(1)
            FROM dbo.Users
            WHERE LOWER(Username) = LOWER(@Username) AND Id <> @Id;";

        using SqlConnection conn = DatabaseHelper.CreateConnection();
        conn.Open();

        using (SqlCommand checkCmd = new(checkSql, conn))
        {
            checkCmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = username.Trim();
            checkCmd.Parameters.Add("@Id", SqlDbType.Int).Value = userId;
            if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                return false;
        }

        const string updateSql = @"
            UPDATE dbo.Users
            SET FullName = @FullName,
                Username = @Username
            WHERE Id = @Id;";

        using SqlCommand cmd = new(updateSql, conn);
        cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = fullName;
        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = username;
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = userId;

        return cmd.ExecuteNonQuery() > 0;
    }

    public bool UpdateUser(User updatedUser)
    {
        const string sql = @"
            UPDATE dbo.Users
            SET FullName = @FullName,
                Username = @Username,
                PasswordHash = @PasswordHash,
                Role = @Role,
                AvatarPath = @AvatarPath
            WHERE Id = @Id;";

        using SqlConnection conn = DatabaseHelper.CreateConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = updatedUser.Id;
        cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = updatedUser.FullName;
        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = updatedUser.Username;
        cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 256).Value = updatedUser.PasswordHash;
        cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 50).Value = updatedUser.Role;
        cmd.Parameters.Add("@AvatarPath", SqlDbType.NVarChar, 500).Value =
            string.IsNullOrWhiteSpace(updatedUser.AvatarPath) ? DBNull.Value : updatedUser.AvatarPath;

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool UpdatePasswordHash(int userId, string newPasswordHash)
    {
        const string sql = @"
            UPDATE dbo.Users
            SET PasswordHash = @PasswordHash
            WHERE Id = @Id;";

        using SqlConnection conn = DatabaseHelper.CreateConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = userId;
        cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 256).Value = newPasswordHash;

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    private static User MapUser(SqlDataReader reader)
    {
        return new User
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            FullName = reader.GetString(reader.GetOrdinal("FullName")),
            Username = reader.GetString(reader.GetOrdinal("Username")),
            PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
            Role = reader.GetString(reader.GetOrdinal("Role")),
            AvatarPath = reader.IsDBNull(reader.GetOrdinal("AvatarPath"))
                ? null
                : reader.GetString(reader.GetOrdinal("AvatarPath"))
        };
    }
}

using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace InventoryApp.BL;

public class AuthBL
{
    private readonly List<User> _users = new();
    private int _nextId = 1;

    public (bool Success, string Message) SignUp(string username, string password)
    {
        username = username.Trim();

        if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
            return (false, "Username must be at least 3 characters.");

        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            return (false, "Password must be at least 6 characters.");

        foreach (var u in _users)
        {
            if (u.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
                return (false, "Username already exists.");
        }

        _users.Add(new User
        {
            Id = _nextId++,
            Username = username,
            PasswordHash = HashPassword(password)
        });

        return (true, "Account created! You can now sign in.");
    }

    public (bool Success, string Message, User? User) SignIn(string username, string password)
    {
        username = username.Trim();
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return (false, "Please enter both username and password.", null);

        User? found = null;
        foreach (var u in _users)
        {
            if (u.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
            {
                found = u;
                break;
            }
        }

        if (found is null)
            return (false, "Invalid username or password.", null);

        string incomingHash = HashPassword(password);
        bool ok = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(found.PasswordHash),
            Encoding.UTF8.GetBytes(incomingHash));

        if (!ok)
            return (false, "Invalid username or password.", null);

        return (true, $"Welcome, {found.Username}!", found);
    }

    private static string HashPassword(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
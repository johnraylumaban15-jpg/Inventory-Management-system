using System;
using System.Security.Cryptography;
using System.Text;
using InventoryApp.DL;
using InventoryApp.Models;

namespace InventoryApp.BL;

public class AuthBL
{
    private readonly AuthDL _authDL;

    public AuthBL(AuthDL authDL)
    {
        _authDL = authDL;
    }

    public (bool Success, string Message, User? User) SignIn(string username, string password)
    {
        username = username.Trim();
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return (false, "Username and password are required.", null);

        User? user = _authDL.GetUserByUsername(username);
        if (user is null)
            return (false, "Invalid username or password.", null);

        string inputHash = HashPassword(password);
        if (!string.Equals(user.PasswordHash, inputHash, StringComparison.OrdinalIgnoreCase))
            return (false, "Invalid username or password.", null);

        return (true, $"Welcome, {user.FullName}!", user);
    }

    public (bool Success, string Message) SignUp(string fullName, string username, string password, string role)
    {
        fullName = fullName.Trim();
        username = username.Trim();
        role = string.IsNullOrWhiteSpace(role) ? "Staff" : role.Trim();

        if (string.IsNullOrWhiteSpace(fullName))
            return (false, "Full name is required.");

        if (string.IsNullOrWhiteSpace(username))
            return (false, "Username is required.");

        if (password.Length < 6)
            return (false, "Password must be at least 6 characters.");

        if (!string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(role, "Staff", StringComparison.OrdinalIgnoreCase))
        {
            role = "Staff";
        }

        if (_authDL.UsernameExists(username))
            return (false, "Username already exists.");

        var newUser = new User
        {
            FullName = fullName,
            Username = username,
            PasswordHash = HashPassword(password),
            Role = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "Staff"
        };

        bool created = _authDL.CreateUser(newUser);
        return created
            ? (true, "Account created successfully. You can now log in.")
            : (false, "Failed to create account.");
    }

    public (bool Success, string Message, User? UpdatedUser) UpdateProfile(User currentUser, string newFullName, string newUsername)
    {
        newFullName = newFullName.Trim();
        newUsername = newUsername.Trim();

        if (string.IsNullOrWhiteSpace(newFullName))
            return (false, "Full name is required.", null);

        if (string.IsNullOrWhiteSpace(newUsername))
            return (false, "Username is required.", null);

        bool updated = _authDL.UpdateProfile(currentUser.Id, newFullName, newUsername);
        if (!updated)
            return (false, "Username is already taken or account was not found.", null);

        User? refreshed = _authDL.GetUserById(currentUser.Id);
        return (true, "Profile updated successfully.", refreshed);
    }

    public (bool Success, string Message) UpdateAvatarPath(int userId, string? avatarPath)
    {
        User? user = _authDL.GetUserById(userId);
        if (user is null)
            return (false, "User account not found.");

        user.AvatarPath = avatarPath;
        bool saved = _authDL.UpdateUser(user);
        return saved
            ? (true, "Profile picture saved.")
            : (false, "Failed to save profile picture.");
    }

    public (bool Success, string Message) ChangePassword(int userId, string currentPassword, string newPassword, string confirmNewPassword)
    {
        if (string.IsNullOrWhiteSpace(currentPassword))
            return (false, "Current password is required.");

        if (newPassword.Length < 6)
            return (false, "New password must be at least 6 characters.");

        if (newPassword != confirmNewPassword)
            return (false, "New passwords do not match.");

        User? user = _authDL.GetUserById(userId);
        if (user is null)
            return (false, "User account not found.");

        string currentHash = HashPassword(currentPassword);
        if (!string.Equals(user.PasswordHash, currentHash, StringComparison.OrdinalIgnoreCase))
            return (false, "Current password is incorrect.");

        bool updated = _authDL.UpdatePasswordHash(userId, HashPassword(newPassword));
        return updated
            ? (true, "Password updated successfully.")
            : (false, "Failed to update password.");
    }

    private static string HashPassword(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}

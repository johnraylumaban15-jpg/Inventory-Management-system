using System;
using System.Security.Cryptography;
using System.Text;
using InventoryApp.DL;

namespace InventoryApp.BL;

public class AuthBL
{
    private readonly AuthDL _authDL;

    public AuthBL(AuthDL authDL)
    {
        _authDL = authDL;
    }

    public (bool Success, string Message) SignUp(
        string fullName,
        string username,
        string password,
        string role)
    {
        string trimmedName = fullName.Trim();
        string trimmedUser = username.Trim();
        string normalizedRole = string.Equals(role.Trim(), "Admin", StringComparison.OrdinalIgnoreCase)
            ? "Admin"
            : "Staff";

        if (string.IsNullOrWhiteSpace(trimmedName))
            return (false, "Full name is required.");

        if (string.IsNullOrWhiteSpace(trimmedUser))
            return (false, "Username is required.");

        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            return (false, "Password must be at least 6 characters.");

        if (_authDL.UsernameExists(trimmedUser))
            return (false, "Username already exists.");

        var user = new User
        {
            FullName = trimmedName,
            Username = trimmedUser,
            PasswordHash = ComputeSha256Hash(password),
            Role = normalizedRole
        };

        bool created = _authDL.CreateUser(user);
        return created
            ? (true, "Account created successfully.")
            : (false, "Failed to create account.");
    }

    public (bool Success, string Message, User? User) SignIn(string username, string password)
    {
        string trimmedUser = username.Trim();
        if (string.IsNullOrWhiteSpace(trimmedUser) || string.IsNullOrWhiteSpace(password))
            return (false, "Please enter both username and password.", null);

        User? user = _authDL.GetUserByUsername(trimmedUser);
        if (user is null || string.IsNullOrEmpty(user.PasswordHash))
            return (false, "Invalid username or password.", null);

        if (!VerifySha256(password, user.PasswordHash))
            return (false, "Invalid username or password.", null);

        return (true, "Login successful.", user);
    }

    public (bool Success, string Message, User? UpdatedUser) UpdateProfile(
        User currentUser,
        string newFullName,
        string newUsername)
    {
        string trimmedName = newFullName.Trim();
        string trimmedUser = newUsername.Trim();

        if (string.IsNullOrWhiteSpace(trimmedName))
            return (false, "Full name is required.", null);

        if (string.IsNullOrWhiteSpace(trimmedUser))
            return (false, "Username is required.", null);

        bool saved = _authDL.UpdateProfile(currentUser.Id, trimmedName, trimmedUser);
        if (!saved)
            return (false, "Failed to update profile in the database.", null);

        var updated = new User
        {
            Id = currentUser.Id,
            FullName = trimmedName,
            Username = trimmedUser,
            Role = currentUser.Role
        };

        return (true, "Profile updated successfully.", updated);
    }

    public (bool Success, string Message) ChangePassword(
        int userId,
        string currentPassword,
        string newPassword,
        string confirmPassword)
    {
        if (string.IsNullOrWhiteSpace(currentPassword) ||
            string.IsNullOrWhiteSpace(newPassword) ||
            string.IsNullOrWhiteSpace(confirmPassword))
        {
            return (false, "Please fill in all password fields.");
        }

        if (newPassword.Length < 6)
            return (false, "New password must be at least 6 characters.");

        if (newPassword != confirmPassword)
            return (false, "New password and confirmation do not match.");

        User? user = _authDL.GetUserById(userId);
        if (user is null || string.IsNullOrEmpty(user.PasswordHash) || !VerifySha256(currentPassword, user.PasswordHash))
            return (false, "Current password is incorrect.");

        string newHash = ComputeSha256Hash(newPassword);
        bool updated = _authDL.UpdatePasswordHash(userId, newHash);

        return updated
            ? (true, "Password updated successfully.")
            : (false, "Failed to update password in the database.");
    }

    private static string ComputeSha256Hash(string input)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }

    private static bool VerifySha256(string plainPassword, string storedHash)
    {
        byte[] computedBytes = Encoding.UTF8.GetBytes(ComputeSha256Hash(plainPassword));
        byte[] storedBytes = Encoding.UTF8.GetBytes(storedHash.Trim());

        if (computedBytes.Length != storedBytes.Length)
            return false;

        return CryptographicOperations.FixedTimeEquals(computedBytes, storedBytes);
    }
}
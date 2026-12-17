using System;
using System.Collections.Generic;
using System.Linq;
using InventoryApp.Models;

namespace InventoryApp.DL;

public class AuthDL
{
    private const string UsersFile = "users.json";

    public bool UsernameExists(string username)
    {
        List<User> users = JsonStorageHelper.LoadList<User>(UsersFile);
        return users.Any(u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));
    }

    public bool CreateUser(User user)
    {
        List<User> users = JsonStorageHelper.LoadList<User>(UsersFile);

        if (users.Any(u => string.Equals(u.Username, user.Username, StringComparison.OrdinalIgnoreCase)))
            return false;

        user.Id = users.Count == 0 ? 1 : users.Max(u => u.Id) + 1;
        users.Add(user);
        JsonStorageHelper.SaveList(UsersFile, users);
        return true;
    }

    public User? GetUserByUsername(string username)
    {
        List<User> users = JsonStorageHelper.LoadList<User>(UsersFile);
        return users.FirstOrDefault(u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));
    }

    public User? GetUserById(int userId)
    {
        List<User> users = JsonStorageHelper.LoadList<User>(UsersFile);
        return users.FirstOrDefault(u => u.Id == userId);
    }

    public bool UpdateProfile(int userId, string fullName, string username)
    {
        List<User> users = JsonStorageHelper.LoadList<User>(UsersFile);
        User? target = users.FirstOrDefault(u => u.Id == userId);
        if (target is null)
            return false;

        bool duplicateUsername = users.Any(u =>
            u.Id != userId &&
            string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));

        if (duplicateUsername)
            return false;

        target.FullName = fullName;
        target.Username = username;

        JsonStorageHelper.SaveList(UsersFile, users);
        return true;
    }

    public bool UpdateUser(User updatedUser)
    {
        List<User> users = JsonStorageHelper.LoadList<User>(UsersFile);
        int index = users.FindIndex(u => u.Id == updatedUser.Id);
        if (index < 0)
            return false;

        users[index] = updatedUser;
        JsonStorageHelper.SaveList(UsersFile, users);
        return true;
    }

    public bool UpdatePasswordHash(int userId, string newPasswordHash)
    {
        List<User> users = JsonStorageHelper.LoadList<User>(UsersFile);
        User? target = users.FirstOrDefault(u => u.Id == userId);
        if (target is null)
            return false;

        target.PasswordHash = newPasswordHash;
        JsonStorageHelper.SaveList(UsersFile, users);
        return true;
    }
}

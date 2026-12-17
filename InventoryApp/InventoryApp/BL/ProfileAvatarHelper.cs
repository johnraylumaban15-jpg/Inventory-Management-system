using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using InventoryApp.Models;

namespace InventoryApp.Helpers;

public static class ProfileAvatarHelper
{
    public static string GetAvatarsFolder()
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "Data", "avatars");
        Directory.CreateDirectory(folder);
        return folder;
    }

    public static void LoadAvatar(PictureBox? pictureBox, User? user)
    {
        if (pictureBox == null)
        {
            return;
        }

        pictureBox.Image?.Dispose();
        pictureBox.Image = null;

        if (user == null || string.IsNullOrWhiteSpace(user.AvatarPath))
        {
            return;
        }

        string normalizedRelativePath = user.AvatarPath.Replace('/', Path.DirectorySeparatorChar);
        string fullPath = Path.Combine(AppContext.BaseDirectory, normalizedRelativePath);

        if (!File.Exists(fullPath))
        {
            return;
        }

        byte[] imageBytes = File.ReadAllBytes(fullPath);
        using var ms = new MemoryStream(imageBytes);
        pictureBox.Image = Image.FromStream(ms);
    }

    public static bool TrySelectAndSaveAvatar(
        IWin32Window owner,
        User currentUser,
        PictureBox? pictureBox,
        Action<User>? saveUserAction)
    {
        if (currentUser == null)
        {
            return false;
        }

        using OpenFileDialog dialog = new OpenFileDialog
        {
            Title = "Select Profile Picture",
            Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp",
            Multiselect = false
        };

        if (dialog.ShowDialog(owner) != DialogResult.OK)
        {
            return false;
        }

        string extension = Path.GetExtension(dialog.FileName).ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = ".png";
        }

        string fileName = $"user_{currentUser.Id}{extension}";
        string destinationFullPath = Path.Combine(GetAvatarsFolder(), fileName);

        File.Copy(dialog.FileName, destinationFullPath, overwrite: true);

        currentUser.AvatarPath = $"Data/avatars/{fileName}";
        saveUserAction?.Invoke(currentUser);

        LoadAvatar(pictureBox, currentUser);
        return true;
    }
}

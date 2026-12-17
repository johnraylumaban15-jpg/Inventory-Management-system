using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using InventoryApp.BL;
using InventoryApp.Helpers;
using InventoryApp.Models;

namespace InventoryApp.UI;

public partial class ProfileSettingsForm : Form
{
    private readonly AuthBL _authBL;
    private User _currentUser;

    private readonly TabControl tabSettings = new();

    private readonly PictureBox picProfile = new();
    private readonly Button btnChoosePhoto = new();
    private readonly Label lblDisplayFullName = new();
    private readonly Label lblDisplayUsername = new();
    private readonly Label lblDisplayRole = new();

    private readonly TextBox txtEditFullName = new();
    private readonly TextBox txtEditUsername = new();
    private readonly Button btnSaveProfile = new();

    private readonly TextBox txtCurrentPassword = new();
    private readonly TextBox txtNewPassword = new();
    private readonly TextBox txtConfirmNewPassword = new();
    private readonly Button btnSavePassword = new();

    private readonly Button btnClose = new();

    public User CurrentUser => _currentUser;

    public ProfileSettingsForm(AuthBL authBL, User currentUser)
    {
        InitializeComponent();
        DoubleBuffered = true;
        _authBL = authBL;
        _currentUser = currentUser;

        BuildLayout();
        RefreshProfileSummary();
    }

    private void BuildLayout()
    {
        Text = "StockBuddy - Profile & Account Settings";
        Size = new Size(640, 560);
        MinimumSize = new Size(560, 500);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(26, 23, 38);
        Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var topBar = new LinearGradientBrush(
                new Rectangle(0, 0, Math.Max(1, ClientSize.Width), 4),
                Color.FromArgb(124, 92, 230),
                Color.FromArgb(196, 181, 253),
                LinearGradientMode.Horizontal);
            e.Graphics.FillRectangle(topBar, 0, 0, ClientSize.Width, 4);
        };

        var lblHeader = new Label
        {
            Text = "Account & Profile Settings",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(24, 18),
            AutoSize = true
        };

        tabSettings.Location = new Point(24, 62);
        tabSettings.Size = new Size(576, 404);
        tabSettings.Font = new Font("Segoe UI", 10f, FontStyle.Bold);

        var tabOverview = new TabPage("Profile")
        {
            BackColor = Color.FromArgb(34, 30, 50),
            ForeColor = Color.White
        };

        var tabEditProfile = new TabPage("Edit Profile")
        {
            BackColor = Color.FromArgb(34, 30, 50),
            ForeColor = Color.White
        };

        var tabEditPassword = new TabPage("Edit Password")
        {
            BackColor = Color.FromArgb(34, 30, 50),
            ForeColor = Color.White
        };

        picProfile.Location = new Point(28, 28);
        picProfile.Size = new Size(120, 120);
        picProfile.BackColor = Color.FromArgb(44, 40, 62);
        picProfile.BorderStyle = BorderStyle.FixedSingle;
        picProfile.SizeMode = PictureBoxSizeMode.Zoom;

        btnChoosePhoto.Text = "Change Photo";
        btnChoosePhoto.Location = new Point(28, 158);
        btnChoosePhoto.Size = new Size(120, 36);
        StylePurpleButton(btnChoosePhoto, Color.FromArgb(124, 92, 230));
        btnChoosePhoto.Click += btnChoosePhoto_Click;

        var lblNameCaption = new Label { Text = "Full Name", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(168, 164, 190), Location = new Point(176, 30), AutoSize = true };
        lblDisplayFullName.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        lblDisplayFullName.ForeColor = Color.White;
        lblDisplayFullName.Location = new Point(176, 54);
        lblDisplayFullName.AutoSize = true;

        var lblUserCaption = new Label { Text = "Username", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(168, 164, 190), Location = new Point(176, 104), AutoSize = true };
        lblDisplayUsername.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        lblDisplayUsername.ForeColor = Color.FromArgb(196, 181, 253);
        lblDisplayUsername.Location = new Point(176, 128);
        lblDisplayUsername.AutoSize = true;

        var lblRoleCaption = new Label { Text = "Account Role", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(168, 164, 190), Location = new Point(176, 178), AutoSize = true };
        lblDisplayRole.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        lblDisplayRole.ForeColor = Color.FromArgb(134, 239, 172);
        lblDisplayRole.Location = new Point(176, 202);
        lblDisplayRole.AutoSize = true;

        tabOverview.Controls.AddRange(new Control[]
        {
            picProfile, btnChoosePhoto,
            lblNameCaption, lblDisplayFullName,
            lblUserCaption, lblDisplayUsername,
            lblRoleCaption, lblDisplayRole
        });

        var lblEditName = new Label { Text = "Full Name", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.White, Location = new Point(28, 28), AutoSize = true };
        txtEditFullName.Location = new Point(28, 54);
        txtEditFullName.Size = new Size(504, 38);
        StyleDarkInput(txtEditFullName);

        var lblEditUser = new Label { Text = "Username", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.White, Location = new Point(28, 110), AutoSize = true };
        txtEditUsername.Location = new Point(28, 136);
        txtEditUsername.Size = new Size(504, 38);
        StyleDarkInput(txtEditUsername);

        btnSaveProfile.Text = "Save Profile Changes";
        btnSaveProfile.Location = new Point(28, 204);
        btnSaveProfile.Size = new Size(220, 44);
        StylePurpleButton(btnSaveProfile, Color.FromArgb(124, 92, 230));
        btnSaveProfile.Click += btnSaveProfile_Click;

        tabEditProfile.Controls.AddRange(new Control[]
        {
            lblEditName, txtEditFullName,
            lblEditUser, txtEditUsername,
            btnSaveProfile
        });

        var lblCurPass = new Label { Text = "Current Password", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.White, Location = new Point(28, 22), AutoSize = true };
        txtCurrentPassword.Location = new Point(28, 46);
        txtCurrentPassword.Size = new Size(504, 36);
        txtCurrentPassword.UseSystemPasswordChar = true;
        StyleDarkInput(txtCurrentPassword);

        var lblNewPass = new Label { Text = "New Password (min. 6 characters)", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.White, Location = new Point(28, 96), AutoSize = true };
        txtNewPassword.Location = new Point(28, 120);
        txtNewPassword.Size = new Size(504, 36);
        txtNewPassword.UseSystemPasswordChar = true;
        StyleDarkInput(txtNewPassword);

        var lblConfirmNew = new Label { Text = "Confirm New Password", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.White, Location = new Point(28, 170), AutoSize = true };
        txtConfirmNewPassword.Location = new Point(28, 194);
        txtConfirmNewPassword.Size = new Size(504, 36);
        txtConfirmNewPassword.UseSystemPasswordChar = true;
        StyleDarkInput(txtConfirmNewPassword);

        btnSavePassword.Text = "Update Password";
        btnSavePassword.Location = new Point(28, 252);
        btnSavePassword.Size = new Size(220, 44);
        StylePurpleButton(btnSavePassword, Color.FromArgb(76, 110, 245));
        btnSavePassword.Click += btnSavePassword_Click;

        tabEditPassword.Controls.AddRange(new Control[]
        {
            lblCurPass, txtCurrentPassword,
            lblNewPass, txtNewPassword,
            lblConfirmNew, txtConfirmNewPassword,
            btnSavePassword
        });

        tabSettings.TabPages.AddRange(new[] { tabOverview, tabEditProfile, tabEditPassword });

        btnClose.Text = "Close";
        btnClose.Location = new Point(476, 480);
        btnClose.Size = new Size(124, 40);
        btnClose.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btnClose.ForeColor = Color.White;
        btnClose.BackColor = Color.FromArgb(56, 51, 78);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Cursor = Cursors.Hand;
        btnClose.Click += (s, e) => Close();

        Controls.AddRange(new Control[] { lblHeader, tabSettings, btnClose });
    }

    private void RefreshProfileSummary()
    {
        ProfileAvatarHelper.LoadAvatar(picProfile, _currentUser);

        lblDisplayFullName.Text = _currentUser.FullName;
        lblDisplayUsername.Text = _currentUser.Username;
        lblDisplayRole.Text = _currentUser.Role;

        txtEditFullName.Text = _currentUser.FullName;
        txtEditUsername.Text = _currentUser.Username;
    }

    private void btnChoosePhoto_Click(object? sender, EventArgs e)
    {
        try
        {
            bool updated = ProfileAvatarHelper.TrySelectAndSaveAvatar(
                this,
                _currentUser,
                picProfile,
                userToSave =>
                {
                    var saveResult = _authBL.UpdateAvatarPath(userToSave.Id, userToSave.AvatarPath);
                    if (!saveResult.Success)
                    {
                        throw new InvalidOperationException(saveResult.Message);
                    }
                });

            if (updated)
            {
                MessageBox.Show(
                    "Profile picture updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to update profile picture: {ex.Message}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private static void StyleDarkInput(TextBox box)
    {
        box.Font = new Font("Segoe UI", 10.5f);
        box.BackColor = Color.FromArgb(44, 40, 62);
        box.ForeColor = Color.White;
        box.BorderStyle = BorderStyle.FixedSingle;
    }

    private static void StylePurpleButton(Button btn, Color fill)
    {
        btn.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        btn.ForeColor = Color.White;
        btn.BackColor = fill;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Cursor = Cursors.Hand;
    }

    private void btnSaveProfile_Click(object? sender, EventArgs e)
    {
        try
        {
            var result = _authBL.UpdateProfile(
                _currentUser,
                txtEditFullName.Text,
                txtEditUsername.Text);

            MessageBox.Show(result.Message, result.Success ? "Success" : "Error",
                MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (result.Success && result.UpdatedUser is not null)
            {
                _currentUser = result.UpdatedUser;
                RefreshProfileSummary();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database error while updating profile: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSavePassword_Click(object? sender, EventArgs e)
    {
        try
        {
            var result = _authBL.ChangePassword(
                _currentUser.Id,
                txtCurrentPassword.Text,
                txtNewPassword.Text,
                txtConfirmNewPassword.Text);

            MessageBox.Show(result.Message, result.Success ? "Success" : "Error",
                MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (result.Success)
            {
                txtCurrentPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmNewPassword.Clear();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database error while changing password: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

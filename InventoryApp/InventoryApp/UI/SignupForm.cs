using System;
using System.Drawing;
using System.Windows.Forms;
using InventoryApp.BL;

namespace InventoryApp.UI;

public partial class SignUpForm : Form
{
    private readonly AuthBL _authBL;

    private readonly Panel pnlOuter = new();
    private readonly Panel pnlCard = new();
    private readonly Label lblTopTitle = new();

    private readonly TextBox txtFullName = new();
    private readonly TextBox txtCompanyCode = new();
    private readonly TextBox txtUsername = new();
    private readonly TextBox txtPassword = new();
    private readonly TextBox txtConfirmPassword = new();
    private readonly Button btnRegister = new();
    private readonly Button btnBack = new();

    public SignUpForm(AuthBL authBL)
    {
        InitializeComponent();
        _authBL = authBL;
        BuildLayout();
    }

    private void BuildLayout()
    {
        Text = "Inventory Management System - Create Account";
        Size = new Size(760, 680);
        MinimumSize = new Size(520, 620);
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = true;

        lblTopTitle.Text = "Inventory Management System";
        lblTopTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        lblTopTitle.AutoSize = true;

        pnlCard.Size = new Size(420, 540);
        pnlCard.BorderStyle = BorderStyle.FixedSingle;

        var lblHeading = new Label
        {
            Text = "Create new account",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            Location = new Point(0, 16),
            Size = new Size(418, 28),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblFullName = new Label { Text = "Full Name:", Font = new Font("Segoe UI", 9.5f), Location = new Point(36, 54), AutoSize = true };
        txtFullName.PlaceholderText = "Full Name";
        txtFullName.Font = new Font("Segoe UI", 10);
        txtFullName.Location = new Point(36, 76);
        txtFullName.Size = new Size(346, 28);

        var lblCompany = new Label { Text = "Company Code:", Font = new Font("Segoe UI", 9.5f), Location = new Point(36, 114), AutoSize = true };
        txtCompanyCode.PlaceholderText = "Company Code";
        txtCompanyCode.Font = new Font("Segoe UI", 10);
        txtCompanyCode.Location = new Point(36, 136);
        txtCompanyCode.Size = new Size(346, 28);

        var lblUser = new Label { Text = "Username / Email:", Font = new Font("Segoe UI", 9.5f), Location = new Point(36, 174), AutoSize = true };
        txtUsername.PlaceholderText = "Username or email";
        txtUsername.Font = new Font("Segoe UI", 10);
        txtUsername.Location = new Point(36, 196);
        txtUsername.Size = new Size(346, 28);

        var lblPass = new Label { Text = "Password:", Font = new Font("Segoe UI", 9.5f), Location = new Point(36, 234), AutoSize = true };
        txtPassword.PlaceholderText = "Password (min. 4 characters)";
        txtPassword.Font = new Font("Segoe UI", 10);
        txtPassword.Location = new Point(36, 256);
        txtPassword.Size = new Size(346, 28);
        txtPassword.UseSystemPasswordChar = true;

        var lblConfirm = new Label { Text = "Confirm Password:", Font = new Font("Segoe UI", 9.5f), Location = new Point(36, 294), AutoSize = true };
        txtConfirmPassword.PlaceholderText = "Confirm password";
        txtConfirmPassword.Font = new Font("Segoe UI", 10);
        txtConfirmPassword.Location = new Point(36, 316);
        txtConfirmPassword.Size = new Size(346, 28);
        txtConfirmPassword.UseSystemPasswordChar = true;

        btnRegister.Text = "Register";
        btnRegister.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        btnRegister.Location = new Point(36, 372);
        btnRegister.Size = new Size(346, 38);
        btnRegister.Click += btnRegister_Click;

        btnBack.Text = "Back to Login";
        btnBack.Font = new Font("Segoe UI", 9.5f);
        btnBack.Location = new Point(135, 422);
        btnBack.Size = new Size(148, 32);
        btnBack.Click += (s, e) => Close();

        pnlCard.Controls.AddRange(new Control[]
        {
            lblHeading,
            lblFullName, txtFullName,
            lblCompany, txtCompanyCode,
            lblUser, txtUsername,
            lblPass, txtPassword,
            lblConfirm, txtConfirmPassword,
            btnRegister, btnBack
        });

        pnlOuter.Size = new Size(460, 600);
        pnlOuter.Controls.AddRange(new Control[] { lblTopTitle, pnlCard });
        Controls.Add(pnlOuter);

        AcceptButton = btnRegister;
        Resize += (s, e) => CenterContent();
        CenterContent();
    }

    private void CenterContent()
    {
        pnlOuter.Location = new Point(
            Math.Max(16, (ClientSize.Width - pnlOuter.Width) / 2),
            Math.Max(12, (ClientSize.Height - pnlOuter.Height) / 2)
        );

        lblTopTitle.Location = new Point(
            Math.Max(0, (pnlCard.Width - lblTopTitle.Width) / 2),
            6
        );

        pnlCard.Location = new Point(20, 46);
    }

    private void btnRegister_Click(object? sender, EventArgs e)
    {
        if (txtPassword.Text != txtConfirmPassword.Text)
        {
            MessageBox.Show("Passwords do not match.", "Registration Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var result = _authBL.SignUp(txtUsername.Text, txtPassword.Text);
        MessageBox.Show(result.Message, result.Success ? "Success" : "Error",
            MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (result.Success)
        {
            Close();
        }
    }
}
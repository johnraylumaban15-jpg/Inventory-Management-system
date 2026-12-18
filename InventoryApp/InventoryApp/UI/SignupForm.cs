using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using InventoryApp.BL;
using InventoryApp.DL;

namespace InventoryApp.UI;

public partial class SignUpForm : Form
{
    private readonly AuthBL _authBL;
    private readonly InventoryBL _inventoryBL;

    public SignUpForm(AuthBL authBL)
        : this(authBL, new InventoryBL(new InventoryDL()))
    {
    }

    public SignUpForm(AuthBL authBL, InventoryBL inventoryBL)
    {
        _authBL = authBL;
        _inventoryBL = inventoryBL;

        InitializeComponent();

        btnSignUp.Click += BtnSignUp_Click;
        lnkBackToSignIn.LinkClicked += (_, _) => Close();
        AcceptButton = btnSignUp;
    }

    private void BtnSignUp_Click(object? sender, EventArgs e)
    {
        lblStatus.ForeColor = Color.FromArgb(248, 113, 113);
        lblStatus.Text = string.Empty;

        string firstName = txtFirstName.Text.Trim();
        string lastName = txtLastName.Text.Trim();
        string fullName = $"{firstName} {lastName}".Trim();
        string username = txtUsername.Text.Trim();
        string role = cmbRole.SelectedItem?.ToString() ?? "Staff";
        string password = txtPassword.Text;
        string confirmPassword = txtConfirmPassword.Text;

        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            lblStatus.Text = "Please fill in all required fields.";
            return;
        }

        if (password != confirmPassword)
        {
            lblStatus.Text = "Passwords do not match.";
            return;
        }

        var (success, message) = TryRegisterUser(fullName, username, password, role);
        if (!success)
        {
            lblStatus.Text = string.IsNullOrWhiteSpace(message)
                ? "Sign up failed. Check AuthBL method signature."
                : message;
            return;
        }

        MessageBox.Show(
            "Account created successfully. You can now sign in.",
            "Sign Up",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        Close();
    }

    private (bool Success, string Message) TryRegisterUser(string fullName, string username, string password, string role)
    {
        string[] candidateNames = ["Register", "SignUp", "CreateAccount", "RegisterUser"];
        MethodInfo? method = null;

        foreach (string name in candidateNames)
        {
            method = typeof(AuthBL).GetMethod(name);
            if (method is not null)
                break;
        }

        if (method is null)
            return (false, "No registration method found in AuthBL.");

        ParameterInfo[] parameters = method.GetParameters();
        object?[] args = parameters.Length switch
        {
            3 => [fullName, username, password],
            4 => [fullName, username, password, role],
            _ => []
        };

        if (parameters.Length is not (3 or 4))
            return (false, $"Unsupported AuthBL.{method.Name} parameter count.");

        object? result = method.Invoke(_authBL, args);
        if (result is null)
            return (false, "Registration returned no result.");

        Type resultType = result.GetType();
        bool? success = resultType.GetProperty("Success")?.GetValue(result) as bool?
            ?? resultType.GetField("Item1")?.GetValue(result) as bool?;
        string? message = resultType.GetProperty("Message")?.GetValue(result) as string
            ?? resultType.GetField("Item2")?.GetValue(result) as string;

        return (success ?? false, message ?? string.Empty);
    }
}

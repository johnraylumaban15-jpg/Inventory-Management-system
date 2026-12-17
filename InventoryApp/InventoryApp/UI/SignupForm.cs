using System;
using System.Drawing;
using System.Windows.Forms;
using InventoryApp.BL;

namespace InventoryApp.UI;

public partial class SignUpForm : Form
{
    private readonly AuthBL _authBL;

    private readonly TextBox txtFullName = new();
    private readonly TextBox txtUsername = new();
    private readonly TextBox txtPassword = new();
    private readonly ComboBox cmbRole = new();
    private readonly Button btnCreateAccount = new();
    private readonly Button btnCancel = new();

    public SignUpForm(AuthBL authBL)
    {
        InitializeComponent();
        _authBL = authBL;
        BuildLayout();
    }

    private void BuildLayout()
    {
        Text = "StockBuddy - Create Account";
        Size = new Size(460, 460);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(26, 23, 38);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblTitle = new Label
        {
            Text = "Create Account",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(28, 22),
            AutoSize = true
        };

        var lblFullName = new Label { Text = "Full Name", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(180, 176, 204), Location = new Point(28, 68), AutoSize = true };
        txtFullName.Location = new Point(28, 90);
        txtFullName.Size = new Size(388, 34);
        StyleInput(txtFullName);

        var lblUsername = new Label { Text = "Username", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(180, 176, 204), Location = new Point(28, 134), AutoSize = true };
        txtUsername.Location = new Point(28, 156);
        txtUsername.Size = new Size(388, 34);
        StyleInput(txtUsername);

        var lblPassword = new Label { Text = "Password (min. 6 characters)", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(180, 176, 204), Location = new Point(28, 200), AutoSize = true };
        txtPassword.Location = new Point(28, 222);
        txtPassword.Size = new Size(388, 34);
        txtPassword.UseSystemPasswordChar = true;
        StyleInput(txtPassword);

        var lblRole = new Label { Text = "Role", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(180, 176, 204), Location = new Point(28, 266), AutoSize = true };
        cmbRole.Location = new Point(28, 288);
        cmbRole.Size = new Size(388, 34);
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRole.Font = new Font("Segoe UI", 10.5f);
        cmbRole.BackColor = Color.FromArgb(44, 40, 62);
        cmbRole.ForeColor = Color.White;
        cmbRole.Items.AddRange(new object[] { "Staff", "Admin" });
        cmbRole.SelectedIndex = 0;

        btnCreateAccount.Text = "Sign Up";
        btnCreateAccount.Location = new Point(28, 346);
        btnCreateAccount.Size = new Size(186, 42);
        StyleButton(btnCreateAccount, Color.FromArgb(124, 92, 230));
        btnCreateAccount.Click += btnCreateAccount_Click;

        btnCancel.Text = "Cancel";
        btnCancel.Location = new Point(230, 346);
        btnCancel.Size = new Size(186, 42);
        StyleButton(btnCancel, Color.FromArgb(56, 51, 78));
        btnCancel.Click += (s, e) => Close();

        Controls.AddRange(new Control[]
        {
            lblTitle,
            lblFullName, txtFullName,
            lblUsername, txtUsername,
            lblPassword, txtPassword,
            lblRole, cmbRole,
            btnCreateAccount, btnCancel
        });
    }

    private static void StyleInput(TextBox box)
    {
        box.Font = new Font("Segoe UI", 10.5f);
        box.BackColor = Color.FromArgb(44, 40, 62);
        box.ForeColor = Color.White;
        box.BorderStyle = BorderStyle.FixedSingle;
    }

    private static void StyleButton(Button btn, Color fill)
    {
        btn.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        btn.ForeColor = Color.White;
        btn.BackColor = fill;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Cursor = Cursors.Hand;
    }

    private void btnCreateAccount_Click(object? sender, EventArgs e)
    {
        string role = cmbRole.SelectedItem?.ToString() ?? "Staff";
        var result = _authBL.SignUp(txtFullName.Text, txtUsername.Text, txtPassword.Text, role);

        MessageBox.Show(
            result.Message,
            result.Success ? "Success" : "Sign Up Failed",
            MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (result.Success)
        {
            Close();
        }
    }
}

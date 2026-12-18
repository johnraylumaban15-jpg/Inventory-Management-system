#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace InventoryApp.UI;

partial class SignUpForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlCard = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblFirstName = null!;
    private TextBox txtFirstName = null!;
    private Label lblLastName = null!;
    private TextBox txtLastName = null!;
    private Label lblUsername = null!;
    private TextBox txtUsername = null!;
    private Label lblRole = null!;
    private ComboBox cmbRole = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Label lblConfirmPassword = null!;
    private TextBox txtConfirmPassword = null!;
    private Button btnSignUp = null!;
    private LinkLabel lnkBackToSignIn = null!;
    private Label lblStatus = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlCard = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblFirstName = new Label();
        txtFirstName = new TextBox();
        lblLastName = new Label();
        txtLastName = new TextBox();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblRole = new Label();
        cmbRole = new ComboBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblConfirmPassword = new Label();
        txtConfirmPassword = new TextBox();
        btnSignUp = new Button();
        lnkBackToSignIn = new LinkLabel();
        lblStatus = new Label();

        pnlCard.SuspendLayout();
        SuspendLayout();

        BackColor = Color.FromArgb(20, 14, 38);
        ClientSize = new Size(520, 690);
        MinimumSize = new Size(460, 650);
        StartPosition = FormStartPosition.CenterScreen;
        Name = "SignUpForm";
        Text = "StockBuddy - Create Account";

        pnlCard.Anchor = AnchorStyles.None;
        pnlCard.BackColor = Color.FromArgb(34, 24, 64);
        pnlCard.Location = new Point(70, 32);
        pnlCard.Size = new Size(380, 626);
        pnlCard.Padding = new Padding(28);

        lblTitle.ForeColor = Color.White;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.Location = new Point(28, 20);
        lblTitle.Size = new Size(324, 42);
        lblTitle.Text = "Sign Up";

        lblSubtitle.ForeColor = Color.FromArgb(196, 181, 253);
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.Location = new Point(28, 62);
        lblSubtitle.Size = new Size(324, 22);
        lblSubtitle.Text = "Create your StockBuddy account.";

        lblFirstName.ForeColor = Color.FromArgb(221, 214, 254);
        lblFirstName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFirstName.Location = new Point(28, 98);
        lblFirstName.Size = new Size(156, 20);
        lblFirstName.Text = "First Name";

        txtFirstName.BackColor = Color.FromArgb(52, 38, 94);
        txtFirstName.ForeColor = Color.White;
        txtFirstName.BorderStyle = BorderStyle.FixedSingle;
        txtFirstName.Font = new Font("Segoe UI", 10.5F);
        txtFirstName.Location = new Point(28, 121);
        txtFirstName.Size = new Size(156, 30);

        lblLastName.ForeColor = Color.FromArgb(221, 214, 254);
        lblLastName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblLastName.Location = new Point(196, 98);
        lblLastName.Size = new Size(156, 20);
        lblLastName.Text = "Last Name";

        txtLastName.BackColor = Color.FromArgb(52, 38, 94);
        txtLastName.ForeColor = Color.White;
        txtLastName.BorderStyle = BorderStyle.FixedSingle;
        txtLastName.Font = new Font("Segoe UI", 10.5F);
        txtLastName.Location = new Point(196, 121);
        txtLastName.Size = new Size(156, 30);

        lblUsername.ForeColor = Color.FromArgb(221, 214, 254);
        lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblUsername.Location = new Point(28, 162);
        lblUsername.Size = new Size(324, 20);
        lblUsername.Text = "Username";

        txtUsername.BackColor = Color.FromArgb(52, 38, 94);
        txtUsername.ForeColor = Color.White;
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Font = new Font("Segoe UI", 10.5F);
        txtUsername.Location = new Point(28, 185);
        txtUsername.Size = new Size(324, 30);

        lblRole.ForeColor = Color.FromArgb(221, 214, 254);
        lblRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblRole.Location = new Point(28, 226);
        lblRole.Size = new Size(324, 20);
        lblRole.Text = "Role";

        cmbRole.BackColor = Color.FromArgb(52, 38, 94);
        cmbRole.ForeColor = Color.White;
        cmbRole.FlatStyle = FlatStyle.Flat;
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRole.Font = new Font("Segoe UI", 10.5F);
        cmbRole.Location = new Point(28, 249);
        cmbRole.Size = new Size(324, 30);
        cmbRole.Items.AddRange(new object[] { "Staff", "Admin" });
        cmbRole.SelectedIndex = 0;

        lblPassword.ForeColor = Color.FromArgb(221, 214, 254);
        lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPassword.Location = new Point(28, 290);
        lblPassword.Size = new Size(324, 20);
        lblPassword.Text = "Password";

        txtPassword.BackColor = Color.FromArgb(52, 38, 94);
        txtPassword.ForeColor = Color.White;
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 10.5F);
        txtPassword.Location = new Point(28, 313);
        txtPassword.Size = new Size(324, 30);
        txtPassword.UseSystemPasswordChar = true;

        lblConfirmPassword.ForeColor = Color.FromArgb(221, 214, 254);
        lblConfirmPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblConfirmPassword.Location = new Point(28, 354);
        lblConfirmPassword.Size = new Size(324, 20);
        lblConfirmPassword.Text = "Confirm Password";

        txtConfirmPassword.BackColor = Color.FromArgb(52, 38, 94);
        txtConfirmPassword.ForeColor = Color.White;
        txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
        txtConfirmPassword.Font = new Font("Segoe UI", 10.5F);
        txtConfirmPassword.Location = new Point(28, 377);
        txtConfirmPassword.Size = new Size(324, 30);
        txtConfirmPassword.UseSystemPasswordChar = true;

        btnSignUp.BackColor = Color.FromArgb(124, 58, 237);
        btnSignUp.FlatAppearance.BorderSize = 0;
        btnSignUp.FlatStyle = FlatStyle.Flat;
        btnSignUp.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnSignUp.ForeColor = Color.White;
        btnSignUp.Location = new Point(28, 430);
        btnSignUp.Size = new Size(324, 42);
        btnSignUp.Text = "Sign Up";
        btnSignUp.UseVisualStyleBackColor = false;

        lblStatus.ForeColor = Color.FromArgb(248, 113, 113);
        lblStatus.Font = new Font("Segoe UI", 8.5F);
        lblStatus.Location = new Point(28, 484);
        lblStatus.Size = new Size(324, 42);
        lblStatus.Text = string.Empty;

        lnkBackToSignIn.ActiveLinkColor = Color.White;
        lnkBackToSignIn.LinkColor = Color.FromArgb(196, 181, 253);
        lnkBackToSignIn.Font = new Font("Segoe UI", 9.5F);
        lnkBackToSignIn.Location = new Point(28, 542);
        lnkBackToSignIn.Size = new Size(324, 26);
        lnkBackToSignIn.TextAlign = ContentAlignment.MiddleCenter;
        lnkBackToSignIn.Text = "Already have an account? Sign In";

        pnlCard.Controls.Add(lblTitle);
        pnlCard.Controls.Add(lblSubtitle);
        pnlCard.Controls.Add(lblFirstName);
        pnlCard.Controls.Add(txtFirstName);
        pnlCard.Controls.Add(lblLastName);
        pnlCard.Controls.Add(txtLastName);
        pnlCard.Controls.Add(lblUsername);
        pnlCard.Controls.Add(txtUsername);
        pnlCard.Controls.Add(lblRole);
        pnlCard.Controls.Add(cmbRole);
        pnlCard.Controls.Add(lblPassword);
        pnlCard.Controls.Add(txtPassword);
        pnlCard.Controls.Add(lblConfirmPassword);
        pnlCard.Controls.Add(txtConfirmPassword);
        pnlCard.Controls.Add(btnSignUp);
        pnlCard.Controls.Add(lblStatus);
        pnlCard.Controls.Add(lnkBackToSignIn);

        Controls.Add(pnlCard);

        pnlCard.ResumeLayout(false);
        pnlCard.PerformLayout();
        ResumeLayout(false);
    }
}

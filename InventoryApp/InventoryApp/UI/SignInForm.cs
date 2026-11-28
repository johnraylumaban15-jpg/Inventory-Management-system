using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using InventoryApp.BL;

namespace InventoryApp.UI;

public partial class SignInForm : Form
{
    private readonly AuthBL _authBL;
    private readonly InventoryBL _inventoryBL;

    private readonly Panel pnlHeader = new();
    private readonly Panel pnlContent = new();
    private readonly Panel pnlLoginCard = new();
    private readonly Panel pnlIllustration = new();

    private readonly TextBox txtUsername = new();
    private readonly TextBox txtPassword = new();
    private readonly CheckBox chkKeepLoggedIn = new();
    private readonly Button btnSignIn = new();
    private readonly Button btnGoToSignUp = new();

    public SignInForm(AuthBL authBL, InventoryBL inventoryBL)
    {
        InitializeComponent();
        _authBL = authBL;
        _inventoryBL = inventoryBL;
        BuildLayout();
    }

    private void InitializeComponent()
    {
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(980, 640);
        Text = "StockBuddy - Login";
    }

    private void BuildLayout()
    {
        Text = "StockBuddy - Login";
        Size = new Size(1020, 660);
        MinimumSize = new Size(820, 540);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(238, 243, 252);
        MaximizeBox = true;

        pnlHeader.Location = new Point(55, 22);
        pnlHeader.Size = new Size(560, 74);
        pnlHeader.BackColor = Color.Transparent;
        pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        var lblTitle = new Label
        {
            Text = "StockBuddy",
            Font = new Font("Segoe UI", 24, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 95, 215),
            Location = new Point(0, 0),
            AutoSize = true
        };

        var lblSubtitle = new Label
        {
            Text = "Online Inventory management system  at your service!!",
            Font = new Font("Segoe UI", 11, FontStyle.Regular),
            ForeColor = Color.FromArgb(55, 71, 95),
            Location = new Point(2, 42),
            AutoSize = true
        };

        pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblSubtitle });

        pnlContent.Size = new Size(900, 470);
        pnlContent.BackColor = Color.Transparent;

        pnlLoginCard.Location = new Point(10, 10);
        pnlLoginCard.Size = new Size(340, 430);
        pnlLoginCard.BackColor = Color.White;
        pnlLoginCard.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var borderPen = new Pen(Color.FromArgb(196, 214, 245), 2);
            e.Graphics.DrawRectangle(borderPen, 1, 1, pnlLoginCard.Width - 2, pnlLoginCard.Height - 2);
        };

        var lblLoginHeading = new Label
        {
            Text = "Login",
            Font = new Font("Segoe UI", 21, FontStyle.Bold),
            ForeColor = Color.FromArgb(20, 35, 65),
            Location = new Point(24, 22),
            AutoSize = true
        };

        var lblUserIcon = new Label
        {
            Text = "User:",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(37, 99, 235),
            Location = new Point(24, 78),
            AutoSize = true
        };

        txtUsername.PlaceholderText = "Username or Email";
        txtUsername.Font = new Font("Segoe UI", 10.5f);
        txtUsername.BackColor = Color.FromArgb(248, 250, 255);
        txtUsername.ForeColor = Color.FromArgb(25, 35, 55);
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Location = new Point(24, 99);
        txtUsername.Size = new Size(290, 32);

        var lblPassIcon = new Label
        {
            Text = "Password:",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(37, 99, 235),
            Location = new Point(24, 142),
            AutoSize = true
        };

        txtPassword.PlaceholderText = "Password";
        txtPassword.Font = new Font("Segoe UI", 10.5f);
        txtPassword.BackColor = Color.FromArgb(248, 250, 255);
        txtPassword.ForeColor = Color.FromArgb(25, 35, 55);
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Location = new Point(24, 163);
        txtPassword.Size = new Size(290, 32);
        txtPassword.UseSystemPasswordChar = true;

        chkKeepLoggedIn.Text = "Keep me logged in";
        chkKeepLoggedIn.Font = new Font("Segoe UI", 9.5f);
        chkKeepLoggedIn.ForeColor = Color.FromArgb(71, 85, 105);
        chkKeepLoggedIn.Location = new Point(24, 208);
        chkKeepLoggedIn.Size = new Size(200, 26);

        btnSignIn.Text = "Log in";
        btnSignIn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        btnSignIn.ForeColor = Color.White;
        btnSignIn.BackColor = Color.FromArgb(37, 99, 235);
        btnSignIn.FlatStyle = FlatStyle.Flat;
        btnSignIn.FlatAppearance.BorderSize = 0;
        btnSignIn.Cursor = Cursors.Hand;
        btnSignIn.Location = new Point(24, 248);
        btnSignIn.Size = new Size(290, 42);
        btnSignIn.Click += btnSignIn_Click;

        var divider = new Panel
        {
            Location = new Point(24, 310),
            Size = new Size(290, 2),
            BackColor = Color.FromArgb(219, 230, 248)
        };

        btnGoToSignUp.Text = "Create new account";
        btnGoToSignUp.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btnGoToSignUp.ForeColor = Color.White;
        btnGoToSignUp.BackColor = Color.FromArgb(22, 163, 74);
        btnGoToSignUp.FlatStyle = FlatStyle.Flat;
        btnGoToSignUp.FlatAppearance.BorderSize = 0;
        btnGoToSignUp.Cursor = Cursors.Hand;
        btnGoToSignUp.Location = new Point(24, 328);
        btnGoToSignUp.Size = new Size(290, 38);
        btnGoToSignUp.Click += btnGoToSignUp_Click;

        pnlLoginCard.Controls.AddRange(new Control[]
        {
            lblLoginHeading, lblUserIcon, txtUsername,
            lblPassIcon, txtPassword, chkKeepLoggedIn,
            btnSignIn, divider, btnGoToSignUp
        });

        pnlIllustration.Location = new Point(370, 10);
        pnlIllustration.Size = new Size(520, 430);
        pnlIllustration.BackColor = Color.Transparent;
        pnlIllustration.Paint += PnlIllustration_Paint;

        pnlContent.Controls.AddRange(new Control[] { pnlLoginCard, pnlIllustration });
        Controls.AddRange(new Control[] { pnlHeader, pnlContent });

        AcceptButton = btnSignIn;
        Resize += (s, e) => LayoutSections();
        LayoutSections();
    }

    private void LayoutSections()
    {
        pnlHeader.Location = new Point(
            Math.Max(24, (ClientSize.Width - pnlContent.Width) / 2 + 10),
            20
        );

        pnlContent.Location = new Point(
            Math.Max(20, (ClientSize.Width - pnlContent.Width) / 2),
            Math.Max(96, 96 + (ClientSize.Height - 96 - pnlContent.Height) / 2)
        );
    }

    private void PnlIllustration_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var skyCircle = new SolidBrush(Color.FromArgb(191, 219, 254));
        using var mintCircle = new SolidBrush(Color.FromArgb(187, 247, 208));
        g.FillEllipse(skyCircle, 130, 38, 325, 325);
        g.FillEllipse(mintCircle, 95, 190, 145, 145);

        using var deskOutline = new Pen(Color.FromArgb(120, 53, 15), 2);
        using var deskFill = new SolidBrush(Color.FromArgb(251, 191, 36));
        using var deskTrim = new SolidBrush(Color.FromArgb(245, 158, 11));
        g.FillRectangle(deskFill, 60, 310, 410, 85);
        g.FillRectangle(deskTrim, 60, 310, 410, 16);
        g.DrawRectangle(deskOutline, 60, 310, 410, 85);

        using var monitorFrame = new SolidBrush(Color.FromArgb(30, 41, 59));
        using var monitorScreen = new SolidBrush(Color.FromArgb(224, 242, 254));
        using var screenBar = new SolidBrush(Color.FromArgb(37, 99, 235));
        using var screenAccent = new SolidBrush(Color.FromArgb(34, 197, 94));
        g.FillRectangle(monitorFrame, 116, 210, 123, 78);
        g.FillRectangle(monitorScreen, 122, 216, 111, 66);
        g.FillRectangle(screenBar, 122, 216, 111, 14);
        g.FillRectangle(screenAccent, 132, 240, 46, 12);
        g.FillRectangle(screenBar, 132, 258, 86, 10);
        g.FillRectangle(monitorFrame, 162, 288, 30, 22);
        using var outlinePen = new Pen(Color.FromArgb(30, 41, 59), 2);
        using var skinBrush = new SolidBrush(Color.FromArgb(253, 186, 116));
        using var hairBrush = new SolidBrush(Color.FromArgb(30, 41, 59));
        using var shirtBrush = new SolidBrush(Color.FromArgb(37, 99, 235));
        using var collarBrush = new SolidBrush(Color.FromArgb(239, 68, 68));

        g.FillEllipse(skinBrush, 305, 115, 68, 68);
        g.DrawEllipse(outlinePen, 305, 115, 68, 68);

        g.FillPie(hairBrush, 305, 112, 68, 42, 180, 180);

        g.FillRectangle(shirtBrush, 280, 192, 118, 118);
        g.DrawRectangle(outlinePen, 280, 192, 118, 118);

        g.FillEllipse(collarBrush, 324, 204, 28, 16);

        using var armPen = new Pen(Color.FromArgb(253, 186, 116), 10)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };
        g.DrawLine(armPen, 282, 232, 238, 248);
    }

    private void btnSignIn_Click(object? sender, EventArgs e)
    {
        var result = _authBL.SignIn(txtUsername.Text, txtPassword.Text);
        if (!result.Success || result.User is null)
        {
            MessageBox.Show(result.Message, "Sign In Failed",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Hide();
        using var invForm = new InventoryForm(_inventoryBL, result.User);
        invForm.ShowDialog();
        txtPassword.Clear();
        Show();
    }

    private void btnGoToSignUp_Click(object? sender, EventArgs e)
    {
        using var signUpForm = new SignUpForm(_authBL);
        signUpForm.ShowDialog();
    }
}
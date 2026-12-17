using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using InventoryApp.BL;
using InventoryApp.Models;

namespace InventoryApp.UI;

public partial class SignInForm : Form
{
    private readonly AuthBL _authBL;
    private readonly InventoryBL _inventoryBL;

    private readonly Panel pnlMainCard = new();
    private readonly Panel pnlLeftArt = new();
    private readonly Panel pnlRightForm = new();

    private readonly TextBox txtUsername = new();
    private readonly TextBox txtPassword = new();
    private readonly CheckBox chkKeepLoggedIn = new();
    private readonly Button btnSignIn = new();
    private readonly Button btnGoToSignUp = new();

    public SignInForm(AuthBL authBL, InventoryBL inventoryBL)
    {
        InitializeComponent();
        DoubleBuffered = true;
        _authBL = authBL;
        _inventoryBL = inventoryBL;
        BuildLayout();
    }

    private void InitializeComponent()
    {
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1060, 700);
        Text = "StockBuddy - Login";
    }

    private void BuildLayout()
    {
        Text = "StockBuddy - Login";
        Size = new Size(1060, 700);
        MinimumSize = new Size(920, 620);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(46, 42, 58);
        MaximizeBox = true;
        Paint += Form_ShadowPaint;

        pnlMainCard.Location = new Point(54, 42);
        pnlMainCard.Size = new Size(936, 592);
        pnlMainCard.BackColor = Color.FromArgb(26, 23, 38);
        pnlMainCard.Paint += PnlMainCard_Paint;

        pnlLeftArt.Location = new Point(14, 14);
        pnlLeftArt.Size = new Size(426, 564);
        pnlLeftArt.BackColor = Color.FromArgb(49, 34, 118);
        pnlLeftArt.Paint += PnlLeftArt_Paint;

        var lblBrand = new Label
        {
            Text = "STOCKBUDDY",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Location = new Point(26, 24),
            AutoSize = true
        };

        var lblHeroTitle = new Label
        {
            Text = "Online Inventory\nat Your Service",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Location = new Point(0, 426),
            Size = new Size(426, 68),
            TextAlign = ContentAlignment.MiddleCenter
        };

        pnlLeftArt.Controls.AddRange(new Control[] { lblBrand, lblHeroTitle });

        pnlRightForm.Location = new Point(456, 14);
        pnlRightForm.Size = new Size(466, 564);
        pnlRightForm.BackColor = Color.FromArgb(26, 23, 38);

        var lblHeading = new Label
        {
            Text = "Welcome back",
            Font = new Font("Segoe UI", 24, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(36, 44),
            AutoSize = true
        };

        var lblSub = new Label
        {
            Text = "Sign in to manage your inventory and stock",
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = Color.FromArgb(156, 152, 178),
            Location = new Point(36, 90),
            AutoSize = true
        };

        txtUsername.PlaceholderText = "Username or email";
        txtUsername.Location = new Point(36, 146);
        txtUsername.Size = new Size(394, 42);
        StyleDarkInput(txtUsername);

        txtPassword.PlaceholderText = "Enter your password";
        txtPassword.Location = new Point(36, 204);
        txtPassword.Size = new Size(394, 42);
        txtPassword.UseSystemPasswordChar = true;
        StyleDarkInput(txtPassword);

        chkKeepLoggedIn.Text = "Keep me logged in";
        chkKeepLoggedIn.Font = new Font("Segoe UI", 9.5f);
        chkKeepLoggedIn.ForeColor = Color.FromArgb(168, 164, 190);
        chkKeepLoggedIn.Location = new Point(36, 260);
        chkKeepLoggedIn.Size = new Size(220, 26);

        btnSignIn.Text = "Log in";
        btnSignIn.Location = new Point(36, 306);
        btnSignIn.Size = new Size(394, 48);
        StylePurpleButton(btnSignIn, Color.FromArgb(124, 92, 230), Color.FromArgb(91, 61, 194));
        btnSignIn.Click += btnSignIn_Click;

        var lblOr = new Label
        {
            Text = "New to StockBuddy?",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(148, 144, 172),
            Location = new Point(36, 376),
            Size = new Size(394, 22),
            TextAlign = ContentAlignment.MiddleCenter
        };

        btnGoToSignUp.Text = "Create an account";
        btnGoToSignUp.Location = new Point(36, 406);
        btnGoToSignUp.Size = new Size(394, 44);
        StyleSecondaryDarkButton(btnGoToSignUp);
        btnGoToSignUp.Click += btnGoToSignUp_Click;

        pnlRightForm.Controls.AddRange(new Control[]
        {
            lblHeading, lblSub, txtUsername, txtPassword,
            chkKeepLoggedIn, btnSignIn, lblOr, btnGoToSignUp
        });

        pnlMainCard.Controls.AddRange(new Control[] { pnlLeftArt, pnlRightForm });
        Controls.Add(pnlMainCard);

        AcceptButton = btnSignIn;
        Resize += (s, e) => LayoutCard();
        LayoutCard();
    }

    private void LayoutCard()
    {
        pnlMainCard.Location = new Point(
            Math.Max(24, (ClientSize.Width - pnlMainCard.Width) / 2),
            Math.Max(20, (ClientSize.Height - pnlMainCard.Height) / 2)
        );
        Invalidate();
    }

    private void Form_ShadowPaint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        DrawSoftShadow(e.Graphics, pnlMainCard.Bounds, 16, 8);
    }

    private void PnlMainCard_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(1, 1, pnlMainCard.Width - 2, pnlMainCard.Height - 2);
        using var path = CreateRoundedRectangle(rect, 16);
        using var border = new Pen(Color.FromArgb(74, 68, 98), 1.5f);
        e.Graphics.DrawPath(border, path);
    }

    private void PnlLeftArt_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var inner = new Rectangle(0, 0, pnlLeftArt.Width, pnlLeftArt.Height);
        using var path = CreateRoundedRectangle(inner, 14);
        g.SetClip(path);

        using var bgGrad = new LinearGradientBrush(
            inner,
            Color.FromArgb(91, 63, 186),
            Color.FromArgb(24, 18, 46),
            LinearGradientMode.ForwardDiagonal);
        g.FillRectangle(bgGrad, inner);

        using var duneBack = new SolidBrush(Color.FromArgb(115, 78, 214));
        using var duneMid = new SolidBrush(Color.FromArgb(62, 42, 128));
        using var duneFront = new SolidBrush(Color.FromArgb(28, 22, 52));

        using var wave1 = new GraphicsPath();
        wave1.AddBezier(new Point(-30, 305), new Point(120, 180), new Point(260, 220), new Point(460, 145));
        wave1.AddLine(460, 580, -30, 580);
        wave1.CloseFigure();
        g.FillPath(duneBack, wave1);

        using var wave2 = new GraphicsPath();
        wave2.AddBezier(new Point(-30, 355), new Point(150, 240), new Point(290, 305), new Point(460, 230));
        wave2.AddLine(460, 580, -30, 580);
        wave2.CloseFigure();
        g.FillPath(duneMid, wave2);

        using var wave3 = new GraphicsPath();
        wave3.AddBezier(new Point(-30, 405), new Point(130, 320), new Point(275, 380), new Point(460, 320));
        wave3.AddLine(460, 580, -30, 580);
        wave3.CloseFigure();
        g.FillPath(duneFront, wave3);

        int dotY = 516;
        int startX = (pnlLeftArt.Width - 62) / 2;
        using var dimDot = new SolidBrush(Color.FromArgb(110, 255, 255, 255));
        using var activePill = new SolidBrush(Color.White);
        g.FillEllipse(dimDot, startX, dotY, 8, 8);
        g.FillEllipse(dimDot, startX + 16, dotY, 8, 8);
        using var pillPath = CreateRoundedRectangle(new Rectangle(startX + 32, dotY, 30, 8), 4);
        g.FillPath(activePill, pillPath);

        g.ResetClip();
    }

    private static void StyleDarkInput(TextBox box)
    {
        box.Font = new Font("Segoe UI", 11f);
        box.BackColor = Color.FromArgb(44, 40, 62);
        box.ForeColor = Color.White;
        box.BorderStyle = BorderStyle.FixedSingle;

        box.Enter += (s, e) =>
        {
            box.BackColor = Color.FromArgb(56, 51, 78);
            box.Invalidate();
        };
        box.Leave += (s, e) =>
        {
            box.BackColor = Color.FromArgb(44, 40, 62);
            box.Invalidate();
        };
        box.Paint += (s, e) =>
        {
            Color c = box.Focused ? Color.FromArgb(167, 139, 250) : Color.FromArgb(92, 86, 122);
            using var pen = new Pen(c, box.Focused ? 2.5f : 1.5f);
            e.Graphics.DrawLine(pen, 0, box.Height - 1, box.Width, box.Height - 1);
        };
    }

    private static void StylePurpleButton(Button btn, Color fill, Color lip)
    {
        btn.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
        btn.ForeColor = Color.White;
        btn.BackColor = fill;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Cursor = Cursors.Hand;

        btn.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var lipBrush = new SolidBrush(lip);
            e.Graphics.FillRectangle(lipBrush, 0, btn.Height - 4, btn.Width, 4);
            using var hiBrush = new SolidBrush(Color.FromArgb(35, 255, 255, 255));
            e.Graphics.FillRectangle(hiBrush, 0, 0, btn.Width, 2);
        };
    }

    private static void StyleSecondaryDarkButton(Button btn)
    {
        btn.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        btn.ForeColor = Color.White;
        btn.BackColor = Color.FromArgb(36, 32, 52);
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderColor = Color.FromArgb(92, 86, 122);
        btn.FlatAppearance.BorderSize = 1;
        btn.Cursor = Cursors.Hand;
    }

    private static void DrawSoftShadow(Graphics g, Rectangle bounds, int radius, int layers)
    {
        for (int i = layers; i >= 1; i--)
        {
            int offset = i * 3;
            int alpha = Math.Max(8, 34 - (i * 4));
            var shadowRect = new Rectangle(bounds.X + offset / 2, bounds.Y + offset, bounds.Width, bounds.Height);
            using var path = CreateRoundedRectangle(shadowRect, radius);
            using var brush = new SolidBrush(Color.FromArgb(alpha, 10, 8, 18));
            g.FillPath(brush, path);
        }
    }

    private static GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
    {
        int d = Math.Max(2, radius * 2);
        var path = new GraphicsPath();
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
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
        using var invForm = new InventoryForm(_authBL, _inventoryBL, result.User);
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

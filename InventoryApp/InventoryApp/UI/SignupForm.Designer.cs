using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using InventoryApp.BL;

namespace InventoryApp.UI;

public partial class SignUpForm : Form
{
    private readonly AuthBL _authBL;

    private readonly Panel pnlMainCard = new();
    private readonly Panel pnlLeftArt = new();
    private readonly Panel pnlRightForm = new();

    private readonly TextBox txtFirstName = new();
    private readonly TextBox txtLastName = new();
    private readonly TextBox txtUsername = new();
    private readonly ComboBox cmbRole = new();
    private readonly TextBox txtPassword = new();
    private readonly TextBox txtConfirmPassword = new();
    private readonly CheckBox chkAgree = new();
    private readonly Button btnRegister = new();
    private readonly LinkLabel lnkBackToLogin = new();

    public SignUpForm(AuthBL authBL)
    {
        InitializeComponent();
        DoubleBuffered = true;
        _authBL = authBL;
        BuildLayout();
    }

    private void BuildLayout()
    {
        Text = "StockBuddy - Create Account";
        Size = new Size(1060, 740);
        MinimumSize = new Size(920, 660);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(46, 42, 58);
        MaximizeBox = true;
        Paint += Form_ShadowPaint;

        pnlMainCard.Location = new Point(54, 42);
        pnlMainCard.Size = new Size(936, 632);
        pnlMainCard.BackColor = Color.FromArgb(26, 23, 38);
        pnlMainCard.Paint += PnlMainCard_Paint;

        // Left visual panel
        pnlLeftArt.Location = new Point(14, 14);
        pnlLeftArt.Size = new Size(426, 604);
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
            Text = "Tracking Stock,\nBuilding Clarity",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Location = new Point(0, 466),
            Size = new Size(426, 68),
            TextAlign = ContentAlignment.MiddleCenter
        };

        pnlLeftArt.Controls.AddRange(new Control[] { lblBrand, lblHeroTitle });

        // Right form panel
        pnlRightForm.Location = new Point(456, 14);
        pnlRightForm.Size = new Size(466, 604);
        pnlRightForm.BackColor = Color.FromArgb(26, 23, 38);

        var lblHeading = new Label
        {
            Text = "Create an account",
            Font = new Font("Segoe UI", 23, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(34, 34),
            AutoSize = true
        };

        var lblSub = new Label
        {
            Text = "Already have an account?",
            Font = new Font("Segoe UI", 10f),
            ForeColor = Color.FromArgb(156, 152, 178),
            Location = new Point(36, 78),
            AutoSize = true
        };

        lnkBackToLogin.Text = "Log in";
        lnkBackToLogin.Font = new Font("Segoe UI", 10f, FontStyle.Underline);
        lnkBackToLogin.LinkColor = Color.FromArgb(196, 181, 253);
        lnkBackToLogin.ActiveLinkColor = Color.White;
        lnkBackToLogin.Location = new Point(192, 78);
        lnkBackToLogin.AutoSize = true;
        lnkBackToLogin.Click += (s, e) => Close();

        txtFirstName.PlaceholderText = "First name";
        txtFirstName.Location = new Point(36, 122);
        txtFirstName.Size = new Size(192, 40);
        StyleDarkInput(txtFirstName);

        txtLastName.PlaceholderText = "Last name";
        txtLastName.Location = new Point(238, 122);
        txtLastName.Size = new Size(192, 40);
        StyleDarkInput(txtLastName);

        txtUsername.PlaceholderText = "Username or email";
        txtUsername.Location = new Point(36, 174);
        txtUsername.Size = new Size(394, 40);
        StyleDarkInput(txtUsername);

        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRole.Font = new Font("Segoe UI", 10.5f);
        cmbRole.BackColor = Color.FromArgb(44, 40, 62);
        cmbRole.ForeColor = Color.White;
        cmbRole.FlatStyle = FlatStyle.Flat;
        cmbRole.Items.AddRange(new object[] { "Staff", "Admin" });
        cmbRole.SelectedIndex = 0;
        cmbRole.Location = new Point(36, 226);
        cmbRole.Size = new Size(394, 40);

        txtPassword.PlaceholderText = "Enter your password (min. 6 chars)";
        txtPassword.Location = new Point(36, 278);
        txtPassword.Size = new Size(394, 40);
        txtPassword.UseSystemPasswordChar = true;
        StyleDarkInput(txtPassword);

        txtConfirmPassword.PlaceholderText = "Confirm your password";
        txtConfirmPassword.Location = new Point(36, 330);
        txtConfirmPassword.Size = new Size(394, 40);
        txtConfirmPassword.UseSystemPasswordChar = true;
        StyleDarkInput(txtConfirmPassword);

        chkAgree.Text = "I confirm my account details are accurate";
        chkAgree.Font = new Font("Segoe UI", 9.5f);
        chkAgree.ForeColor = Color.FromArgb(168, 164, 190);
        chkAgree.Checked = true;
        chkAgree.Location = new Point(36, 382);
        chkAgree.Size = new Size(340, 26);

        btnRegister.Text = "Create account";
        btnRegister.Location = new Point(36, 424);
        btnRegister.Size = new Size(394, 46);
        StylePurpleButton(btnRegister, Color.FromArgb(124, 92, 230), Color.FromArgb(91, 61, 194));
        btnRegister.Click += btnRegister_Click;

        var lblRoleHint = new Label
        {
            Text = "Role: Staff (update stock)  •  Admin (add, update & delete items)",
            Font = new Font("Segoe UI", 9f),
            ForeColor = Color.FromArgb(132, 128, 156),
            Location = new Point(36, 488),
            Size = new Size(394, 24),
            TextAlign = ContentAlignment.MiddleCenter
        };

        pnlRightForm.Controls.AddRange(new Control[]
        {
            lblHeading, lblSub, lnkBackToLogin,
            txtFirstName, txtLastName, txtUsername, cmbRole,
            txtPassword, txtConfirmPassword, chkAgree,
            btnRegister, lblRoleHint
        });

        pnlMainCard.Controls.AddRange(new Control[] { pnlLeftArt, pnlRightForm });
        Controls.Add(pnlMainCard);

        AcceptButton = btnRegister;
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

        var wave1 = new GraphicsPath();
        wave1.AddBezier(new Point(-30, 340), new Point(120, 210), new Point(260, 250), new Point(460, 170));
        wave1.AddLine(460, 620, -30, 620);
        wave1.CloseFigure();
        g.FillPath(duneBack, wave1);

        var wave2 = new GraphicsPath();
        wave2.AddBezier(new Point(-30, 390), new Point(150, 270), new Point(290, 340), new Point(460, 260));
        wave2.AddLine(460, 620, -30, 620);
        wave2.CloseFigure();
        g.FillPath(duneMid, wave2);

        var wave3 = new GraphicsPath();
        wave3.AddBezier(new Point(-30, 445), new Point(130, 355), new Point(275, 420), new Point(460, 355));
        wave3.AddLine(460, 620, -30, 620);
        wave3.CloseFigure();
        g.FillPath(duneFront, wave3);

        
        int dotY = 556;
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
        box.Font = new Font("Segoe UI", 10.5f);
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
        btn.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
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

    private void btnRegister_Click(object? sender, EventArgs e)
    {
        if (!chkAgree.Checked)
        {
            MessageBox.Show("Please confirm your account details first.", "Registration Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (txtPassword.Text != txtConfirmPassword.Text)
        {
            MessageBox.Show("Passwords do not match.", "Registration Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string fullName = $"{txtFirstName.Text.Trim()} {txtLastName.Text.Trim()}".Trim();
        string selectedRole = cmbRole.SelectedItem?.ToString() ?? "Staff";

        try
        {
            var result = _authBL.SignUp(
                fullName,
                txtUsername.Text,
                txtPassword.Text,
                selectedRole);

            MessageBox.Show(result.Message, result.Success ? "Success" : "Error",
                MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (result.Success)
            {
                Close();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database error while registering: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SignUpForm_Load(object sender, EventArgs e)
    {
    }
}
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using InventoryApp.BL;

namespace InventoryApp.UI;

public partial class InventoryForm : Form
{
    private readonly AuthBL _authBL;
    private readonly InventoryBL _inventoryBL;
    private User _currentUser;

    private readonly Label lblUserInfo = new();
    private readonly DataGridView dgvItems = new();
    private readonly Panel pnlControls = new();

    private readonly TextBox txtItemId = new();
    private readonly TextBox txtName = new();
    private readonly NumericUpDown numQuantity = new();
    private readonly NumericUpDown numPrice = new();

    private readonly Button btnAdd = new();
    private readonly Button btnUpdateStock = new();
    private readonly Button btnDelete = new();
    private readonly Button btnRefresh = new();
    private readonly Button btnProfileSettings = new();
    private readonly Button btnLogout = new();

    public InventoryForm(AuthBL authBL, InventoryBL inventoryBL, User currentUser)
    {
        InitializeComponent();
        DoubleBuffered = true;
        _authBL = authBL;
        _inventoryBL = inventoryBL;
        _currentUser = currentUser;

        BuildLayout();
        ApplyRolePermissions();
        LoadItems();
    }

    private bool IsAdmin =>
        string.Equals(_currentUser.Role, "Admin", StringComparison.OrdinalIgnoreCase);

    private void BuildLayout()
    {
        Text = "StockBuddy - Inventory Dashboard";
        Size = new Size(1060, 700);
        MinimumSize = new Size(920, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(46, 42, 58);
        Paint += Form_ShadowPaint;

        var pnlTop = new Panel
        {
            Dock = DockStyle.Top,
            Height = 74,
            BackColor = Color.FromArgb(26, 23, 38),
            Padding = new Padding(20, 12, 20, 12)
        };
        pnlTop.Paint += (s, e) =>
        {
            using var bottomLine = new Pen(Color.FromArgb(74, 68, 98), 2);
            e.Graphics.DrawLine(bottomLine, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1);
            using var topBar = new LinearGradientBrush(
                new Rectangle(0, 0, Math.Max(1, pnlTop.Width), 4),
                Color.FromArgb(124, 92, 230),
                Color.FromArgb(196, 181, 253),
                LinearGradientMode.Horizontal);
            e.Graphics.FillRectangle(topBar, 0, 0, pnlTop.Width, 4);
        };

        UpdateUserBannerText();
        lblUserInfo.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        lblUserInfo.ForeColor = Color.FromArgb(196, 181, 253);
        lblUserInfo.Location = new Point(22, 24);
        lblUserInfo.AutoSize = true;

        btnProfileSettings.Text = "Profile";
        btnProfileSettings.Size = new Size(106, 40);
        StyleButton(btnProfileSettings, Color.FromArgb(124, 92, 230), Color.FromArgb(91, 61, 194), Color.White);
        btnProfileSettings.Click += btnProfileSettings_Click;

        btnLogout.Text = "Log Out";
        btnLogout.Size = new Size(116, 40);
        StyleButton(btnLogout, Color.FromArgb(190, 52, 85), Color.FromArgb(140, 32, 60), Color.White);
        btnLogout.Click += btnLogout_Click;

        void PositionTopButtons()
        {
            btnLogout.Location = new Point(
                Math.Max(20, pnlTop.Width - btnLogout.Width - 20),
                (pnlTop.Height - btnLogout.Height) / 2);

            btnProfileSettings.Location = new Point(
                Math.Max(20, btnLogout.Left - btnProfileSettings.Width - 12),
                (pnlTop.Height - btnProfileSettings.Height) / 2);
        }

        PositionTopButtons();
        pnlTop.Resize += (s, e) => PositionTopButtons();

        pnlTop.Controls.AddRange(new Control[] { lblUserInfo, btnProfileSettings, btnLogout });

        dgvItems.Location = new Point(26, 98);
        dgvItems.Size = new Size(612, 536);
        dgvItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        dgvItems.ReadOnly = true;
        dgvItems.AllowUserToAddRows = false;
        dgvItems.AllowUserToDeleteRows = false;
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvItems.MultiSelect = false;
        dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvItems.BackgroundColor = Color.FromArgb(26, 23, 38);
        dgvItems.GridColor = Color.FromArgb(62, 56, 84);
        dgvItems.BorderStyle = BorderStyle.FixedSingle;
        dgvItems.EnableHeadersVisualStyles = false;
        dgvItems.RowTemplate.Height = 34;
        dgvItems.ColumnHeadersHeight = 40;
        dgvItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(56, 42, 108);
        dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        dgvItems.DefaultCellStyle.BackColor = Color.FromArgb(34, 30, 50);
        dgvItems.DefaultCellStyle.ForeColor = Color.White;
        dgvItems.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f);
        dgvItems.DefaultCellStyle.SelectionBackColor = Color.FromArgb(124, 92, 230);
        dgvItems.DefaultCellStyle.SelectionForeColor = Color.White;
        dgvItems.CellClick += dgvItems_CellClick;

        pnlControls.Location = new Point(662, 98);
        pnlControls.Size = new Size(358, 536);
        pnlControls.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pnlControls.BackColor = Color.FromArgb(26, 23, 38);
        pnlControls.BorderStyle = BorderStyle.None;
        pnlControls.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(1, 1, pnlControls.Width - 2, pnlControls.Height - 2);
            using var path = CreateRoundedRectangle(rect, 14);
            using var border = new Pen(Color.FromArgb(74, 68, 98), 1.5f);
            e.Graphics.DrawPath(border, path);
        };

        var lblFormTitle = new Label
        {
            Text = "Manage Inventory Item",
            Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(22, 20),
            AutoSize = true
        };

        var lblId = new Label { Text = "Item ID", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(180, 176, 204), Location = new Point(22, 66), AutoSize = true };
        txtItemId.ReadOnly = true;
        txtItemId.Font = new Font("Segoe UI", 10.5f);
        txtItemId.BackColor = Color.FromArgb(36, 32, 52);
        txtItemId.ForeColor = Color.FromArgb(196, 181, 253);
        txtItemId.BorderStyle = BorderStyle.FixedSingle;
        txtItemId.Location = new Point(22, 90);
        txtItemId.Size = new Size(314, 36);

        var lblName = new Label { Text = "Item Name", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(180, 176, 204), Location = new Point(22, 138), AutoSize = true };
        txtName.PlaceholderText = "e.g., USB Hub, Mechanical Keyboard";
        txtName.Location = new Point(22, 162);
        txtName.Size = new Size(314, 36);
        StyleDarkInput(txtName);

        var lblQty = new Label { Text = "Quantity", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(180, 176, 204), Location = new Point(22, 210), AutoSize = true };
        numQuantity.Font = new Font("Segoe UI", 10.5f);
        numQuantity.BackColor = Color.FromArgb(44, 40, 62);
        numQuantity.ForeColor = Color.White;
        numQuantity.Location = new Point(22, 234);
        numQuantity.Size = new Size(314, 36);
        numQuantity.Minimum = 0;
        numQuantity.Maximum = 1_000_000;

        var lblPrice = new Label { Text = "Price", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(180, 176, 204), Location = new Point(22, 282), AutoSize = true };
        numPrice.Font = new Font("Segoe UI", 10.5f);
        numPrice.BackColor = Color.FromArgb(44, 40, 62);
        numPrice.ForeColor = Color.White;
        numPrice.Location = new Point(22, 306);
        numPrice.Size = new Size(314, 36);
        numPrice.DecimalPlaces = 2;
        numPrice.Minimum = 0;
        numPrice.Maximum = 100_000_000;

        btnAdd.Text = "Add Item";
        btnAdd.Location = new Point(22, 366);
        btnAdd.Size = new Size(150, 46);
        StyleButton(btnAdd, Color.FromArgb(124, 92, 230), Color.FromArgb(91, 61, 194), Color.White);
        btnAdd.Click += btnAdd_Click;

        btnUpdateStock.Text = "Update Stock";
        btnUpdateStock.Location = new Point(186, 366);
        btnUpdateStock.Size = new Size(150, 46);
        StyleButton(btnUpdateStock, Color.FromArgb(76, 110, 245), Color.FromArgb(54, 79, 199), Color.White);
        btnUpdateStock.Click += btnUpdateStock_Click;

        btnDelete.Text = "Delete Item";
        btnDelete.Location = new Point(22, 424);
        btnDelete.Size = new Size(150, 46);
        StyleButton(btnDelete, Color.FromArgb(190, 52, 85), Color.FromArgb(140, 32, 60), Color.White);
        btnDelete.Click += btnDelete_Click;

        btnRefresh.Text = "Refresh";
        btnRefresh.Location = new Point(186, 424);
        btnRefresh.Size = new Size(150, 46);
        StyleButton(btnRefresh, Color.FromArgb(56, 51, 78), Color.FromArgb(36, 32, 52), Color.White);
        btnRefresh.Click += (s, e) => LoadItems();

        pnlControls.Controls.AddRange(new Control[]
        {
            lblFormTitle,
            lblId, txtItemId,
            lblName, txtName,
            lblQty, numQuantity,
            lblPrice, numPrice,
            btnAdd, btnUpdateStock, btnDelete, btnRefresh
        });

        Controls.AddRange(new Control[] { pnlTop, dgvItems, pnlControls });
        Resize += (s, e) => Invalidate();
    }

    private void UpdateUserBannerText()
    {
        lblUserInfo.Text = $"STOCKBUDDY  |  {_currentUser.FullName} ({_currentUser.Username})  •  Role: {_currentUser.Role}";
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

    private static void StyleButton(Button btn, Color fill, Color lip, Color fore)
    {
        btn.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        btn.ForeColor = fore;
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

    private void Form_ShadowPaint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        DrawSoftShadow(e.Graphics, dgvItems.Bounds, 8, 6);
        DrawSoftShadow(e.Graphics, pnlControls.Bounds, 14, 7);
    }

    private static void DrawSoftShadow(Graphics g, Rectangle bounds, int radius, int layers)
    {
        for (int i = layers; i >= 1; i--)
        {
            int offset = i * 2;
            int alpha = Math.Max(8, 30 - (i * 4));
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

    private void ApplyRolePermissions()
    {
        btnAdd.Enabled = IsAdmin;
        btnDelete.Enabled = IsAdmin;
        txtName.ReadOnly = !IsAdmin;
        numPrice.Enabled = IsAdmin;

        if (!IsAdmin)
        {
            btnAdd.BackColor = Color.FromArgb(72, 68, 92);
            btnDelete.BackColor = Color.FromArgb(72, 68, 92);
        }
    }

    private void LoadItems()
    {
        try
        {
            List<InventoryItem> items = _inventoryBL.GetAllItems();
            dgvItems.DataSource = null;
            dgvItems.DataSource = items;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load inventory items: {ex.Message}", "Database Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void dgvItems_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvItems.Rows.Count)
            return;

        if (dgvItems.Rows[e.RowIndex].DataBoundItem is InventoryItem item)
        {
            txtItemId.Text = item.Id.ToString();
            txtName.Text = item.Name;
            numQuantity.Value = Math.Clamp(item.Quantity, numQuantity.Minimum, numQuantity.Maximum);
            numPrice.Value = Math.Clamp(item.Price, numPrice.Minimum, numPrice.Maximum);
        }
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (!IsAdmin)
        {
            MessageBox.Show("Only Admin users can add new inventory items.", "Access Denied",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var result = _inventoryBL.AddItem(txtName.Text, (int)numQuantity.Value, numPrice.Value);
            MessageBox.Show(result.Message, result.Success ? "Success" : "Error",
                MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (result.Success)
            {
                ClearInputs();
                LoadItems();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database error while adding item: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnUpdateStock_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtItemId.Text, out int id))
        {
            MessageBox.Show("Please select an item from the table first.", "Selection Required",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var result = _inventoryBL.UpdateStock(id, (int)numQuantity.Value);
            MessageBox.Show(result.Message, result.Success ? "Success" : "Error",
                MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (result.Success)
            {
                LoadItems();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database error while updating stock: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!IsAdmin)
        {
            MessageBox.Show("Only Admin users can delete inventory items.", "Access Denied",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(txtItemId.Text, out int id))
        {
            MessageBox.Show("Please select an item from the table first.", "Selection Required",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show("Are you sure you want to delete this item?", "Confirm Delete",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes)
            return;

        try
        {
            var result = _inventoryBL.DeleteItem(id);
            MessageBox.Show(result.Message, result.Success ? "Success" : "Error",
                MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (result.Success)
            {
                ClearInputs();
                LoadItems();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database error while deleting item: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnProfileSettings_Click(object? sender, EventArgs e)
    {
        using var settingsForm = new ProfileSettingsForm(_authBL, _currentUser);
        settingsForm.ShowDialog();
        _currentUser = settingsForm.CurrentUser;
        UpdateUserBannerText();
    }

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        var confirm = MessageBox.Show(
            "Are you sure you want to log out?",
            "Confirm Log Out",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
        {
            Close();
        }
    }

    private void ClearInputs()
    {
        txtItemId.Clear();
        txtName.Clear();
        numQuantity.Value = 0;
        numPrice.Value = 0;
    }
}
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using InventoryApp.BL;
using InventoryApp.Helpers;
using InventoryApp.Models;

namespace InventoryApp.UI;

public partial class InventoryForm : Form
{
    private readonly AuthBL _authBL;
    private readonly InventoryBL _inventoryBL;
    private User _currentUser;

    private readonly Dictionary<int, ItemActivityRecord> _itemActivityRecords = new();

    private readonly Panel pnlTopBar = new();
    private readonly PictureBox picHeaderAvatar = new();
    private readonly Label lblUserBadge = new();
    private readonly Button btnProfileSettings = new();
    private readonly Button btnLogout = new();

    private readonly Panel pnlAddCard = new();
    private readonly TextBox txtItemName = new();
    private readonly TextBox txtQuantity = new();
    private readonly TextBox txtPrice = new();
    private readonly Button btnAddItem = new();

    private readonly Panel pnlGridCard = new();
    private readonly TextBox txtSearch = new();
    private readonly DataGridView dgvInventory = new();
    private readonly TextBox txtRestockQty = new();
    private readonly Button btnUpdateStock = new();
    private readonly Button btnDeleteItem = new();
    private readonly Label lblSummary = new();

    private bool IsAdmin => string.Equals(_currentUser.Role, "Admin", StringComparison.OrdinalIgnoreCase);

    public InventoryForm(AuthBL authBL, InventoryBL inventoryBL, User currentUser)
    {
        InitializeComponent();
        DoubleBuffered = true;
        _authBL = authBL;
        _inventoryBL = inventoryBL;
        _currentUser = currentUser;

        BuildLayout();
        RefreshUserBadge();
        ApplyRolePermissions();
        LoadInventoryGrid();
    }

    private void BuildLayout()
    {
        Text = "StockBuddy - Inventory Dashboard";
        Size = new Size(1180, 700);
        MinimumSize = new Size(980, 620);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(18, 22, 30);

        pnlTopBar.Location = new Point(24, 18);
        pnlTopBar.Size = new Size(1116, 68);
        pnlTopBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlTopBar.BackColor = Color.FromArgb(26, 32, 44);
        pnlTopBar.Paint += (s, e) => DrawCardBorder(e.Graphics, pnlTopBar.ClientRectangle, 10);

        var lblAppTitle = new Label
        {
            Text = "STOCKBUDDY INVENTORY",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(226, 232, 240),
            Location = new Point(20, 20),
            AutoSize = true
        };

        picHeaderAvatar.Location = new Point(680, 14);
        picHeaderAvatar.Size = new Size(40, 40);
        picHeaderAvatar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        picHeaderAvatar.BackColor = Color.FromArgb(36, 44, 58);
        picHeaderAvatar.SizeMode = PictureBoxSizeMode.Zoom;

        lblUserBadge.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblUserBadge.ForeColor = Color.FromArgb(56, 189, 248);
        lblUserBadge.Location = new Point(728, 16);
        lblUserBadge.Size = new Size(158, 36);
        lblUserBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblUserBadge.TextAlign = ContentAlignment.MiddleLeft;

        btnProfileSettings.Text = "Profile";
        btnProfileSettings.Location = new Point(894, 16);
        btnProfileSettings.Size = new Size(104, 36);
        btnProfileSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        StyleActionButton(btnProfileSettings, Color.FromArgb(37, 99, 235));
        btnProfileSettings.Click += btnProfileSettings_Click;

        btnLogout.Text = "Sign Out";
        btnLogout.Location = new Point(1006, 16);
        btnLogout.Size = new Size(100, 36);
        btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        StyleActionButton(btnLogout, Color.FromArgb(153, 27, 27));
        btnLogout.Click += (s, e) => Close();

        pnlTopBar.Controls.AddRange(new Control[]
        {
            lblAppTitle, picHeaderAvatar, lblUserBadge, btnProfileSettings, btnLogout
        });

        pnlAddCard.Location = new Point(24, 102);
        pnlAddCard.Size = new Size(310, 540);
        pnlAddCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        pnlAddCard.BackColor = Color.FromArgb(26, 32, 44);
        pnlAddCard.Paint += (s, e) => DrawCardBorder(e.Graphics, pnlAddCard.ClientRectangle, 12);

        var lblAddHeading = new Label
        {
            Text = "Add New Item",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(226, 232, 240),
            Location = new Point(22, 22),
            AutoSize = true
        };

        var lblName = CreateFieldLabel("Item Name", 22, 72);
        txtItemName.PlaceholderText = "e.g. Mechanical Keyboard";
        txtItemName.Location = new Point(22, 96);
        txtItemName.Size = new Size(266, 36);
        StyleInput(txtItemName);

        var lblQty = CreateFieldLabel("Quantity", 22, 148);
        txtQuantity.PlaceholderText = "e.g. 10";
        txtQuantity.Location = new Point(22, 172);
        txtQuantity.Size = new Size(266, 36);
        StyleInput(txtQuantity);

        var lblPrice = CreateFieldLabel("Unit Price", 22, 224);
        txtPrice.PlaceholderText = "e.g. 1499.00";
        txtPrice.Location = new Point(22, 248);
        txtPrice.Size = new Size(266, 36);
        StyleInput(txtPrice);

        btnAddItem.Text = "+ Add Item";
        btnAddItem.Location = new Point(22, 308);
        btnAddItem.Size = new Size(266, 44);
        StyleActionButton(btnAddItem, Color.FromArgb(2, 132, 199));
        btnAddItem.Click += btnAddItem_Click;

        pnlAddCard.Controls.AddRange(new Control[]
        {
            lblAddHeading,
            lblName, txtItemName,
            lblQty, txtQuantity,
            lblPrice, txtPrice,
            btnAddItem
        });

        pnlGridCard.Location = new Point(350, 102);
        pnlGridCard.Size = new Size(790, 540);
        pnlGridCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlGridCard.BackColor = Color.FromArgb(26, 32, 44);
        pnlGridCard.Paint += (s, e) => DrawCardBorder(e.Graphics, pnlGridCard.ClientRectangle, 12);

        var lblGridHeading = new Label
        {
            Text = "Stock List",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(226, 232, 240),
            Location = new Point(22, 22),
            AutoSize = true
        };

        txtSearch.PlaceholderText = "Search item name...";
        txtSearch.Location = new Point(510, 20);
        txtSearch.Size = new Size(258, 34);
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        StyleInput(txtSearch);
        txtSearch.TextChanged += (s, e) => LoadInventoryGrid();

        dgvInventory.Location = new Point(22, 68);
        dgvInventory.Size = new Size(746, 342);
        dgvInventory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        ConfigureGrid(dgvInventory);

        var lblNewQty = new Label
        {
            Text = "New Qty:",
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = Color.FromArgb(148, 163, 184),
            Location = new Point(22, 432),
            Size = new Size(76, 32),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            TextAlign = ContentAlignment.MiddleLeft
        };

        txtRestockQty.PlaceholderText = "Qty";
        txtRestockQty.Location = new Point(102, 428);
        txtRestockQty.Size = new Size(92, 38);
        txtRestockQty.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        StyleInput(txtRestockQty);

        btnUpdateStock.Text = "Update Stock";
        btnUpdateStock.Location = new Point(204, 428);
        btnUpdateStock.Size = new Size(146, 38);
        btnUpdateStock.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        StyleActionButton(btnUpdateStock, Color.FromArgb(37, 99, 235));
        btnUpdateStock.Click += btnUpdateStock_Click;

        btnDeleteItem.Text = "Delete Item";
        btnDeleteItem.Location = new Point(360, 428);
        btnDeleteItem.Size = new Size(134, 38);
        btnDeleteItem.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        StyleActionButton(btnDeleteItem, Color.FromArgb(153, 27, 27));
        btnDeleteItem.Click += btnDeleteItem_Click;

        lblSummary.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblSummary.ForeColor = Color.FromArgb(56, 189, 248);
        lblSummary.Location = new Point(22, 482);
        lblSummary.Size = new Size(746, 30);
        lblSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        pnlGridCard.Controls.AddRange(new Control[]
        {
            lblGridHeading, txtSearch, dgvInventory,
            lblNewQty, txtRestockQty, btnUpdateStock, btnDeleteItem,
            lblSummary
        });

        Controls.AddRange(new Control[] { pnlTopBar, pnlAddCard, pnlGridCard });
    }

    private void ApplyRolePermissions()
    {
        bool isAdmin = IsAdmin;

        pnlAddCard.Visible = isAdmin;
        txtItemName.Enabled = isAdmin;
        txtQuantity.Enabled = isAdmin;
        txtPrice.Enabled = isAdmin;
        btnAddItem.Enabled = isAdmin;
        btnAddItem.Visible = isAdmin;

        btnDeleteItem.Enabled = isAdmin;
        btnDeleteItem.Visible = isAdmin;

        if (isAdmin)
        {
            pnlGridCard.Location = new Point(350, 102);
            pnlGridCard.Size = new Size(790, 540);
        }
        else
        {
            pnlGridCard.Location = new Point(24, 102);
            pnlGridCard.Size = new Size(1116, 540);
        }
    }

    private void RefreshUserBadge()
    {
        ProfileAvatarHelper.LoadAvatar(picHeaderAvatar, _currentUser);
        string displayName = string.IsNullOrWhiteSpace(_currentUser.FullName)
            ? _currentUser.Username
            : _currentUser.FullName;
        string modeTag = IsAdmin ? "Full Access" : "Limited Access";
        lblUserBadge.Text = $"{displayName}\n({_currentUser.Role} • {modeTag})";
    }

    private string GetActorDisplayName()
    {
        string name = string.IsNullOrWhiteSpace(_currentUser.FullName)
            ? _currentUser.Username
            : _currentUser.FullName;
        return $"{name} ({_currentUser.Role})";
    }

    private ItemActivityRecord ResolveActivityRecord(InventoryItem item)
    {
        if (_itemActivityRecords.TryGetValue(item.Id, out ItemActivityRecord? recorded) && recorded is not null)
        {
            return recorded;
        }

        string timestampText = "Not recorded yet";
        string[] candidateDateProps =
        {
            "UpdatedAt", "LastUpdated", "ModifiedAt", "DateUpdated",
            "StockedAt", "CreatedAt", "DateCreated", "DateAdded"
        };

        Type t = item.GetType();
        foreach (string propName in candidateDateProps)
        {
            PropertyInfo? prop = t.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (prop is null)
            {
                continue;
            }

            object? val = prop.GetValue(item);
            if (val is DateTime dt && dt != default)
            {
                timestampText = dt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                break;
            }
            if (val is DateTimeOffset dto && dto != default)
            {
                timestampText = dto.LocalDateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                break;
            }
            if (val is string s && !string.IsNullOrWhiteSpace(s))
            {
                timestampText = s;
                break;
            }
        }

        string actorText = "—";
        string[] candidateActorProps =
        {
            "UpdatedBy", "LastUpdatedBy", "ModifiedBy", "StockedBy", "CreatedBy", "UserName", "Username"
        };

        foreach (string propName in candidateActorProps)
        {
            PropertyInfo? prop = t.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (prop is null)
            {
                continue;
            }

            object? val = prop.GetValue(item);
            if (val is string s && !string.IsNullOrWhiteSpace(s))
            {
                actorText = s;
                break;
            }
        }

        return new ItemActivityRecord
        {
            Timestamp = timestampText,
            UpdatedBy = actorText
        };
    }

    private void LoadInventoryGrid()
    {
        List<InventoryItem> items = _inventoryBL.GetAllItems();

        string filter = txtSearch.Text.Trim();
        if (!string.IsNullOrEmpty(filter))
        {
            items = items
                .Where(i => i.Name.Contains(filter, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        var rows = items.Select(i =>
        {
            ItemActivityRecord rec = ResolveActivityRecord(i);
            return new InventoryRowView
            {
                Id = i.Id,
                Name = i.Name,
                Quantity = i.Quantity,
                Price = i.Price,
                LastUpdated = rec.Timestamp,
                UpdatedBy = rec.UpdatedBy
            };
        }).ToList();

        dgvInventory.DataSource = null;
        dgvInventory.DataSource = rows;

        if (dgvInventory.Columns[nameof(InventoryRowView.Id)] is DataGridViewColumn idCol)
        {
            idCol.HeaderText = "ID";
            idCol.Width = 55;
        }
        if (dgvInventory.Columns[nameof(InventoryRowView.Name)] is DataGridViewColumn nameCol)
        {
            nameCol.HeaderText = "Item Name";
            nameCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
        if (dgvInventory.Columns[nameof(InventoryRowView.Quantity)] is DataGridViewColumn qtyCol)
        {
            qtyCol.HeaderText = "Qty";
            qtyCol.Width = 75;
        }
        if (dgvInventory.Columns[nameof(InventoryRowView.Price)] is DataGridViewColumn priceCol)
        {
            priceCol.HeaderText = "Price";
            priceCol.Width = 105;
            priceCol.DefaultCellStyle.Format = "N2";
        }
        if (dgvInventory.Columns[nameof(InventoryRowView.LastUpdated)] is DataGridViewColumn timeCol)
        {
            timeCol.HeaderText = "Stocked / Updated At";
            timeCol.Width = 155;
        }
        if (dgvInventory.Columns[nameof(InventoryRowView.UpdatedBy)] is DataGridViewColumn actorCol)
        {
            actorCol.HeaderText = "Updated By";
            actorCol.Width = 175;
        }

        int totalUnits = items.Sum(i => i.Quantity);
        decimal totalValue = items.Sum(i => i.Quantity * i.Price);
        string roleNote = IsAdmin ? "Admin Mode" : "Staff Mode (Stock Update & Search Only)";
        lblSummary.Text = $"{roleNote}  |  Items: {items.Count}  |  Total Units: {totalUnits}  |  Total Stock Value: {totalValue.ToString("N2", CultureInfo.InvariantCulture)}";
    }

    private int? GetSelectedItemId()
    {
        if (dgvInventory.CurrentRow?.DataBoundItem is InventoryRowView row)
        {
            return row.Id;
        }
        return null;
    }

    private void btnAddItem_Click(object? sender, EventArgs e)
    {
        if (!IsAdmin)
        {
            MessageBox.Show("Only Admin accounts can add new items.", "Access Denied",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(txtQuantity.Text.Trim(), out int quantity))
        {
            MessageBox.Show("Please enter a valid integer quantity.", "Invalid Input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) &&
            !decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price))
        {
            MessageBox.Show("Please enter a valid price.", "Invalid Input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string cleanName = txtItemName.Text.Trim();
        var result = _inventoryBL.AddItem(cleanName, quantity, price);
        MessageBox.Show(result.Message, result.Success ? "Success" : "Error",
            MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (result.Success)
        {
            InventoryItem? added = _inventoryBL.GetAllItems()
                .FirstOrDefault(i => string.Equals(i.Name, cleanName, StringComparison.OrdinalIgnoreCase));
            if (added is not null)
            {
                _itemActivityRecords[added.Id] = new ItemActivityRecord
                {
                    Timestamp = $"{DateTime.Now:yyyy-MM-dd HH:mm} (Stocked)",
                    UpdatedBy = GetActorDisplayName()
                };
            }

            txtItemName.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();
            LoadInventoryGrid();
        }
    }

    private void btnUpdateStock_Click(object? sender, EventArgs e)
    {
        int? selectedId = GetSelectedItemId();
        if (selectedId is null)
        {
            MessageBox.Show("Please select an item from the list first.", "No Item Selected",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(txtRestockQty.Text.Trim(), out int newQty))
        {
            MessageBox.Show("Please enter a valid integer quantity.", "Invalid Input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var result = _inventoryBL.UpdateStock(selectedId.Value, newQty);
        MessageBox.Show(result.Message, result.Success ? "Success" : "Error",
            MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (result.Success)
        {
            _itemActivityRecords[selectedId.Value] = new ItemActivityRecord
            {
                Timestamp = $"{DateTime.Now:yyyy-MM-dd HH:mm} (Restocked)",
                UpdatedBy = GetActorDisplayName()
            };
            txtRestockQty.Clear();
            LoadInventoryGrid();
        }
    }

    private void btnDeleteItem_Click(object? sender, EventArgs e)
    {
        if (!IsAdmin)
        {
            MessageBox.Show("Only Admin accounts can delete items.", "Access Denied",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int? selectedId = GetSelectedItemId();
        if (selectedId is null)
        {
            MessageBox.Show("Please select an item from the list first.", "No Item Selected",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        InventoryItem? target = _inventoryBL.GetAllItems().FirstOrDefault(i => i.Id == selectedId.Value);
        string itemTitle = target?.Name ?? $"Item #{selectedId.Value}";

        DialogResult confirm = MessageBox.Show(
            $"Delete \"{itemTitle}\"?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        var result = _inventoryBL.DeleteItem(selectedId.Value);
        MessageBox.Show(result.Message, result.Success ? "Success" : "Error",
            MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (result.Success)
        {
            _itemActivityRecords.Remove(selectedId.Value);
            LoadInventoryGrid();
        }
    }

    private void btnProfileSettings_Click(object? sender, EventArgs e)
    {
        using var settingsForm = new ProfileSettingsForm(_authBL, _currentUser);
        settingsForm.ShowDialog(this);

        _currentUser = settingsForm.CurrentUser;
        RefreshUserBadge();
        ApplyRolePermissions();
        LoadInventoryGrid();
    }

    private sealed class ItemActivityRecord
    {
        public string Timestamp { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
    }

    private sealed class InventoryRowView
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string LastUpdated { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
    }

    private static Label CreateFieldLabel(string text, int x, int y)
    {
        return new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(148, 163, 184),
            Location = new Point(x, y),
            AutoSize = true
        };
    }

    private static void StyleInput(TextBox box)
    {
        box.Font = new Font("Segoe UI", 10.5f);
        box.BackColor = Color.FromArgb(36, 44, 58);
        box.ForeColor = Color.FromArgb(241, 245, 249);
        box.BorderStyle = BorderStyle.FixedSingle;
    }

    private static void StyleActionButton(Button btn, Color fill)
    {
        btn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btn.ForeColor = Color.White;
        btn.BackColor = fill;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Cursor = Cursors.Hand;
    }

    private static void ConfigureGrid(DataGridView grid)
    {
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.RowHeadersVisible = false;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.BackgroundColor = Color.FromArgb(20, 25, 35);
        grid.GridColor = Color.FromArgb(45, 55, 72);
        grid.EnableHeadersVisualStyles = false;

        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 38, 52);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(226, 232, 240);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        grid.ColumnHeadersHeight = 36;

        grid.DefaultCellStyle.BackColor = Color.FromArgb(26, 32, 44);
        grid.DefaultCellStyle.ForeColor = Color.FromArgb(226, 232, 240);
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 10f);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(2, 132, 199);
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
        grid.RowTemplate.Height = 30;
    }

    private static void DrawCardBorder(Graphics g, Rectangle bounds, int radius)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(1, 1, Math.Max(2, bounds.Width - 2), Math.Max(2, bounds.Height - 2));
        using var path = new GraphicsPath();
        int d = radius * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();

        using var pen = new Pen(Color.FromArgb(51, 65, 85), 1.5f);
        g.DrawPath(pen, path);
    }
}
    
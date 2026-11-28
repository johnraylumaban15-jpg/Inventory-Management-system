using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using InventoryApp.BL;

namespace InventoryApp.UI;

public partial class InventoryForm : Form
{
    private readonly InventoryBL _inventoryBL;
    private readonly User _currentUser;

    private readonly Label lblWelcome = new();
    private readonly Label lblItemCount = new();
    private readonly TextBox txtSearch = new();
    private readonly DataGridView dgvItems = new();

    private readonly TextBox txtItemId = new();
    private readonly TextBox txtItemName = new();
    private readonly TextBox txtQuantity = new();
    private readonly TextBox txtPrice = new();

    private readonly Button btnAdd = new();
    private readonly Button btnUpdateStock = new();
    private readonly Button btnDelete = new();
    private readonly Button btnClear = new();
    private readonly Button btnLogout = new();

    public InventoryForm(InventoryBL inventoryBL, User currentUser)
    {
        InitializeComponent();
        _inventoryBL = inventoryBL;
        _currentUser = currentUser;
        BuildLayout();
        RefreshGrid();
    }

    private void BuildLayout()
    {
        Text = "StockBuddy - Inventory Management";
        Size = new Size(1080, 660);
        MinimumSize = new Size(880, 540);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(238, 243, 252);
        MaximizeBox = true;

        var pnlTopBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 58,
            BackColor = Color.FromArgb(25, 95, 215)
        };

        var lblAppTitle = new Label
        {
            Text = "StockBuddy",
            Font = new Font("Segoe UI", 17, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Location = new Point(22, 12),
            AutoSize = true
        };

        var lblSubtitle = new Label
        {
            Text = "|  Inventory Dashboard",
            Font = new Font("Segoe UI", 11),
            ForeColor = Color.FromArgb(219, 234, 254),
            BackColor = Color.Transparent,
            Location = new Point(152, 18),
            AutoSize = true
        };

        lblWelcome.Text = $"Signed in: {_currentUser.Username}";
        lblWelcome.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblWelcome.ForeColor = Color.White;
        lblWelcome.BackColor = Color.Transparent;
        lblWelcome.AutoSize = true;
        lblWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblWelcome.Location = new Point(770, 19);

        btnLogout.Text = "Log Out";
        btnLogout.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnLogout.ForeColor = Color.FromArgb(25, 95, 215);
        btnLogout.BackColor = Color.White;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.Cursor = Cursors.Hand;
        btnLogout.Size = new Size(92, 32);
        btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLogout.Location = new Point(955, 13);
        btnLogout.Click += (s, e) => Close();

        pnlTopBar.Controls.AddRange(new Control[]
        {
            lblAppTitle, lblSubtitle, lblWelcome, btnLogout
        });

        var pnlFormBox = new Panel
        {
            Location = new Point(22, 78),
            Size = new Size(310, 526),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left,
            BackColor = Color.White
        };
        pnlFormBox.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(196, 214, 245), 2);
            e.Graphics.DrawRectangle(pen, 1, 1, pnlFormBox.Width - 2, pnlFormBox.Height - 2);
        };

        var lblFormTitle = new Label
        {
            Text = "Product Form",
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(20, 35, 65),
            Location = new Point(20, 16),
            AutoSize = true
        };

        var lblFormHint = new Label
        {
            Text = "Click a row on the right to load item details.",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(20, 43),
            AutoSize = true
        };

        var formDivider = new Panel
        {
            Location = new Point(20, 67),
            Size = new Size(268, 2),
            BackColor = Color.FromArgb(219, 230, 248)
        };

        var lblId = new Label
        {
            Text = "Item ID",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(37, 99, 235),
            Location = new Point(20, 80),
            AutoSize = true
        };
        txtItemId.PlaceholderText = "Auto / Selected ID";
        txtItemId.Font = new Font("Segoe UI", 10);
        txtItemId.BackColor = Color.FromArgb(241, 245, 249);
        txtItemId.ForeColor = Color.FromArgb(25, 35, 55);
        txtItemId.BorderStyle = BorderStyle.FixedSingle;
        txtItemId.Location = new Point(20, 102);
        txtItemId.Size = new Size(268, 30);

        var lblName = new Label
        {
            Text = "Product Name",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(37, 99, 235),
            Location = new Point(20, 144),
            AutoSize = true
        };
        txtItemName.PlaceholderText = "Enter product name";
        txtItemName.Font = new Font("Segoe UI", 10);
        txtItemName.BackColor = Color.FromArgb(248, 250, 255);
        txtItemName.ForeColor = Color.FromArgb(25, 35, 55);
        txtItemName.BorderStyle = BorderStyle.FixedSingle;
        txtItemName.Location = new Point(20, 166);
        txtItemName.Size = new Size(268, 30);

        var lblQty = new Label
        {
            Text = "Quantity",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(37, 99, 235),
            Location = new Point(20, 208),
            AutoSize = true
        };
        txtQuantity.PlaceholderText = "0";
        txtQuantity.Font = new Font("Segoe UI", 10);
        txtQuantity.BackColor = Color.FromArgb(248, 250, 255);
        txtQuantity.ForeColor = Color.FromArgb(25, 35, 55);
        txtQuantity.BorderStyle = BorderStyle.FixedSingle;
        txtQuantity.Location = new Point(20, 230);
        txtQuantity.Size = new Size(268, 30);

        var lblPrice = new Label
        {
            Text = "Unit Price",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(37, 99, 235),
            Location = new Point(20, 272),
            AutoSize = true
        };
        txtPrice.PlaceholderText = "0.00";
        txtPrice.Font = new Font("Segoe UI", 10);
        txtPrice.BackColor = Color.FromArgb(248, 250, 255);
        txtPrice.ForeColor = Color.FromArgb(25, 35, 55);
        txtPrice.BorderStyle = BorderStyle.FixedSingle;
        txtPrice.Location = new Point(20, 294);
        txtPrice.Size = new Size(268, 30);

        btnAdd.Text = "+ Add Product";
        btnAdd.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.BackColor = Color.FromArgb(37, 99, 235);
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.Location = new Point(20, 344);
        btnAdd.Size = new Size(268, 38);
        btnAdd.Click += btnAdd_Click;

        btnUpdateStock.Text = "Update Quantity";
        btnUpdateStock.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnUpdateStock.ForeColor = Color.White;
        btnUpdateStock.BackColor = Color.FromArgb(22, 163, 74);
        btnUpdateStock.FlatStyle = FlatStyle.Flat;
        btnUpdateStock.FlatAppearance.BorderSize = 0;
        btnUpdateStock.Cursor = Cursors.Hand;
        btnUpdateStock.Location = new Point(20, 392);
        btnUpdateStock.Size = new Size(268, 36);
        btnUpdateStock.Click += btnUpdateStock_Click;

        btnDelete.Text = "Delete Item";
        btnDelete.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.BackColor = Color.FromArgb(220, 38, 38);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.Location = new Point(20, 438);
        btnDelete.Size = new Size(168, 36);
        btnDelete.Click += btnDelete_Click;

        btnClear.Text = "Clear";
        btnClear.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnClear.ForeColor = Color.FromArgb(30, 41, 59);
        btnClear.BackColor = Color.FromArgb(226, 232, 240);
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.Cursor = Cursors.Hand;
        btnClear.Location = new Point(196, 438);
        btnClear.Size = new Size(92, 36);
        btnClear.Click += (s, e) => ClearFields();

        pnlFormBox.Controls.AddRange(new Control[]
        {
            lblFormTitle, lblFormHint, formDivider,
            lblId, txtItemId,
            lblName, txtItemName,
            lblQty, txtQuantity,
            lblPrice, txtPrice,
            btnAdd, btnUpdateStock, btnDelete, btnClear
        });

       
        var pnlGridBox = new Panel
        {
            Location = new Point(348, 78),
            Size = new Size(694, 526),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = Color.White
        };
        pnlGridBox.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(196, 214, 245), 2);
            e.Graphics.DrawRectangle(pen, 1, 1, pnlGridBox.Width - 2, pnlGridBox.Height - 2);
        };

        var lblGridTitle = new Label
        {
            Text = "Inventory Items",
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(20, 35, 65),
            Location = new Point(18, 16),
            AutoSize = true
        };

        txtSearch.PlaceholderText = "Search by name or ID...";
        txtSearch.Font = new Font("Segoe UI", 9.5f);
        txtSearch.BackColor = Color.FromArgb(248, 250, 255);
        txtSearch.ForeColor = Color.FromArgb(25, 35, 55);
        txtSearch.BorderStyle = BorderStyle.FixedSingle;
        txtSearch.Size = new Size(220, 28);
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        txtSearch.Location = new Point(454, 16);
        txtSearch.TextChanged += (s, e) => RefreshGrid();

        dgvItems.Location = new Point(18, 56);
        dgvItems.Size = new Size(656, 422);
        dgvItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvItems.BackgroundColor = Color.White;
        dgvItems.BorderStyle = BorderStyle.FixedSingle;
        dgvItems.GridColor = Color.FromArgb(226, 232, 240);
        dgvItems.EnableHeadersVisualStyles = false;
        dgvItems.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dgvItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(219, 234, 254);
        dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(20, 35, 65);
        dgvItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        dgvItems.DefaultCellStyle.BackColor = Color.White;
        dgvItems.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        dgvItems.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
        dgvItems.DefaultCellStyle.SelectionForeColor = Color.White;
        dgvItems.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 255);
        dgvItems.ReadOnly = true;
        dgvItems.AllowUserToAddRows = false;
        dgvItems.AllowUserToResizeRows = false;
        dgvItems.MultiSelect = false;
        dgvItems.RowHeadersVisible = false;
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvItems.ColumnHeadersHeight = 34;
        dgvItems.RowTemplate.Height = 30;
        dgvItems.Font = new Font("Segoe UI", 9.5f);
        dgvItems.CellClick += dgvItems_CellClick;

        lblItemCount.Text = "Total Items: 0";
        lblItemCount.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblItemCount.ForeColor = Color.FromArgb(25, 95, 215);
        lblItemCount.AutoSize = true;
        lblItemCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblItemCount.Location = new Point(18, 490);

        pnlGridBox.Controls.AddRange(new Control[]
        {
            lblGridTitle, txtSearch, dgvItems, lblItemCount
        });

        Controls.AddRange(new Control[] { pnlTopBar, pnlFormBox, pnlGridBox });
    }

    private void ClearFields()
    {
        txtItemId.Clear();
        txtItemName.Clear();
        txtQuantity.Clear();
        txtPrice.Clear();
        txtItemName.Focus();
    }

    private void RefreshGrid()
    {
        var items = _inventoryBL.GetAllItems().ToList();
        string keyword = txtSearch.Text.Trim();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            items = items.Where(i =>
                i.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                i.Id.ToString().Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        dgvItems.DataSource = null;
        dgvItems.DataSource = items;
        lblItemCount.Text = $"Total Items: {items.Count}";
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtQuantity.Text, out int qty))
        {
            MessageBox.Show("Enter a valid integer quantity.", "Invalid Input");
            return;
        }

        if (!decimal.TryParse(txtPrice.Text, out decimal price))
        {
            MessageBox.Show("Enter a valid decimal price.", "Invalid Input");
            return;
        }

        var result = _inventoryBL.AddItem(txtItemName.Text, qty, price);
        MessageBox.Show(result.Message);

        if (result.Success)
        {
            ClearFields();
            RefreshGrid();
        }
    }

    private void btnUpdateStock_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtItemId.Text, out int id))
        {
            MessageBox.Show("Enter a valid Item ID.", "Invalid Input");
            return;
        }

        if (!int.TryParse(txtQuantity.Text, out int qty))
        {
            MessageBox.Show("Enter a valid new quantity.", "Invalid Input");
            return;
        }

        var result = _inventoryBL.UpdateStock(id, qty);
        MessageBox.Show(result.Message);
        if (result.Success) RefreshGrid();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtItemId.Text, out int id))
        {
            MessageBox.Show("Enter a valid Item ID.", "Invalid Input");
            return;
        }

        var result = _inventoryBL.DeleteItem(id);
        MessageBox.Show(result.Message);
        if (result.Success)
        {
            ClearFields();
            RefreshGrid();
        }
    }

    private void dgvItems_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvItems.Rows[e.RowIndex].DataBoundItem is InventoryItem item)
        {
            txtItemId.Text = item.Id.ToString();
            txtItemName.Text = item.Name;
            txtQuantity.Text = item.Quantity.ToString();
            txtPrice.Text = item.Price.ToString("0.00");
        }
    }
}
using System.Collections.Generic;
using InventoryApp.DL;
using InventoryApp.Models;

namespace InventoryApp.BL;

public class InventoryBL
{
    private readonly InventoryDL _inventoryDL;

    public InventoryBL(InventoryDL inventoryDL)
    {
        _inventoryDL = inventoryDL;
    }

    public List<InventoryItem> GetAllItems() => _inventoryDL.GetAllItems();

    public (bool Success, string Message) AddItem(string name, int quantity, decimal price)
    {
        name = name.Trim();
        if (string.IsNullOrWhiteSpace(name))
            return (false, "Item name is required.");

        if (quantity < 0)
            return (false, "Quantity cannot be negative.");

        if (price < 0)
            return (false, "Price cannot be negative.");

        var item = new InventoryItem
        {
            Name = name,
            Quantity = quantity,
            Price = price
        };

        bool created = _inventoryDL.AddItem(item);
        return created
            ? (true, "Item added.")
            : (false, "Failed to add item.");
    }

    public (bool Success, string Message) UpdateStock(int id, int newQuantity)
    {
        if (id <= 0)
            return (false, "Select or enter a valid Item ID.");

        if (newQuantity < 0)
            return (false, "Quantity cannot be negative.");

        bool updated = _inventoryDL.UpdateStock(id, newQuantity);
        return updated
            ? (true, "Stock updated.")
            : (false, "Item not found.");
    }

    public (bool Success, string Message) DeleteItem(int id)
    {
        if (id <= 0)
            return (false, "Select or enter a valid Item ID.");

        bool deleted = _inventoryDL.DeleteItem(id);
        return deleted
            ? (true, "Item deleted.")
            : (false, "Item not found.");
    }
}

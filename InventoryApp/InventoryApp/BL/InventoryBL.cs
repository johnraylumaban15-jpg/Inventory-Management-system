using System.Collections.Generic;

namespace InventoryApp.BL;

public class InventoryBL
{
    private readonly List<InventoryItem> _items = new();
    private int _nextId = 1;

    public List<InventoryItem> GetAllItems() => new List<InventoryItem>(_items);

    public (bool Success, string Message) AddItem(string name, int quantity, decimal price)
    {
        name = name.Trim();
        if (string.IsNullOrWhiteSpace(name))
            return (false, "Item name is required.");

        if (quantity < 0)
            return (false, "Quantity cannot be negative.");

        if (price < 0)
            return (false, "Price cannot be negative.");

        _items.Add(new InventoryItem
        {
            Id = _nextId++,
            Name = name,
            Quantity = quantity,
            Price = price
        });

        return (true, "Item added.");
    }

    public (bool Success, string Message) UpdateStock(int id, int newQuantity)
    {
        if (id <= 0)
            return (false, "Select or enter a valid Item ID.");

        if (newQuantity < 0)
            return (false, "Quantity cannot be negative.");

        foreach (var item in _items)
        {
            if (item.Id == id)
            {
                item.Quantity = newQuantity;
                return (true, "Stock updated.");
            }
        }

        return (false, "Item not found.");
    }

    public (bool Success, string Message) DeleteItem(int id)
    {
        if (id <= 0)
            return (false, "Select or enter a valid Item ID.");

        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i].Id == id)
            {
                _items.RemoveAt(i);
                return (true, "Item deleted.");
            }
        }

        return (false, "Item not found.");
    }
}
using System.Collections.Generic;
using System.Linq;
using InventoryApp.Models;

namespace InventoryApp.DL;

public class InventoryDL
{
    private const string InventoryFile = "inventory.json";

    public List<InventoryItem> GetAllItems()
    {
        List<InventoryItem> items = JsonStorageHelper.LoadList<InventoryItem>(InventoryFile);
        return items.OrderByDescending(i => i.Id).ToList();
    }

    public bool AddItem(InventoryItem item)
    {
        List<InventoryItem> items = JsonStorageHelper.LoadList<InventoryItem>(InventoryFile);
        item.Id = items.Count == 0 ? 1 : items.Max(i => i.Id) + 1;
        items.Add(item);
        JsonStorageHelper.SaveList(InventoryFile, items);
        return true;
    }

    public bool UpdateStock(int id, int newQuantity)
    {
        List<InventoryItem> items = JsonStorageHelper.LoadList<InventoryItem>(InventoryFile);
        InventoryItem? target = items.FirstOrDefault(i => i.Id == id);
        if (target is null)
            return false;

        target.Quantity = newQuantity;
        JsonStorageHelper.SaveList(InventoryFile, items);
        return true;
    }

    public bool DeleteItem(int id)
    {
        List<InventoryItem> items = JsonStorageHelper.LoadList<InventoryItem>(InventoryFile);
        int removed = items.RemoveAll(i => i.Id == id);
        if (removed == 0)
            return false;

        JsonStorageHelper.SaveList(InventoryFile, items);
        return true;
    }
}

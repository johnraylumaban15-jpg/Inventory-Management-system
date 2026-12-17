using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace InventoryApp.DL;

public static class JsonStorageHelper
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private static string GetDataFilePath(string fileName)
    {
        string dataDir = Path.Combine(AppContext.BaseDirectory, "Data");
        Directory.CreateDirectory(dataDir);
        return Path.Combine(dataDir, fileName);
    }

    public static List<T> LoadList<T>(string fileName)
    {
        string path = GetDataFilePath(fileName);

        if (!File.Exists(path))
        {
            var emptyList = new List<T>();
            SaveList(fileName, emptyList);
            return emptyList;
        }

        string json = File.ReadAllText(path);
        if (string.IsNullOrWhiteSpace(json))
            return new List<T>();

        return JsonSerializer.Deserialize<List<T>>(json, SerializerOptions) ?? new List<T>();
    }

    public static void SaveList<T>(string fileName, List<T> items)
    {
        string path = GetDataFilePath(fileName);
        string json = JsonSerializer.Serialize(items, SerializerOptions);
        File.WriteAllText(path, json);
    }
}

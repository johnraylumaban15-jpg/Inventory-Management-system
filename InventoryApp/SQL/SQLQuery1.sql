USE InventoryAppDb;
GO

SELECT Id, FullName, Username, PasswordHash, Role, AvatarPath
FROM dbo.Users
ORDER BY Id DESC;

SELECT Id, Name, Quantity, Price
FROM dbo.InventoryItems
ORDER BY Id DESC;

USE InventoryAppDb;
GO

CREATE TABLE dbo.Users
(
    Id           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    FullName     NVARCHAR(150) NOT NULL,
    Username     NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role         NVARCHAR(50)  NOT NULL CONSTRAINT DF_Users_Role DEFAULT N'Staff',
    AvatarPath   NVARCHAR(500) NULL,
    CreatedAt    DATETIME2(0)  NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME()
);
GO

CREATE TABLE dbo.InventoryItems
(
    Id          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name        NVARCHAR(150)   NOT NULL,
    Quantity    INT             NOT NULL CONSTRAINT DF_InventoryItems_Quantity DEFAULT 0,
    Price       DECIMAL(18, 2)  NOT NULL CONSTRAINT DF_InventoryItems_Price DEFAULT 0.00,
    UpdatedById INT             NULL REFERENCES dbo.Users(Id),
    UpdatedAt   DATETIME2(0)    NOT NULL CONSTRAINT DF_InventoryItems_UpdatedAt DEFAULT SYSUTCDATETIME()
);
GO

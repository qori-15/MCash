IF DB_ID(N'McashDB') IS NULL
BEGIN
    CREATE DATABASE [McashDB];
END;
GO

USE [McashDB];
GO

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories
    (
        CategoryID   INT IDENTITY(1,1) NOT NULL,
        CategoryName NVARCHAR(100) NOT NULL,
        CategoryType NVARCHAR(20) NOT NULL,
        CreatedAt    DATETIME2 NOT NULL CONSTRAINT DF_Categories_CreatedAt DEFAULT (SYSDATETIME()),
        CONSTRAINT PK_Categories PRIMARY KEY CLUSTERED (CategoryID),
        CONSTRAINT CK_Categories_CategoryName_NotEmpty CHECK (LEN(LTRIM(RTRIM(CategoryName))) > 0),
        CONSTRAINT CK_Categories_CategoryType CHECK (CategoryType IN (N'Income', N'Expense')),
        CONSTRAINT UQ_Categories_Name_Type UNIQUE (CategoryName, CategoryType)
    );
END;
GO

IF OBJECT_ID(N'dbo.Transactions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Transactions
    (
        TransactionID   INT IDENTITY(1,1) NOT NULL,
        CategoryID      INT NOT NULL,
        Amount          DECIMAL(18,2) NOT NULL,
        Description     NVARCHAR(500) NULL,
        TransactionDate DATE NOT NULL,
        CreatedAt       DATETIME2 NOT NULL CONSTRAINT DF_Transactions_CreatedAt DEFAULT (SYSDATETIME()),
        CONSTRAINT PK_Transactions PRIMARY KEY CLUSTERED (TransactionID),
        CONSTRAINT FK_Transactions_Categories FOREIGN KEY (CategoryID) REFERENCES dbo.Categories(CategoryID),
        CONSTRAINT CK_Transactions_Amount CHECK (Amount > 0)
    );
END;
GO

IF OBJECT_ID(N'dbo.Budgets', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Budgets
    (
        BudgetID    INT IDENTITY(1,1) NOT NULL,
        CategoryID  INT NOT NULL,
        [Month]     INT NOT NULL,
        [Year]      INT NOT NULL,
        LimitAmount DECIMAL(18,2) NOT NULL,
        CreatedAt   DATETIME2 NOT NULL CONSTRAINT DF_Budgets_CreatedAt DEFAULT (SYSDATETIME()),
        CONSTRAINT PK_Budgets PRIMARY KEY CLUSTERED (BudgetID),
        CONSTRAINT FK_Budgets_Categories FOREIGN KEY (CategoryID) REFERENCES dbo.Categories(CategoryID),
        CONSTRAINT CK_Budgets_Month CHECK ([Month] BETWEEN 1 AND 12),
        CONSTRAINT CK_Budgets_Year CHECK ([Year] BETWEEN 1 AND 9999),
        CONSTRAINT CK_Budgets_LimitAmount CHECK (LimitAmount > 0),
        CONSTRAINT UQ_Budgets_Category_Month_Year UNIQUE (CategoryID, [Year], [Month])
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Transactions') AND name = N'IX_Transactions_Date_Category')
    CREATE INDEX IX_Transactions_Date_Category ON dbo.Transactions (TransactionDate, CategoryID) INCLUDE (Amount);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Budgets') AND name = N'IX_Budgets_Year_Month')
    CREATE INDEX IX_Budgets_Year_Month ON dbo.Budgets ([Year], [Month]) INCLUDE (CategoryID, LimitAmount);
GO

CREATE OR ALTER TRIGGER dbo.TR_Budgets_RequireExpenseCategory
ON dbo.Budgets
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted AS i
        INNER JOIN dbo.Categories AS c WITH (UPDLOCK, HOLDLOCK) ON c.CategoryID = i.CategoryID
        WHERE c.CategoryType <> N'Expense'
    )
    BEGIN
        THROW 51001, 'Budgets can only reference Expense categories.', 1;
    END;
END;
GO

CREATE OR ALTER TRIGGER dbo.TR_Categories_KeepBudgetCategoryExpense
ON dbo.Categories
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF UPDATE(CategoryType) AND EXISTS
    (
        SELECT 1
        FROM inserted AS i
        INNER JOIN dbo.Budgets AS b WITH (UPDLOCK, HOLDLOCK) ON b.CategoryID = i.CategoryID
        WHERE i.CategoryType <> N'Expense'
    )
    BEGIN
        THROW 51002, 'A category with budgets must remain an Expense category.', 1;
    END;
END;
GO

;WITH SeedCategories AS
(
    SELECT CategoryName, CategoryType
    FROM (VALUES
        (N'Gaji', N'Income'),
        (N'Freelance', N'Income'),
        (N'Bonus', N'Income'),
        (N'Investasi', N'Income'),
        (N'Pendapatan Lainnya', N'Income'),
        (N'Makanan', N'Expense'),
        (N'Transportasi', N'Expense'),
        (N'Belanja', N'Expense'),
        (N'Pendidikan', N'Expense'),
        (N'Kesehatan', N'Expense'),
        (N'Hiburan', N'Expense'),
        (N'Tagihan', N'Expense'),
        (N'Kebutuhan Lainnya', N'Expense')
    ) AS v(CategoryName, CategoryType)
)
INSERT INTO dbo.Categories (CategoryName, CategoryType)
SELECT seed.CategoryName, seed.CategoryType
FROM SeedCategories AS seed
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Categories AS existing
    WHERE existing.CategoryName = seed.CategoryName
      AND existing.CategoryType = seed.CategoryType
);
GO

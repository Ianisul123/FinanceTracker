IF DB_ID(N'FinanceTracker') IS NULL
BEGIN
    CREATE DATABASE FinanceTracker;
END;
GO

USE FinanceTracker;
GO

-- 1. Users
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        ID INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(50) NOT NULL,
        Email NVARCHAR(254) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(200) NOT NULL,
        [Plan] NVARCHAR(20) NOT NULL DEFAULT 'Free',
        PremiumUntil DATETIME2 NULL,
        [Role] NVARCHAR(20) NOT NULL DEFAULT 'User'
    );
END;
GO

-- 2. Transactions
IF OBJECT_ID(N'dbo.Transaction', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Transaction] (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        Name NVARCHAR(200) NOT NULL,
        Amount DECIMAL(18,2) NOT NULL,
        Category NVARCHAR(100) NOT NULL,
        [Date] DATE NOT NULL,
        [Type] NVARCHAR(20) NOT NULL,

        CONSTRAINT FK_Transaction_Users
            FOREIGN KEY (UserId)
            REFERENCES dbo.Users(ID)
    );
END;
GO

-- 3. Recurring expenses
IF OBJECT_ID(N'dbo.RecurringExpense', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RecurringExpense (
        ID INT IDENTITY(1,1) PRIMARY KEY,
        UserID INT NOT NULL,
        Name NVARCHAR(200) NOT NULL,
        Amount DECIMAL(18,2) NOT NULL,
        Frequency NVARCHAR(50) NOT NULL DEFAULT 'Monthly',
        NextDueDate DATE NULL,

        CONSTRAINT FK_RecurringExpense_Users
            FOREIGN KEY (UserID)
            REFERENCES dbo.Users(ID)
    );
END;
GO

-- 4. Savings goals
IF OBJECT_ID(N'dbo.SavingsGoal', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SavingsGoal (
        ID INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        Name NVARCHAR(200) NOT NULL,
        TargetAmount DECIMAL(18,2) NOT NULL,
        CurrentAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        Deadline DATE NOT NULL,
        IsCompleted BIT NOT NULL DEFAULT 0,
        CompletedAt DATETIME2 NULL,

        CONSTRAINT FK_SavingsGoal_Users
            FOREIGN KEY (UserId)
            REFERENCES dbo.Users(ID)
    );
END;
GO

-- Verify database tables
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE';
GO
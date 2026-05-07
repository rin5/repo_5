IF DB_ID('PersonalFinanceDB') IS NOT NULL
    DROP DATABASE PersonalFinanceDB;
GO
CREATE DATABASE PersonalFinanceDB;
GO
USE PersonalFinanceDB;
GO

/* =====================================================
   1. LOOKUP: AccountTypes
===================================================== */
CREATE TABLE AccountTypes
(
    AccountTypeID        TINYINT      NOT NULL PRIMARY KEY,
    TypeName             NVARCHAR(50) NOT NULL,
    IsAsset              BIT          NOT NULL,
    AllowNegativeBalance BIT          NOT NULL
);

INSERT INTO AccountTypes (AccountTypeID, TypeName, IsAsset, AllowNegativeBalance)
VALUES
(1, N'Cash',       1, 0),
(2, N'Bank',       1, 0),
(3, N'EWallet',    1, 0),
(4, N'Savings',    1, 0),
(5, N'CreditCard', 0, 1),
(6, N'Debt',       0, 1);
GO

/* =====================================================
   2. LOOKUP: TransactionTypes
===================================================== */
CREATE TABLE TransactionTypes
(
    TypeID   TINYINT      NOT NULL PRIMARY KEY,
    TypeName NVARCHAR(50) NOT NULL
);

INSERT INTO TransactionTypes (TypeID, TypeName)
VALUES
(1, N'Income'),
(2, N'Expense'),
(3, N'Transfer'),
(4, N'Adjustment');
GO

/* =====================================================
   3. LOOKUP: ExchangeRates
===================================================== */
CREATE TABLE ExchangeRates
(
    Currency  CHAR(3)       NOT NULL PRIMARY KEY,
    RateToVND DECIMAL(18,4) NOT NULL,
    UpdatedAt DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);

INSERT INTO ExchangeRates (Currency, RateToVND)
VALUES
('VND', 1),
('USD', 24000);
GO

/* =====================================================
   4. USERS
===================================================== */
CREATE TABLE Users
(
    UserID       INT             NOT NULL IDENTITY PRIMARY KEY,
    Username     NVARCHAR(50)    NOT NULL,
    PasswordHash NVARCHAR(255)   NOT NULL,
    Email        NVARCHAR(100)   NULL,
    AvatarImage  VARBINARY(MAX)  NULL,
    CreatedAt    DATETIME2       NOT NULL DEFAULT SYSDATETIME(),
    IsActive     BIT             NOT NULL DEFAULT 1,
    CONSTRAINT UQ_Users_Username UNIQUE (Username)
);
GO

CREATE TABLE UserSettings
(
    UserID               INT          NOT NULL PRIMARY KEY,
    Theme                NVARCHAR(10) NOT NULL DEFAULT 'Light',
    DefaultCurrency      CHAR(3)      NOT NULL DEFAULT 'VND',
    EnableNotifications  BIT          NOT NULL DEFAULT 1,
    CONSTRAINT FK_UserSettings_User
        FOREIGN KEY (UserID) REFERENCES Users(UserID)
        ON DELETE CASCADE,
    CONSTRAINT FK_UserSettings_Currency
        FOREIGN KEY (DefaultCurrency) REFERENCES ExchangeRates(Currency)
);
GO

/* =====================================================
   5. ACCOUNTS
===================================================== */
CREATE TABLE Accounts
(
    AccountID      INT           NOT NULL IDENTITY PRIMARY KEY,
    UserID         INT           NOT NULL,
    AccountTypeID  TINYINT       NOT NULL,
    AccountName    NVARCHAR(100) NOT NULL,
    InitialBalance DECIMAL(18,2) NOT NULL DEFAULT 0,
    Balance        DECIMAL(18,2) NOT NULL DEFAULT 0,
    Currency       CHAR(3)       NOT NULL DEFAULT 'VND',
    CreatedAt      DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Accounts_User
        FOREIGN KEY (UserID) REFERENCES Users(UserID)
        ON DELETE CASCADE,
    CONSTRAINT FK_Accounts_AccountType
        FOREIGN KEY (AccountTypeID) REFERENCES AccountTypes(AccountTypeID),
    CONSTRAINT FK_Accounts_Currency
        FOREIGN KEY (Currency) REFERENCES ExchangeRates(Currency)
);
GO

CREATE INDEX IX_Accounts_UserID ON Accounts (UserID);
GO

/* =====================================================
   6. CATEGORIES
===================================================== */
CREATE TABLE Categories
(
    CategoryID   INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
    UserID       INT           NULL,
    CategoryName NVARCHAR(100) NOT NULL,
    CategoryType TINYINT       NOT NULL,
    IsDefault    BIT           NOT NULL DEFAULT 0,
    CreatedAt    DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT CK_Category_Type
        CHECK (CategoryType IN (1, 2)),
    CONSTRAINT FK_Category_User
        FOREIGN KEY (UserID) REFERENCES Users(UserID)
        ON DELETE CASCADE
);
GO

-- Filtered unique index: chỉ áp dụng cho category của user
-- Cho phép nhiều system category cùng tên (UserID IS NULL)
CREATE UNIQUE INDEX UX_Category_User_Name_Type
    ON Categories (UserID, CategoryName, CategoryType)
    WHERE UserID IS NOT NULL;
GO

CREATE INDEX IX_Category_User_Type
    ON Categories (UserID, CategoryType);
GO

/* =====================================================
   7. DEFAULT CATEGORIES
===================================================== */
INSERT INTO Categories (CategoryName, CategoryType, IsDefault)
VALUES
-- EXPENSE
(N'Ăn uống',    2, 1),
(N'Học tập',    2, 1),
(N'Giải trí',   2, 1),
(N'Di chuyển',  2, 1),
(N'Nhà ở',      2, 1),
(N'Mua sắm',    2, 1),
(N'Điện thoại', 2, 1),
(N'Sắc đẹp',    2, 1),
(N'Thể thao',   2, 1),
(N'Sức khỏe',   2, 1),
(N'Thú cưng',   2, 1),
(N'Nhà cửa',    2, 1),
(N'Du lịch',    2, 1),
(N'Xe cộ',      2, 1),
(N'Quà tặng',   2, 1),
(N'Hóa đơn',    2, 1),
(N'Khác',       2, 1),
-- INCOME
(N'Lương',      1, 1),
(N'Đầu tư',     1, 1),
(N'Làm thêm',   1, 1),
(N'Quà tặng',   1, 1),
(N'Khác',       1, 1);
GO

/* =====================================================
   8. TRANSACTIONS
===================================================== */
CREATE TABLE Transactions
(
    TransactionID   BIGINT        NOT NULL IDENTITY PRIMARY KEY,
    UserID          INT           NOT NULL,
    TransactionType TINYINT       NOT NULL,
    AdjustmentDelta DECIMAL(18,2) NULL,
    AccountID       INT           NULL,
    ToAccountID     INT           NULL,
    CategoryID      INT           NULL,
    Amount          DECIMAL(18,2) NOT NULL,
    Currency        CHAR(3)       NOT NULL DEFAULT 'VND',
    TransactionDate DATE          NOT NULL,
    TxMonth AS CAST(MONTH(TransactionDate) AS TINYINT)  PERSISTED,
    TxYear  AS CAST(YEAR(TransactionDate)  AS SMALLINT) PERSISTED,
    Note          NVARCHAR(255) NULL,
    CreatedAt     DATETIME2     NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_Tx_User
        FOREIGN KEY (UserID) REFERENCES Users(UserID)
        ON DELETE CASCADE,
    CONSTRAINT FK_Tx_Account
        FOREIGN KEY (AccountID) REFERENCES Accounts(AccountID)
        ON DELETE NO ACTION,
    CONSTRAINT FK_Tx_ToAccount
        FOREIGN KEY (ToAccountID) REFERENCES Accounts(AccountID)
        ON DELETE NO ACTION,
    CONSTRAINT FK_Tx_Category
        FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
        ON DELETE NO ACTION,
    CONSTRAINT FK_Tx_Currency
        FOREIGN KEY (Currency) REFERENCES ExchangeRates(Currency),

    CONSTRAINT CK_Tx_Amount
        CHECK (Amount > 0),
    CONSTRAINT CK_Tx_AdjustmentDelta CHECK (
        (TransactionType = 4  AND AdjustmentDelta IS NOT NULL)
        OR
        (TransactionType <> 4 AND AdjustmentDelta IS NULL)
    ),
    CONSTRAINT CK_Tx_AccountRequired CHECK (
        (TransactionType IN (1, 2, 4) AND AccountID IS NOT NULL)
        OR
        (TransactionType = 3 AND AccountID IS NOT NULL AND ToAccountID IS NOT NULL)
    ),
    CONSTRAINT CK_Tx_DiffAccount
        CHECK (AccountID <> ToAccountID OR ToAccountID IS NULL)
);
GO

/* =====================================================
   9. INDEXES — Transactions
===================================================== */
CREATE INDEX IX_Transaction_User_Date
    ON Transactions (UserID, TransactionDate DESC)
    INCLUDE (Amount, TransactionType, AccountID, CategoryID);

CREATE INDEX IX_Transaction_Paging
    ON Transactions (UserID, TransactionDate DESC, TransactionID DESC);

CREATE INDEX IX_Transaction_Category
    ON Transactions (UserID, CategoryID);

CREATE INDEX IX_Transaction_Type
    ON Transactions (UserID, TransactionType);

CREATE INDEX IX_Transaction_Category_Report
    ON Transactions (UserID, CategoryID, TransactionDate)
    INCLUDE (Amount);

CREATE INDEX IX_Transaction_Budget
    ON Transactions (UserID, TxYear, TxMonth, TransactionType)
    INCLUDE (Amount);
GO

/* =====================================================
   10. BUDGETS
===================================================== */
CREATE TABLE Budgets
(
    BudgetID      INT           NOT NULL IDENTITY PRIMARY KEY,
    UserID        INT           NOT NULL,
    Month         TINYINT       NOT NULL,
    Year          SMALLINT      NOT NULL,
    Amount        DECIMAL(18,2) NOT NULL,
    Name          NVARCHAR(100) NULL,
    CategoryID    INT           NULL,
    PeriodType    NVARCHAR(20)  NOT NULL DEFAULT 'Monthly',
    FromDate      DATE          NULL,
    ToDate        DATE          NULL,
    AlertEnabled  BIT           NOT NULL DEFAULT 1,
    Alert50       BIT           NOT NULL DEFAULT 0,
    Alert80       BIT           NOT NULL DEFAULT 1,
    Alert100      BIT           NOT NULL DEFAULT 1,
    RepeatMonthly BIT           NOT NULL DEFAULT 0,
    AutoRenew     BIT           NOT NULL DEFAULT 0,
    CarryOver     BIT           NOT NULL DEFAULT 0,
    CategoryIDKey AS ISNULL(CategoryID, 0) PERSISTED,
    CONSTRAINT CK_Budget_Month CHECK (Month BETWEEN 1 AND 12),
    CONSTRAINT CK_Budget_Year  CHECK (Year  BETWEEN 2000 AND 2100),
    CONSTRAINT UQ_User_Budget  UNIQUE (UserID, Month, Year, CategoryIDKey),
    CONSTRAINT FK_Budgets_User
        FOREIGN KEY (UserID) REFERENCES Users(UserID)
        ON DELETE CASCADE,
    CONSTRAINT FK_Budgets_Category
        FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
        ON DELETE NO ACTION
);
GO

/* =====================================================
   11. TRIGGER: Validate Transfer Currency
===================================================== */
CREATE TRIGGER TR_Transaction_ValidateTransferCurrency
ON Transactions
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted I
        JOIN Accounts FA ON I.AccountID   = FA.AccountID
        JOIN Accounts TA ON I.ToAccountID = TA.AccountID
        WHERE I.TransactionType = 3
          AND FA.Currency <> TA.Currency
    )
    BEGIN
        RAISERROR(
            N'Transfer between accounts with different Currency is not supported.',
            16, 1
        );
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

/* =====================================================
   12. TRIGGER: Validate Category vs TransactionType
===================================================== */
CREATE TRIGGER TR_Transaction_ValidateCategory
ON Transactions
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted I
        JOIN Categories C ON I.CategoryID = C.CategoryID
        WHERE
            (I.TransactionType = 1 AND C.CategoryType <> 1)
            OR
            (I.TransactionType = 2 AND C.CategoryType <> 2)
    )
    BEGIN
        RAISERROR(N'CategoryType does not match TransactionType', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

/* =====================================================
   13. TRIGGER: INSERT — cập nhật Balance
===================================================== */
CREATE TRIGGER TR_Transaction_Insert
ON Transactions
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra số dư trước khi trừ (Expense + Transfer OUT)
    IF EXISTS (
        SELECT 1
        FROM inserted I
        JOIN Accounts A     ON I.AccountID = A.AccountID
        JOIN AccountTypes T ON A.AccountTypeID = T.AccountTypeID
        WHERE T.AllowNegativeBalance = 0
          AND I.TransactionType IN (2, 3)
          AND A.Balance < I.Amount
    )
    BEGIN
        RAISERROR(N'Insufficient balance', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- INCOME: cộng vào AccountID
    UPDATE A SET A.Balance = A.Balance + I.Amount
    FROM Accounts A JOIN inserted I ON A.AccountID = I.AccountID
    WHERE I.TransactionType = 1;

    -- EXPENSE: trừ từ AccountID
    UPDATE A SET A.Balance = A.Balance - I.Amount
    FROM Accounts A JOIN inserted I ON A.AccountID = I.AccountID
    WHERE I.TransactionType = 2;

    -- TRANSFER OUT: trừ từ AccountID
    UPDATE A SET A.Balance = A.Balance - I.Amount
    FROM Accounts A JOIN inserted I ON A.AccountID = I.AccountID
    WHERE I.TransactionType = 3;

    -- TRANSFER IN: cộng vào ToAccountID
    UPDATE A SET A.Balance = A.Balance + I.Amount
    FROM Accounts A JOIN inserted I ON A.AccountID = I.ToAccountID
    WHERE I.TransactionType = 3;

    -- ADJUSTMENT: cộng AdjustmentDelta (có thể âm)
    UPDATE A SET A.Balance = A.Balance + I.AdjustmentDelta
    FROM Accounts A JOIN inserted I ON A.AccountID = I.AccountID
    WHERE I.TransactionType = 4;
END;
GO

/* =====================================================
   14. TRIGGER: DELETE — rollback Balance
===================================================== */
CREATE TRIGGER TR_Transaction_Delete
ON Transactions
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- INCOME rollback
    UPDATE A SET A.Balance = A.Balance - D.Amount
    FROM Accounts A JOIN deleted D ON A.AccountID = D.AccountID
    WHERE D.TransactionType = 1;

    -- EXPENSE rollback
    UPDATE A SET A.Balance = A.Balance + D.Amount
    FROM Accounts A JOIN deleted D ON A.AccountID = D.AccountID
    WHERE D.TransactionType = 2;

    -- TRANSFER rollback OUT
    UPDATE A SET A.Balance = A.Balance + D.Amount
    FROM Accounts A JOIN deleted D ON A.AccountID = D.AccountID
    WHERE D.TransactionType = 3;

    -- TRANSFER rollback IN
    UPDATE A SET A.Balance = A.Balance - D.Amount
    FROM Accounts A JOIN deleted D ON A.AccountID = D.ToAccountID
    WHERE D.TransactionType = 3;

    -- ADJUSTMENT rollback
    UPDATE A SET A.Balance = A.Balance - D.AdjustmentDelta
    FROM Accounts A JOIN deleted D ON A.AccountID = D.AccountID
    WHERE D.TransactionType = 4;
END;
GO

/* =====================================================
   15. TRIGGER: UPDATE — rollback OLD rồi apply NEW
===================================================== */
CREATE TRIGGER TR_Transaction_Update
ON Transactions
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- GUARD: Không cho phép đổi chủ sở hữu giao dịch
    IF EXISTS (
        SELECT 1
        FROM inserted I
        JOIN deleted D ON I.TransactionID = D.TransactionID
        WHERE I.UserID <> D.UserID
    )
    BEGIN
        RAISERROR(N'Cannot change transaction owner (UserID)', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- GUARD: Kiểm tra số dư tài khoản MỚI
    IF EXISTS (
        SELECT 1
        FROM inserted I
        JOIN deleted  D     ON I.TransactionID = D.TransactionID
        JOIN Accounts A     ON I.AccountID     = A.AccountID
        JOIN AccountTypes T ON A.AccountTypeID = T.AccountTypeID
        WHERE T.AllowNegativeBalance = 0
          AND I.TransactionType IN (2, 3)
          AND (
                (I.AccountID = D.AccountID
                 AND (A.Balance
                      + CASE WHEN D.TransactionType IN (2,3) THEN D.Amount
                             ELSE -D.Amount END
                      - I.Amount) < 0
                )
                OR
                (I.AccountID <> D.AccountID
                 AND A.Balance - I.Amount < 0
                )
          )
    )
    BEGIN
        RAISERROR(N'Insufficient balance after update', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- STEP 1: Rollback tài khoản CŨ (dùng deleted)
    UPDATE A SET A.Balance = A.Balance - D.Amount
    FROM Accounts A JOIN deleted D ON A.AccountID = D.AccountID
    WHERE D.TransactionType = 1;

    UPDATE A SET A.Balance = A.Balance + D.Amount
    FROM Accounts A JOIN deleted D ON A.AccountID = D.AccountID
    WHERE D.TransactionType = 2;

    UPDATE A SET A.Balance = A.Balance + D.Amount
    FROM Accounts A JOIN deleted D ON A.AccountID = D.AccountID
    WHERE D.TransactionType = 3;

    UPDATE A SET A.Balance = A.Balance - D.Amount
    FROM Accounts A JOIN deleted D ON A.AccountID = D.ToAccountID
    WHERE D.TransactionType = 3;

    UPDATE A SET A.Balance = A.Balance - D.AdjustmentDelta
    FROM Accounts A JOIN deleted D ON A.AccountID = D.AccountID
    WHERE D.TransactionType = 4;

    -- STEP 2: Apply tài khoản MỚI (dùng inserted)
    UPDATE A SET A.Balance = A.Balance + I.Amount
    FROM Accounts A JOIN inserted I ON A.AccountID = I.AccountID
    WHERE I.TransactionType = 1;

    UPDATE A SET A.Balance = A.Balance - I.Amount
    FROM Accounts A JOIN inserted I ON A.AccountID = I.AccountID
    WHERE I.TransactionType = 2;

    UPDATE A SET A.Balance = A.Balance - I.Amount
    FROM Accounts A JOIN inserted I ON A.AccountID = I.AccountID
    WHERE I.TransactionType = 3;

    UPDATE A SET A.Balance = A.Balance + I.Amount
    FROM Accounts A JOIN inserted I ON A.AccountID = I.ToAccountID
    WHERE I.TransactionType = 3;

    UPDATE A SET A.Balance = A.Balance + I.AdjustmentDelta
    FROM Accounts A JOIN inserted I ON A.AccountID = I.AccountID
    WHERE I.TransactionType = 4;
END;
GO

/* =====================================================
   16. VIEWS
===================================================== */
CREATE VIEW VW_DashboardSummary
AS
SELECT
    U.UserID,
    ISNULL(T.TotalIncome,    0) AS TotalIncome,
    ISNULL(T.TotalExpense,   0) AS TotalExpense,
    ISNULL(A.CurrentBalance, 0) AS CurrentBalance
FROM Users U
LEFT JOIN (
    SELECT
        UserID,
        SUM(CASE WHEN TransactionType = 1 THEN Amount ELSE 0 END) AS TotalIncome,
        SUM(CASE WHEN TransactionType = 2 THEN Amount ELSE 0 END) AS TotalExpense
    FROM Transactions
    GROUP BY UserID
) T ON U.UserID = T.UserID
LEFT JOIN (
    SELECT UserID, SUM(Balance) AS CurrentBalance
    FROM Accounts
    GROUP BY UserID
) A ON U.UserID = A.UserID;
GO

CREATE VIEW VW_NetWorth
AS
SELECT
    A.UserID,
    SUM(CASE WHEN AT.IsAsset = 1 THEN  A.Balance ELSE 0 END)
  - SUM(CASE WHEN AT.IsAsset = 0 THEN  A.Balance ELSE 0 END)
    AS NetWorth
FROM Accounts A
JOIN AccountTypes AT ON A.AccountTypeID = AT.AccountTypeID
GROUP BY A.UserID;
GO

/* =====================================================
   17. RECURRING TRANSACTIONS
===================================================== */
CREATE TABLE RecurringTransactions
(
    RecurringID     INT           NOT NULL IDENTITY PRIMARY KEY,
    UserID          INT           NOT NULL,
    TransactionType TINYINT       NOT NULL,
    AccountID       INT           NULL,
    ToAccountID     INT           NULL,
    CategoryID      INT           NULL,
    Amount          DECIMAL(18,2) NOT NULL,
    Currency        NVARCHAR(10)  NOT NULL DEFAULT N'VND',
    Note            NVARCHAR(500) NULL,
    Frequency       TINYINT       NOT NULL,    -- 1=Daily 2=Weekly 3=Monthly
    StartDate       DATE          NOT NULL,
    EndDate         DATE          NULL,        -- NULL = không có ngày kết thúc
    NextRunDate     DATE          NOT NULL,
    LastRunDate     DATE          NULL,
    IsActive        BIT           NOT NULL DEFAULT 1,
    CreatedAt       DATETIME2     NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Recurring_User
        FOREIGN KEY (UserID)      REFERENCES Users(UserID)      ON DELETE CASCADE,
    CONSTRAINT FK_Recurring_Account
        FOREIGN KEY (AccountID)   REFERENCES Accounts(AccountID) ON DELETE NO ACTION,
    CONSTRAINT FK_Recurring_ToAccount
        FOREIGN KEY (ToAccountID) REFERENCES Accounts(AccountID) ON DELETE NO ACTION,
    CONSTRAINT FK_Recurring_Category
        FOREIGN KEY (CategoryID)  REFERENCES Categories(CategoryID) ON DELETE NO ACTION,
    CONSTRAINT CK_Recurring_Frequency
        CHECK (Frequency IN (1, 2, 3)),
    CONSTRAINT CK_Recurring_Amount
        CHECK (Amount > 0)
);
GO

CREATE INDEX IX_Recurring_User_NextRun
    ON RecurringTransactions (UserID, NextRunDate)
    INCLUDE (IsActive, EndDate);
GO

/* =====================================================
   18. CATEGORIZATION RULES
===================================================== */
CREATE TABLE CategorizationRules
(
    RuleID     INT           NOT NULL IDENTITY PRIMARY KEY,
    UserID     INT           NULL,
    Keyword    NVARCHAR(200) NOT NULL,
    CategoryID INT           NOT NULL,
    Priority   INT           NOT NULL DEFAULT 0,
    IsActive   BIT           NOT NULL DEFAULT 1,
    CreatedAt  DATETIME2     NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_CatRule_User
        FOREIGN KEY (UserID)      REFERENCES Users(UserID)          ON DELETE CASCADE,
    CONSTRAINT FK_CatRule_Category
        FOREIGN KEY (CategoryID)  REFERENCES Categories(CategoryID)  ON DELETE NO ACTION
);
GO

CREATE INDEX IX_CatRule_User_Active
    ON CategorizationRules (UserID, IsActive)
    INCLUDE (Keyword, CategoryID, Priority);
GO

/* ── Seed: system-wide Vietnamese keywords (CategoryID tham chiếu seed ở mục 7) ─ */
INSERT INTO CategorizationRules (UserID, Keyword, CategoryID, Priority)
VALUES
-- Ăn uống (1)
(NULL, N'ăn',        1, 10),
(NULL, N'cafe',      1, 10),
(NULL, N'cà phê',    1, 10),
(NULL, N'trà sữa',   1, 10),
(NULL, N'grab food', 1, 10),
(NULL, N'shopeefood',1, 10),
(NULL, N'bữa',       1,  5),
(NULL, N'nhậu',      1,  5),
-- Di chuyển (4)
(NULL, N'xăng',      4, 10),
(NULL, N'grab',      4,  8),
(NULL, N'gojek',     4,  8),
(NULL, N'xe ôm',     4,  5),
(NULL, N'taxi',      4,  5),
(NULL, N'vé xe',     4,  5),
(NULL, N'bãi đỗ',    4,  5),
-- Hóa đơn (16)
(NULL, N'điện',      16, 10),
(NULL, N'nước',      16, 10),
(NULL, N'internet',  16, 10),
(NULL, N'wifi',      16,  8),
(NULL, N'điện thoại',16,  8),
-- Mua sắm (6)
(NULL, N'shopee',    6, 10),
(NULL, N'lazada',    6, 10),
(NULL, N'tiki',      6, 10),
(NULL, N'siêu thị',  6,  8),
(NULL, N'vinmart',   6,  8),
-- Sức khỏe (10)
(NULL, N'thuốc',     10, 10),
(NULL, N'khám',      10, 10),
(NULL, N'bệnh viện', 10, 10),
(NULL, N'nha khoa',  10, 10),
-- Thu nhập
(NULL, N'lương',     18, 10),
(NULL, N'thưởng',    18,  8),
(NULL, N'lãi',       19,  5),
(NULL, N'cổ tức',    19, 10),
(NULL, N'làm thêm',  20, 10),
(NULL, N'freelance', 20, 10);
GO

/* =====================================================
   20. NET WORTH SNAPSHOTS
===================================================== */
CREATE TABLE NetWorthSnapshots
(
    SnapshotID       INT           NOT NULL IDENTITY PRIMARY KEY,
    UserID           INT           NOT NULL,
    SnapshotMonth    TINYINT       NOT NULL,
    SnapshotYear     SMALLINT      NOT NULL,
    TotalAssets      DECIMAL(18,2) NOT NULL,
    TotalLiabilities DECIMAL(18,2) NOT NULL,
    NetWorth         AS (TotalAssets - TotalLiabilities) PERSISTED,
    CapturedAt       DATETIME2     NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_NWSnapshot_User
        FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE,
    CONSTRAINT CK_NWSnapshot_Month
        CHECK (SnapshotMonth BETWEEN 1 AND 12),
    CONSTRAINT UQ_NetWorthSnapshot
        UNIQUE (UserID, SnapshotMonth, SnapshotYear)
);
GO

CREATE INDEX IX_NWSnapshot_User_Date
    ON NetWorthSnapshots (UserID, SnapshotYear DESC, SnapshotMonth DESC);
GO

/* =====================================================
   21. USER NOTES
===================================================== */
CREATE TABLE UserNotes
(
    NoteID    INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
    UserID    INT           NOT NULL,
    Title     NVARCHAR(200) NOT NULL,
    Content   NVARCHAR(MAX) NOT NULL DEFAULT '',
    NoteDate  DATE          NOT NULL,
    Category  NVARCHAR(100) NULL,
    IsRead    BIT           NOT NULL DEFAULT 0,
    CreatedAt DATETIME      NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_UserNotes_User
        FOREIGN KEY (UserID) REFERENCES Users(UserID)
        ON DELETE CASCADE
);
GO

CREATE INDEX IX_UserNotes_UserID_NoteDate
    ON UserNotes (UserID, NoteDate);
GO

/* ===================================================== */

CREATE VIEW VW_BudgetAlert
AS
SELECT
    B.UserID,
    B.Year,
    B.Month,
    B.Amount                                   AS BudgetAmount,
    ISNULL(S.TotalSpent, 0)                    AS TotalSpent,
    B.Amount - ISNULL(S.TotalSpent, 0)         AS Remaining,
    CASE
        WHEN ISNULL(S.TotalSpent, 0) >= B.Amount THEN 1
        ELSE 0
    END                                        AS IsOverBudget
FROM Budgets B
LEFT JOIN (
    SELECT
        UserID,
        TxYear,
        TxMonth,
        SUM(Amount) AS TotalSpent
    FROM Transactions
    WHERE TransactionType = 2
    GROUP BY UserID, TxYear, TxMonth
) S ON  B.UserID = S.UserID
    AND B.Year   = S.TxYear
    AND B.Month  = S.TxMonth;
GO

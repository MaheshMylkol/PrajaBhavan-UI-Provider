/* Praja Bhavan accounting foundation (adapted from Podupu; no Users/Members FKs). */

/* --- from 034_Phase4_AccountingFoundation.sql --- */
/* ============================================================
   Phase 4.1 - Accounting foundation
   Database: PodupuSangam_New
   ============================================================ */

IF OBJECT_ID(N'dbo.ChartOfAccounts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChartOfAccounts
    (
        ChartOfAccountId    INT IDENTITY(1,1) NOT NULL,
        AccountCode         NVARCHAR(20) NOT NULL,
        AccountName         NVARCHAR(150) NOT NULL,
        AccountType         NVARCHAR(30) NOT NULL,
        ParentAccountId     INT NULL,
        Description         NVARCHAR(500) NULL,
        IsActive            BIT NOT NULL CONSTRAINT DF_ChartOfAccounts_IsActive DEFAULT (1),
        DisplayOrder        INT NOT NULL CONSTRAINT DF_ChartOfAccounts_DisplayOrder DEFAULT (0),
        CreatedBy           INT NULL,
        CreatedDate         DATETIME2(0) NOT NULL CONSTRAINT DF_ChartOfAccounts_CreatedDate DEFAULT (SYSDATETIME()),
        ModifiedBy          INT NULL,
        ModifiedDate        DATETIME2(0) NULL,

        CONSTRAINT PK_ChartOfAccounts PRIMARY KEY (ChartOfAccountId),
        CONSTRAINT CK_ChartOfAccounts_AccountType
            CHECK (AccountType IN (N'Asset', N'Liability', N'Income', N'Expense', N'Equity')),
        CONSTRAINT CK_ChartOfAccounts_AccountName CHECK (LEN(LTRIM(RTRIM(AccountName))) > 0),
        CONSTRAINT CK_ChartOfAccounts_NotSelfParent
            CHECK (ParentAccountId IS NULL OR ParentAccountId <> ChartOfAccountId),
        CONSTRAINT FK_ChartOfAccounts_Parent
            FOREIGN KEY (ParentAccountId) REFERENCES dbo.ChartOfAccounts (ChartOfAccountId)
    );

    CREATE UNIQUE INDEX UX_ChartOfAccounts_AccountCode
        ON dbo.ChartOfAccounts (AccountCode);

    CREATE INDEX IX_ChartOfAccounts_ParentAccountId
        ON dbo.ChartOfAccounts (ParentAccountId);

    CREATE INDEX IX_ChartOfAccounts_AccountType
        ON dbo.ChartOfAccounts (AccountType);

    CREATE INDEX IX_ChartOfAccounts_IsActive
        ON dbo.ChartOfAccounts (IsActive);
END
GO

IF OBJECT_ID(N'dbo.LedgerAccounts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LedgerAccounts
    (
        LedgerAccountId         INT IDENTITY(1,1) NOT NULL,
        ChartOfAccountId        INT NOT NULL,
        LedgerCode              NVARCHAR(30) NOT NULL,
        LedgerName              NVARCHAR(150) NOT NULL,
        OpeningBalance          DECIMAL(18,2) NOT NULL CONSTRAINT DF_LedgerAccounts_OpeningBalance DEFAULT (0),
        OpeningBalanceType      NVARCHAR(10) NOT NULL CONSTRAINT DF_LedgerAccounts_OpeningBalanceType DEFAULT (N'Debit'),
        CurrentBalance          DECIMAL(18,2) NOT NULL CONSTRAINT DF_LedgerAccounts_CurrentBalance DEFAULT (0),
        IsControlAccount        BIT NOT NULL CONSTRAINT DF_LedgerAccounts_IsControlAccount DEFAULT (0),
        IsCashAccount           BIT NOT NULL CONSTRAINT DF_LedgerAccounts_IsCashAccount DEFAULT (0),
        IsBankAccount           BIT NOT NULL CONSTRAINT DF_LedgerAccounts_IsBankAccount DEFAULT (0),
        IsMemberAccount         BIT NOT NULL CONSTRAINT DF_LedgerAccounts_IsMemberAccount DEFAULT (0),
        IsActive                BIT NOT NULL CONSTRAINT DF_LedgerAccounts_IsActive DEFAULT (1),
        CreatedBy               INT NULL,
        CreatedDate             DATETIME2(0) NOT NULL CONSTRAINT DF_LedgerAccounts_CreatedDate DEFAULT (SYSDATETIME()),
        ModifiedBy              INT NULL,
        ModifiedDate            DATETIME2(0) NULL,

        CONSTRAINT PK_LedgerAccounts PRIMARY KEY (LedgerAccountId),
        CONSTRAINT CK_LedgerAccounts_OpeningBalance CHECK (OpeningBalance >= 0),
        CONSTRAINT CK_LedgerAccounts_CurrentBalance CHECK (CurrentBalance >= 0),
        CONSTRAINT CK_LedgerAccounts_OpeningBalanceType
            CHECK (OpeningBalanceType IN (N'Debit', N'Credit')),
        CONSTRAINT FK_LedgerAccounts_ChartOfAccount
            FOREIGN KEY (ChartOfAccountId) REFERENCES dbo.ChartOfAccounts (ChartOfAccountId)
    );

    CREATE UNIQUE INDEX UX_LedgerAccounts_LedgerCode
        ON dbo.LedgerAccounts (LedgerCode);

    CREATE INDEX IX_LedgerAccounts_ChartOfAccountId
        ON dbo.LedgerAccounts (ChartOfAccountId);

    CREATE INDEX IX_LedgerAccounts_IsCashAccount
        ON dbo.LedgerAccounts (IsCashAccount);

    CREATE INDEX IX_LedgerAccounts_IsBankAccount
        ON dbo.LedgerAccounts (IsBankAccount);

    CREATE INDEX IX_LedgerAccounts_IsActive
        ON dbo.LedgerAccounts (IsActive);
END
GO

IF OBJECT_ID(N'dbo.JournalEntries', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.JournalEntries
    (
        JournalEntryId      BIGINT IDENTITY(1,1) NOT NULL,
        JournalNumber       NVARCHAR(30) NOT NULL,
        JournalDate         DATE NOT NULL,
        ReferenceNumber     NVARCHAR(50) NULL,
        ReferenceType       NVARCHAR(50) NULL,
        Description         NVARCHAR(500) NULL,
        TotalDebit          DECIMAL(18,2) NOT NULL CONSTRAINT DF_JournalEntries_TotalDebit DEFAULT (0),
        TotalCredit         DECIMAL(18,2) NOT NULL CONSTRAINT DF_JournalEntries_TotalCredit DEFAULT (0),
        Status              NVARCHAR(20) NOT NULL CONSTRAINT DF_JournalEntries_Status DEFAULT (N'Draft'),
        CreatedBy           INT NULL,
        CreatedDate         DATETIME2(0) NOT NULL CONSTRAINT DF_JournalEntries_CreatedDate DEFAULT (SYSDATETIME()),
        ModifiedBy          INT NULL,
        ModifiedDate        DATETIME2(0) NULL,

        CONSTRAINT PK_JournalEntries PRIMARY KEY (JournalEntryId),
        CONSTRAINT CK_JournalEntries_TotalDebit CHECK (TotalDebit >= 0),
        CONSTRAINT CK_JournalEntries_TotalCredit CHECK (TotalCredit >= 0),
        CONSTRAINT CK_JournalEntries_Status
            CHECK (Status IN (N'Draft', N'Posted', N'Cancelled'))
    );

    CREATE UNIQUE INDEX UX_JournalEntries_JournalNumber
        ON dbo.JournalEntries (JournalNumber);

    CREATE INDEX IX_JournalEntries_JournalDate
        ON dbo.JournalEntries (JournalDate);

    CREATE INDEX IX_JournalEntries_Status
        ON dbo.JournalEntries (Status);
END
GO

IF OBJECT_ID(N'dbo.JournalEntryLines', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.JournalEntryLines
    (
        JournalEntryLineId      BIGINT IDENTITY(1,1) NOT NULL,
        JournalEntryId          BIGINT NOT NULL,
        LedgerAccountId         INT NOT NULL,
        LineDescription         NVARCHAR(500) NULL,
        DebitAmount             DECIMAL(18,2) NOT NULL CONSTRAINT DF_JournalEntryLines_Debit DEFAULT (0),
        CreditAmount            DECIMAL(18,2) NOT NULL CONSTRAINT DF_JournalEntryLines_Credit DEFAULT (0),
        ReferenceMemberId       INT NULL,
        CreatedDate             DATETIME2(0) NOT NULL CONSTRAINT DF_JournalEntryLines_CreatedDate DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_JournalEntryLines PRIMARY KEY (JournalEntryLineId),
        CONSTRAINT CK_JournalEntryLines_Debit CHECK (DebitAmount >= 0),
        CONSTRAINT CK_JournalEntryLines_Credit CHECK (CreditAmount >= 0),
        CONSTRAINT CK_JournalEntryLines_OneSide
            CHECK (NOT (DebitAmount > 0 AND CreditAmount > 0)),
        CONSTRAINT CK_JournalEntryLines_HasAmount
            CHECK (DebitAmount > 0 OR CreditAmount > 0),
        CONSTRAINT FK_JournalEntryLines_Journal
            FOREIGN KEY (JournalEntryId) REFERENCES dbo.JournalEntries (JournalEntryId),
        CONSTRAINT FK_JournalEntryLines_Ledger
            FOREIGN KEY (LedgerAccountId) REFERENCES dbo.LedgerAccounts (LedgerAccountId)
    );

    CREATE INDEX IX_JournalEntryLines_JournalEntryId
        ON dbo.JournalEntryLines (JournalEntryId);

    CREATE INDEX IX_JournalEntryLines_LedgerAccountId
        ON dbo.JournalEntryLines (LedgerAccountId);

    CREATE INDEX IX_JournalEntryLines_ReferenceMemberId
        ON dbo.JournalEntryLines (ReferenceMemberId);
END
GO

/* Seed chart of accounts (foundation code 1000 — not merely any row in table) */
IF NOT EXISTS (SELECT 1 FROM dbo.ChartOfAccounts WHERE AccountCode = N'1000')
BEGIN
    DECLARE @Assets INT, @Liabilities INT, @Equity INT, @Income INT, @Expense INT;

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'1000', N'Assets', N'Asset', NULL, N'Asset grouping', 10);
    SET @Assets = SCOPE_IDENTITY();

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'1100', N'Cash', N'Asset', @Assets, N'Cash on hand', 11);

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'1200', N'Bank Accounts', N'Asset', @Assets, N'Bank balances', 12);

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'2000', N'Liabilities', N'Liability', NULL, N'Liability grouping', 20);
    SET @Liabilities = SCOPE_IDENTITY();

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'2100', N'Member Savings', N'Liability', @Liabilities, N'Member savings control', 21);

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'3000', N'Equity', N'Equity', NULL, N'Equity grouping', 30);
    SET @Equity = SCOPE_IDENTITY();

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'3100', N'Opening Balance Equity', N'Equity', @Equity, N'Opening balance contra account', 31);

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'4000', N'Income', N'Income', NULL, N'Income grouping', 40);
    SET @Income = SCOPE_IDENTITY();

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'4100', N'Savings Interest Income', N'Income', @Income, N'Interest credited to members', 41);

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'4200', N'Loan Interest Income', N'Income', @Income, N'Loan interest income', 42);

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'4300', N'Processing Fee Income', N'Income', @Income, N'Processing fees', 43);

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'4400', N'Penalty Income', N'Income', @Income, N'Penalty income', 44);

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'5000', N'Expenses', N'Expense', NULL, N'Expense grouping', 50);
    SET @Expense = SCOPE_IDENTITY();

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'5100', N'General Expenses', N'Expense', @Expense, N'General expenses', 51);

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'5200', N'Bank Charges', N'Expense', @Expense, N'Bank charges', 52);

    INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
    VALUES (N'5300', N'Administrative Expenses', N'Expense', @Expense, N'Administrative expenses', 53);
END
GO

/* Seed posting ledger accounts for leaf chart accounts (foundation cash ledger 1100) */
IF NOT EXISTS (SELECT 1 FROM dbo.LedgerAccounts WHERE LedgerCode = N'1100')
BEGIN
    INSERT INTO dbo.LedgerAccounts
    (
        ChartOfAccountId, LedgerCode, LedgerName,
        OpeningBalanceType, IsControlAccount, IsCashAccount, IsBankAccount, IsMemberAccount
    )
    SELECT
        c.ChartOfAccountId,
        c.AccountCode,
        c.AccountName,
        CASE WHEN c.AccountType IN (N'Asset', N'Expense') THEN N'Debit' ELSE N'Credit' END,
        CASE WHEN c.AccountCode IN (N'1200', N'2100') THEN 1 ELSE 0 END,
        CASE WHEN c.AccountCode = N'1100' THEN 1 ELSE 0 END,
        CASE WHEN c.AccountCode = N'1200' THEN 1 ELSE 0 END,
        CASE WHEN c.AccountCode = N'2100' THEN 1 ELSE 0 END
    FROM dbo.ChartOfAccounts c
    WHERE c.AccountCode IN (
        N'1100', N'1200', N'2100', N'3100',
        N'4100', N'4200', N'4300', N'4400',
        N'5100', N'5200', N'5300'
    );
END
GO




/* --- from 035_usp_ChartOfAccounts_LedgerAccounts.sql --- */
/* ============================================================
   Phase 4.1 - Chart of Accounts and Ledger stored procedures
   Database: PodupuSangam_New
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.usp_ChartOfAccounts_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.ChartOfAccountId,
        c.AccountCode,
        c.AccountName,
        c.AccountType,
        c.ParentAccountId,
        p.AccountCode AS ParentAccountCode,
        p.AccountName AS ParentAccountName,
        c.Description,
        c.IsActive,
        c.DisplayOrder,
        c.CreatedBy,
        c.CreatedDate,
        c.ModifiedBy,
        c.ModifiedDate
    FROM dbo.ChartOfAccounts c
    LEFT JOIN dbo.ChartOfAccounts p
        ON p.ChartOfAccountId = c.ParentAccountId
    ORDER BY c.DisplayOrder, c.AccountCode;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ChartOfAccounts_GetById
    @ChartOfAccountId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.ChartOfAccountId,
        c.AccountCode,
        c.AccountName,
        c.AccountType,
        c.ParentAccountId,
        p.AccountCode AS ParentAccountCode,
        p.AccountName AS ParentAccountName,
        c.Description,
        c.IsActive,
        c.DisplayOrder,
        c.CreatedBy,
        c.CreatedDate,
        c.ModifiedBy,
        c.ModifiedDate
    FROM dbo.ChartOfAccounts c
    LEFT JOIN dbo.ChartOfAccounts p
        ON p.ChartOfAccountId = c.ParentAccountId
    WHERE c.ChartOfAccountId = @ChartOfAccountId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ChartOfAccounts_Create
    @AccountCode NVARCHAR(20),
    @AccountName NVARCHAR(150),
    @AccountType NVARCHAR(30),
    @ParentAccountId INT = NULL,
    @Description NVARCHAR(500) = NULL,
    @IsActive BIT = 1,
    @DisplayOrder INT = 0,
    @CreatedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @AccountCode = LTRIM(RTRIM(@AccountCode));
    SET @AccountName = LTRIM(RTRIM(@AccountName));

    IF (@AccountCode IS NULL OR @AccountCode = N'')
        THROW 50101, 'Account code is required.', 1;

    IF (@AccountName IS NULL OR @AccountName = N'')
        THROW 50102, 'Account name is required.', 1;

    IF (@AccountType NOT IN (N'Asset', N'Liability', N'Income', N'Expense', N'Equity'))
        THROW 50103, 'Account type must be Asset, Liability, Income, Expense, or Equity.', 1;

    IF (@ParentAccountId IS NOT NULL AND NOT EXISTS (
        SELECT 1 FROM dbo.ChartOfAccounts WHERE ChartOfAccountId = @ParentAccountId))
        THROW 50104, 'Parent account was not found.', 1;

    BEGIN TRY
        INSERT INTO dbo.ChartOfAccounts
        (
            AccountCode, AccountName, AccountType, ParentAccountId,
            Description, IsActive, DisplayOrder, CreatedBy
        )
        VALUES
        (
            @AccountCode, @AccountName, @AccountType, @ParentAccountId,
            @Description, @IsActive, @DisplayOrder, @CreatedBy
        );

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS ChartOfAccountId;
    END TRY
    BEGIN CATCH
        IF (ERROR_NUMBER() IN (2601, 2627))
            THROW 50105, 'Account code already exists.', 1;

        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ChartOfAccounts_Update
    @ChartOfAccountId INT,
    @AccountCode NVARCHAR(20),
    @AccountName NVARCHAR(150),
    @AccountType NVARCHAR(30),
    @ParentAccountId INT = NULL,
    @Description NVARCHAR(500) = NULL,
    @IsActive BIT,
    @DisplayOrder INT,
    @ModifiedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @AccountCode = LTRIM(RTRIM(@AccountCode));
    SET @AccountName = LTRIM(RTRIM(@AccountName));

    IF NOT EXISTS (SELECT 1 FROM dbo.ChartOfAccounts WHERE ChartOfAccountId = @ChartOfAccountId)
        THROW 50106, 'Chart of account was not found.', 1;

    IF (@AccountCode IS NULL OR @AccountCode = N'')
        THROW 50101, 'Account code is required.', 1;

    IF (@AccountName IS NULL OR @AccountName = N'')
        THROW 50102, 'Account name is required.', 1;

    IF (@AccountType NOT IN (N'Asset', N'Liability', N'Income', N'Expense', N'Equity'))
        THROW 50103, 'Account type must be Asset, Liability, Income, Expense, or Equity.', 1;

    IF (@ParentAccountId = @ChartOfAccountId)
        THROW 50107, 'An account cannot be its own parent.', 1;

    IF (@ParentAccountId IS NOT NULL AND NOT EXISTS (
        SELECT 1 FROM dbo.ChartOfAccounts WHERE ChartOfAccountId = @ParentAccountId))
        THROW 50104, 'Parent account was not found.', 1;

    DECLARE @WalkId INT = @ParentAccountId;
    DECLARE @Guard INT = 0;

    WHILE (@WalkId IS NOT NULL AND @Guard < 50)
    BEGIN
        IF (@WalkId = @ChartOfAccountId)
            THROW 50108, 'Parent account would create a circular reference.', 1;

        SELECT @WalkId = ParentAccountId
        FROM dbo.ChartOfAccounts
        WHERE ChartOfAccountId = @WalkId;

        SET @Guard += 1;
    END

    BEGIN TRY
        UPDATE dbo.ChartOfAccounts
        SET
            AccountCode = @AccountCode,
            AccountName = @AccountName,
            AccountType = @AccountType,
            ParentAccountId = @ParentAccountId,
            Description = @Description,
            IsActive = @IsActive,
            DisplayOrder = @DisplayOrder,
            ModifiedBy = @ModifiedBy,
            ModifiedDate = SYSDATETIME()
        WHERE ChartOfAccountId = @ChartOfAccountId;

        SELECT @@ROWCOUNT AS RowsAffected;
    END TRY
    BEGIN CATCH
        IF (ERROR_NUMBER() IN (2601, 2627))
            THROW 50105, 'Account code already exists.', 1;

        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_LedgerAccounts_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        l.LedgerAccountId,
        l.ChartOfAccountId,
        c.AccountCode,
        c.AccountName,
        c.AccountType,
        l.LedgerCode,
        l.LedgerName,
        l.OpeningBalance,
        l.OpeningBalanceType,
        l.CurrentBalance,
        l.IsControlAccount,
        l.IsCashAccount,
        l.IsBankAccount,
        l.IsMemberAccount,
        l.IsActive,
        l.CreatedBy,
        l.CreatedDate,
        l.ModifiedBy,
        l.ModifiedDate
    FROM dbo.LedgerAccounts l
    INNER JOIN dbo.ChartOfAccounts c
        ON c.ChartOfAccountId = l.ChartOfAccountId
    ORDER BY l.LedgerCode;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_LedgerAccounts_GetById
    @LedgerAccountId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        l.LedgerAccountId,
        l.ChartOfAccountId,
        c.AccountCode,
        c.AccountName,
        c.AccountType,
        l.LedgerCode,
        l.LedgerName,
        l.OpeningBalance,
        l.OpeningBalanceType,
        l.CurrentBalance,
        l.IsControlAccount,
        l.IsCashAccount,
        l.IsBankAccount,
        l.IsMemberAccount,
        l.IsActive,
        l.CreatedBy,
        l.CreatedDate,
        l.ModifiedBy,
        l.ModifiedDate
    FROM dbo.LedgerAccounts l
    INNER JOIN dbo.ChartOfAccounts c
        ON c.ChartOfAccountId = l.ChartOfAccountId
    WHERE l.LedgerAccountId = @LedgerAccountId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_LedgerAccounts_Create
    @ChartOfAccountId INT,
    @LedgerCode NVARCHAR(30),
    @LedgerName NVARCHAR(150),
    @IsControlAccount BIT = 0,
    @IsCashAccount BIT = 0,
    @IsBankAccount BIT = 0,
    @IsMemberAccount BIT = 0,
    @IsActive BIT = 1,
    @CreatedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @LedgerCode = LTRIM(RTRIM(@LedgerCode));
    SET @LedgerName = LTRIM(RTRIM(@LedgerName));

    IF NOT EXISTS (SELECT 1 FROM dbo.ChartOfAccounts WHERE ChartOfAccountId = @ChartOfAccountId)
        THROW 50110, 'Chart of account was not found.', 1;

    IF (@LedgerCode IS NULL OR @LedgerCode = N'')
        THROW 50111, 'Ledger code is required.', 1;

    IF (@LedgerName IS NULL OR @LedgerName = N'')
        THROW 50112, 'Ledger name is required.', 1;

    DECLARE @AccountType NVARCHAR(30);
    SELECT @AccountType = AccountType
    FROM dbo.ChartOfAccounts
    WHERE ChartOfAccountId = @ChartOfAccountId;

    BEGIN TRY
        INSERT INTO dbo.LedgerAccounts
        (
            ChartOfAccountId, LedgerCode, LedgerName, OpeningBalanceType,
            IsControlAccount, IsCashAccount, IsBankAccount, IsMemberAccount,
            IsActive, CreatedBy
        )
        VALUES
        (
            @ChartOfAccountId, @LedgerCode, @LedgerName,
            CASE WHEN @AccountType IN (N'Asset', N'Expense') THEN N'Debit' ELSE N'Credit' END,
            @IsControlAccount, @IsCashAccount, @IsBankAccount, @IsMemberAccount,
            @IsActive, @CreatedBy
        );

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS LedgerAccountId;
    END TRY
    BEGIN CATCH
        IF (ERROR_NUMBER() IN (2601, 2627))
            THROW 50113, 'Ledger code already exists.', 1;

        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_LedgerAccounts_Update
    @LedgerAccountId INT,
    @ChartOfAccountId INT,
    @LedgerCode NVARCHAR(30),
    @LedgerName NVARCHAR(150),
    @IsControlAccount BIT,
    @IsCashAccount BIT,
    @IsBankAccount BIT,
    @IsMemberAccount BIT,
    @IsActive BIT,
    @ModifiedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @LedgerCode = LTRIM(RTRIM(@LedgerCode));
    SET @LedgerName = LTRIM(RTRIM(@LedgerName));

    IF NOT EXISTS (SELECT 1 FROM dbo.LedgerAccounts WHERE LedgerAccountId = @LedgerAccountId)
        THROW 50114, 'Ledger account was not found.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.ChartOfAccounts WHERE ChartOfAccountId = @ChartOfAccountId)
        THROW 50110, 'Chart of account was not found.', 1;

    IF (@LedgerCode IS NULL OR @LedgerCode = N'')
        THROW 50111, 'Ledger code is required.', 1;

    IF (@LedgerName IS NULL OR @LedgerName = N'')
        THROW 50112, 'Ledger name is required.', 1;

    BEGIN TRY
        UPDATE dbo.LedgerAccounts
        SET
            ChartOfAccountId = @ChartOfAccountId,
            LedgerCode = @LedgerCode,
            LedgerName = @LedgerName,
            IsControlAccount = @IsControlAccount,
            IsCashAccount = @IsCashAccount,
            IsBankAccount = @IsBankAccount,
            IsMemberAccount = @IsMemberAccount,
            IsActive = @IsActive,
            ModifiedBy = @ModifiedBy,
            ModifiedDate = SYSDATETIME()
        WHERE LedgerAccountId = @LedgerAccountId;

        SELECT @@ROWCOUNT AS RowsAffected;
    END TRY
    BEGIN CATCH
        IF (ERROR_NUMBER() IN (2601, 2627))
            THROW 50113, 'Ledger code already exists.', 1;

        THROW;
    END CATCH
END
GO


/* --- from 036_usp_Journal.sql --- */
/* ============================================================
   Phase 4.1 - Journal and opening-balance stored procedures
   Database: PodupuSangam_New
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.usp_Journal_GetList
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        JournalEntryId,
        JournalNumber,
        JournalDate,
        ReferenceNumber,
        ReferenceType,
        Description,
        TotalDebit,
        TotalCredit,
        Status,
        CreatedBy,
        CreatedDate,
        ModifiedBy,
        ModifiedDate
    FROM dbo.JournalEntries
    ORDER BY JournalDate DESC, JournalEntryId DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Journal_GetById
    @JournalEntryId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        JournalEntryId,
        JournalNumber,
        JournalDate,
        ReferenceNumber,
        ReferenceType,
        Description,
        TotalDebit,
        TotalCredit,
        Status,
        CreatedBy,
        CreatedDate,
        ModifiedBy,
        ModifiedDate
    FROM dbo.JournalEntries
    WHERE JournalEntryId = @JournalEntryId;

    SELECT
        jl.JournalEntryLineId,
        jl.JournalEntryId,
        jl.LedgerAccountId,
        la.LedgerCode,
        la.LedgerName,
        jl.LineDescription,
        jl.DebitAmount,
        jl.CreditAmount,
        jl.ReferenceMemberId,
        jl.CreatedDate
    FROM dbo.JournalEntryLines jl
    INNER JOIN dbo.LedgerAccounts la
        ON la.LedgerAccountId = jl.LedgerAccountId
    WHERE jl.JournalEntryId = @JournalEntryId
    ORDER BY jl.JournalEntryLineId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Journal_Create
    @JournalDate DATE,
    @ReferenceNumber NVARCHAR(50) = NULL,
    @ReferenceType NVARCHAR(50) = NULL,
    @Description NVARCHAR(500) = NULL,
    @LinesJson NVARCHAR(MAX),
    @CreatedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF (@JournalDate IS NULL)
        THROW 50120, 'Journal date is required.', 1;

    IF (@LinesJson IS NULL OR LTRIM(RTRIM(@LinesJson)) = N'')
        THROW 50121, 'At least two journal lines are required.', 1;

    DECLARE @LineCount INT =
    (
        SELECT COUNT(*)
        FROM OPENJSON(@LinesJson)
        WITH
        (
            LedgerAccountId INT,
            LineDescription NVARCHAR(500),
            DebitAmount DECIMAL(18,2),
            CreditAmount DECIMAL(18,2),
            ReferenceMemberId INT
        )
    );

    IF (@LineCount < 2)
        THROW 50121, 'At least two journal lines are required.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM OPENJSON(@LinesJson)
        WITH
        (
            LedgerAccountId INT,
            DebitAmount DECIMAL(18,2),
            CreditAmount DECIMAL(18,2)
        ) l
        WHERE l.LedgerAccountId IS NULL
           OR l.DebitAmount < 0
           OR l.CreditAmount < 0
           OR (l.DebitAmount > 0 AND l.CreditAmount > 0)
           OR (ISNULL(l.DebitAmount, 0) = 0 AND ISNULL(l.CreditAmount, 0) = 0)
    )
        THROW 50122, 'Each journal line must have a ledger account and either a debit or a credit, not both.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM OPENJSON(@LinesJson)
        WITH (LedgerAccountId INT) l
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM dbo.LedgerAccounts a
            WHERE a.LedgerAccountId = l.LedgerAccountId
              AND a.IsActive = 1
        )
    )
        THROW 50123, 'One or more ledger accounts are missing or inactive.', 1;

    DECLARE @TotalDebit DECIMAL(18,2) =
    (
        SELECT ISNULL(SUM(DebitAmount), 0)
        FROM OPENJSON(@LinesJson)
        WITH (DebitAmount DECIMAL(18,2))
    );
    DECLARE @TotalCredit DECIMAL(18,2) =
    (
        SELECT ISNULL(SUM(CreditAmount), 0)
        FROM OPENJSON(@LinesJson)
        WITH (CreditAmount DECIMAL(18,2))
    );

    DECLARE @Seq INT;
    DECLARE @JournalNumber NVARCHAR(30);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @Seq = ISNULL(MAX(
            CASE
                WHEN JournalNumber LIKE N'JE-' + CONVERT(NVARCHAR(4), YEAR(@JournalDate)) + N'-%'
                THEN TRY_CONVERT(INT, RIGHT(JournalNumber, 4))
                ELSE 0
            END), 0) + 1
        FROM dbo.JournalEntries
        WHERE JournalNumber LIKE N'JE-' + CONVERT(NVARCHAR(4), YEAR(@JournalDate)) + N'-%';

        SET @JournalNumber = N'JE-' + CONVERT(NVARCHAR(4), YEAR(@JournalDate)) + N'-' + RIGHT(N'0000' + CONVERT(NVARCHAR(4), @Seq), 4);

        INSERT INTO dbo.JournalEntries
        (
            JournalNumber, JournalDate, ReferenceNumber, ReferenceType,
            Description, TotalDebit, TotalCredit, Status, CreatedBy
        )
        VALUES
        (
            @JournalNumber, @JournalDate, @ReferenceNumber, @ReferenceType,
            @Description, @TotalDebit, @TotalCredit, N'Draft', @CreatedBy
        );

        DECLARE @JournalEntryId BIGINT = SCOPE_IDENTITY();

        INSERT INTO dbo.JournalEntryLines
        (
            JournalEntryId, LedgerAccountId, LineDescription,
            DebitAmount, CreditAmount, ReferenceMemberId
        )
        SELECT
            @JournalEntryId,
            l.LedgerAccountId,
            l.LineDescription,
            ISNULL(l.DebitAmount, 0),
            ISNULL(l.CreditAmount, 0),
            l.ReferenceMemberId
        FROM OPENJSON(@LinesJson)
        WITH
        (
            LedgerAccountId INT,
            LineDescription NVARCHAR(500),
            DebitAmount DECIMAL(18,2),
            CreditAmount DECIMAL(18,2),
            ReferenceMemberId INT
        ) l;

        COMMIT TRANSACTION;

        SELECT @JournalEntryId AS JournalEntryId, @JournalNumber AS JournalNumber;
    END TRY
    BEGIN CATCH
        IF (@@TRANCOUNT > 0)
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Journal_Post
    @JournalEntryId BIGINT,
    @ModifiedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @OwnsTransaction BIT = 0;

    BEGIN TRY
        IF (@@TRANCOUNT = 0)
        BEGIN
            BEGIN TRANSACTION;
            SET @OwnsTransaction = 1;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.JournalEntries WHERE JournalEntryId = @JournalEntryId)
            THROW 50130, 'Journal entry was not found.', 1;

        DECLARE @Status NVARCHAR(20);
        SELECT @Status = Status
        FROM dbo.JournalEntries
        WHERE JournalEntryId = @JournalEntryId;

        IF (@Status = N'Posted')
            THROW 50131, 'Journal entry is already posted.', 1;

        IF (@Status = N'Cancelled')
            THROW 50132, 'Cancelled journal entries cannot be posted.', 1;

        DECLARE @TotalDebit DECIMAL(18,2);
        DECLARE @TotalCredit DECIMAL(18,2);

        SELECT
            @TotalDebit = ISNULL(SUM(DebitAmount), 0),
            @TotalCredit = ISNULL(SUM(CreditAmount), 0)
        FROM dbo.JournalEntryLines
        WHERE JournalEntryId = @JournalEntryId;

        IF (@TotalDebit = 0 AND @TotalCredit = 0)
            THROW 50133, 'Journal entry has no lines.', 1;

        IF (@TotalDebit <> @TotalCredit)
            THROW 50134, 'Journal entry is not balanced. Total debit must equal total credit.', 1;

        DECLARE @LineId BIGINT;
        DECLARE @LedgerAccountId INT;
        DECLARE @Debit DECIMAL(18,2);
        DECLARE @Credit DECIMAL(18,2);
        DECLARE @AccountType NVARCHAR(30);
        DECLARE @CurrentBalance DECIMAL(18,2);
        DECLARE @Delta DECIMAL(18,2);
        DECLARE @NewBalance DECIMAL(18,2);

        DECLARE line_cursor CURSOR LOCAL FAST_FORWARD FOR
            SELECT JournalEntryLineId, LedgerAccountId, DebitAmount, CreditAmount
            FROM dbo.JournalEntryLines
            WHERE JournalEntryId = @JournalEntryId;

        OPEN line_cursor;
        FETCH NEXT FROM line_cursor INTO @LineId, @LedgerAccountId, @Debit, @Credit;

        WHILE (@@FETCH_STATUS = 0)
        BEGIN
            SELECT
                @AccountType = c.AccountType,
                @CurrentBalance = l.CurrentBalance
            FROM dbo.LedgerAccounts l
            INNER JOIN dbo.ChartOfAccounts c
                ON c.ChartOfAccountId = l.ChartOfAccountId
            WHERE l.LedgerAccountId = @LedgerAccountId;

            IF (@AccountType IS NULL)
                THROW 50135, 'Ledger account was not found for a journal line.', 1;

            IF (@AccountType IN (N'Asset', N'Expense'))
                SET @Delta = @Debit - @Credit;
            ELSE
                SET @Delta = @Credit - @Debit;

            SET @NewBalance = @CurrentBalance + @Delta;

            IF (@NewBalance < 0)
                THROW 50136, 'Posting would make a ledger balance negative.', 1;

            UPDATE dbo.LedgerAccounts
            SET
                CurrentBalance = @NewBalance,
                ModifiedBy = @ModifiedBy,
                ModifiedDate = SYSDATETIME()
            WHERE LedgerAccountId = @LedgerAccountId;

            FETCH NEXT FROM line_cursor INTO @LineId, @LedgerAccountId, @Debit, @Credit;
        END

        CLOSE line_cursor;
        DEALLOCATE line_cursor;

        UPDATE dbo.JournalEntries
        SET
            TotalDebit = @TotalDebit,
            TotalCredit = @TotalCredit,
            Status = N'Posted',
            ModifiedBy = @ModifiedBy,
            ModifiedDate = SYSDATETIME()
        WHERE JournalEntryId = @JournalEntryId;

        IF (@OwnsTransaction = 1)
            COMMIT TRANSACTION;

        SELECT @JournalEntryId AS JournalEntryId, @TotalDebit AS TotalDebit, @TotalCredit AS TotalCredit;
    END TRY
    BEGIN CATCH
        IF (CURSOR_STATUS('local', 'line_cursor') >= 0)
        BEGIN
            CLOSE line_cursor;
            DEALLOCATE line_cursor;
        END

        IF (@OwnsTransaction = 1 AND @@TRANCOUNT > 0)
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_LedgerAccounts_SetOpeningBalance
    @LedgerAccountId INT,
    @OpeningBalance DECIMAL(18,2),
    @OpeningBalanceType NVARCHAR(10),
    @OpeningDate DATE,
    @Description NVARCHAR(500) = NULL,
    @CreatedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF (@OpeningBalance < 0)
        THROW 50140, 'Opening balance cannot be negative.', 1;

    IF (@OpeningBalanceType NOT IN (N'Debit', N'Credit'))
        THROW 50141, 'Opening balance type must be Debit or Credit.', 1;

    IF (@OpeningDate IS NULL)
        THROW 50142, 'Opening date is required.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.LedgerAccounts WHERE LedgerAccountId = @LedgerAccountId AND IsActive = 1)
        THROW 50114, 'Ledger account was not found.', 1;

    DECLARE @CurrentBalance DECIMAL(18,2);
    DECLARE @ExistingOpening DECIMAL(18,2);

    SELECT
        @CurrentBalance = CurrentBalance,
        @ExistingOpening = OpeningBalance
    FROM dbo.LedgerAccounts
    WHERE LedgerAccountId = @LedgerAccountId;

    IF (@ExistingOpening <> 0 OR @CurrentBalance <> 0)
        THROW 50143, 'Opening balance can only be set when the ledger has no existing balance.', 1;

    IF (@OpeningBalance = 0)
    BEGIN
        UPDATE dbo.LedgerAccounts
        SET
            OpeningBalance = 0,
            OpeningBalanceType = @OpeningBalanceType,
            ModifiedBy = @CreatedBy,
            ModifiedDate = SYSDATETIME()
        WHERE LedgerAccountId = @LedgerAccountId;

        SELECT CAST(0 AS BIGINT) AS JournalEntryId, N'' AS JournalNumber;
        RETURN;
    END

    DECLARE @EquityId INT;
    SELECT @EquityId = LedgerAccountId
    FROM dbo.LedgerAccounts
    WHERE LedgerCode = N'3100'
      AND IsActive = 1;

    IF (@EquityId IS NULL)
        THROW 50144, 'Opening Balance Equity ledger (3100) was not found.', 1;

    IF (@EquityId = @LedgerAccountId)
        THROW 50145, 'Set opening balance on the target ledger, not on Opening Balance Equity.', 1;

    DECLARE @DebitLedger INT;
    DECLARE @CreditLedger INT;

    IF (@OpeningBalanceType = N'Debit')
    BEGIN
        SET @DebitLedger = @LedgerAccountId;
        SET @CreditLedger = @EquityId;
    END
    ELSE
    BEGIN
        SET @DebitLedger = @EquityId;
        SET @CreditLedger = @LedgerAccountId;
    END

    DECLARE @Seq INT;
    DECLARE @JournalNumber NVARCHAR(30);
    DECLARE @JournalEntryId BIGINT;
    DECLARE @Note NVARCHAR(500) = ISNULL(@Description, N'Opening balance');

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @Seq = ISNULL(MAX(
            CASE
                WHEN JournalNumber LIKE N'JE-' + CONVERT(NVARCHAR(4), YEAR(@OpeningDate)) + N'-%'
                THEN TRY_CONVERT(INT, RIGHT(JournalNumber, 4))
                ELSE 0
            END), 0) + 1
        FROM dbo.JournalEntries
        WHERE JournalNumber LIKE N'JE-' + CONVERT(NVARCHAR(4), YEAR(@OpeningDate)) + N'-%';

        SET @JournalNumber = N'JE-' + CONVERT(NVARCHAR(4), YEAR(@OpeningDate)) + N'-' + RIGHT(N'0000' + CONVERT(NVARCHAR(4), @Seq), 4);

        INSERT INTO dbo.JournalEntries
        (
            JournalNumber, JournalDate, ReferenceNumber, ReferenceType,
            Description, TotalDebit, TotalCredit, Status, CreatedBy
        )
        VALUES
        (
            @JournalNumber, @OpeningDate, CONVERT(NVARCHAR(50), @LedgerAccountId), N'OpeningBalance',
            @Note, @OpeningBalance, @OpeningBalance, N'Draft', @CreatedBy
        );

        SET @JournalEntryId = SCOPE_IDENTITY();

        INSERT INTO dbo.JournalEntryLines
        (JournalEntryId, LedgerAccountId, LineDescription, DebitAmount, CreditAmount)
        VALUES
        (@JournalEntryId, @DebitLedger, N'Opening balance', @OpeningBalance, 0),
        (@JournalEntryId, @CreditLedger, N'Opening balance', 0, @OpeningBalance);

        EXEC dbo.usp_Journal_Post
            @JournalEntryId = @JournalEntryId,
            @ModifiedBy = @CreatedBy;

        UPDATE dbo.LedgerAccounts
        SET
            OpeningBalance = @OpeningBalance,
            OpeningBalanceType = @OpeningBalanceType,
            ModifiedBy = @CreatedBy,
            ModifiedDate = SYSDATETIME()
        WHERE LedgerAccountId = @LedgerAccountId;

        COMMIT TRANSACTION;

        SELECT @JournalEntryId AS JournalEntryId, @JournalNumber AS JournalNumber;
    END TRY
    BEGIN CATCH
        IF (@@TRANCOUNT > 0)
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO


/* --- from 037_Phase4_CashBank.sql --- */
/* ============================================================
   Phase 4.2 - Cash book and bank management
   Database: PodupuSangam_New
   ============================================================ */

IF OBJECT_ID(N'dbo.BankAccounts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BankAccounts
    (
        BankAccountId       INT IDENTITY(1,1) NOT NULL,
        LedgerAccountId     INT NOT NULL,
        BankName            NVARCHAR(150) NOT NULL,
        BranchName          NVARCHAR(150) NULL,
        AccountNumber       NVARCHAR(50) NOT NULL,
        IFSCCode            NVARCHAR(20) NULL,
        AccountType         NVARCHAR(20) NOT NULL,
        OpeningBalance      DECIMAL(18,2) NOT NULL CONSTRAINT DF_BankAccounts_OpeningBalance DEFAULT (0),
        CurrentBalance      DECIMAL(18,2) NOT NULL CONSTRAINT DF_BankAccounts_CurrentBalance DEFAULT (0),
        OpeningDate         DATE NOT NULL,
        ClosingDate         DATE NULL,
        Status              NVARCHAR(20) NOT NULL CONSTRAINT DF_BankAccounts_Status DEFAULT (N'Active'),
        CreatedBy           INT NULL,
        CreatedDate         DATETIME2(0) NOT NULL CONSTRAINT DF_BankAccounts_CreatedDate DEFAULT (SYSDATETIME()),
        ModifiedBy          INT NULL,
        ModifiedDate        DATETIME2(0) NULL,

        CONSTRAINT PK_BankAccounts PRIMARY KEY (BankAccountId),
        CONSTRAINT CK_BankAccounts_AccountType
            CHECK (AccountType IN (N'Current', N'Savings', N'Other')),
        CONSTRAINT CK_BankAccounts_Status
            CHECK (Status IN (N'Active', N'Closed')),
        CONSTRAINT CK_BankAccounts_OpeningBalance CHECK (OpeningBalance >= 0),
        CONSTRAINT CK_BankAccounts_CurrentBalance CHECK (CurrentBalance >= 0),
        CONSTRAINT CK_BankAccounts_Closing
            CHECK (ClosingDate IS NULL OR ClosingDate >= OpeningDate),
        CONSTRAINT FK_BankAccounts_LedgerAccount
            FOREIGN KEY (LedgerAccountId) REFERENCES dbo.LedgerAccounts (LedgerAccountId)
    );

    CREATE UNIQUE INDEX UX_BankAccounts_AccountNumber
        ON dbo.BankAccounts (AccountNumber);

    CREATE UNIQUE INDEX UX_BankAccounts_LedgerAccountId
        ON dbo.BankAccounts (LedgerAccountId);

    CREATE INDEX IX_BankAccounts_Status
        ON dbo.BankAccounts (Status);
END
GO

IF OBJECT_ID(N'dbo.CashBankTransactions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CashBankTransactions
    (
        CashBankTransactionId       BIGINT IDENTITY(1,1) NOT NULL,
        TransactionDate             DATE NOT NULL,
        TransactionType             NVARCHAR(20) NOT NULL,
        Instrument                  NVARCHAR(10) NOT NULL,
        SourceType                  NVARCHAR(30) NOT NULL,
        ReferenceNumber             NVARCHAR(30) NOT NULL,
        CashLedgerAccountId         INT NULL,
        BankAccountId               INT NULL,
        ContraLedgerAccountId       INT NOT NULL,
        Amount                      DECIMAL(18,2) NOT NULL,
        PaymentMode                 NVARCHAR(30) NULL,
        ChequeOrInstrumentNo        NVARCHAR(50) NULL,
        Description                 NVARCHAR(500) NULL,
        JournalEntryId              BIGINT NOT NULL,
        Status                      NVARCHAR(20) NOT NULL CONSTRAINT DF_CashBankTransactions_Status DEFAULT (N'Posted'),
        ReversedByTransactionId     BIGINT NULL,
        CreatedBy                   INT NULL,
        CreatedDate                 DATETIME2(0) NOT NULL CONSTRAINT DF_CashBankTransactions_CreatedDate DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_CashBankTransactions PRIMARY KEY (CashBankTransactionId),
        CONSTRAINT CK_CashBankTransactions_Type
            CHECK (TransactionType IN (N'Receipt', N'Payment', N'Transfer', N'Opening', N'Adjustment')),
        CONSTRAINT CK_CashBankTransactions_Instrument
            CHECK (Instrument IN (N'Cash', N'Bank')),
        CONSTRAINT CK_CashBankTransactions_SourceType
            CHECK (SourceType IN (N'Savings', N'Loan', N'Expense', N'Income', N'Manual', N'Transfer', N'Opening', N'Other')),
        CONSTRAINT CK_CashBankTransactions_PaymentMode
            CHECK (PaymentMode IS NULL OR PaymentMode IN (N'Cash', N'UPI', N'Bank', N'Cheque', N'Other')),
        CONSTRAINT CK_CashBankTransactions_Amount CHECK (Amount > 0),
        CONSTRAINT CK_CashBankTransactions_Status
            CHECK (Status IN (N'Posted', N'Reversed')),
        CONSTRAINT CK_CashBankTransactions_Accounts
            CHECK (
                (TransactionType = N'Transfer'
                    AND CashLedgerAccountId IS NOT NULL
                    AND BankAccountId IS NOT NULL)
                OR (TransactionType <> N'Transfer' AND Instrument = N'Cash'
                    AND CashLedgerAccountId IS NOT NULL)
                OR (TransactionType <> N'Transfer' AND Instrument = N'Bank'
                    AND BankAccountId IS NOT NULL)
            ),
        CONSTRAINT FK_CashBankTransactions_CashLedger
            FOREIGN KEY (CashLedgerAccountId) REFERENCES dbo.LedgerAccounts (LedgerAccountId),
        CONSTRAINT FK_CashBankTransactions_BankAccount
            FOREIGN KEY (BankAccountId) REFERENCES dbo.BankAccounts (BankAccountId),
        CONSTRAINT FK_CashBankTransactions_ContraLedger
            FOREIGN KEY (ContraLedgerAccountId) REFERENCES dbo.LedgerAccounts (LedgerAccountId),
        CONSTRAINT FK_CashBankTransactions_Journal
            FOREIGN KEY (JournalEntryId) REFERENCES dbo.JournalEntries (JournalEntryId),
        CONSTRAINT FK_CashBankTransactions_ReversedBy
            FOREIGN KEY (ReversedByTransactionId) REFERENCES dbo.CashBankTransactions (CashBankTransactionId)
    );

    CREATE UNIQUE INDEX UX_CashBankTransactions_ReferenceNumber
        ON dbo.CashBankTransactions (ReferenceNumber);

    CREATE INDEX IX_CashBankTransactions_TransactionDate
        ON dbo.CashBankTransactions (TransactionDate);

    CREATE INDEX IX_CashBankTransactions_BankAccountId
        ON dbo.CashBankTransactions (BankAccountId);

    CREATE INDEX IX_CashBankTransactions_CashLedgerAccountId
        ON dbo.CashBankTransactions (CashLedgerAccountId);

    CREATE INDEX IX_CashBankTransactions_JournalEntryId
        ON dbo.CashBankTransactions (JournalEntryId);
END
GO

IF OBJECT_ID(N'dbo.CashBankDailyClosings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CashBankDailyClosings
    (
        CashBankDailyClosingId      INT IDENTITY(1,1) NOT NULL,
        ClosingDate                 DATE NOT NULL,
        Instrument                  NVARCHAR(10) NOT NULL,
        BankAccountId               INT NULL,
        OpeningBalance              DECIMAL(18,2) NOT NULL,
        TotalReceipts               DECIMAL(18,2) NOT NULL,
        TotalPayments               DECIMAL(18,2) NOT NULL,
        SystemClosingBalance        DECIMAL(18,2) NOT NULL,
        DeclaredClosingBalance      DECIMAL(18,2) NOT NULL,
        Status                      NVARCHAR(20) NOT NULL,
        PreparedBy                  INT NULL,
        PreparedDate                DATETIME2(0) NULL,
        FinalizedBy                 INT NULL,
        FinalizedDate               DATETIME2(0) NULL,

        CONSTRAINT PK_CashBankDailyClosings PRIMARY KEY (CashBankDailyClosingId),
        CONSTRAINT CK_CashBankDailyClosings_Instrument
            CHECK (Instrument IN (N'Cash', N'Bank')),
        CONSTRAINT CK_CashBankDailyClosings_Status
            CHECK (Status IN (N'Prepared', N'Finalized')),
        CONSTRAINT CK_CashBankDailyClosings_Money
            CHECK (
                OpeningBalance >= 0
                AND TotalReceipts >= 0
                AND TotalPayments >= 0
                AND SystemClosingBalance >= 0
                AND DeclaredClosingBalance >= 0
            ),
        CONSTRAINT CK_CashBankDailyClosings_Bank
            CHECK (
                (Instrument = N'Cash' AND BankAccountId IS NULL)
                OR (Instrument = N'Bank' AND BankAccountId IS NOT NULL)
            ),
        CONSTRAINT FK_CashBankDailyClosings_BankAccount
            FOREIGN KEY (BankAccountId) REFERENCES dbo.BankAccounts (BankAccountId)
    );

    CREATE UNIQUE INDEX UX_CashBankDailyClosings_Cash
        ON dbo.CashBankDailyClosings (ClosingDate, Instrument)
        WHERE BankAccountId IS NULL;

    CREATE UNIQUE INDEX UX_CashBankDailyClosings_Bank
        ON dbo.CashBankDailyClosings (ClosingDate, Instrument, BankAccountId)
        WHERE BankAccountId IS NOT NULL;
END
GO

IF OBJECT_ID(N'dbo.BankReconciliations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BankReconciliations
    (
        BankReconciliationId    INT IDENTITY(1,1) NOT NULL,
        BankAccountId           INT NOT NULL,
        StatementDate           DATE NOT NULL,
        StatementReference      NVARCHAR(50) NULL,
        StatementAmount         DECIMAL(18,2) NOT NULL,
        BookAmount              DECIMAL(18,2) NOT NULL,
        Difference              DECIMAL(18,2) NOT NULL,
        IsReconciled            BIT NOT NULL CONSTRAINT DF_BankReconciliations_IsReconciled DEFAULT (0),
        ReconciledDate          DATE NULL,
        ReconciledBy            INT NULL,
        Notes                   NVARCHAR(500) NULL,
        CreatedDate             DATETIME2(0) NOT NULL CONSTRAINT DF_BankReconciliations_CreatedDate DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_BankReconciliations PRIMARY KEY (BankReconciliationId),
        CONSTRAINT FK_BankReconciliations_BankAccount
            FOREIGN KEY (BankAccountId) REFERENCES dbo.BankAccounts (BankAccountId)
    );

    CREATE INDEX IX_BankReconciliations_BankAccountId
        ON dbo.BankReconciliations (BankAccountId);

    CREATE INDEX IX_BankReconciliations_StatementDate
        ON dbo.BankReconciliations (StatementDate);
END
GO




/* --- from 038_usp_CashBank.sql --- */
/* ============================================================
   Phase 4.2 - Cash/bank stored procedures
   Database: PodupuSangam_New
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.usp_BankAccounts_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        b.BankAccountId,
        b.LedgerAccountId,
        l.LedgerCode,
        l.LedgerName,
        l.CurrentBalance AS LedgerCurrentBalance,
        b.BankName,
        b.BranchName,
        b.AccountNumber,
        b.IFSCCode,
        b.AccountType,
        b.OpeningBalance,
        b.CurrentBalance,
        b.OpeningDate,
        b.ClosingDate,
        b.Status,
        b.CreatedBy,
        b.CreatedDate,
        b.ModifiedBy,
        b.ModifiedDate
    FROM dbo.BankAccounts b
    INNER JOIN dbo.LedgerAccounts l
        ON l.LedgerAccountId = b.LedgerAccountId
    ORDER BY b.BankName, b.AccountNumber;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BankAccounts_GetById
    @BankAccountId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        b.BankAccountId,
        b.LedgerAccountId,
        l.LedgerCode,
        l.LedgerName,
        l.CurrentBalance AS LedgerCurrentBalance,
        b.BankName,
        b.BranchName,
        b.AccountNumber,
        b.IFSCCode,
        b.AccountType,
        b.OpeningBalance,
        b.CurrentBalance,
        b.OpeningDate,
        b.ClosingDate,
        b.Status,
        b.CreatedBy,
        b.CreatedDate,
        b.ModifiedBy,
        b.ModifiedDate
    FROM dbo.BankAccounts b
    INNER JOIN dbo.LedgerAccounts l
        ON l.LedgerAccountId = b.LedgerAccountId
    WHERE b.BankAccountId = @BankAccountId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BankAccounts_Create
    @BankName NVARCHAR(150),
    @BranchName NVARCHAR(150) = NULL,
    @AccountNumber NVARCHAR(50),
    @IFSCCode NVARCHAR(20) = NULL,
    @AccountType NVARCHAR(20),
    @OpeningDate DATE,
    @CreatedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @BankName = LTRIM(RTRIM(@BankName));
    SET @AccountNumber = LTRIM(RTRIM(@AccountNumber));

    IF (@BankName IS NULL OR @BankName = N'')
        THROW 50201, 'Bank name is required.', 1;

    IF (@AccountNumber IS NULL OR @AccountNumber = N'')
        THROW 50202, 'Account number is required.', 1;

    IF (@AccountType NOT IN (N'Current', N'Savings', N'Other'))
        THROW 50203, 'Account type must be Current, Savings, or Other.', 1;

    IF (@OpeningDate IS NULL)
        THROW 50204, 'Opening date is required.', 1;

    DECLARE @ChartId INT;
    SELECT @ChartId = ChartOfAccountId
    FROM dbo.ChartOfAccounts
    WHERE AccountCode = N'1200';

    IF (@ChartId IS NULL)
        THROW 50205, 'Bank chart account 1200 was not found.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Seq INT;
        SELECT @Seq = ISNULL(MAX(TRY_CONVERT(INT, REPLACE(LedgerCode, N'1200-', N''))), 0) + 1
        FROM dbo.LedgerAccounts WITH (UPDLOCK, HOLDLOCK)
        WHERE LedgerCode LIKE N'1200-%';

        DECLARE @LedgerCode NVARCHAR(30) = N'1200-' + RIGHT(N'0000' + CONVERT(NVARCHAR(4), @Seq), 4);
        DECLARE @LedgerName NVARCHAR(150) = LEFT(@BankName + N' - ' + @AccountNumber, 150);

        INSERT INTO dbo.LedgerAccounts
        (
            ChartOfAccountId, LedgerCode, LedgerName, OpeningBalanceType,
            IsControlAccount, IsCashAccount, IsBankAccount, IsMemberAccount,
            IsActive, CreatedBy
        )
        VALUES
        (
            @ChartId, @LedgerCode, @LedgerName, N'Debit',
            0, 0, 1, 0,
            1, @CreatedBy
        );

        DECLARE @LedgerAccountId INT = SCOPE_IDENTITY();

        INSERT INTO dbo.BankAccounts
        (
            LedgerAccountId, BankName, BranchName, AccountNumber, IFSCCode,
            AccountType, OpeningDate, Status, CreatedBy
        )
        VALUES
        (
            @LedgerAccountId, @BankName, @BranchName, @AccountNumber, @IFSCCode,
            @AccountType, @OpeningDate, N'Active', @CreatedBy
        );

        DECLARE @BankAccountId INT = SCOPE_IDENTITY();

        COMMIT TRANSACTION;

        SELECT @BankAccountId AS BankAccountId, @LedgerAccountId AS LedgerAccountId, @LedgerCode AS LedgerCode;
    END TRY
    BEGIN CATCH
        IF (@@TRANCOUNT > 0)
            ROLLBACK TRANSACTION;

        IF (ERROR_NUMBER() IN (2601, 2627))
            THROW 50206, 'Bank account number already exists.', 1;

        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BankAccounts_Update
    @BankAccountId INT,
    @BankName NVARCHAR(150),
    @BranchName NVARCHAR(150) = NULL,
    @AccountNumber NVARCHAR(50),
    @IFSCCode NVARCHAR(20) = NULL,
    @AccountType NVARCHAR(20),
    @Status NVARCHAR(20),
    @ClosingDate DATE = NULL,
    @ModifiedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.BankAccounts WHERE BankAccountId = @BankAccountId)
        THROW 50207, 'Bank account was not found.', 1;

    SET @BankName = LTRIM(RTRIM(@BankName));
    SET @AccountNumber = LTRIM(RTRIM(@AccountNumber));

    IF (@BankName IS NULL OR @BankName = N'')
        THROW 50201, 'Bank name is required.', 1;

    IF (@AccountNumber IS NULL OR @AccountNumber = N'')
        THROW 50202, 'Account number is required.', 1;

    IF (@AccountType NOT IN (N'Current', N'Savings', N'Other'))
        THROW 50203, 'Account type must be Current, Savings, or Other.', 1;

    IF (@Status NOT IN (N'Active', N'Closed'))
        THROW 50208, 'Status must be Active or Closed.', 1;

    IF (@Status = N'Closed' AND @ClosingDate IS NULL)
        SET @ClosingDate = CONVERT(DATE, SYSDATETIME());

    BEGIN TRY
        UPDATE dbo.BankAccounts
        SET
            BankName = @BankName,
            BranchName = @BranchName,
            AccountNumber = @AccountNumber,
            IFSCCode = @IFSCCode,
            AccountType = @AccountType,
            Status = @Status,
            ClosingDate = CASE WHEN @Status = N'Closed' THEN @ClosingDate ELSE NULL END,
            ModifiedBy = @ModifiedBy,
            ModifiedDate = SYSDATETIME()
        WHERE BankAccountId = @BankAccountId;

        SELECT @@ROWCOUNT AS RowsAffected;
    END TRY
    BEGIN CATCH
        IF (ERROR_NUMBER() IN (2601, 2627))
            THROW 50206, 'Bank account number already exists.', 1;

        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BankAccounts_SetOpeningBalance
    @BankAccountId INT,
    @OpeningBalance DECIMAL(18,2),
    @OpeningDate DATE,
    @Description NVARCHAR(500) = NULL,
    @CreatedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @LedgerAccountId INT;
    DECLARE @Status NVARCHAR(20);
    DECLARE @ExistingOpening DECIMAL(18,2);
    DECLARE @ExistingCurrent DECIMAL(18,2);

    SELECT
        @LedgerAccountId = LedgerAccountId,
        @Status = Status,
        @ExistingOpening = OpeningBalance,
        @ExistingCurrent = CurrentBalance
    FROM dbo.BankAccounts
    WHERE BankAccountId = @BankAccountId;

    IF (@LedgerAccountId IS NULL)
        THROW 50207, 'Bank account was not found.', 1;

    IF (@Status <> N'Active')
        THROW 50209, 'Bank account is not active.', 1;

    IF (@ExistingOpening <> 0 OR @ExistingCurrent <> 0)
        THROW 50210, 'Opening balance can only be set when the bank account has no existing balance.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        EXEC dbo.usp_LedgerAccounts_SetOpeningBalance
            @LedgerAccountId = @LedgerAccountId,
            @OpeningBalance = @OpeningBalance,
            @OpeningBalanceType = N'Debit',
            @OpeningDate = @OpeningDate,
            @Description = @Description,
            @CreatedBy = @CreatedBy;

        DECLARE @JournalEntryId BIGINT = 0;
        DECLARE @JournalNumber NVARCHAR(30) = N'';

        IF (@OpeningBalance > 0)
        BEGIN
            SELECT TOP (1)
                @JournalEntryId = je.JournalEntryId,
                @JournalNumber = je.JournalNumber
            FROM dbo.JournalEntries je
            INNER JOIN dbo.JournalEntryLines jl
                ON jl.JournalEntryId = je.JournalEntryId
            WHERE je.ReferenceType = N'OpeningBalance'
              AND je.Status = N'Posted'
              AND je.JournalDate = @OpeningDate
              AND jl.LedgerAccountId = @LedgerAccountId
            ORDER BY je.JournalEntryId DESC;
        END

        UPDATE b
        SET
            OpeningBalance = l.OpeningBalance,
            CurrentBalance = l.CurrentBalance,
            ModifiedBy = @CreatedBy,
            ModifiedDate = SYSDATETIME()
        FROM dbo.BankAccounts b
        INNER JOIN dbo.LedgerAccounts l
            ON l.LedgerAccountId = b.LedgerAccountId
        WHERE b.BankAccountId = @BankAccountId;

        IF (@OpeningBalance > 0 AND @JournalEntryId IS NOT NULL AND @JournalEntryId <> 0)
        BEGIN
            DECLARE @ContraId INT;
            SELECT @ContraId = LedgerAccountId
            FROM dbo.LedgerAccounts
            WHERE LedgerCode = N'3100' AND IsActive = 1;

            DECLARE @Prefix NVARCHAR(20) = N'BR-' + CONVERT(NVARCHAR(4), YEAR(@OpeningDate)) + N'-';
            DECLARE @Seq INT;

            SELECT @Seq = ISNULL(MAX(TRY_CONVERT(INT, RIGHT(ReferenceNumber, 6))), 0) + 1
            FROM dbo.CashBankTransactions WITH (UPDLOCK, HOLDLOCK)
            WHERE ReferenceNumber LIKE @Prefix + N'%';

            INSERT INTO dbo.CashBankTransactions
            (
                TransactionDate, TransactionType, Instrument, SourceType, ReferenceNumber,
                BankAccountId, ContraLedgerAccountId, Amount, PaymentMode, Description,
                JournalEntryId, Status, CreatedBy
            )
            VALUES
            (
                @OpeningDate, N'Opening', N'Bank', N'Opening',
                @Prefix + RIGHT(N'000000' + CONVERT(NVARCHAR(6), @Seq), 6),
                @BankAccountId, @ContraId, @OpeningBalance, N'Bank',
                ISNULL(@Description, N'Opening balance'),
                @JournalEntryId, N'Posted', @CreatedBy
            );
        END

        COMMIT TRANSACTION;

        SELECT @JournalEntryId AS JournalEntryId, @JournalNumber AS JournalNumber;
    END TRY
    BEGIN CATCH
        IF (@@TRANCOUNT > 0)
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_CashBank_SetCashOpeningBalance
    @OpeningBalance DECIMAL(18,2),
    @OpeningDate DATE,
    @Description NVARCHAR(500) = NULL,
    @CreatedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @CashLedgerId INT;
    SELECT @CashLedgerId = LedgerAccountId
    FROM dbo.LedgerAccounts
    WHERE LedgerCode = N'1100'
      AND IsCashAccount = 1
      AND IsActive = 1;

    IF (@CashLedgerId IS NULL)
        THROW 50211, 'Cash ledger 1100 was not found.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        EXEC dbo.usp_LedgerAccounts_SetOpeningBalance
            @LedgerAccountId = @CashLedgerId,
            @OpeningBalance = @OpeningBalance,
            @OpeningBalanceType = N'Debit',
            @OpeningDate = @OpeningDate,
            @Description = @Description,
            @CreatedBy = @CreatedBy;

        DECLARE @JournalEntryId BIGINT = 0;
        DECLARE @JournalNumber NVARCHAR(30) = N'';

        IF (@OpeningBalance > 0)
        BEGIN
            SELECT TOP (1)
                @JournalEntryId = je.JournalEntryId,
                @JournalNumber = je.JournalNumber
            FROM dbo.JournalEntries je
            INNER JOIN dbo.JournalEntryLines jl
                ON jl.JournalEntryId = je.JournalEntryId
            WHERE je.ReferenceType = N'OpeningBalance'
              AND je.Status = N'Posted'
              AND je.JournalDate = @OpeningDate
              AND jl.LedgerAccountId = @CashLedgerId
            ORDER BY je.JournalEntryId DESC;
        END

        IF (@OpeningBalance > 0 AND @JournalEntryId IS NOT NULL AND @JournalEntryId <> 0)
        BEGIN
            DECLARE @ContraId INT;
            SELECT @ContraId = LedgerAccountId
            FROM dbo.LedgerAccounts
            WHERE LedgerCode = N'3100' AND IsActive = 1;

            DECLARE @Prefix NVARCHAR(20) = N'CR-' + CONVERT(NVARCHAR(4), YEAR(@OpeningDate)) + N'-';
            DECLARE @Seq INT;

            SELECT @Seq = ISNULL(MAX(TRY_CONVERT(INT, RIGHT(ReferenceNumber, 6))), 0) + 1
            FROM dbo.CashBankTransactions WITH (UPDLOCK, HOLDLOCK)
            WHERE ReferenceNumber LIKE @Prefix + N'%';

            INSERT INTO dbo.CashBankTransactions
            (
                TransactionDate, TransactionType, Instrument, SourceType, ReferenceNumber,
                CashLedgerAccountId, ContraLedgerAccountId, Amount, PaymentMode, Description,
                JournalEntryId, Status, CreatedBy
            )
            VALUES
            (
                @OpeningDate, N'Opening', N'Cash', N'Opening',
                @Prefix + RIGHT(N'000000' + CONVERT(NVARCHAR(6), @Seq), 6),
                @CashLedgerId, @ContraId, @OpeningBalance, N'Cash',
                ISNULL(@Description, N'Opening balance'),
                @JournalEntryId, N'Posted', @CreatedBy
            );
        END

        COMMIT TRANSACTION;

        SELECT @JournalEntryId AS JournalEntryId, @JournalNumber AS JournalNumber;
    END TRY
    BEGIN CATCH
        IF (@@TRANCOUNT > 0)
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_CashBank_Receipt
    @TransactionDate DATE,
    @Instrument NVARCHAR(10),
    @BankAccountId INT = NULL,
    @ContraLedgerAccountId INT,
    @Amount DECIMAL(18,2),
    @SourceType NVARCHAR(30) = N'Manual',
    @PaymentMode NVARCHAR(30) = NULL,
    @ChequeOrInstrumentNo NVARCHAR(50) = NULL,
    @Description NVARCHAR(500) = NULL,
    @CreatedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF (@TransactionDate IS NULL)
        THROW 50220, 'Transaction date is required.', 1;

    IF (@Instrument NOT IN (N'Cash', N'Bank'))
        THROW 50221, 'Instrument must be Cash or Bank.', 1;

    IF (@Amount IS NULL OR @Amount <= 0)
        THROW 50222, 'Amount must be greater than zero.', 1;

    IF (@SourceType NOT IN (N'Savings', N'Loan', N'Expense', N'Income', N'Manual', N'Transfer', N'Opening', N'Other'))
        THROW 50223, 'Invalid source type.', 1;

    IF (@PaymentMode IS NOT NULL AND @PaymentMode NOT IN (N'Cash', N'UPI', N'Bank', N'Cheque', N'Other'))
        THROW 50224, 'Invalid payment mode.', 1;

    DECLARE @CashLedgerId INT;
    DECLARE @BankLedgerId INT;
    DECLARE @DebitLedgerId INT;
    DECLARE @BankStatus NVARCHAR(20);

    SELECT @CashLedgerId = LedgerAccountId
    FROM dbo.LedgerAccounts
    WHERE LedgerCode = N'1100'
      AND IsCashAccount = 1
      AND IsActive = 1;

    IF (@CashLedgerId IS NULL)
        THROW 50211, 'Cash ledger 1100 was not found.', 1;

    IF (@Instrument = N'Cash')
    BEGIN
        SET @DebitLedgerId = @CashLedgerId;
        SET @BankAccountId = NULL;
        SET @PaymentMode = ISNULL(@PaymentMode, N'Cash');
    END
    ELSE
    BEGIN
        IF (@BankAccountId IS NULL)
            THROW 50225, 'Bank account is required for a bank receipt.', 1;

        SELECT
            @BankLedgerId = LedgerAccountId,
            @BankStatus = Status
        FROM dbo.BankAccounts
        WHERE BankAccountId = @BankAccountId;

        IF (@BankLedgerId IS NULL)
            THROW 50207, 'Bank account was not found.', 1;

        IF (@BankStatus <> N'Active')
            THROW 50209, 'Bank account is not active.', 1;

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.LedgerAccounts
            WHERE LedgerAccountId = @BankLedgerId
              AND IsActive = 1
              AND IsControlAccount = 0
        )
            THROW 50226, 'Bank leaf ledger is missing or is a control account.', 1;

        SET @DebitLedgerId = @BankLedgerId;
        SET @PaymentMode = ISNULL(@PaymentMode, N'Bank');
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.LedgerAccounts WHERE LedgerAccountId = @ContraLedgerAccountId AND IsActive = 1)
        THROW 50227, 'Contra ledger was not found or is inactive.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.LedgerAccounts
        WHERE LedgerAccountId = @ContraLedgerAccountId
          AND (IsControlAccount = 1 OR LedgerCode = N'1200')
    )
        THROW 50228, 'Cannot post to Bank control account 1200 or another control account.', 1;

    IF (@ContraLedgerAccountId = @DebitLedgerId)
        THROW 50229, 'Contra ledger cannot be the same as the cash or bank ledger.', 1;

    DECLARE @Prefix NVARCHAR(20) =
        CASE WHEN @Instrument = N'Cash' THEN N'CR-' ELSE N'BR-' END
        + CONVERT(NVARCHAR(4), YEAR(@TransactionDate)) + N'-';

    DECLARE @LinesJson NVARCHAR(MAX);
    SELECT @LinesJson =
    (
        SELECT LedgerAccountId, LineDescription, DebitAmount, CreditAmount
        FROM
        (
            SELECT @DebitLedgerId AS LedgerAccountId, ISNULL(@Description, N'Cash/bank receipt') AS LineDescription, @Amount AS DebitAmount, CAST(0 AS DECIMAL(18,2)) AS CreditAmount
            UNION ALL
            SELECT @ContraLedgerAccountId, ISNULL(@Description, N'Cash/bank receipt'), CAST(0 AS DECIMAL(18,2)), @Amount
        ) lines
        FOR JSON PATH
    );

    DECLARE @Journal TABLE
    (
        JournalEntryId BIGINT,
        JournalNumber NVARCHAR(30)
    );

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Seq INT;
        SELECT @Seq = ISNULL(MAX(TRY_CONVERT(INT, RIGHT(ReferenceNumber, 6))), 0) + 1
        FROM dbo.CashBankTransactions WITH (UPDLOCK, HOLDLOCK)
        WHERE ReferenceNumber LIKE @Prefix + N'%';

        DECLARE @ReferenceNumber NVARCHAR(30) = @Prefix + RIGHT(N'000000' + CONVERT(NVARCHAR(6), @Seq), 6);

        INSERT INTO @Journal (JournalEntryId, JournalNumber)
        EXEC dbo.usp_Journal_Create
            @JournalDate = @TransactionDate,
            @ReferenceNumber = @ReferenceNumber,
            @ReferenceType = N'CashBankReceipt',
            @Description = @Description,
            @LinesJson = @LinesJson,
            @CreatedBy = @CreatedBy;

        DECLARE @JournalEntryId BIGINT;
        SELECT @JournalEntryId = JournalEntryId FROM @Journal;

        DECLARE @Posted TABLE
        (
            JournalEntryId BIGINT,
            TotalDebit DECIMAL(18,2),
            TotalCredit DECIMAL(18,2)
        );

        INSERT INTO @Posted (JournalEntryId, TotalDebit, TotalCredit)
        EXEC dbo.usp_Journal_Post
            @JournalEntryId = @JournalEntryId,
            @ModifiedBy = @CreatedBy;

        INSERT INTO dbo.CashBankTransactions
        (
            TransactionDate, TransactionType, Instrument, SourceType, ReferenceNumber,
            CashLedgerAccountId, BankAccountId, ContraLedgerAccountId, Amount,
            PaymentMode, ChequeOrInstrumentNo, Description, JournalEntryId, Status, CreatedBy
        )
        VALUES
        (
            @TransactionDate, N'Receipt', @Instrument, @SourceType, @ReferenceNumber,
            CASE WHEN @Instrument = N'Cash' THEN @CashLedgerId ELSE NULL END,
            @BankAccountId, @ContraLedgerAccountId, @Amount,
            @PaymentMode, @ChequeOrInstrumentNo, @Description, @JournalEntryId, N'Posted', @CreatedBy
        );

        DECLARE @CashBankTransactionId BIGINT = SCOPE_IDENTITY();

        IF (@Instrument = N'Bank')
        BEGIN
            UPDATE b
            SET
                CurrentBalance = l.CurrentBalance,
                ModifiedBy = @CreatedBy,
                ModifiedDate = SYSDATETIME()
            FROM dbo.BankAccounts b
            INNER JOIN dbo.LedgerAccounts l
                ON l.LedgerAccountId = b.LedgerAccountId
            WHERE b.BankAccountId = @BankAccountId;

            IF EXISTS (SELECT 1 FROM dbo.BankAccounts WHERE BankAccountId = @BankAccountId AND CurrentBalance < 0)
                THROW 50230, 'Bank account balance cannot become negative.', 1;
        END

        COMMIT TRANSACTION;

        SELECT
            @CashBankTransactionId AS CashBankTransactionId,
            @ReferenceNumber AS ReferenceNumber,
            @JournalEntryId AS JournalEntryId;
    END TRY
    BEGIN CATCH
        IF (@@TRANCOUNT > 0)
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_CashBank_Payment
    @TransactionDate DATE,
    @Instrument NVARCHAR(10),
    @BankAccountId INT = NULL,
    @ContraLedgerAccountId INT,
    @Amount DECIMAL(18,2),
    @SourceType NVARCHAR(30) = N'Manual',
    @PaymentMode NVARCHAR(30) = NULL,
    @ChequeOrInstrumentNo NVARCHAR(50) = NULL,
    @Description NVARCHAR(500) = NULL,
    @CreatedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF (@TransactionDate IS NULL)
        THROW 50220, 'Transaction date is required.', 1;

    IF (@Instrument NOT IN (N'Cash', N'Bank'))
        THROW 50221, 'Instrument must be Cash or Bank.', 1;

    IF (@Amount IS NULL OR @Amount <= 0)
        THROW 50222, 'Amount must be greater than zero.', 1;

    IF (@SourceType NOT IN (N'Savings', N'Loan', N'Expense', N'Income', N'Manual', N'Transfer', N'Opening', N'Other'))
        THROW 50223, 'Invalid source type.', 1;

    IF (@PaymentMode IS NOT NULL AND @PaymentMode NOT IN (N'Cash', N'UPI', N'Bank', N'Cheque', N'Other'))
        THROW 50224, 'Invalid payment mode.', 1;

    DECLARE @CashLedgerId INT;
    DECLARE @BankLedgerId INT;
    DECLARE @CreditLedgerId INT;
    DECLARE @Available DECIMAL(18,2);
    DECLARE @BankStatus NVARCHAR(20);

    SELECT @CashLedgerId = LedgerAccountId
    FROM dbo.LedgerAccounts
    WHERE LedgerCode = N'1100'
      AND IsCashAccount = 1
      AND IsActive = 1;

    IF (@CashLedgerId IS NULL)
        THROW 50211, 'Cash ledger 1100 was not found.', 1;

    IF (@Instrument = N'Cash')
    BEGIN
        SET @CreditLedgerId = @CashLedgerId;
        SET @BankAccountId = NULL;
        SET @PaymentMode = ISNULL(@PaymentMode, N'Cash');

        SELECT @Available = CurrentBalance
        FROM dbo.LedgerAccounts
        WHERE LedgerAccountId = @CashLedgerId;
    END
    ELSE
    BEGIN
        IF (@BankAccountId IS NULL)
            THROW 50225, 'Bank account is required for a bank payment.', 1;

        SELECT
            @BankLedgerId = LedgerAccountId,
            @BankStatus = Status
        FROM dbo.BankAccounts
        WHERE BankAccountId = @BankAccountId;

        IF (@BankLedgerId IS NULL)
            THROW 50207, 'Bank account was not found.', 1;

        IF (@BankStatus <> N'Active')
            THROW 50209, 'Bank account is not active.', 1;

        SET @CreditLedgerId = @BankLedgerId;
        SET @PaymentMode = ISNULL(@PaymentMode, N'Bank');

        SELECT @Available = CurrentBalance
        FROM dbo.LedgerAccounts
        WHERE LedgerAccountId = @BankLedgerId
          AND IsActive = 1
          AND IsControlAccount = 0;

        IF (@Available IS NULL)
            THROW 50226, 'Bank leaf ledger is missing or is a control account.', 1;
    END

    IF (@Available < @Amount)
        THROW 50231, 'Insufficient balance.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.LedgerAccounts WHERE LedgerAccountId = @ContraLedgerAccountId AND IsActive = 1)
        THROW 50227, 'Contra ledger was not found or is inactive.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.LedgerAccounts
        WHERE LedgerAccountId = @ContraLedgerAccountId
          AND (IsControlAccount = 1 OR LedgerCode = N'1200')
    )
        THROW 50228, 'Cannot post to Bank control account 1200 or another control account.', 1;

    IF (@ContraLedgerAccountId = @CreditLedgerId)
        THROW 50229, 'Contra ledger cannot be the same as the cash or bank ledger.', 1;

    DECLARE @Prefix NVARCHAR(20) =
        CASE WHEN @Instrument = N'Cash' THEN N'CP-' ELSE N'BP-' END
        + CONVERT(NVARCHAR(4), YEAR(@TransactionDate)) + N'-';

    DECLARE @LinesJson NVARCHAR(MAX);
    SELECT @LinesJson =
    (
        SELECT LedgerAccountId, LineDescription, DebitAmount, CreditAmount
        FROM
        (
            SELECT @ContraLedgerAccountId AS LedgerAccountId, ISNULL(@Description, N'Cash/bank payment') AS LineDescription, @Amount AS DebitAmount, CAST(0 AS DECIMAL(18,2)) AS CreditAmount
            UNION ALL
            SELECT @CreditLedgerId, ISNULL(@Description, N'Cash/bank payment'), CAST(0 AS DECIMAL(18,2)), @Amount
        ) lines
        FOR JSON PATH
    );

    DECLARE @Journal TABLE
    (
        JournalEntryId BIGINT,
        JournalNumber NVARCHAR(30)
    );

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Seq INT;
        SELECT @Seq = ISNULL(MAX(TRY_CONVERT(INT, RIGHT(ReferenceNumber, 6))), 0) + 1
        FROM dbo.CashBankTransactions WITH (UPDLOCK, HOLDLOCK)
        WHERE ReferenceNumber LIKE @Prefix + N'%';

        DECLARE @ReferenceNumber NVARCHAR(30) = @Prefix + RIGHT(N'000000' + CONVERT(NVARCHAR(6), @Seq), 6);

        INSERT INTO @Journal (JournalEntryId, JournalNumber)
        EXEC dbo.usp_Journal_Create
            @JournalDate = @TransactionDate,
            @ReferenceNumber = @ReferenceNumber,
            @ReferenceType = N'CashBankPayment',
            @Description = @Description,
            @LinesJson = @LinesJson,
            @CreatedBy = @CreatedBy;

        DECLARE @JournalEntryId BIGINT;
        SELECT @JournalEntryId = JournalEntryId FROM @Journal;

        DECLARE @Posted TABLE
        (
            JournalEntryId BIGINT,
            TotalDebit DECIMAL(18,2),
            TotalCredit DECIMAL(18,2)
        );

        INSERT INTO @Posted (JournalEntryId, TotalDebit, TotalCredit)
        EXEC dbo.usp_Journal_Post
            @JournalEntryId = @JournalEntryId,
            @ModifiedBy = @CreatedBy;

        INSERT INTO dbo.CashBankTransactions
        (
            TransactionDate, TransactionType, Instrument, SourceType, ReferenceNumber,
            CashLedgerAccountId, BankAccountId, ContraLedgerAccountId, Amount,
            PaymentMode, ChequeOrInstrumentNo, Description, JournalEntryId, Status, CreatedBy
        )
        VALUES
        (
            @TransactionDate, N'Payment', @Instrument, @SourceType, @ReferenceNumber,
            CASE WHEN @Instrument = N'Cash' THEN @CashLedgerId ELSE NULL END,
            @BankAccountId, @ContraLedgerAccountId, @Amount,
            @PaymentMode, @ChequeOrInstrumentNo, @Description, @JournalEntryId, N'Posted', @CreatedBy
        );

        DECLARE @CashBankTransactionId BIGINT = SCOPE_IDENTITY();

        IF (@Instrument = N'Bank')
        BEGIN
            UPDATE b
            SET
                CurrentBalance = l.CurrentBalance,
                ModifiedBy = @CreatedBy,
                ModifiedDate = SYSDATETIME()
            FROM dbo.BankAccounts b
            INNER JOIN dbo.LedgerAccounts l
                ON l.LedgerAccountId = b.LedgerAccountId
            WHERE b.BankAccountId = @BankAccountId;

            IF EXISTS (SELECT 1 FROM dbo.BankAccounts WHERE BankAccountId = @BankAccountId AND CurrentBalance < 0)
                THROW 50230, 'Bank account balance cannot become negative.', 1;
        END

        COMMIT TRANSACTION;

        SELECT
            @CashBankTransactionId AS CashBankTransactionId,
            @ReferenceNumber AS ReferenceNumber,
            @JournalEntryId AS JournalEntryId;
    END TRY
    BEGIN CATCH
        IF (@@TRANCOUNT > 0)
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_CashBank_Transfer
    @TransactionDate DATE,
    @Direction NVARCHAR(20),
    @BankAccountId INT,
    @Amount DECIMAL(18,2),
    @Description NVARCHAR(500) = NULL,
    @CreatedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF (@TransactionDate IS NULL)
        THROW 50220, 'Transaction date is required.', 1;

    IF (@Direction NOT IN (N'CashToBank', N'BankToCash'))
        THROW 50232, 'Direction must be CashToBank or BankToCash.', 1;

    IF (@BankAccountId IS NULL)
        THROW 50225, 'Bank account is required for a transfer.', 1;

    IF (@Amount IS NULL OR @Amount <= 0)
        THROW 50222, 'Amount must be greater than zero.', 1;

    DECLARE @CashLedgerId INT;
    DECLARE @BankLedgerId INT;
    DECLARE @BankStatus NVARCHAR(20);
    DECLARE @CashBalance DECIMAL(18,2);
    DECLARE @BankBalance DECIMAL(18,2);

    SELECT @CashLedgerId = LedgerAccountId
    FROM dbo.LedgerAccounts
    WHERE LedgerCode = N'1100'
      AND IsCashAccount = 1
      AND IsActive = 1;

    IF (@CashLedgerId IS NULL)
        THROW 50211, 'Cash ledger 1100 was not found.', 1;

    SELECT
        @BankLedgerId = LedgerAccountId,
        @BankStatus = Status
    FROM dbo.BankAccounts
    WHERE BankAccountId = @BankAccountId;

    IF (@BankLedgerId IS NULL)
        THROW 50207, 'Bank account was not found.', 1;

    IF (@BankStatus <> N'Active')
        THROW 50209, 'Bank account is not active.', 1;

    SELECT @CashBalance = CurrentBalance
    FROM dbo.LedgerAccounts
    WHERE LedgerAccountId = @CashLedgerId;

    SELECT @BankBalance = CurrentBalance
    FROM dbo.LedgerAccounts
    WHERE LedgerAccountId = @BankLedgerId
      AND IsActive = 1
      AND IsControlAccount = 0;

    IF (@BankBalance IS NULL)
        THROW 50226, 'Bank leaf ledger is missing or is a control account.', 1;

    DECLARE @DebitLedgerId INT;
    DECLARE @CreditLedgerId INT;
    DECLARE @ContraLedgerId INT;
    DECLARE @Instrument NVARCHAR(10);

    IF (@Direction = N'CashToBank')
    BEGIN
        IF (@CashBalance < @Amount)
            THROW 50231, 'Insufficient balance.', 1;

        SET @DebitLedgerId = @BankLedgerId;
        SET @CreditLedgerId = @CashLedgerId;
        SET @ContraLedgerId = @CashLedgerId;
        SET @Instrument = N'Bank';
    END
    ELSE
    BEGIN
        IF (@BankBalance < @Amount)
            THROW 50231, 'Insufficient balance.', 1;

        SET @DebitLedgerId = @CashLedgerId;
        SET @CreditLedgerId = @BankLedgerId;
        SET @ContraLedgerId = @BankLedgerId;
        SET @Instrument = N'Cash';
    END

    DECLARE @Prefix NVARCHAR(20) = N'TR-' + CONVERT(NVARCHAR(4), YEAR(@TransactionDate)) + N'-';

    DECLARE @LinesJson NVARCHAR(MAX);
    SELECT @LinesJson =
    (
        SELECT LedgerAccountId, LineDescription, DebitAmount, CreditAmount
        FROM
        (
            SELECT @DebitLedgerId AS LedgerAccountId, ISNULL(@Description, N'Cash/bank transfer') AS LineDescription, @Amount AS DebitAmount, CAST(0 AS DECIMAL(18,2)) AS CreditAmount
            UNION ALL
            SELECT @CreditLedgerId, ISNULL(@Description, N'Cash/bank transfer'), CAST(0 AS DECIMAL(18,2)), @Amount
        ) lines
        FOR JSON PATH
    );

    DECLARE @Journal TABLE
    (
        JournalEntryId BIGINT,
        JournalNumber NVARCHAR(30)
    );

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Seq INT;
        SELECT @Seq = ISNULL(MAX(TRY_CONVERT(INT, RIGHT(ReferenceNumber, 6))), 0) + 1
        FROM dbo.CashBankTransactions WITH (UPDLOCK, HOLDLOCK)
        WHERE ReferenceNumber LIKE @Prefix + N'%';

        DECLARE @ReferenceNumber NVARCHAR(30) = @Prefix + RIGHT(N'000000' + CONVERT(NVARCHAR(6), @Seq), 6);

        INSERT INTO @Journal (JournalEntryId, JournalNumber)
        EXEC dbo.usp_Journal_Create
            @JournalDate = @TransactionDate,
            @ReferenceNumber = @ReferenceNumber,
            @ReferenceType = N'CashBankTransfer',
            @Description = @Description,
            @LinesJson = @LinesJson,
            @CreatedBy = @CreatedBy;

        DECLARE @JournalEntryId BIGINT;
        SELECT @JournalEntryId = JournalEntryId FROM @Journal;

        DECLARE @Posted TABLE
        (
            JournalEntryId BIGINT,
            TotalDebit DECIMAL(18,2),
            TotalCredit DECIMAL(18,2)
        );

        INSERT INTO @Posted (JournalEntryId, TotalDebit, TotalCredit)
        EXEC dbo.usp_Journal_Post
            @JournalEntryId = @JournalEntryId,
            @ModifiedBy = @CreatedBy;

        INSERT INTO dbo.CashBankTransactions
        (
            TransactionDate, TransactionType, Instrument, SourceType, ReferenceNumber,
            CashLedgerAccountId, BankAccountId, ContraLedgerAccountId, Amount,
            PaymentMode, Description, JournalEntryId, Status, CreatedBy
        )
        VALUES
        (
            @TransactionDate, N'Transfer', @Instrument, N'Transfer', @ReferenceNumber,
            @CashLedgerId, @BankAccountId, @ContraLedgerId, @Amount,
            N'Other', @Description, @JournalEntryId, N'Posted', @CreatedBy
        );

        DECLARE @CashBankTransactionId BIGINT = SCOPE_IDENTITY();

        UPDATE b
        SET
            CurrentBalance = l.CurrentBalance,
            ModifiedBy = @CreatedBy,
            ModifiedDate = SYSDATETIME()
        FROM dbo.BankAccounts b
        INNER JOIN dbo.LedgerAccounts l
            ON l.LedgerAccountId = b.LedgerAccountId
        WHERE b.BankAccountId = @BankAccountId;

        IF EXISTS (SELECT 1 FROM dbo.BankAccounts WHERE BankAccountId = @BankAccountId AND CurrentBalance < 0)
            THROW 50230, 'Bank account balance cannot become negative.', 1;

        COMMIT TRANSACTION;

        SELECT
            @CashBankTransactionId AS CashBankTransactionId,
            @ReferenceNumber AS ReferenceNumber,
            @JournalEntryId AS JournalEntryId;
    END TRY
    BEGIN CATCH
        IF (@@TRANCOUNT > 0)
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_CashBook_Get
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    IF (@FromDate IS NULL OR @ToDate IS NULL)
        THROW 50240, 'From date and to date are required.', 1;

    IF (@ToDate < @FromDate)
        THROW 50241, 'To date cannot be before from date.', 1;

    DECLARE @CashLedgerId INT;
    SELECT @CashLedgerId = LedgerAccountId
    FROM dbo.LedgerAccounts
    WHERE LedgerCode = N'1100'
      AND IsCashAccount = 1;

    IF (@CashLedgerId IS NULL)
        THROW 50211, 'Cash ledger 1100 was not found.', 1;

    DECLARE @OpeningBalance DECIMAL(18,2) = 0;

    SELECT @OpeningBalance = ISNULL(SUM(jl.DebitAmount - jl.CreditAmount), 0)
    FROM dbo.JournalEntryLines jl
    INNER JOIN dbo.JournalEntries je
        ON je.JournalEntryId = jl.JournalEntryId
    WHERE jl.LedgerAccountId = @CashLedgerId
      AND je.Status = N'Posted'
      AND je.JournalDate < @FromDate;

    ;WITH Lines AS
    (
        SELECT
            t.CashBankTransactionId,
            t.TransactionDate,
            t.ReferenceNumber,
            t.TransactionType,
            t.SourceType,
            contra.LedgerCode AS ContraLedgerCode,
            contra.LedgerName AS ContraLedgerName,
            ISNULL(jl.DebitAmount, 0) AS Receipt,
            ISNULL(jl.CreditAmount, 0) AS Payment,
            t.Description,
            t.JournalEntryId,
            t.Status
        FROM dbo.CashBankTransactions t
        INNER JOIN dbo.JournalEntryLines jl
            ON jl.JournalEntryId = t.JournalEntryId
           AND jl.LedgerAccountId = @CashLedgerId
        INNER JOIN dbo.LedgerAccounts contra
            ON contra.LedgerAccountId = t.ContraLedgerAccountId
        WHERE t.TransactionDate >= @FromDate
          AND t.TransactionDate <= @ToDate
          AND t.Status = N'Posted'
    ),
    Running AS
    (
        SELECT
            *,
            @OpeningBalance + SUM(Receipt - Payment) OVER (
                ORDER BY TransactionDate, CashBankTransactionId
                ROWS UNBOUNDED PRECEDING
            ) AS Balance
        FROM Lines
    )
    SELECT
        CashBankTransactionId,
        TransactionDate,
        ReferenceNumber,
        TransactionType,
        SourceType,
        ContraLedgerCode,
        ContraLedgerName,
        Receipt,
        Payment,
        Balance,
        Description,
        JournalEntryId,
        Status
    FROM Running
    ORDER BY TransactionDate, CashBankTransactionId;

    DECLARE @TotalReceipts DECIMAL(18,2);
    DECLARE @TotalPayments DECIMAL(18,2);

    SELECT
        @TotalReceipts = ISNULL(SUM(jl.DebitAmount), 0),
        @TotalPayments = ISNULL(SUM(jl.CreditAmount), 0)
    FROM dbo.CashBankTransactions t
    INNER JOIN dbo.JournalEntryLines jl
        ON jl.JournalEntryId = t.JournalEntryId
       AND jl.LedgerAccountId = @CashLedgerId
    WHERE t.TransactionDate >= @FromDate
      AND t.TransactionDate <= @ToDate
      AND t.Status = N'Posted';

    SELECT
        @FromDate AS FromDate,
        @ToDate AS ToDate,
        @OpeningBalance AS OpeningBalance,
        @TotalReceipts AS TotalReceipts,
        @TotalPayments AS TotalPayments,
        @OpeningBalance + @TotalReceipts - @TotalPayments AS ClosingBalance;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BankBook_Get
    @BankAccountId INT,
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    IF (@BankAccountId IS NULL)
        THROW 50225, 'Bank account is required.', 1;

    IF (@FromDate IS NULL OR @ToDate IS NULL)
        THROW 50240, 'From date and to date are required.', 1;

    IF (@ToDate < @FromDate)
        THROW 50241, 'To date cannot be before from date.', 1;

    DECLARE @BankLedgerId INT;
    SELECT @BankLedgerId = LedgerAccountId
    FROM dbo.BankAccounts
    WHERE BankAccountId = @BankAccountId;

    IF (@BankLedgerId IS NULL)
        THROW 50207, 'Bank account was not found.', 1;

    DECLARE @OpeningBalance DECIMAL(18,2) = 0;

    SELECT @OpeningBalance = ISNULL(SUM(jl.DebitAmount - jl.CreditAmount), 0)
    FROM dbo.JournalEntryLines jl
    INNER JOIN dbo.JournalEntries je
        ON je.JournalEntryId = jl.JournalEntryId
    WHERE jl.LedgerAccountId = @BankLedgerId
      AND je.Status = N'Posted'
      AND je.JournalDate < @FromDate;

    ;WITH Lines AS
    (
        SELECT
            t.CashBankTransactionId,
            t.TransactionDate,
            t.ReferenceNumber,
            t.TransactionType,
            t.SourceType,
            contra.LedgerCode AS ContraLedgerCode,
            contra.LedgerName AS ContraLedgerName,
            ISNULL(jl.DebitAmount, 0) AS Receipt,
            ISNULL(jl.CreditAmount, 0) AS Payment,
            t.Description,
            t.JournalEntryId,
            t.Status
        FROM dbo.CashBankTransactions t
        INNER JOIN dbo.JournalEntryLines jl
            ON jl.JournalEntryId = t.JournalEntryId
           AND jl.LedgerAccountId = @BankLedgerId
        INNER JOIN dbo.LedgerAccounts contra
            ON contra.LedgerAccountId = t.ContraLedgerAccountId
        WHERE t.BankAccountId = @BankAccountId
          AND t.TransactionDate >= @FromDate
          AND t.TransactionDate <= @ToDate
          AND t.Status = N'Posted'
    ),
    Running AS
    (
        SELECT
            *,
            @OpeningBalance + SUM(Receipt - Payment) OVER (
                ORDER BY TransactionDate, CashBankTransactionId
                ROWS UNBOUNDED PRECEDING
            ) AS Balance
        FROM Lines
    )
    SELECT
        CashBankTransactionId,
        TransactionDate,
        ReferenceNumber,
        TransactionType,
        SourceType,
        ContraLedgerCode,
        ContraLedgerName,
        Receipt,
        Payment,
        Balance,
        Description,
        JournalEntryId,
        Status
    FROM Running
    ORDER BY TransactionDate, CashBankTransactionId;

    DECLARE @TotalReceipts DECIMAL(18,2);
    DECLARE @TotalPayments DECIMAL(18,2);

    SELECT
        @TotalReceipts = ISNULL(SUM(jl.DebitAmount), 0),
        @TotalPayments = ISNULL(SUM(jl.CreditAmount), 0)
    FROM dbo.CashBankTransactions t
    INNER JOIN dbo.JournalEntryLines jl
        ON jl.JournalEntryId = t.JournalEntryId
       AND jl.LedgerAccountId = @BankLedgerId
    WHERE t.BankAccountId = @BankAccountId
      AND t.TransactionDate >= @FromDate
      AND t.TransactionDate <= @ToDate
      AND t.Status = N'Posted';

    SELECT
        @BankAccountId AS BankAccountId,
        @FromDate AS FromDate,
        @ToDate AS ToDate,
        @OpeningBalance AS OpeningBalance,
        @TotalReceipts AS TotalReceipts,
        @TotalPayments AS TotalPayments,
        @OpeningBalance + @TotalReceipts - @TotalPayments AS ClosingBalance;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_CashBankDailyClosing_Get
    @ClosingDate DATE = NULL,
    @Instrument NVARCHAR(10) = NULL,
    @BankAccountId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.CashBankDailyClosingId,
        c.ClosingDate,
        c.Instrument,
        c.BankAccountId,
        b.BankName,
        b.AccountNumber,
        c.OpeningBalance,
        c.TotalReceipts,
        c.TotalPayments,
        c.SystemClosingBalance,
        c.DeclaredClosingBalance,
        c.DeclaredClosingBalance - c.SystemClosingBalance AS Difference,
        c.Status,
        c.PreparedBy,
        c.PreparedDate,
        c.FinalizedBy,
        c.FinalizedDate
    FROM dbo.CashBankDailyClosings c
    LEFT JOIN dbo.BankAccounts b
        ON b.BankAccountId = c.BankAccountId
    WHERE (@ClosingDate IS NULL OR c.ClosingDate = @ClosingDate)
      AND (@Instrument IS NULL OR c.Instrument = @Instrument)
      AND (@BankAccountId IS NULL OR c.BankAccountId = @BankAccountId)
    ORDER BY c.ClosingDate DESC, c.Instrument, c.BankAccountId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_CashBankDailyClosing_Prepare
    @ClosingDate DATE,
    @Instrument NVARCHAR(10),
    @BankAccountId INT = NULL,
    @DeclaredClosingBalance DECIMAL(18,2),
    @PreparedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF (@ClosingDate IS NULL)
        THROW 50250, 'Closing date is required.', 1;

    IF (@Instrument NOT IN (N'Cash', N'Bank'))
        THROW 50221, 'Instrument must be Cash or Bank.', 1;

    IF (@DeclaredClosingBalance IS NULL OR @DeclaredClosingBalance < 0)
        THROW 50251, 'Declared closing balance cannot be negative.', 1;

    IF (@Instrument = N'Cash')
        SET @BankAccountId = NULL;
    ELSE IF (@BankAccountId IS NULL)
        THROW 50225, 'Bank account is required for a bank closing.', 1;

    DECLARE @ExistingId INT;
    DECLARE @ExistingStatus NVARCHAR(20);

    SELECT
        @ExistingId = CashBankDailyClosingId,
        @ExistingStatus = Status
    FROM dbo.CashBankDailyClosings
    WHERE ClosingDate = @ClosingDate
      AND Instrument = @Instrument
      AND ((@BankAccountId IS NULL AND BankAccountId IS NULL) OR BankAccountId = @BankAccountId);

    IF (@ExistingStatus = N'Finalized')
        THROW 50252, 'Finalized daily closings cannot be modified.', 1;

    DECLARE @LedgerId INT;

    IF (@Instrument = N'Cash')
    BEGIN
        SELECT @LedgerId = LedgerAccountId
        FROM dbo.LedgerAccounts
        WHERE LedgerCode = N'1100' AND IsCashAccount = 1;
    END
    ELSE
    BEGIN
        SELECT @LedgerId = LedgerAccountId
        FROM dbo.BankAccounts
        WHERE BankAccountId = @BankAccountId;

        IF (@LedgerId IS NULL)
            THROW 50207, 'Bank account was not found.', 1;
    END

    DECLARE @OpeningBalance DECIMAL(18,2) = 0;

    SELECT @OpeningBalance = ISNULL(SUM(jl.DebitAmount - jl.CreditAmount), 0)
    FROM dbo.JournalEntryLines jl
    INNER JOIN dbo.JournalEntries je
        ON je.JournalEntryId = jl.JournalEntryId
    WHERE jl.LedgerAccountId = @LedgerId
      AND je.Status = N'Posted'
      AND je.JournalDate < @ClosingDate;

    DECLARE @TotalReceipts DECIMAL(18,2);
    DECLARE @TotalPayments DECIMAL(18,2);

    SELECT
        @TotalReceipts = ISNULL(SUM(jl.DebitAmount), 0),
        @TotalPayments = ISNULL(SUM(jl.CreditAmount), 0)
    FROM dbo.CashBankTransactions t
    INNER JOIN dbo.JournalEntryLines jl
        ON jl.JournalEntryId = t.JournalEntryId
       AND jl.LedgerAccountId = @LedgerId
    WHERE t.TransactionDate = @ClosingDate
      AND t.Status = N'Posted'
      AND (
            (@Instrument = N'Cash')
            OR (@Instrument = N'Bank' AND t.BankAccountId = @BankAccountId)
          );

    DECLARE @SystemClosing DECIMAL(18,2) = @OpeningBalance + @TotalReceipts - @TotalPayments;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF (@ExistingId IS NULL)
        BEGIN
            INSERT INTO dbo.CashBankDailyClosings
            (
                ClosingDate, Instrument, BankAccountId, OpeningBalance, TotalReceipts, TotalPayments,
                SystemClosingBalance, DeclaredClosingBalance, Status, PreparedBy, PreparedDate
            )
            VALUES
            (
                @ClosingDate, @Instrument, @BankAccountId, @OpeningBalance, @TotalReceipts, @TotalPayments,
                @SystemClosing, @DeclaredClosingBalance, N'Prepared', @PreparedBy, SYSDATETIME()
            );

            SET @ExistingId = SCOPE_IDENTITY();
        END
        ELSE
        BEGIN
            UPDATE dbo.CashBankDailyClosings
            SET
                OpeningBalance = @OpeningBalance,
                TotalReceipts = @TotalReceipts,
                TotalPayments = @TotalPayments,
                SystemClosingBalance = @SystemClosing,
                DeclaredClosingBalance = @DeclaredClosingBalance,
                Status = N'Prepared',
                PreparedBy = @PreparedBy,
                PreparedDate = SYSDATETIME()
            WHERE CashBankDailyClosingId = @ExistingId
              AND Status = N'Prepared';
        END

        COMMIT TRANSACTION;

        SELECT @ExistingId AS CashBankDailyClosingId, @SystemClosing AS SystemClosingBalance;
    END TRY
    BEGIN CATCH
        IF (@@TRANCOUNT > 0)
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_CashBankDailyClosing_Finalize
    @CashBankDailyClosingId INT,
    @FinalizedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Status NVARCHAR(20);
    SELECT @Status = Status
    FROM dbo.CashBankDailyClosings
    WHERE CashBankDailyClosingId = @CashBankDailyClosingId;

    IF (@Status IS NULL)
        THROW 50253, 'Daily closing was not found.', 1;

    IF (@Status = N'Finalized')
        THROW 50252, 'Finalized daily closings cannot be modified.', 1;

    UPDATE dbo.CashBankDailyClosings
    SET
        Status = N'Finalized',
        FinalizedBy = @FinalizedBy,
        FinalizedDate = SYSDATETIME()
    WHERE CashBankDailyClosingId = @CashBankDailyClosingId
      AND Status = N'Prepared';

    IF (@@ROWCOUNT = 0)
        THROW 50252, 'Finalized daily closings cannot be modified.', 1;

    SELECT @CashBankDailyClosingId AS CashBankDailyClosingId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BankReconciliations_Get
    @BankAccountId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.BankReconciliationId,
        r.BankAccountId,
        b.BankName,
        b.AccountNumber,
        r.StatementDate,
        r.StatementReference,
        r.StatementAmount,
        r.BookAmount,
        r.Difference,
        r.IsReconciled,
        r.ReconciledDate,
        r.ReconciledBy,
        r.Notes,
        r.CreatedDate
    FROM dbo.BankReconciliations r
    INNER JOIN dbo.BankAccounts b
        ON b.BankAccountId = r.BankAccountId
    WHERE (@BankAccountId IS NULL OR r.BankAccountId = @BankAccountId)
    ORDER BY r.StatementDate DESC, r.BankReconciliationId DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BankReconciliations_Create
    @BankAccountId INT,
    @StatementDate DATE,
    @StatementReference NVARCHAR(50) = NULL,
    @StatementAmount DECIMAL(18,2),
    @Notes NVARCHAR(500) = NULL,
    @ReconciledBy INT = NULL,
    @IsReconciled BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF (@BankAccountId IS NULL)
        THROW 50225, 'Bank account is required.', 1;

    IF (@StatementDate IS NULL)
        THROW 50260, 'Statement date is required.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.BankAccounts WHERE BankAccountId = @BankAccountId)
        THROW 50207, 'Bank account was not found.', 1;

    DECLARE @BankLedgerId INT;
    SELECT @BankLedgerId = LedgerAccountId
    FROM dbo.BankAccounts
    WHERE BankAccountId = @BankAccountId;

    DECLARE @BookAmount DECIMAL(18,2);
    SELECT @BookAmount = OpeningBalance
    FROM dbo.LedgerAccounts
    WHERE LedgerAccountId = @BankLedgerId;

    SELECT @BookAmount = @BookAmount + ISNULL(SUM(jl.DebitAmount - jl.CreditAmount), 0)
    FROM dbo.JournalEntryLines jl
    INNER JOIN dbo.JournalEntries je
        ON je.JournalEntryId = jl.JournalEntryId
    WHERE jl.LedgerAccountId = @BankLedgerId
      AND je.Status = N'Posted'
      AND je.JournalDate <= @StatementDate;

    DECLARE @Difference DECIMAL(18,2) = ISNULL(@StatementAmount, 0) - ISNULL(@BookAmount, 0);

    INSERT INTO dbo.BankReconciliations
    (
        BankAccountId, StatementDate, StatementReference, StatementAmount, BookAmount,
        Difference, IsReconciled, ReconciledDate, ReconciledBy, Notes
    )
    VALUES
    (
        @BankAccountId, @StatementDate, @StatementReference, @StatementAmount, @BookAmount,
        @Difference, @IsReconciled,
        CASE WHEN @IsReconciled = 1 THEN @StatementDate ELSE NULL END,
        CASE WHEN @IsReconciled = 1 THEN @ReconciledBy ELSE NULL END,
        @Notes
    );

    SELECT SCOPE_IDENTITY() AS BankReconciliationId, @BookAmount AS BookAmount, @Difference AS Difference;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BankReconciliations_Update
    @BankReconciliationId INT,
    @StatementReference NVARCHAR(50) = NULL,
    @StatementAmount DECIMAL(18,2),
    @Notes NVARCHAR(500) = NULL,
    @IsReconciled BIT,
    @ReconciledBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @BankAccountId INT;
    DECLARE @StatementDate DATE;

    SELECT
        @BankAccountId = BankAccountId,
        @StatementDate = StatementDate
    FROM dbo.BankReconciliations
    WHERE BankReconciliationId = @BankReconciliationId;

    IF (@BankAccountId IS NULL)
        THROW 50261, 'Bank reconciliation was not found.', 1;

    DECLARE @BankLedgerId INT;
    SELECT @BankLedgerId = LedgerAccountId
    FROM dbo.BankAccounts
    WHERE BankAccountId = @BankAccountId;

    DECLARE @BookAmount DECIMAL(18,2);
    SELECT @BookAmount = OpeningBalance
    FROM dbo.LedgerAccounts
    WHERE LedgerAccountId = @BankLedgerId;

    SELECT @BookAmount = @BookAmount + ISNULL(SUM(jl.DebitAmount - jl.CreditAmount), 0)
    FROM dbo.JournalEntryLines jl
    INNER JOIN dbo.JournalEntries je
        ON je.JournalEntryId = jl.JournalEntryId
    WHERE jl.LedgerAccountId = @BankLedgerId
      AND je.Status = N'Posted'
      AND je.JournalDate <= @StatementDate;

    DECLARE @Difference DECIMAL(18,2) = ISNULL(@StatementAmount, 0) - ISNULL(@BookAmount, 0);

    UPDATE dbo.BankReconciliations
    SET
        StatementReference = @StatementReference,
        StatementAmount = @StatementAmount,
        BookAmount = @BookAmount,
        Difference = @Difference,
        IsReconciled = @IsReconciled,
        ReconciledDate = CASE WHEN @IsReconciled = 1 THEN ISNULL(ReconciledDate, CONVERT(DATE, SYSDATETIME())) ELSE NULL END,
        ReconciledBy = CASE WHEN @IsReconciled = 1 THEN @ReconciledBy ELSE NULL END,
        Notes = @Notes
    WHERE BankReconciliationId = @BankReconciliationId;

    SELECT @BankReconciliationId AS BankReconciliationId, @BookAmount AS BookAmount, @Difference AS Difference;
END
GO


/* --- from 040_usp_CashBank_Reverse.sql --- */
/* ============================================================
   Phase 4.2 - Cash/bank transaction reversal
   Database: PodupuSangam_New
   ============================================================ */



CREATE OR ALTER PROCEDURE dbo.usp_CashBank_Reverse
    @CashBankTransactionId BIGINT,
    @UserId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF (@CashBankTransactionId IS NULL OR @CashBankTransactionId <= 0)
        THROW 50270, 'Cash/bank transaction was not found.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @TransactionDate DATE;
        DECLARE @TransactionType NVARCHAR(20);
        DECLARE @Instrument NVARCHAR(10);
        DECLARE @SourceType NVARCHAR(30);
        DECLARE @ReferenceNumber NVARCHAR(30);
        DECLARE @CashLedgerAccountId INT;
        DECLARE @BankAccountId INT;
        DECLARE @ContraLedgerAccountId INT;
        DECLARE @Amount DECIMAL(18,2);
        DECLARE @PaymentMode NVARCHAR(30);
        DECLARE @ChequeOrInstrumentNo NVARCHAR(50);
        DECLARE @OriginalJournalId BIGINT;
        DECLARE @Status NVARCHAR(20);
        DECLARE @ReversedByTransactionId BIGINT;

        SELECT
            @TransactionDate = TransactionDate,
            @TransactionType = TransactionType,
            @Instrument = Instrument,
            @SourceType = SourceType,
            @ReferenceNumber = ReferenceNumber,
            @CashLedgerAccountId = CashLedgerAccountId,
            @BankAccountId = BankAccountId,
            @ContraLedgerAccountId = ContraLedgerAccountId,
            @Amount = Amount,
            @PaymentMode = PaymentMode,
            @ChequeOrInstrumentNo = ChequeOrInstrumentNo,
            @OriginalJournalId = JournalEntryId,
            @Status = Status,
            @ReversedByTransactionId = ReversedByTransactionId
        FROM dbo.CashBankTransactions WITH (UPDLOCK, HOLDLOCK)
        WHERE CashBankTransactionId = @CashBankTransactionId;

        IF (@ReferenceNumber IS NULL)
            THROW 50270, 'Cash/bank transaction was not found.', 1;

        IF (@Status <> N'Posted')
            THROW 50271, 'Only posted transactions can be reversed.', 1;

        IF (@ReversedByTransactionId IS NOT NULL OR @Status = N'Reversed')
            THROW 50272, 'Transaction has already been reversed.', 1;

        IF (@TransactionType = N'Opening' OR @SourceType = N'Opening')
            THROW 50273, 'Opening transactions cannot be reversed.', 1;

        IF (@TransactionType = N'Adjustment' AND @ReferenceNumber LIKE N'RV-%')
            THROW 50274, 'A reversal cannot be reversed. Post a new transaction if needed.', 1;

        IF EXISTS
        (
            SELECT 1
            FROM dbo.CashBankTransactions
            WHERE ReversedByTransactionId = @CashBankTransactionId
        )
            THROW 50274, 'A reversal cannot be reversed. Post a new transaction if needed.', 1;

        IF (@OriginalJournalId IS NULL)
            THROW 50270, 'Cash/bank transaction was not found.', 1;

        DECLARE @Prefix NVARCHAR(20) = N'RV-' + CONVERT(NVARCHAR(4), YEAR(@TransactionDate)) + N'-';
        DECLARE @Seq INT;

        SELECT @Seq = ISNULL(MAX(TRY_CONVERT(INT, RIGHT(ReferenceNumber, 6))), 0) + 1
        FROM dbo.CashBankTransactions WITH (UPDLOCK, HOLDLOCK)
        WHERE ReferenceNumber LIKE @Prefix + N'%';

        DECLARE @ReversalReference NVARCHAR(30) = @Prefix + RIGHT(N'000000' + CONVERT(NVARCHAR(6), @Seq), 6);
        DECLARE @ReversalDescription NVARCHAR(500) = N'Reversal of ' + @ReferenceNumber;

        DECLARE @LinesJson NVARCHAR(MAX);
        SELECT @LinesJson =
        (
            SELECT
                jl.LedgerAccountId,
                @ReversalDescription AS LineDescription,
                jl.CreditAmount AS DebitAmount,
                jl.DebitAmount AS CreditAmount
            FROM dbo.JournalEntryLines jl
            WHERE jl.JournalEntryId = @OriginalJournalId
            FOR JSON PATH, INCLUDE_NULL_VALUES
        );

        IF (@LinesJson IS NULL OR LTRIM(RTRIM(@LinesJson)) = N'')
            THROW 50277, 'Original journal lines were not found.', 1;

        DECLARE @Journal TABLE
        (
            JournalEntryId BIGINT,
            JournalNumber NVARCHAR(30)
        );

        INSERT INTO @Journal (JournalEntryId, JournalNumber)
        EXEC dbo.usp_Journal_Create
            @JournalDate = @TransactionDate,
            @ReferenceNumber = @ReversalReference,
            @ReferenceType = N'CashBankReversal',
            @Description = @ReversalDescription,
            @LinesJson = @LinesJson,
            @CreatedBy = @UserId;

        DECLARE @JournalEntryId BIGINT;
        DECLARE @JournalNumber NVARCHAR(30);

        SELECT @JournalEntryId = JournalEntryId, @JournalNumber = JournalNumber FROM @Journal;

        DECLARE @Posted TABLE
        (
            JournalEntryId BIGINT,
            TotalDebit DECIMAL(18,2),
            TotalCredit DECIMAL(18,2)
        );

        INSERT INTO @Posted (JournalEntryId, TotalDebit, TotalCredit)
        EXEC dbo.usp_Journal_Post
            @JournalEntryId = @JournalEntryId,
            @ModifiedBy = @UserId;

        INSERT INTO dbo.CashBankTransactions
        (
            TransactionDate, TransactionType, Instrument, SourceType, ReferenceNumber,
            CashLedgerAccountId, BankAccountId, ContraLedgerAccountId, Amount,
            PaymentMode, ChequeOrInstrumentNo, Description, JournalEntryId, Status, CreatedBy
        )
        VALUES
        (
            @TransactionDate, N'Adjustment', @Instrument, @SourceType, @ReversalReference,
            @CashLedgerAccountId, @BankAccountId, @ContraLedgerAccountId, @Amount,
            @PaymentMode, @ChequeOrInstrumentNo, @ReversalDescription, @JournalEntryId, N'Posted', @UserId
        );

        DECLARE @ReversalTransactionId BIGINT = SCOPE_IDENTITY();

        UPDATE dbo.CashBankTransactions
        SET
            Status = N'Reversed',
            ReversedByTransactionId = @ReversalTransactionId
        WHERE CashBankTransactionId = @CashBankTransactionId
          AND Status = N'Posted';

        IF (@@ROWCOUNT = 0)
            THROW 50272, 'Transaction has already been reversed.', 1;

        IF (@CashLedgerAccountId IS NOT NULL)
        BEGIN
            IF EXISTS
            (
                SELECT 1
                FROM dbo.LedgerAccounts
                WHERE LedgerAccountId = @CashLedgerAccountId
                  AND CurrentBalance < 0
            )
                THROW 50275, 'Reversal would make the cash balance negative.', 1;
        END

        IF (@BankAccountId IS NOT NULL)
        BEGIN
            UPDATE b
            SET
                CurrentBalance = l.CurrentBalance,
                ModifiedBy = @UserId,
                ModifiedDate = SYSDATETIME()
            FROM dbo.BankAccounts b
            INNER JOIN dbo.LedgerAccounts l
                ON l.LedgerAccountId = b.LedgerAccountId
            WHERE b.BankAccountId = @BankAccountId;

            IF EXISTS (SELECT 1 FROM dbo.BankAccounts WHERE BankAccountId = @BankAccountId AND CurrentBalance < 0)
                THROW 50276, 'Reversal would make the bank account balance negative.', 1;
        END

        DECLARE @CashBalance DECIMAL(18,2);
        DECLARE @BankBalance DECIMAL(18,2);

        IF (@CashLedgerAccountId IS NOT NULL)
            SELECT @CashBalance = CurrentBalance
            FROM dbo.LedgerAccounts
            WHERE LedgerAccountId = @CashLedgerAccountId;

        IF (@BankAccountId IS NOT NULL)
            SELECT @BankBalance = CurrentBalance
            FROM dbo.BankAccounts
            WHERE BankAccountId = @BankAccountId;

        COMMIT TRANSACTION;

        SELECT
            @CashBankTransactionId AS OriginalTransactionId,
            @ReversalTransactionId AS ReversalTransactionId,
            @ReversalReference AS ReversalReferenceNumber,
            @JournalEntryId AS JournalEntryId,
            @JournalNumber AS JournalNumber,
            @Amount AS Amount,
            @CashBalance AS CashBalance,
            @BankBalance AS BankBalance;
    END TRY
    BEGIN CATCH
        IF (@@TRANCOUNT > 0)
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_CashBook_Get
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    IF (@FromDate IS NULL OR @ToDate IS NULL)
        THROW 50240, 'From date and to date are required.', 1;

    IF (@ToDate < @FromDate)
        THROW 50241, 'To date cannot be before from date.', 1;

    DECLARE @CashLedgerId INT;
    SELECT @CashLedgerId = LedgerAccountId
    FROM dbo.LedgerAccounts
    WHERE LedgerCode = N'1100'
      AND IsCashAccount = 1;

    IF (@CashLedgerId IS NULL)
        THROW 50211, 'Cash ledger 1100 was not found.', 1;

    DECLARE @OpeningBalance DECIMAL(18,2) = 0;

    SELECT @OpeningBalance = ISNULL(SUM(jl.DebitAmount - jl.CreditAmount), 0)
    FROM dbo.JournalEntryLines jl
    INNER JOIN dbo.JournalEntries je
        ON je.JournalEntryId = jl.JournalEntryId
    WHERE jl.LedgerAccountId = @CashLedgerId
      AND je.Status = N'Posted'
      AND je.JournalDate < @FromDate;

    ;WITH Lines AS
    (
        SELECT
            t.CashBankTransactionId,
            t.TransactionDate,
            t.ReferenceNumber,
            t.TransactionType,
            t.SourceType,
            contra.LedgerCode AS ContraLedgerCode,
            contra.LedgerName AS ContraLedgerName,
            ISNULL(jl.DebitAmount, 0) AS Receipt,
            ISNULL(jl.CreditAmount, 0) AS Payment,
            t.Description,
            t.JournalEntryId,
            t.Status,
            t.ReversedByTransactionId
        FROM dbo.CashBankTransactions t
        INNER JOIN dbo.JournalEntryLines jl
            ON jl.JournalEntryId = t.JournalEntryId
           AND jl.LedgerAccountId = @CashLedgerId
        INNER JOIN dbo.LedgerAccounts contra
            ON contra.LedgerAccountId = t.ContraLedgerAccountId
        WHERE t.TransactionDate >= @FromDate
          AND t.TransactionDate <= @ToDate
          AND t.Status IN (N'Posted', N'Reversed')
    ),
    Running AS
    (
        SELECT
            *,
            @OpeningBalance + SUM(Receipt - Payment) OVER (
                ORDER BY TransactionDate, CashBankTransactionId
                ROWS UNBOUNDED PRECEDING
            ) AS Balance
        FROM Lines
    )
    SELECT
        CashBankTransactionId,
        TransactionDate,
        ReferenceNumber,
        TransactionType,
        SourceType,
        ContraLedgerCode,
        ContraLedgerName,
        Receipt,
        Payment,
        Balance,
        Description,
        JournalEntryId,
        Status,
        ReversedByTransactionId
    FROM Running
    ORDER BY TransactionDate, CashBankTransactionId;

    DECLARE @TotalReceipts DECIMAL(18,2);
    DECLARE @TotalPayments DECIMAL(18,2);

    SELECT
        @TotalReceipts = ISNULL(SUM(jl.DebitAmount), 0),
        @TotalPayments = ISNULL(SUM(jl.CreditAmount), 0)
    FROM dbo.CashBankTransactions t
    INNER JOIN dbo.JournalEntryLines jl
        ON jl.JournalEntryId = t.JournalEntryId
       AND jl.LedgerAccountId = @CashLedgerId
    WHERE t.TransactionDate >= @FromDate
      AND t.TransactionDate <= @ToDate
      AND t.Status IN (N'Posted', N'Reversed');

    SELECT
        @FromDate AS FromDate,
        @ToDate AS ToDate,
        @OpeningBalance AS OpeningBalance,
        @TotalReceipts AS TotalReceipts,
        @TotalPayments AS TotalPayments,
        @OpeningBalance + @TotalReceipts - @TotalPayments AS ClosingBalance;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BankBook_Get
    @BankAccountId INT,
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    IF (@BankAccountId IS NULL)
        THROW 50225, 'Bank account is required.', 1;

    IF (@FromDate IS NULL OR @ToDate IS NULL)
        THROW 50240, 'From date and to date are required.', 1;

    IF (@ToDate < @FromDate)
        THROW 50241, 'To date cannot be before from date.', 1;

    DECLARE @BankLedgerId INT;
    SELECT @BankLedgerId = LedgerAccountId
    FROM dbo.BankAccounts
    WHERE BankAccountId = @BankAccountId;

    IF (@BankLedgerId IS NULL)
        THROW 50207, 'Bank account was not found.', 1;

    DECLARE @OpeningBalance DECIMAL(18,2) = 0;

    SELECT @OpeningBalance = ISNULL(SUM(jl.DebitAmount - jl.CreditAmount), 0)
    FROM dbo.JournalEntryLines jl
    INNER JOIN dbo.JournalEntries je
        ON je.JournalEntryId = jl.JournalEntryId
    WHERE jl.LedgerAccountId = @BankLedgerId
      AND je.Status = N'Posted'
      AND je.JournalDate < @FromDate;

    ;WITH Lines AS
    (
        SELECT
            t.CashBankTransactionId,
            t.TransactionDate,
            t.ReferenceNumber,
            t.TransactionType,
            t.SourceType,
            contra.LedgerCode AS ContraLedgerCode,
            contra.LedgerName AS ContraLedgerName,
            ISNULL(jl.DebitAmount, 0) AS Receipt,
            ISNULL(jl.CreditAmount, 0) AS Payment,
            t.Description,
            t.JournalEntryId,
            t.Status,
            t.ReversedByTransactionId
        FROM dbo.CashBankTransactions t
        INNER JOIN dbo.JournalEntryLines jl
            ON jl.JournalEntryId = t.JournalEntryId
           AND jl.LedgerAccountId = @BankLedgerId
        INNER JOIN dbo.LedgerAccounts contra
            ON contra.LedgerAccountId = t.ContraLedgerAccountId
        WHERE t.BankAccountId = @BankAccountId
          AND t.TransactionDate >= @FromDate
          AND t.TransactionDate <= @ToDate
          AND t.Status IN (N'Posted', N'Reversed')
    ),
    Running AS
    (
        SELECT
            *,
            @OpeningBalance + SUM(Receipt - Payment) OVER (
                ORDER BY TransactionDate, CashBankTransactionId
                ROWS UNBOUNDED PRECEDING
            ) AS Balance
        FROM Lines
    )
    SELECT
        CashBankTransactionId,
        TransactionDate,
        ReferenceNumber,
        TransactionType,
        SourceType,
        ContraLedgerCode,
        ContraLedgerName,
        Receipt,
        Payment,
        Balance,
        Description,
        JournalEntryId,
        Status,
        ReversedByTransactionId
    FROM Running
    ORDER BY TransactionDate, CashBankTransactionId;

    DECLARE @TotalReceipts DECIMAL(18,2);
    DECLARE @TotalPayments DECIMAL(18,2);

    SELECT
        @TotalReceipts = ISNULL(SUM(jl.DebitAmount), 0),
        @TotalPayments = ISNULL(SUM(jl.CreditAmount), 0)
    FROM dbo.CashBankTransactions t
    INNER JOIN dbo.JournalEntryLines jl
        ON jl.JournalEntryId = t.JournalEntryId
       AND jl.LedgerAccountId = @BankLedgerId
    WHERE t.BankAccountId = @BankAccountId
      AND t.TransactionDate >= @FromDate
      AND t.TransactionDate <= @ToDate
      AND t.Status IN (N'Posted', N'Reversed');

    SELECT
        @BankAccountId AS BankAccountId,
        @FromDate AS FromDate,
        @ToDate AS ToDate,
        @OpeningBalance AS OpeningBalance,
        @TotalReceipts AS TotalReceipts,
        @TotalPayments AS TotalPayments,
        @OpeningBalance + @TotalReceipts - @TotalPayments AS ClosingBalance;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_CashBankDailyClosing_Prepare
    @ClosingDate DATE,
    @Instrument NVARCHAR(10),
    @BankAccountId INT = NULL,
    @DeclaredClosingBalance DECIMAL(18,2),
    @PreparedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF (@ClosingDate IS NULL)
        THROW 50250, 'Closing date is required.', 1;

    IF (@Instrument NOT IN (N'Cash', N'Bank'))
        THROW 50221, 'Instrument must be Cash or Bank.', 1;

    IF (@DeclaredClosingBalance IS NULL OR @DeclaredClosingBalance < 0)
        THROW 50251, 'Declared closing balance cannot be negative.', 1;

    IF (@Instrument = N'Cash')
        SET @BankAccountId = NULL;
    ELSE IF (@BankAccountId IS NULL)
        THROW 50225, 'Bank account is required for a bank closing.', 1;

    DECLARE @ExistingId INT;
    DECLARE @ExistingStatus NVARCHAR(20);

    SELECT
        @ExistingId = CashBankDailyClosingId,
        @ExistingStatus = Status
    FROM dbo.CashBankDailyClosings
    WHERE ClosingDate = @ClosingDate
      AND Instrument = @Instrument
      AND ((@BankAccountId IS NULL AND BankAccountId IS NULL) OR BankAccountId = @BankAccountId);

    IF (@ExistingStatus = N'Finalized')
        THROW 50252, 'Finalized daily closings cannot be modified.', 1;

    DECLARE @LedgerId INT;

    IF (@Instrument = N'Cash')
    BEGIN
        SELECT @LedgerId = LedgerAccountId
        FROM dbo.LedgerAccounts
        WHERE LedgerCode = N'1100' AND IsCashAccount = 1;
    END
    ELSE
    BEGIN
        SELECT @LedgerId = LedgerAccountId
        FROM dbo.BankAccounts
        WHERE BankAccountId = @BankAccountId;

        IF (@LedgerId IS NULL)
            THROW 50207, 'Bank account was not found.', 1;
    END

    DECLARE @OpeningBalance DECIMAL(18,2) = 0;

    SELECT @OpeningBalance = ISNULL(SUM(jl.DebitAmount - jl.CreditAmount), 0)
    FROM dbo.JournalEntryLines jl
    INNER JOIN dbo.JournalEntries je
        ON je.JournalEntryId = jl.JournalEntryId
    WHERE jl.LedgerAccountId = @LedgerId
      AND je.Status = N'Posted'
      AND je.JournalDate < @ClosingDate;

    DECLARE @TotalReceipts DECIMAL(18,2);
    DECLARE @TotalPayments DECIMAL(18,2);

    SELECT
        @TotalReceipts = ISNULL(SUM(jl.DebitAmount), 0),
        @TotalPayments = ISNULL(SUM(jl.CreditAmount), 0)
    FROM dbo.CashBankTransactions t
    INNER JOIN dbo.JournalEntryLines jl
        ON jl.JournalEntryId = t.JournalEntryId
       AND jl.LedgerAccountId = @LedgerId
    WHERE t.TransactionDate = @ClosingDate
      AND t.Status IN (N'Posted', N'Reversed')
      AND (
            (@Instrument = N'Cash')
            OR (@Instrument = N'Bank' AND t.BankAccountId = @BankAccountId)
          );

    DECLARE @SystemClosing DECIMAL(18,2) = @OpeningBalance + @TotalReceipts - @TotalPayments;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF (@ExistingId IS NULL)
        BEGIN
            INSERT INTO dbo.CashBankDailyClosings
            (
                ClosingDate, Instrument, BankAccountId, OpeningBalance, TotalReceipts, TotalPayments,
                SystemClosingBalance, DeclaredClosingBalance, Status, PreparedBy, PreparedDate
            )
            VALUES
            (
                @ClosingDate, @Instrument, @BankAccountId, @OpeningBalance, @TotalReceipts, @TotalPayments,
                @SystemClosing, @DeclaredClosingBalance, N'Prepared', @PreparedBy, SYSDATETIME()
            );

            SET @ExistingId = SCOPE_IDENTITY();
        END
        ELSE
        BEGIN
            UPDATE dbo.CashBankDailyClosings
            SET
                OpeningBalance = @OpeningBalance,
                TotalReceipts = @TotalReceipts,
                TotalPayments = @TotalPayments,
                SystemClosingBalance = @SystemClosing,
                DeclaredClosingBalance = @DeclaredClosingBalance,
                Status = N'Prepared',
                PreparedBy = @PreparedBy,
                PreparedDate = SYSDATETIME()
            WHERE CashBankDailyClosingId = @ExistingId
              AND Status = N'Prepared';
        END

        COMMIT TRANSACTION;

        SELECT @ExistingId AS CashBankDailyClosingId, @SystemClosing AS SystemClosingBalance;
    END TRY
    BEGIN CATCH
        IF (@@TRANCOUNT > 0)
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO


/* --- from 041_Accounting_FinalizeClosingBalance.sql --- */
/* ============================================================
   Phase 4.2 - Daily closing finalize permission
   Database: PodupuSangam_New
   ============================================================ */




/* --- from 042_usp_CashBank_BookDetails.sql --- */
/* ============================================================
   Phase 4.2 - Cash Book / Bank Book transaction details
   Database: PodupuSangam_New
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.usp_CashBook_Get
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    IF (@FromDate IS NULL OR @ToDate IS NULL)
        THROW 50240, 'From date and to date are required.', 1;

    IF (@ToDate < @FromDate)
        THROW 50241, 'To date cannot be before from date.', 1;

    DECLARE @CashLedgerId INT;
    SELECT @CashLedgerId = LedgerAccountId
    FROM dbo.LedgerAccounts
    WHERE LedgerCode = N'1100'
      AND IsCashAccount = 1;

    IF (@CashLedgerId IS NULL)
        THROW 50211, 'Cash ledger 1100 was not found.', 1;

    DECLARE @OpeningBalance DECIMAL(18,2) = 0;

    SELECT @OpeningBalance = ISNULL(SUM(jl.DebitAmount - jl.CreditAmount), 0)
    FROM dbo.JournalEntryLines jl
    INNER JOIN dbo.JournalEntries je
        ON je.JournalEntryId = jl.JournalEntryId
    WHERE jl.LedgerAccountId = @CashLedgerId
      AND je.Status = N'Posted'
      AND je.JournalDate < @FromDate;

    ;WITH Lines AS
    (
        SELECT
            t.CashBankTransactionId,
            t.TransactionDate,
            t.ReferenceNumber,
            t.TransactionType,
            t.SourceType,
            t.Instrument,
            t.PaymentMode,
            t.ChequeOrInstrumentNo,
            contra.LedgerCode AS ContraLedgerCode,
            contra.LedgerName AS ContraLedgerName,
            ISNULL(jl.DebitAmount, 0) AS Receipt,
            ISNULL(jl.CreditAmount, 0) AS Payment,
            t.Description,
            t.JournalEntryId,
            t.Status,
            t.ReversedByTransactionId
        FROM dbo.CashBankTransactions t
        INNER JOIN dbo.JournalEntryLines jl
            ON jl.JournalEntryId = t.JournalEntryId
           AND jl.LedgerAccountId = @CashLedgerId
        INNER JOIN dbo.LedgerAccounts contra
            ON contra.LedgerAccountId = t.ContraLedgerAccountId
        WHERE t.TransactionDate >= @FromDate
          AND t.TransactionDate <= @ToDate
          AND t.Status IN (N'Posted', N'Reversed')
    ),
    Running AS
    (
        SELECT
            *,
            @OpeningBalance + SUM(Receipt - Payment) OVER (
                ORDER BY TransactionDate, CashBankTransactionId
                ROWS UNBOUNDED PRECEDING
            ) AS Balance
        FROM Lines
    )
    SELECT
        CashBankTransactionId,
        TransactionDate,
        ReferenceNumber,
        TransactionType,
        SourceType,
        Instrument,
        PaymentMode,
        ChequeOrInstrumentNo,
        ContraLedgerCode,
        ContraLedgerName,
        Receipt,
        Payment,
        Receipt + Payment AS Amount,
        CASE
            WHEN TransactionType = N'Transfer' AND Payment > 0 THEN N'Cash -> Bank'
            WHEN TransactionType = N'Transfer' AND Receipt > 0 THEN N'Bank -> Cash'
            WHEN Receipt > 0 THEN N'Debit'
            WHEN Payment > 0 THEN N'Credit'
            ELSE N''
        END AS Direction,
        Balance,
        Description,
        JournalEntryId,
        Status,
        ReversedByTransactionId
    FROM Running
    ORDER BY TransactionDate, CashBankTransactionId;

    DECLARE @TotalReceipts DECIMAL(18,2);
    DECLARE @TotalPayments DECIMAL(18,2);

    SELECT
        @TotalReceipts = ISNULL(SUM(jl.DebitAmount), 0),
        @TotalPayments = ISNULL(SUM(jl.CreditAmount), 0)
    FROM dbo.CashBankTransactions t
    INNER JOIN dbo.JournalEntryLines jl
        ON jl.JournalEntryId = t.JournalEntryId
       AND jl.LedgerAccountId = @CashLedgerId
    WHERE t.TransactionDate >= @FromDate
      AND t.TransactionDate <= @ToDate
      AND t.Status IN (N'Posted', N'Reversed');

    SELECT
        @FromDate AS FromDate,
        @ToDate AS ToDate,
        @OpeningBalance AS OpeningBalance,
        @TotalReceipts AS TotalReceipts,
        @TotalPayments AS TotalPayments,
        @OpeningBalance + @TotalReceipts - @TotalPayments AS ClosingBalance;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BankBook_Get
    @BankAccountId INT,
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    IF (@BankAccountId IS NULL)
        THROW 50225, 'Bank account is required.', 1;

    IF (@FromDate IS NULL OR @ToDate IS NULL)
        THROW 50240, 'From date and to date are required.', 1;

    IF (@ToDate < @FromDate)
        THROW 50241, 'To date cannot be before from date.', 1;

    DECLARE @BankLedgerId INT;
    SELECT @BankLedgerId = LedgerAccountId
    FROM dbo.BankAccounts
    WHERE BankAccountId = @BankAccountId;

    IF (@BankLedgerId IS NULL)
        THROW 50207, 'Bank account was not found.', 1;

    DECLARE @OpeningBalance DECIMAL(18,2) = 0;

    SELECT @OpeningBalance = ISNULL(SUM(jl.DebitAmount - jl.CreditAmount), 0)
    FROM dbo.JournalEntryLines jl
    INNER JOIN dbo.JournalEntries je
        ON je.JournalEntryId = jl.JournalEntryId
    WHERE jl.LedgerAccountId = @BankLedgerId
      AND je.Status = N'Posted'
      AND je.JournalDate < @FromDate;

    ;WITH Lines AS
    (
        SELECT
            t.CashBankTransactionId,
            t.TransactionDate,
            t.ReferenceNumber,
            t.TransactionType,
            t.SourceType,
            t.Instrument,
            t.PaymentMode,
            t.ChequeOrInstrumentNo,
            contra.LedgerCode AS ContraLedgerCode,
            contra.LedgerName AS ContraLedgerName,
            ISNULL(jl.DebitAmount, 0) AS Receipt,
            ISNULL(jl.CreditAmount, 0) AS Payment,
            t.Description,
            t.JournalEntryId,
            t.Status,
            t.ReversedByTransactionId
        FROM dbo.CashBankTransactions t
        INNER JOIN dbo.JournalEntryLines jl
            ON jl.JournalEntryId = t.JournalEntryId
           AND jl.LedgerAccountId = @BankLedgerId
        INNER JOIN dbo.LedgerAccounts contra
            ON contra.LedgerAccountId = t.ContraLedgerAccountId
        WHERE t.BankAccountId = @BankAccountId
          AND t.TransactionDate >= @FromDate
          AND t.TransactionDate <= @ToDate
          AND t.Status IN (N'Posted', N'Reversed')
    ),
    Running AS
    (
        SELECT
            *,
            @OpeningBalance + SUM(Receipt - Payment) OVER (
                ORDER BY TransactionDate, CashBankTransactionId
                ROWS UNBOUNDED PRECEDING
            ) AS Balance
        FROM Lines
    )
    SELECT
        CashBankTransactionId,
        TransactionDate,
        ReferenceNumber,
        TransactionType,
        SourceType,
        Instrument,
        PaymentMode,
        ChequeOrInstrumentNo,
        ContraLedgerCode,
        ContraLedgerName,
        Receipt,
        Payment,
        Receipt + Payment AS Amount,
        CASE
            WHEN TransactionType = N'Transfer' AND Receipt > 0 THEN N'Cash -> Bank'
            WHEN TransactionType = N'Transfer' AND Payment > 0 THEN N'Bank -> Cash'
            WHEN Receipt > 0 THEN N'Debit'
            WHEN Payment > 0 THEN N'Credit'
            ELSE N''
        END AS Direction,
        Balance,
        Description,
        JournalEntryId,
        Status,
        ReversedByTransactionId
    FROM Running
    ORDER BY TransactionDate, CashBankTransactionId;

    DECLARE @TotalReceipts DECIMAL(18,2);
    DECLARE @TotalPayments DECIMAL(18,2);

    SELECT
        @TotalReceipts = ISNULL(SUM(jl.DebitAmount), 0),
        @TotalPayments = ISNULL(SUM(jl.CreditAmount), 0)
    FROM dbo.CashBankTransactions t
    INNER JOIN dbo.JournalEntryLines jl
        ON jl.JournalEntryId = t.JournalEntryId
       AND jl.LedgerAccountId = @BankLedgerId
    WHERE t.BankAccountId = @BankAccountId
      AND t.TransactionDate >= @FromDate
      AND t.TransactionDate <= @ToDate
      AND t.Status IN (N'Posted', N'Reversed');

    SELECT
        @BankAccountId AS BankAccountId,
        @FromDate AS FromDate,
        @ToDate AS ToDate,
        @OpeningBalance AS OpeningBalance,
        @TotalReceipts AS TotalReceipts,
        @TotalPayments AS TotalPayments,
        @OpeningBalance + @TotalReceipts - @TotalPayments AS ClosingBalance;
END
GO


/* --- from 065_ExpenseLedgersAndListing.sql --- */
/* Expense listing + common expense ledger accounts (meeting, stationery). */
DECLARE @ExpenseGroup INT = (SELECT ChartOfAccountId FROM dbo.ChartOfAccounts WHERE AccountCode = N'5000');

IF (@ExpenseGroup IS NOT NULL)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.ChartOfAccounts WHERE AccountCode = N'5110')
        INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
        VALUES (N'5110', N'Meeting Expenses', N'Expense', @ExpenseGroup, N'Meeting and gathering costs', 52);

    IF NOT EXISTS (SELECT 1 FROM dbo.ChartOfAccounts WHERE AccountCode = N'5120')
        INSERT INTO dbo.ChartOfAccounts (AccountCode, AccountName, AccountType, ParentAccountId, Description, DisplayOrder)
        VALUES (N'5120', N'Stationery Expenses', N'Expense', @ExpenseGroup, N'Stationery and printing', 53);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.LedgerAccounts WHERE LedgerCode = N'5110')
    INSERT INTO dbo.LedgerAccounts
    (ChartOfAccountId, LedgerCode, LedgerName, OpeningBalanceType, IsControlAccount, IsCashAccount, IsBankAccount, IsMemberAccount)
    SELECT c.ChartOfAccountId, c.AccountCode, c.AccountName, N'Debit', 0, 0, 0, 0
    FROM dbo.ChartOfAccounts c
    WHERE c.AccountCode = N'5110';

IF NOT EXISTS (SELECT 1 FROM dbo.LedgerAccounts WHERE LedgerCode = N'5120')
    INSERT INTO dbo.LedgerAccounts
    (ChartOfAccountId, LedgerCode, LedgerName, OpeningBalanceType, IsControlAccount, IsCashAccount, IsBankAccount, IsMemberAccount)
    SELECT c.ChartOfAccountId, c.AccountCode, c.AccountName, N'Debit', 0, 0, 0, 0
    FROM dbo.ChartOfAccounts c
    WHERE c.AccountCode = N'5120';
GO

CREATE OR ALTER PROCEDURE dbo.usp_CashBank_GetExpenses
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    IF (@FromDate IS NULL OR @ToDate IS NULL)
        THROW 50250, 'From date and to date are required.', 1;

    IF (@ToDate < @FromDate)
        THROW 50251, 'To date cannot be before from date.', 1;

    SELECT
        t.CashBankTransactionId,
        t.TransactionDate,
        t.ReferenceNumber,
        t.Instrument,
        t.PaymentMode,
        t.Amount,
        t.Description,
        t.JournalEntryId,
        t.Status,
        contra.LedgerCode AS ExpenseLedgerCode,
        contra.LedgerName AS ExpenseLedgerName,
        CASE WHEN t.Instrument = N'Cash' THEN N'Cash' ELSE bank.BankName + N' ' + bank.AccountNumber END AS PaidFrom
    FROM dbo.CashBankTransactions t
    INNER JOIN dbo.LedgerAccounts contra
        ON contra.LedgerAccountId = t.ContraLedgerAccountId
    LEFT JOIN dbo.BankAccounts bank
        ON bank.BankAccountId = t.BankAccountId
    WHERE t.SourceType = N'Expense'
      AND t.TransactionType = N'Payment'
      AND t.TransactionDate >= @FromDate
      AND t.TransactionDate <= @ToDate
      AND t.Status IN (N'Posted', N'Reversed')
    ORDER BY t.TransactionDate DESC, t.CashBankTransactionId DESC;
END
GO

PRINT 'Expense ledgers and listing proc applied.';
GO




/* Resequence ChartOfAccountId and LedgerAccountId to 1..N (no gaps) after deletes.
   Backs up nothing — take a DB backup first. Updates all ledger FK references. */

SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.ChartOfAccounts', N'U') IS NULL
   OR OBJECT_ID(N'dbo.LedgerAccounts', N'U') IS NULL
BEGIN
    RAISERROR(N'ChartOfAccounts / LedgerAccounts not found. Run 017_Accounting.sql first.', 16, 1);
    RETURN;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.ChartOfAccounts)
   AND NOT EXISTS (SELECT 1 FROM dbo.LedgerAccounts)
BEGIN
    PRINT N'No chart or ledger rows — nothing to resequence.';
    RETURN;
END;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'tempdb..#CoaMap', N'U') IS NOT NULL DROP TABLE #CoaMap;
    IF OBJECT_ID(N'tempdb..#LedMap', N'U') IS NOT NULL DROP TABLE #LedMap;
    IF OBJECT_ID(N'tempdb..#CoaStage', N'U') IS NOT NULL DROP TABLE #CoaStage;
    IF OBJECT_ID(N'tempdb..#LedStage', N'U') IS NOT NULL DROP TABLE #LedStage;

    SELECT
        c.ChartOfAccountId AS OldId,
        ROW_NUMBER() OVER (ORDER BY c.DisplayOrder, c.AccountCode, c.ChartOfAccountId) AS NewId
    INTO #CoaMap
    FROM dbo.ChartOfAccounts c;

    SELECT
        l.LedgerAccountId AS OldId,
        ROW_NUMBER() OVER (ORDER BY l.LedgerCode, l.LedgerAccountId) AS NewId
    INTO #LedMap
    FROM dbo.LedgerAccounts l;

    SELECT
        m.NewId AS ChartOfAccountId,
        c.AccountCode,
        c.AccountName,
        c.AccountType,
        pm.NewId AS ParentAccountId,
        c.Description,
        c.IsActive,
        c.DisplayOrder,
        c.CreatedBy,
        c.CreatedDate,
        c.ModifiedBy,
        c.ModifiedDate
    INTO #CoaStage
    FROM dbo.ChartOfAccounts c
    INNER JOIN #CoaMap m ON m.OldId = c.ChartOfAccountId
    LEFT JOIN #CoaMap pm ON pm.OldId = c.ParentAccountId;

    SELECT
        lm.NewId AS LedgerAccountId,
        cm.NewId AS ChartOfAccountId,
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
    INTO #LedStage
    FROM dbo.LedgerAccounts l
    INNER JOIN #LedMap lm ON lm.OldId = l.LedgerAccountId
    INNER JOIN #CoaMap cm ON cm.OldId = l.ChartOfAccountId;

    /* Drop FKs that reference chart / ledger (recreated at end). */
    DECLARE @dropFk NVARCHAR(MAX) = N'';

    SELECT @dropFk += N'ALTER TABLE '
        + QUOTENAME(OBJECT_SCHEMA_NAME(fk.parent_object_id)) + N'.'
        + QUOTENAME(OBJECT_NAME(fk.parent_object_id))
        + N' DROP CONSTRAINT ' + QUOTENAME(fk.name) + N';' + CHAR(13)
    FROM sys.foreign_keys fk
    WHERE fk.referenced_object_id IN (
        OBJECT_ID(N'dbo.ChartOfAccounts'),
        OBJECT_ID(N'dbo.LedgerAccounts')
    );

    IF LEN(@dropFk) > 0
        EXEC sys.sp_executesql @dropFk;

    IF COL_LENGTH(N'dbo.JournalEntryLines', N'LedgerAccountId') IS NOT NULL
    BEGIN
        UPDATE jl
        SET jl.LedgerAccountId = lm.NewId
        FROM dbo.JournalEntryLines jl
        INNER JOIN #LedMap lm ON lm.OldId = jl.LedgerAccountId;
    END;

    IF OBJECT_ID(N'dbo.BankAccounts', N'U') IS NOT NULL
    BEGIN
        UPDATE b
        SET b.LedgerAccountId = lm.NewId
        FROM dbo.BankAccounts b
        INNER JOIN #LedMap lm ON lm.OldId = b.LedgerAccountId;
    END;

    IF OBJECT_ID(N'dbo.CashBankTransactions', N'U') IS NOT NULL
    BEGIN
        UPDATE t
        SET t.CashLedgerAccountId = clm.NewId
        FROM dbo.CashBankTransactions t
        INNER JOIN #LedMap clm ON clm.OldId = t.CashLedgerAccountId
        WHERE t.CashLedgerAccountId IS NOT NULL;

        UPDATE t
        SET t.ContraLedgerAccountId = lm.NewId
        FROM dbo.CashBankTransactions t
        INNER JOIN #LedMap lm ON lm.OldId = t.ContraLedgerAccountId;
    END;

    DELETE FROM dbo.LedgerAccounts;
    DELETE FROM dbo.ChartOfAccounts;

    SET IDENTITY_INSERT dbo.ChartOfAccounts ON;

    INSERT INTO dbo.ChartOfAccounts (
        ChartOfAccountId,
        AccountCode,
        AccountName,
        AccountType,
        ParentAccountId,
        Description,
        IsActive,
        DisplayOrder,
        CreatedBy,
        CreatedDate,
        ModifiedBy,
        ModifiedDate
    )
    SELECT
        ChartOfAccountId,
        AccountCode,
        AccountName,
        AccountType,
        ParentAccountId,
        Description,
        IsActive,
        DisplayOrder,
        CreatedBy,
        CreatedDate,
        ModifiedBy,
        ModifiedDate
    FROM #CoaStage
    ORDER BY ChartOfAccountId;

    SET IDENTITY_INSERT dbo.ChartOfAccounts OFF;

    DECLARE @CoaMax INT = (SELECT ISNULL(MAX(ChartOfAccountId), 0) FROM dbo.ChartOfAccounts);
    DBCC CHECKIDENT (N'dbo.ChartOfAccounts', RESEED, @CoaMax) WITH NO_INFOMSGS;

    SET IDENTITY_INSERT dbo.LedgerAccounts ON;

    INSERT INTO dbo.LedgerAccounts (
        LedgerAccountId,
        ChartOfAccountId,
        LedgerCode,
        LedgerName,
        OpeningBalance,
        OpeningBalanceType,
        CurrentBalance,
        IsControlAccount,
        IsCashAccount,
        IsBankAccount,
        IsMemberAccount,
        IsActive,
        CreatedBy,
        CreatedDate,
        ModifiedBy,
        ModifiedDate
    )
    SELECT
        LedgerAccountId,
        ChartOfAccountId,
        LedgerCode,
        LedgerName,
        OpeningBalance,
        OpeningBalanceType,
        CurrentBalance,
        IsControlAccount,
        IsCashAccount,
        IsBankAccount,
        IsMemberAccount,
        IsActive,
        CreatedBy,
        CreatedDate,
        ModifiedBy,
        ModifiedDate
    FROM #LedStage
    ORDER BY LedgerAccountId;

    SET IDENTITY_INSERT dbo.LedgerAccounts OFF;

    DECLARE @LedMax INT = (SELECT ISNULL(MAX(LedgerAccountId), 0) FROM dbo.LedgerAccounts);
    DBCC CHECKIDENT (N'dbo.LedgerAccounts', RESEED, @LedMax) WITH NO_INFOMSGS;

    IF NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ChartOfAccounts_Parent'
    )
    BEGIN
        ALTER TABLE dbo.ChartOfAccounts
            ADD CONSTRAINT FK_ChartOfAccounts_Parent FOREIGN KEY (ParentAccountId)
                REFERENCES dbo.ChartOfAccounts (ChartOfAccountId);
    END;

    IF NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_LedgerAccounts_ChartOfAccount'
    )
    BEGIN
        ALTER TABLE dbo.LedgerAccounts
            ADD CONSTRAINT FK_LedgerAccounts_ChartOfAccount FOREIGN KEY (ChartOfAccountId)
                REFERENCES dbo.ChartOfAccounts (ChartOfAccountId);
    END;

    IF OBJECT_ID(N'dbo.JournalEntryLines', N'U') IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_JournalEntryLines_Ledger')
    BEGIN
        ALTER TABLE dbo.JournalEntryLines
            ADD CONSTRAINT FK_JournalEntryLines_Ledger FOREIGN KEY (LedgerAccountId)
                REFERENCES dbo.LedgerAccounts (LedgerAccountId);
    END;

    IF OBJECT_ID(N'dbo.BankAccounts', N'U') IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_BankAccounts_LedgerAccount')
    BEGIN
        ALTER TABLE dbo.BankAccounts
            ADD CONSTRAINT FK_BankAccounts_LedgerAccount FOREIGN KEY (LedgerAccountId)
                REFERENCES dbo.LedgerAccounts (LedgerAccountId);
    END;

    IF OBJECT_ID(N'dbo.CashBankTransactions', N'U') IS NOT NULL
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_CashBankTransactions_CashLedger')
        BEGIN
            ALTER TABLE dbo.CashBankTransactions
                ADD CONSTRAINT FK_CashBankTransactions_CashLedger FOREIGN KEY (CashLedgerAccountId)
                    REFERENCES dbo.LedgerAccounts (LedgerAccountId);
        END;

        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_CashBankTransactions_ContraLedger')
        BEGIN
            ALTER TABLE dbo.CashBankTransactions
                ADD CONSTRAINT FK_CashBankTransactions_ContraLedger FOREIGN KEY (ContraLedgerAccountId)
                    REFERENCES dbo.LedgerAccounts (LedgerAccountId);
        END;

        IF OBJECT_ID(N'dbo.BankAccounts', N'U') IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_CashBankTransactions_BankAccount')
        BEGIN
            ALTER TABLE dbo.CashBankTransactions
                ADD CONSTRAINT FK_CashBankTransactions_BankAccount FOREIGN KEY (BankAccountId)
                    REFERENCES dbo.BankAccounts (BankAccountId);
        END;
    END;

    COMMIT TRANSACTION;

    PRINT N'ChartOfAccounts and LedgerAccounts IDs resequenced. Next identity: COA='
        + CAST(@CoaMax + 1 AS NVARCHAR(20)) + N', Ledger=' + CAST(@LedMax + 1 AS NVARCHAR(20)) + N'.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    DECLARE @Err NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(N'Resequence failed: %s', 16, 1, @Err);
END CATCH;
GO
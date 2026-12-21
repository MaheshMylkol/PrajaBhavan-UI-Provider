/* Run only if a failed 017 left no accounting tables (safe no-op when nothing exists). */

IF OBJECT_ID(N'dbo.BankReconciliations', N'U') IS NOT NULL
    DROP TABLE dbo.BankReconciliations;
GO
IF OBJECT_ID(N'dbo.CashBankDailyClosings', N'U') IS NOT NULL
    DROP TABLE dbo.CashBankDailyClosings;
GO
IF OBJECT_ID(N'dbo.CashBankTransactions', N'U') IS NOT NULL
    DROP TABLE dbo.CashBankTransactions;
GO
IF OBJECT_ID(N'dbo.BankAccounts', N'U') IS NOT NULL
    DROP TABLE dbo.BankAccounts;
GO
IF OBJECT_ID(N'dbo.JournalEntryLines', N'U') IS NOT NULL
    DROP TABLE dbo.JournalEntryLines;
GO
IF OBJECT_ID(N'dbo.JournalEntries', N'U') IS NOT NULL
    DROP TABLE dbo.JournalEntries;
GO
IF OBJECT_ID(N'dbo.LedgerAccounts', N'U') IS NOT NULL
    DROP TABLE dbo.LedgerAccounts;
GO
IF OBJECT_ID(N'dbo.ChartOfAccounts', N'U') IS NOT NULL
    DROP TABLE dbo.ChartOfAccounts;
GO
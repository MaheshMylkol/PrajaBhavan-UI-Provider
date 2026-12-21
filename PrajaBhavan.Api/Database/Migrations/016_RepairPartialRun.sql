/* Run once if 016 failed mid-way (Name column errors / ShutterId drop blocked by UQ_ShutterDocuments_Shutter_Type).
   Then re-run the full 016_ShutterTenanciesAndBilling.sql script. */

IF EXISTS (
    SELECT 1
    FROM sys.key_constraints
    WHERE name = N'UQ_ShutterDocuments_Shutter_Type'
        AND parent_object_id = OBJECT_ID(N'dbo.ShutterDocuments')
)
BEGIN
    ALTER TABLE dbo.ShutterDocuments DROP CONSTRAINT UQ_ShutterDocuments_Shutter_Type;
END;
GO

IF EXISTS (
    SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ShutterDocuments_Shutters'
)
BEGIN
    ALTER TABLE dbo.ShutterDocuments DROP CONSTRAINT FK_ShutterDocuments_Shutters;
END;
GO

IF COL_LENGTH(N'dbo.ShutterDocuments', N'ShutterId') IS NOT NULL
BEGIN
  /* Orphan docs without a tenancy cannot keep ShutterId — remove if tenancy link missing. */
    DELETE FROM dbo.ShutterDocuments WHERE ShutterTenancyId IS NULL;

    ALTER TABLE dbo.ShutterDocuments DROP COLUMN ShutterId;
END;
GO

IF COL_LENGTH(N'dbo.ShutterDocuments', N'ShutterTenancyId') IS NOT NULL
    AND NOT EXISTS (
        SELECT 1 FROM dbo.ShutterDocuments WHERE ShutterTenancyId IS NULL
    )
BEGIN
    ALTER TABLE dbo.ShutterDocuments ALTER COLUMN ShutterTenancyId INT NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ShutterDocuments_ShutterTenancies'
)
    AND COL_LENGTH(N'dbo.ShutterDocuments', N'ShutterTenancyId') IS NOT NULL
    AND NOT EXISTS (SELECT 1 FROM dbo.ShutterDocuments WHERE ShutterTenancyId IS NULL)
BEGIN
    ALTER TABLE dbo.ShutterDocuments
        ADD CONSTRAINT FK_ShutterDocuments_ShutterTenancies FOREIGN KEY (ShutterTenancyId)
            REFERENCES dbo.ShutterTenancies (ShutterTenancyId) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes WHERE name = N'UQ_ShutterDocuments_Tenancy_Type'
)
    AND COL_LENGTH(N'dbo.ShutterDocuments', N'ShutterTenancyId') IS NOT NULL
BEGIN
    CREATE UNIQUE INDEX UQ_ShutterDocuments_Tenancy_Type
        ON dbo.ShutterDocuments (ShutterTenancyId, DocumentType);
END;
GO
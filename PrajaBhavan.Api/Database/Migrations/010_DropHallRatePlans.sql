-- Pricing comes from package type configuration; hall rate plans are no longer used.

IF OBJECT_ID(N'dbo.usp_HallRatePlans_GetEffective', N'P') IS NOT NULL
BEGIN
    DROP PROCEDURE dbo.usp_HallRatePlans_GetEffective;
END;
GO

IF OBJECT_ID(N'dbo.HallRatePlans', N'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.HallRatePlans;
END;
GO
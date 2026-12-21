CREATE OR ALTER PROCEDURE dbo.usp_ShutterBillingSettings_List
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        b.ShutterFloorId,
        f.Name AS FloorName,
        b.RentDueDay,
        b.MaintenanceDueDay,
        b.LateFineMode,
        b.LateFineValue,
        b.LateFineAppliesTo,
        b.UpdatedUtc
    FROM dbo.ShutterFloors f
    INNER JOIN dbo.ShutterBillingSettings b ON b.ShutterFloorId = f.ShutterFloorId
    ORDER BY f.DisplayOrder, f.Name;
END;
GO
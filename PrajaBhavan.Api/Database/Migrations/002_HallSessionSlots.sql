-- Morning / Evening / FullDay session slots (max 2 events per day per hall)
IF COL_LENGTH(N'dbo.HallBookings', N'EventDate') IS NULL
BEGIN
    ALTER TABLE dbo.HallBookings ADD EventDate DATE NULL;
END

IF COL_LENGTH(N'dbo.HallBookings', N'SessionSlot') IS NULL
BEGIN
    ALTER TABLE dbo.HallBookings ADD SessionSlot NVARCHAR(20) NULL;
END
GO

UPDATE dbo.HallBookings
SET
    EventDate = COALESCE(EventDate, CAST(SWITCHOFFSET(CAST(EventStartUtc AS DATETIMEOFFSET), N'+05:30') AS DATE)),
    SessionSlot = COALESCE(SessionSlot, N'FullDay')
WHERE EventDate IS NULL OR SessionSlot IS NULL;
GO

ALTER TABLE dbo.HallBookings ALTER COLUMN EventDate DATE NOT NULL;
ALTER TABLE dbo.HallBookings ALTER COLUMN SessionSlot NVARCHAR(20) NOT NULL;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_HallBookings_Hall_EventDate'
      AND object_id = OBJECT_ID(N'dbo.HallBookings'))
BEGIN
    CREATE INDEX IX_HallBookings_Hall_EventDate
        ON dbo.HallBookings (FunctionHallId, EventDate);
END
GO
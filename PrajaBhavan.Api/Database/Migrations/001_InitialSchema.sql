-- Praja Bhavan Phase 1 schema
-- Run against a dedicated database, e.g. PrajaBhavan

IF OBJECT_ID(N'dbo.HallBookings', N'U') IS NOT NULL DROP TABLE dbo.HallBookings;
IF OBJECT_ID(N'dbo.FunctionHalls', N'U') IS NOT NULL DROP TABLE dbo.FunctionHalls;
GO

CREATE TABLE dbo.FunctionHalls
(
    FunctionHallId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_FunctionHalls PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Capacity INT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_FunctionHalls_IsActive DEFAULT (1),
    CreatedUtc DATETIME2(7) NOT NULL CONSTRAINT DF_FunctionHalls_CreatedUtc DEFAULT (SYSUTCDATETIME())
);

CREATE TABLE dbo.HallBookings
(
    HallBookingId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_HallBookings PRIMARY KEY,
    FunctionHallId INT NOT NULL,
    EventDate DATE NOT NULL,
    SessionSlot NVARCHAR(20) NOT NULL,
    EventStartUtc DATETIME2(7) NOT NULL,
    EventEndUtc DATETIME2(7) NOT NULL,
    BookingStatus NVARCHAR(50) NOT NULL CONSTRAINT DF_HallBookings_Status DEFAULT (N'Confirmed'),
    IsMemberBooking BIT NOT NULL,
    GuestName NVARCHAR(200) NULL,
    GuestMobile NVARCHAR(20) NULL,
    PodupuMemberId INT NULL,
    AccountNumber INT NULL,
    MemberName NVARCHAR(200) NULL,
    MembershipTypeAtBooking NVARCHAR(50) NULL,
    MemberStatusAtBooking NVARCHAR(50) NULL,
    MembershipStatusAtBooking NVARCHAR(50) NULL,
    ConcessionApplied BIT NOT NULL,
    ConcessionReasonCode NVARCHAR(50) NULL,
    StandardAmount DECIMAL(18, 2) NOT NULL,
    ChargedAmount DECIMAL(18, 2) NOT NULL,
    PricingDate DATE NOT NULL,
    CreatedUtc DATETIME2(7) NOT NULL CONSTRAINT DF_HallBookings_CreatedUtc DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT FK_HallBookings_FunctionHalls FOREIGN KEY (FunctionHallId)
        REFERENCES dbo.FunctionHalls (FunctionHallId),
    CONSTRAINT CK_HallBookings_EventRange CHECK (EventEndUtc > EventStartUtc)
);

CREATE INDEX IX_HallBookings_Hall_EventStart
    ON dbo.HallBookings (FunctionHallId, EventStartUtc);

GO

INSERT INTO dbo.FunctionHalls (Name, Capacity, IsActive)
VALUES (N'Praja Bhavan', 500, 1);

GO
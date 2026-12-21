-- Rename default function hall display name to Praja Bhavan
UPDATE dbo.FunctionHalls
SET Name = N'Praja Bhavan'
WHERE Name = N'Main Function Hall';
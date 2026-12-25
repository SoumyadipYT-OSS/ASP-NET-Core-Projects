USE CalculatorDB;

SELECT
    COLUMN_NAME,
    DATA_TYPE,
    DATETIME_PRECISION,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'dbo'
  AND TABLE_NAME = 'CalculationHistory';


-- Adding 'function_dt' column
ALTER TABLE dbo.CalculationHistory
ADD function_dt DATETIME2(7) NOT NULL
    CONSTRAINT DF_CalculationHistory_function_dt
    DEFAULT SYSUTCDATETIME();


-- Adding UNIQUE Constraint
ALTER TABLE dbo.CalculationHistory
ADD CONSTRAINT UQ_CalculationHistory_function_dt
UNIQUE (function_dt);
GO

--




/*

SELECT * FROM dbo.CalculationHistory
USE CalculatorDB;
GO

BEGIN TRANSACTION;

UPDATE dbo.CalculationHistory
SET function_dt = DATEADD(MINUTE, 1, function_dt)
WHERE CalculationID = '576EC4D33927A59F3D3A8D68EA92AD73';

-- Verify updated timestamp
SELECT CalculationID, function_dt
FROM dbo.CalculationHistory
WHERE CalculationID = '576EC4D33927A59F3D3A8D68EA92AD73';

-- COMMIT TRANSACTION;      -- after updating timestamp, if it is correct use this command
-- ROLLBACK TRANSACTION;    -- after updating timestamp, if it is not correct use this command
*/
USE CalculatorDB

-- Verify tables
SELECT
    name,
    create_date
FROM sys.tables
WHERE name = 'CalculationHistory'
  AND schema_id = SCHEMA_ID('dbo');


SELECT
    name,
    create_date
FROM sys.tables
WHERE name = 'calculate_log'
  AND schema_id = SCHEMA_ID('dbo');
  GO
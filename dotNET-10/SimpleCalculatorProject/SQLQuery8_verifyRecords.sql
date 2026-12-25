USE CalculatorDB;
GO

SELECT
    ch.CalculationID,
    ch.FirstVal,
    ch.OperationIcon,
    ch.SecondVal,
    ch.Result,
    ch.Exception,
    ch.function_dt,
    cl.log_id,
    cl.log_dt,
    cl.log_level,
    cl.log_message
FROM dbo.CalculationHistory AS ch
LEFT JOIN dbo.calculate_log AS cl
    ON ch.CalculationID = cl.CalculationID
ORDER BY ch.function_dt DESC;
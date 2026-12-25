USE CalculatorDB;
GO

CREATE TABLE dbo.calculate_log
(
    log_id BIGINT IDENTITY(1,1) PRIMARY KEY,

    CalculationID VARCHAR(32) NOT NULL,

    log_dt DATETIME2(7) NOT NULL
        DEFAULT SYSUTCDATETIME(),

    log_level VARCHAR(20) NOT NULL,

    log_message NVARCHAR(MAX) NOT NULL,

    CONSTRAINT FK_calculate_log_CalculationHistory
        FOREIGN KEY (CalculationID)
        REFERENCES dbo.CalculationHistory(CalculationID)
);
GO
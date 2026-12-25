USE CalculatorDB;
GO

CREATE TABLE [dbo].[CalculationHistory]
(
    CalculationID VARCHAR(32) NOT NULL PRIMARY KEY,

    FirstVal BIGINT NOT NULL,

    OperationIcon NCHAR(1) NOT NULL,

    OperationName VARCHAR(20) NOT NULL,

    SecondVal BIGINT NOT NULL,

    Result BIGINT NULL,

    Exception NVARCHAR(MAX) NULL
);
GO
using System.Data.Odbc;
using CalcApi.Data;
using CalcApi.Models;
using System.Globalization;

namespace CalcApi.Repositories;

public sealed class CalculationRepository(
    OdbcConnectionFactory connectionFactory,
    ILogger<CalculationRepository> logger
) : ICalculationRepository
{
    public void SaveCalculationWithLog(
        CalculationHistory calculation,
        CalculateLog log)
    {
        using var connection =
            connectionFactory.CreateConnection();

        connection.Open();

        using var transaction =
            connection.BeginTransaction();

        try
        {
            InsertCalculation(
                connection,
                transaction,
                calculation);

            InsertLog(
                connection,
                transaction,
                log);

            transaction.Commit();
        }
        catch (Exception ex)
        {
            try
            {
                transaction.Rollback();
            }
            catch (Exception rollbackEx)
            {
                logger.LogError(
                    rollbackEx,
                    "Transaction rollback failed for {CalculationID}",
                    calculation.CalculationID);
            }

            logger.LogError(
                ex,
                "Database transaction failed for {CalculationID}",
                calculation.CalculationID);

            throw;
        }
    }

    private static void InsertCalculation(
        OdbcConnection connection,
        OdbcTransaction transaction,
        CalculationHistory calculation)
    {
        const string sql = """
            INSERT INTO dbo.CalculationHistory
            (
                CalculationID,
                FirstVal,
                OperationIcon,
                OperationName,
                SecondVal,
                Result,
                Exception,
                function_dt
            )
            VALUES
            (
                ?, ?, ?, ?, ?, ?, ?,
                CONVERT(DATETIME2(7), ?, 126)
            );
            """;

        using var command =
            new OdbcCommand(sql, connection, transaction);

        command.Parameters.Add(
            "CalculationID",
            OdbcType.VarChar,
            32
        ).Value = calculation.CalculationID;

        command.Parameters.Add(
            "FirstVal",
            OdbcType.BigInt
        ).Value = calculation.FirstVal;

        command.Parameters.Add(
            "OperationIcon",
            OdbcType.NChar,
            1
        ).Value = calculation.OperationIcon.ToString();

        command.Parameters.Add(
            "OperationName",
            OdbcType.VarChar,
            20
        ).Value = calculation.OperationName;

        command.Parameters.Add(
            "SecondVal",
            OdbcType.BigInt
        ).Value = calculation.SecondVal;

        command.Parameters.Add(
            "Result",
            OdbcType.BigInt
        ).Value = calculation.Result is long result
            ? result
            : DBNull.Value;

        command.Parameters.Add(
            "Exception",
            OdbcType.NVarChar
        ).Value = calculation.Exception is string exception
            ? exception
            : DBNull.Value;

        command.Parameters.Add("function_dt", OdbcType.VarChar, 27)
            .Value = calculation.FunctionDt.ToUniversalTime()
            .ToString("yyyy-MM-ddTHH:mm:ss.fffffff", CultureInfo.InvariantCulture);

        command.ExecuteNonQuery();
    }

    private static void InsertLog(
        OdbcConnection connection,
        OdbcTransaction transaction,
        CalculateLog log)
    {
        const string sql = """
             INSERT INTO dbo.calculate_log
             (
                 CalculationID,
                 log_dt,
                 log_level,
                 log_message
             )
             VALUES
             (
                 ?,
                 CONVERT(DATETIME2(7), ?, 126),
                 ?,
                 ?
             );
             """;

        using var command =
            new OdbcCommand(sql, connection, transaction);

        command.Parameters.Add(
            "CalculationID",
            OdbcType.VarChar,
            32
        ).Value = log.CalculationID;

        command.Parameters.Add("log_dt", OdbcType.VarChar, 27)
            .Value = log.LogDt.ToUniversalTime()
            .ToString("yyyy-MM-ddTHH:mm:ss.fffffff", CultureInfo.InvariantCulture);

        command.Parameters.Add(
            "log_level",
            OdbcType.VarChar,
            20
        ).Value = log.LogLevel;

        command.Parameters.Add(
            "log_message",
            OdbcType.NVarChar
        ).Value = log.LogMessage;

        command.ExecuteNonQuery();
    }
}
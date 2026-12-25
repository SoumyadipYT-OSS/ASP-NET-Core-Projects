using System.Security.Cryptography;
using CalcApi.DTOs;
using CalcApi.Models;
using CalcApi.Repositories;

namespace CalcApi.Services;

public sealed class CalculatorService(
    ICalculationRepository repository,
    ILogger<CalculatorService> logger
) : ICalculatorService
{
    public CalculationResponse Calculate(
        CalculationRequest request)
    {
        var calculation = new CalculationHistory
        {
            CalculationID = Convert.ToHexString(
                RandomNumberGenerator.GetBytes(16)),

            FirstVal = request.FirstVal,

            SecondVal = request.SecondVal,

            OperationIcon = request.OperationIcon,

            OperationName = GetOperationName(
                request.OperationIcon),

            FunctionDt = DateTime.UtcNow
        };

        string logLevel;
        string logMessage;

        try
        {
            calculation.Result = request.OperationIcon switch
            {
                '+' => checked(
                    request.FirstVal + request.SecondVal),

                '-' => checked(
                    request.FirstVal - request.SecondVal),

                '×' => checked(
                    request.FirstVal * request.SecondVal),

                '÷' => checked(
                    request.FirstVal / request.SecondVal),

                _ => throw new ArgumentException(
                    "Invalid arithmetic operation.")
            };

            logLevel = "INFO";

            logMessage =
                $"{calculation.OperationName} completed successfully.";

            logger.LogInformation(
                "Calculation {CalculationID} completed successfully.",
                calculation.CalculationID);
        }
        catch (Exception ex) when (
            ex is DivideByZeroException
            or OverflowException
            or ArgumentException)
        {
            calculation.Result = null;

            calculation.Exception = ex.ToString();

            logLevel = "ERROR";

            logMessage = ex.Message;

            logger.LogWarning(
                ex,
                "Calculation {CalculationID} failed.",
                calculation.CalculationID);
        }

        var log = new CalculateLog
        {
            CalculationID = calculation.CalculationID,

            LogDt = DateTime.UtcNow,

            LogLevel = logLevel,

            LogMessage = logMessage
        };

        repository.SaveCalculationWithLog(
            calculation,
            log);

        return new CalculationResponse(
            calculation.CalculationID,
            calculation.Result,
            calculation.Exception);
    }

    private static string GetOperationName(char operation)
    {
        return operation switch
        {
            '+' => "Add",
            '-' => "Subtract",
            '×' => "Multiply",
            '÷' => "Divide",
            _ => "Unknown"
        };
    }
}
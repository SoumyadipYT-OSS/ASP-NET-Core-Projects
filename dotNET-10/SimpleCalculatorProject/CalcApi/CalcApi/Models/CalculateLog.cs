namespace CalcApi.Models;

public sealed class CalculateLog
{
    public long LogId { get; set; }

    public string CalculationID { get; set; } = string.Empty;

    public DateTime LogDt { get; set; }

    public string LogLevel { get; set; } = string.Empty;

    public string LogMessage { get; set; } = string.Empty;
}
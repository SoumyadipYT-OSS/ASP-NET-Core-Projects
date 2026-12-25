namespace CalcApi.Models;

public sealed class CalculationHistory
{
    public string CalculationID { get; set; } = string.Empty;

    public long FirstVal { get; set; }

    public char OperationIcon { get; set; }

    public string OperationName { get; set; } = string.Empty;

    public long SecondVal { get; set; }

    public long? Result { get; set; }

    public string? Exception { get; set; }
    public DateTime FunctionDt { get; set; }
}
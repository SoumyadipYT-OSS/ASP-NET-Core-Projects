namespace CalcApi.DTOs;

public sealed record CalculationRequest(
    long FirstVal,
    long SecondVal,
    char OperationIcon
);
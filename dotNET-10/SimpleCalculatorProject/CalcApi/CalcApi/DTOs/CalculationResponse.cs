namespace CalcApi.DTOs;

public sealed record CalculationResponse(
    string CalculationID,
    long? Result,
    string? Exception
);

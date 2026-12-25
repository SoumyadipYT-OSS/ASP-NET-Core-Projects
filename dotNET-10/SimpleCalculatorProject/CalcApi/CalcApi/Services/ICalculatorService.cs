using CalcApi.DTOs;

namespace CalcApi.Services;

public interface ICalculatorService
{
    CalculationResponse Calculate(
        CalculationRequest request);
}
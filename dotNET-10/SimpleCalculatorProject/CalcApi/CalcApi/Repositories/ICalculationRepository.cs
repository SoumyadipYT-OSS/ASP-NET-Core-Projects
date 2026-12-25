using CalcApi.Models;

namespace CalcApi.Repositories;

public interface ICalculationRepository
{
    void SaveCalculationWithLog(
        CalculationHistory calculation,
        CalculateLog log);
}
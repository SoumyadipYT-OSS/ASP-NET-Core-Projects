using CalcApi.DTOs;
using CalcApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalcApi.Controllers;


[ApiController]
[Route("api/[controller]")]
public sealed class CalculatorController(
    ICalculatorService calculatorService
) : ControllerBase
{
    [HttpPost("calculate")]
    public ActionResult<CalculationResponse> Calculate(
        [FromBody] CalculationRequest request)
    {
        var response = calculatorService.Calculate(request);

        if (response.Exception is not null)
        {
            return BadRequest(new
            {
                response.CalculationID,
                response.Result,
                Error = "Calculation failed. Check the input values."
            });
        }

        return Ok(response);
    }
}
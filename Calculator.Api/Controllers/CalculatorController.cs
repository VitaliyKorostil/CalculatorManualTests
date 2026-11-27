using Calculator.Api.Models;
using Calculator.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Calculator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CalculatorController : ControllerBase
{
    private readonly ICalculatorService _calculator;

    public CalculatorController(ICalculatorService calculator)
    {
        _calculator = calculator;
    }

    [HttpPost("calculate")]
    [ProducesResponseType(typeof(CalculateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public ActionResult<CalculateResponse> Calculate([FromBody] CalculateRequest? request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Operation))
        {
            return BadRequest(new ErrorResponse("A valid operation is required."));
        }

        try
        {
            var result = _calculator.Calculate(request.Operation, request.A, request.B);
            return Ok(new CalculateResponse(result));
        }
        catch (DivideByZeroException exception)
        {
            return BadRequest(new ErrorResponse(exception.Message));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new ErrorResponse(exception.Message));
        }
    }
}

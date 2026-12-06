using Calculator.Models;
using Calculator.Parsing;
using Calculator.Service;
using Microsoft.AspNetCore.Mvc;

namespace Calculator.Controller;

[ApiController]
[Route("[controller]")]
public class CalculatorController : ControllerBase
{
    private readonly CalculatorService _calculatorService;
    private readonly XmlRequestParser _xmlParser;
    private readonly JsonRequestParser _jsonParser;

    public CalculatorController(
        CalculatorService calculatorService,
        XmlRequestParser xmlParser,
        JsonRequestParser jsonParser)
    {
        _calculatorService = calculatorService;
        _xmlParser = xmlParser;
        _jsonParser = jsonParser;
    }

    [HttpPost("calculate")]
    [Produces("application/xml")]
    public async Task<IActionResult> Calculate()
    {
        using var reader = new StreamReader(Request.Body);
        string input = await reader.ReadToEndAsync();

        try
        {
            Operation operation;

            if (Request.ContentType?.StartsWith("application/xml") == true)
            {
                operation = _xmlParser.Parse(input);
            }
            else if (Request.ContentType?.StartsWith("application/json") == true)
            {
                operation = _jsonParser.Parse(input);
            }
            else
            {
                return StatusCode(415);
            }

            double result = _calculatorService.Calculate(operation);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
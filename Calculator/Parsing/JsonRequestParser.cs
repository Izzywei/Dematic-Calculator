using System.Globalization;
using System.Text.Json;
using Calculator.Models;

namespace Calculator.Parsing;

public class JsonRequestParser
{
    private readonly InputFormatOptions _format;

    public JsonRequestParser(InputFormatOptions format)
    {
        _format = format;
    }
    public Operation Parse(string json)
    {
        using var document = JsonDocument.Parse(json);

        var operation = document.RootElement
            .GetProperty(_format.RootName)
            .GetProperty(_format.OperationName);

        return ParseOperation(operation);
    }

    private Operation ParseOperation(JsonElement element)
    {
        var operation = new Operation
        {
            Id = element.GetProperty("@ID").GetString()
                ?? throw new ArgumentException("Operation ID is required."),

            Value = element.GetProperty(_format.ValueName)
                .EnumerateArray()
                .Select(value => double.Parse(
                    value.ToString(),
                    CultureInfo.InvariantCulture))
                .ToList()
        };

        if (element.TryGetProperty(_format.OperationName, out var child))
        {
            operation.Operations.Add(ParseOperation(child));
        }

        return operation;
    }
}
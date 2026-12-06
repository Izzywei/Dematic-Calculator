using Calculator.Parsing;
using Calculator.Service;
using Xunit;

namespace Calculator.Tests;

public class InputValidateTests
{
    // Test for the XmlRequestParser with nested operations
    [Fact]
    public void Test1()
    {
        string xml = """
            <Maths>
                <Operation ID="Plus">
                    <Value>2</Value>
                    <Value>3</Value>
                    <Operation ID="Multiplication">
                        <Value>4</Value>
                        <Value>5</Value>
                    </Operation>
                </Operation>
            </Maths>
            """;

        var parser = new XmlRequestParser(new InputFormatOptions());

        var result = parser.Parse(xml);

        Assert.Equal("Plus", result.Id);
        Assert.Equal(new double[] { 2, 3 }, result.Value);

        var child = Assert.Single(result.Operations);

        Assert.Equal("Multiplication", child.Id);
        Assert.Equal(new double[] { 4, 5 }, child.Value);
    }
    
    [Fact]
    // Test for the JsonRequestParser with nested operations
    public void Test2()
    {
        string json = """
        {
          "Maths": {
            "Operation": {
              "@ID": "Plus",
              "Value": ["2", "3"],
              "Operation": {
                "@ID": "Multiplication",
                "Value": ["4", "5"]
              }
            }
          }
        }
        """;

        var parser = new JsonRequestParser(new InputFormatOptions());
        var service = new CalculatorService();

        var operation = parser.Parse(json);
        double result = service.Calculate(operation);

        Assert.Equal(25, result);
    }
}
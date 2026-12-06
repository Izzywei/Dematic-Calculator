using Xunit;
using Calculator.Service;

namespace Calculator.Tests;

public class CalculatorServiceTests
{
    // Test for the Calculate method with two values
    [Fact]
    public void Test1()
    {
        var service = new CalculatorService();
        var result = service.Calculate("Plus", 5, 3);
        Assert.Equal(8, result);
    }
    [Fact]
    // Test for the Calculate method with a list of values
    public void Test2()
    {

        var service = new CalculatorService();

        var operation = new Calculator.Models.Operation
        {
            Id = "Plus",
            Value = new List<double> { 2, 3, 4 }
        };

        double result = service.Calculate(operation);

        Assert.Equal(9, result);
    }
    // Test for the Calculate method with nested operations
    [Fact]
    public void Test3()
    {
        var service = new CalculatorService();

        var operation = new Calculator.Models.Operation
        {
            Id = "Multiplication",
            Value = new List<double>(),
            Operations = new List<Calculator.Models.Operation>
            {
                new()
                {
                    Id = "Plus",
                    Value = new List<double> { 2, 3 }
                },
                new()
                {
                    Id = "Plus",
                    Value = new List<double> { 4, 5 }
                }
            }
        };

        double result = service.Calculate(operation);

        Assert.Equal(45, result);
    }
    
}

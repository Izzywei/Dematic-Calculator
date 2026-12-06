namespace Calculator.Models;

public class Operation
{
    public string Id { get; set; }  = string.Empty;
    public List<double> Value { get; set; } = new();

    public List<Operation> Operations { get; set; } = new();


}
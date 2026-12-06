namespace Calculator.OperationActions;

public abstract class MathOperation : IMathOperation
{
    public abstract string Id { get; }
    public abstract double Calculate(double a, double b);
    public static IMathOperation GetOperation(string operation)
    {
        return operation switch
        {
            "Plus" => new Add(),
            "Subtract" => new Subtract(),
            "Multiplication" => new Multiple(),
            "Divide" => new Divide(),
            _ => throw new ArgumentException("Invalid operation")
        };
    }

    public void PrintLog()
    {
        Console.WriteLine("Calculating operation...");
    }

}
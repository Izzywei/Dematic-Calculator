namespace Calculator.OperationActions
{
    public interface IMathOperation
    {
        string Id { get; }
        double Calculate(double a, double b);
    }
}

namespace Calculator.OperationActions
{
    public class Divide: MathOperation
    {   
        public override string Id => "Division";
        public override double Calculate(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }
            return a / b ;

        }
    }
}
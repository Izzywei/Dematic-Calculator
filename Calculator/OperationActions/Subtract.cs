
namespace Calculator.OperationActions
{
    public class Subtract: MathOperation
    {   
        public override string Id => "Subtraction";
        public override double Calculate(double a, double b)
        {
            return a - b ;
        }
    }
}
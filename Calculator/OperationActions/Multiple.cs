
namespace Calculator.OperationActions
{
    public class Multiple: MathOperation
    {   
        public override string Id => "Multiplication";
        public override double Calculate(double a, double b)
        {
            return a * b ;
        }
    }
}
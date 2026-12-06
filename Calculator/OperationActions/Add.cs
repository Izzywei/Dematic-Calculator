
namespace Calculator.OperationActions
{
    public class Add: MathOperation
    {   
        public override string Id => "Plus";
        public override double Calculate(double a, double b)
        {
            return a + b ;
        }
    }
}
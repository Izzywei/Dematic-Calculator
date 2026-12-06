using Calculator.OperationActions;
using Calculator.Models;

namespace Calculator.Service
{
    public class CalculatorService
    {
        private readonly List<IMathOperation> _operations;

        public CalculatorService()
        {
            _operations = new List<IMathOperation>
            {
                new Add(),
                new Subtract(),
                new Multiple(),
                new Divide()
            };
        }

        public double Calculate(string operationId, double a, double b)
        {
            var operation = _operations.FirstOrDefault(op => op.Id == operationId);
            if (operation == null)
            {
                throw new InvalidOperationException($"Operation '{operationId}' not found.");
            }
            return operation.Calculate(a, b);
        }
        public double Calculate(Operation operation)
        {
            var values = new List<double>(operation.Value);

            foreach (var child in operation.Operations)
            {
                values.Add(Calculate(child));
            }



            double result = values[0];

            for (int i = 1; i < values.Count; i++)
            {
                result = Calculate(
                    operation.Id,
                    result,
                    values[i]);
            }

            return result;
        }
    }
}
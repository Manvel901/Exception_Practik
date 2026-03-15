namespace ExceptionPractik
{
    /*Доработайте реализацию калькулятора разработав собственные типы ошибок.
        CalculatorDivideByZeroException
        CalculateOperationCauseOverflowException*/

    /*В прошлой лекции мы реализовали метод CancelLast позволяющий отменить любое сделанное действие. 
     * Реализуйте класс - список, описывающий последовательность действий приведших исключению. 
     * Очевидно что класс калькулятора должен быть доработан чтобы хранить не только информацию необходимую 
     * нам для отмены но и информацию о самом действии.
     * Продумайте как лучше это реализовать. */
    internal class Program
    {
        static void SomeBodyMethod(object sender, EventArgs e)
        {
            Console.WriteLine($"results = {((Calculator)sender).Results}");
        }

        static void Execute(Action<int > action, int value)
        {
            try
            {
                action.Invoke(value);
            }
            catch (CalculatorDivideByZeroException ex)
            {
                Console.WriteLine(ex);
            }
            catch (CalculateOperationCauseOverflowException ex)
            {
                Console.WriteLine(ex);
            }
        }

        static void Main(string[] args)
        {
            ICalc res = new Calculator();
            res.GotResults += SomeBodyMethod;

            Execute(res.Sum, int.MaxValue);
            Execute(res.Sum, int.MaxValue);
            Execute(res.Multiply, 3);
            Execute(res.Divide, 0);

            
        }
    }
}

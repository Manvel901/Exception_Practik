using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionPractik
{
    internal class Calculator : ICalc
    {
        public event EventHandler<EventArgs> GotResults;

        public int Results = 0;
        public Stack<int> ResultsStack = new Stack<int>();
        public Stack<CancelLastLog>? CancelLastLog = new Stack<CancelLastLog>(); 

        public void CancelLast()
        {
            if (ResultsStack.Count>0)
            {
             Results = ResultsStack.Pop();
             RayseShow();
                
            }
        }

        public void Divide(int value)
        {
            if (value==0)
            {
                CancelLastLog.Push(new CancelLastLog(CancelLog.Divide, value));
                throw new CalculatorDivideByZeroException("Нельзя делить на 0!!!", CancelLastLog);
            }
            ResultsStack.Push(Results);
            Results /= value;
            RayseShow();
        }

        public void Multiply(int value)
        {
            long temp = Results*value;
            if (temp>int.MaxValue)
            {
                CancelLastLog.Push(new CancelLastLog(CancelLog.Multiply, value));
                throw new CalculateOperationCauseOverflowException("Переполнение", CancelLastLog);
            }
            ResultsStack.Push(Results);
            Results *= value;
            RayseShow();
        }

        public void Substruct(int value)
        {
            long temp = Results - value;
            if (temp < int.MinValue)
            {
                CancelLastLog.Push(new CancelLastLog(CancelLog.Substruct, value));
                throw new CalculateOperationCauseOverflowException("Переполнение", CancelLastLog);
            }
            ResultsStack.Push(Results);
            Results -= value;
            RayseShow();
        }

        public void Sum(int value)
        {
            ulong temp =(ulong)(Results + value);
            if (temp > int.MaxValue)
            {
                CancelLastLog.Push(new CancelLastLog(CancelLog.Sum, value));
                throw new CalculateOperationCauseOverflowException("Переполнение", CancelLastLog);
            }
            ResultsStack.Push(Results);
            Results += value;
            RayseShow();

            
        }
        private void RayseShow()
        {
            GotResults.Invoke(this, new EventArgs());
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionPractik
{
    internal class CalcukatorException:Exception
    {
        public CalcukatorException(string msg, Stack<CancelLastLog> lastLog) 
        {
            LastLog = lastLog;
        }
        public CalcukatorException(string msg, Exception ex) : base(msg, ex)
        {
            
        }
        public CalcukatorException(string msg) : base(msg)
        {

        }

        public override string ToString()
        {
            return Message + ":" +  String.Join("\n ", LastLog.Select(x=> $"{ x.CancelLog} {x.CancelArgument }"));
        }

        public Stack<CancelLastLog> LastLog { get; set; }
    }
    internal class CalculatorDivideByZeroException: CalcukatorException
    {
        public CalculatorDivideByZeroException(string msg, Stack<CancelLastLog> lastLog) : base(msg, lastLog)
        {

        }
        public CalculatorDivideByZeroException(string msg, Exception ex) : base(msg, ex)
        {

        }
        public CalculatorDivideByZeroException(string msg) : base(msg)
        {

        }
    }
    internal class CalculateOperationCauseOverflowException: CalcukatorException
    {
        public CalculateOperationCauseOverflowException(string msg, Stack<CancelLastLog> lastLog) : base(msg, lastLog)
        {

        }
        public CalculateOperationCauseOverflowException(string msg, Exception ex) : base(msg, ex)
        {

        }
        public CalculateOperationCauseOverflowException(string msg) : base(msg)
        {

        }
    }
}
